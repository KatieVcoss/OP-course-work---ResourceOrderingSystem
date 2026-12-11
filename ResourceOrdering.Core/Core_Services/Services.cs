using ResourceOrdering.Core.Enums;
using ResourceOrdering.Core.Events;
using ResourceOrdering.Core.Interfaces;
using ResourceOrdering.Core.Models;
using ResourceOrdering.Core.Security;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace ResourceOrdering.Core.Services
{
    public class AuthService : INotifier
    {
        // Строка подключения к базе данных
        private readonly string _connectionString;

        // События сервиса аутентификации
        public event EventHandler<UserAuthenticatedEventArgs> UserAuthenticated;
        public event EventHandler<string> NotificationReceived;
        public event EventHandler<UserBlockedEventArgs> UserBlocked;

        // Конструктор: загрузка строки подключения из конфигурации
        public AuthService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString;
        }

        #region Основные методы аутентификации

        // Аутентификация пользователя по логину и паролю
        public async Task<User> AuthenticateAsync(string login, string password)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var command = new SqlCommand(
                        @"SELECT UserId, Login, PasswordHash, Role, DepartmentId, FullName, 
                                 IsActive, FailedLoginAttempts, LastFailedLogin, 
                                 LockedUntil, IsLocked
                          FROM Users 
                          WHERE Login = @Login", connection);

                    command.Parameters.AddWithValue("@Login", login);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            int userId = (int)reader["UserId"];
                            string fullName = reader["FullName"].ToString();
                            bool isActive = Convert.ToBoolean(reader["IsActive"]);

                            // Проверка временной блокировки
                            bool isLocked = reader["IsLocked"] != DBNull.Value &&
                                          Convert.ToBoolean(reader["IsLocked"]);
                            DateTime? lockedUntil = reader["LockedUntil"] == DBNull.Value ?
                                                  null : (DateTime?)reader["LockedUntil"];

                            if (isLocked && lockedUntil.HasValue && lockedUntil > DateTime.Now)
                            {
                                OnUserBlocked(new UserBlockedEventArgs
                                {
                                    UserId = userId,
                                    Login = login,
                                    FullName = fullName,
                                    BlockedTime = DateTime.Now,
                                    Message = $"Аккаунт '{login}' временно заблокирован до {lockedUntil:dd.MM.yyyy HH:mm}",
                                    BlockedBy = "System",
                                    Reason = "Временная блокировка из-за неудачных попыток",
                                    IsPermanent = false,
                                    UnlockDate = lockedUntil
                                });

                                SendNotification($"Аккаунт '{login}' временно заблокирован");
                                return null;
                            }

                            if (!isActive)
                            {
                                OnUserBlocked(new UserBlockedEventArgs
                                {
                                    UserId = userId,
                                    Login = login,
                                    FullName = fullName,
                                    BlockedTime = DateTime.Now,
                                    Message = $"Пользователь '{fullName}' ({login}) заблокирован!",
                                    BlockedBy = "Administrator",
                                    Reason = "Неактивный аккаунт",
                                    IsPermanent = true
                                });

                                SendNotification($"Пользователь '{login}' заблокирован");
                                return null;
                            }

                            string storedHash = reader["PasswordHash"].ToString();

                            if (PasswordHasher.VerifyPassword(password, storedHash))
                            {
                                // Сброс счетчика неудачных попыток и блокировки при успешном входе
                                await ResetFailedAttemptsAndLock(userId);

                                // Обновляем дату последнего входа
                                await UpdateLastLoginDate(userId);

                                return await CreateUserFromReader(reader);
                            }
                            else
                            {
                                // Неверный пароль - увеличение счетчика неудачных попыток
                                await IncrementFailedAttempts(userId);

                                // Проверка необходимости временной блокировки
                                await CheckAndTemporarilyBlock(userId, login, fullName);

                                SendNotification("Неверный пароль");
                                return null;
                            }
                        }
                    }
                }

                SendNotification("Неверный логин или пароль");
                return null;
            }
            catch (Exception ex)
            {
                SendNotification($"Ошибка аутентификации: {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Методы управления учетными записями

        // Создание объекта User на основе данных из SqlDataReader
        private async Task<User> CreateUserFromReader(SqlDataReader reader)
        {
            string roleString = reader["Role"].ToString();
            User user = CreateUserByRole(roleString);

            user.Id = (int)reader["UserId"];
            user.Login = reader["Login"].ToString();
            user.PasswordHash = reader["PasswordHash"].ToString();
            user.FullName = reader["FullName"].ToString();
            user.IsActive = true;

            if (reader["DepartmentId"] != DBNull.Value)
            {
                user.DepartmentId = (int?)reader["DepartmentId"];
            }

            // Получаем название отдела
            user.DepartmentName = await GetDepartmentNameAsync(user.DepartmentId);

            OnUserAuthenticated(user);
            return user;
        }

        // Создание пользователя в зависимости от роли
        private User CreateUserByRole(string role)
        {
            switch (role)
            {
                case "Admin":
                    return new Administrator();
                case "Manager":
                    return new Manager();
                case "Employee":
                    return new Employee();
                default:
                    return new Employee();
            }
        }

        // Получение названия отдела по его ID
        private async Task<string> GetDepartmentNameAsync(int? departmentId)
        {
            if (!departmentId.HasValue)
                return "Администрация";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(
                        "SELECT DepartmentName FROM Departments WHERE DepartmentId = @DepartmentId",
                        connection);
                    command.Parameters.AddWithValue("@DepartmentId", departmentId.Value);

                    var result = await command.ExecuteScalarAsync();
                    return result?.ToString() ?? "Неизвестный отдел";
                }
            }
            catch
            {
                return "Неизвестный отдел";
            }
        }

        #endregion

        #region Методы безопасности и блокировок

        // Увеличение счетчика неудачных попыток входа
        private async Task IncrementFailedAttempts(int userId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(
                        @"UPDATE Users SET 
                            FailedLoginAttempts = ISNULL(FailedLoginAttempts, 0) + 1, 
                            LastFailedLogin = GETDATE() 
                          WHERE UserId = @UserId",
                        connection);
                    command.Parameters.AddWithValue("@UserId", userId);
                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка увеличения счетчика попыток: {ex.Message}");
            }
        }

        // Проверка необходимости блокировки после неудачных попыток
        private async Task CheckAndTemporarilyBlock(int userId, string login, string fullName)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var getAttemptsCmd = new SqlCommand(
                        "SELECT FailedLoginAttempts FROM Users WHERE UserId = @UserId",
                        connection);
                    getAttemptsCmd.Parameters.AddWithValue("@UserId", userId);

                    var result = await getAttemptsCmd.ExecuteScalarAsync();
                    int failedAttempts = result != DBNull.Value ? Convert.ToInt32(result) : 0;

                    if (failedAttempts >= 5)
                    {
                        // Блокировка аккаунта на 15 минут
                        await LockUserAccount(userId, 15);

                        OnUserBlocked(new UserBlockedEventArgs
                        {
                            UserId = userId,
                            Login = login,
                            FullName = fullName,
                            BlockedTime = DateTime.Now,
                            Message = $"Аккаунт '{login}' временно заблокирован на 15 минут из-за 5 неудачных попыток входа",
                            BlockedBy = "System",
                            Reason = "Превышено количество неудачных попыток входа",
                            IsPermanent = false,
                            UnlockDate = DateTime.Now.AddMinutes(15)
                        });

                        SendNotification($"Аккаунт '{login}' заблокирован на 15 минут");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка проверки блокировки: {ex.Message}");
            }
        }

        // Блокировка учетной записи на указанное количество минут
        private async Task LockUserAccount(int userId, int minutes)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(
                        @"UPDATE Users SET 
                            IsLocked = 1, 
                            LockedUntil = DATEADD(MINUTE, @Minutes, GETDATE()) 
                          WHERE UserId = @UserId",
                        connection);
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Minutes", minutes);
                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка блокировки аккаунта: {ex.Message}");
            }
        }

        // Сброс счетчика неудачных попыток и снятие блокировки
        private async Task ResetFailedAttemptsAndLock(int userId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(
                        @"UPDATE Users SET 
                            FailedLoginAttempts = 0,
                            IsLocked = 0,
                            LockedUntil = NULL 
                          WHERE UserId = @UserId",
                        connection);
                    command.Parameters.AddWithValue("@UserId", userId);
                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сброса блокировки: {ex.Message}");
            }
        }

        // Обновление даты последнего входа
        private async Task UpdateLastLoginDate(int userId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    var command = new SqlCommand(
                        "UPDATE Users SET LastLoginDate = GETDATE() WHERE UserId = @UserId",
                        connection);
                    command.Parameters.AddWithValue("@UserId", userId);
                    await command.ExecuteNonQueryAsync();
                }
            }
            catch
            {
                // Игнорируем ошибки обновления даты
            }
        }

        #endregion

        #region Методы событий

        // Вызов события успешной аутентификации
        protected virtual void OnUserAuthenticated(User user)
        {
            UserAuthenticated?.Invoke(this, new UserAuthenticatedEventArgs
            {
                UserId = user.Id,
                Login = user.Login,
                FullName = user.FullName,
                Role = user.Role.ToString(),
                LoginTime = DateTime.Now
            });
        }

        // Вызов события блокировки пользователя
        protected virtual void OnUserBlocked(UserBlockedEventArgs e)
        {
            UserBlocked?.Invoke(this, e);
        }

        // Отправка уведомления
        public void SendNotification(string message)
        {
            NotificationReceived?.Invoke(this, message);
        }

        #endregion

        #region Методы работы с паролями

        // Обновление хэшей паролей в базе данных (для отладки)
        public void FixPasswordHashesInDatabase()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    var users = new[]
                    {
                        new { Login = "admin", Password = "admin123" },
                        new { Login = "manager", Password = "manager1" },
                        new { Login = "user1", Password = "1" },
                        new { Login = "user2", Password = "12" },
                        new { Login = "user3", Password = "123" },
                        new { Login = "user4", Password = "1234" }
                    };

                    int updatedCount = 0;

                    foreach (var user in users)
                    {
                        string newHash = PasswordHasher.HashPassword(user.Password);

                        var updateCmd = new SqlCommand(
                            "UPDATE Users SET PasswordHash = @PasswordHash WHERE Login = @Login",
                            connection);
                        updateCmd.Parameters.AddWithValue("@PasswordHash", newHash);
                        updateCmd.Parameters.AddWithValue("@Login", user.Login);

                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            updatedCount++;
                            Console.WriteLine($"Обновлен хэш для {user.Login}: {newHash}");
                        }
                    }

                    SendNotification($"Обновлено {updatedCount} хэшей паролей!");
                }
            }
            catch (Exception ex)
            {
                SendNotification($"Ошибка при обновлении хэшей: {ex.Message}");
            }
        }

        #endregion
    }
}