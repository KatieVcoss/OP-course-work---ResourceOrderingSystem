// ResourceOrdering.Data/DataLayer.cs
using ResourceOrdering.Core.Enums;
using ResourceOrdering.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Drawing;        // Добавьте для Color

namespace ResourceOrdering.Data
{
    // ============================================
    // 1. МОДЕЛИ ДЛЯ БАЗЫ ДАННЫХ
    // ============================================

    // Эти классы используются только для работы с БД
    public class DbUser
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public int? DepartmentId { get; set; }
        public string FullName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string DepartmentName { get; set; }
    }

    public class DbResource
    {
        public int ResourceId { get; set; }
        public string ResourceName { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public int MinQuantity { get; set; }
        public int? SupplierId { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsAvailable { get; set; }
        public string Unit { get; set; }
        public string SupplierName { get; set; }
    }

    public class DbOrder
    {
        public int OrderId { get; set; }
        public int ResourceId { get; set; }
        public int? ReservationId { get; set; }
        public int QuantityOrdered { get; set; }
        public DateTime OrderDate { get; set; }
        public string RequesterName { get; set; }
        public string Department { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public int UserId { get; set; }
    }

    public class DbReservation
    {
        public int Id { get; set; }
        public int ResourceId { get; set; }
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
    }

    public class DbDepartment
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }
    }

    public class DbSupplier
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int Rating { get; set; }
    }

    // ============================================
    // 2. КОНКРЕТНЫЕ КЛАССЫ РЕСУРСОВ
    // ============================================

    /// <summary>
    /// Конкретная реализация Resource для работы с базой данных
    /// </summary>
    public class DatabaseResource : Resource
    {
        public DatabaseResource() { }

        public DatabaseResource(int id, string name, string category, decimal price, int totalQuantity, int availableQuantity)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
            TotalQuantity = totalQuantity;
            AvailableQuantity = availableQuantity;
        }

        public override bool CanBeOrdered(int quantity)
        {
            return AvailableQuantity >= quantity;
        }

        public override decimal CalculateTotal(int quantity)
        {
            return Price * quantity;
        }
    }

    /// <summary>
    /// Ресурс с информацией о доступности (для отображения)
    /// </summary>
    public class AvailableResource : DatabaseResource
    {
        public string Description { get; set; }
        public string Unit { get; set; }
        public string SupplierName { get; set; }
        public int MinQuantity { get; set; }
    }

    // ============================================
    // 3. ОСНОВНОЙ КЛАСС ДЛЯ РАБОТЫ С БАЗОЙ ДАННЫХ
    // ============================================

    /// <summary>
    /// Легковесный микро-ORM для работы с базой данных
    /// (кастомная реализация вместо Dapper)
    /// </summary>
    public class DataAccess : IDisposable
    {
        private readonly string _connectionString;
        private SqlConnection _connection;
        public string ConnectionString => _connectionString;

        public DataAccess(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ===== ОСНОВНЫЕ МЕТОДЫ =====

        /// <summary>
        /// Выполняет запрос и возвращает список объектов
        /// </summary>
        public List<T> Query<T>(string sql, object parameters = null) where T : class, new()
        {
            using (var cmd = CreateCommand(sql, parameters))
            using (var reader = cmd.ExecuteReader())
            {
                return MapToList<T>(reader);
            }
        }

        /// <summary>
        /// Выполняет запрос и возвращает первый результат
        /// </summary>
        public T QuerySingle<T>(string sql, object parameters = null) where T : class, new()
        {
            using (var cmd = CreateCommand(sql, parameters))
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                    return MapToObject<T>(reader);
                return default(T);
            }
        }

        /// <summary>
        /// Выполняет SQL-команду (INSERT, UPDATE, DELETE)
        /// </summary>
        public int Execute(string sql, object parameters = null)
        {
            using (var cmd = CreateCommand(sql, parameters))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Выполняет запрос и возвращает скалярное значение
        /// </summary>
        public object Scalar(string sql, object parameters = null)
        {
            using (var cmd = CreateCommand(sql, parameters))
            {
                return cmd.ExecuteScalar();
            }
        }

        // ===== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ =====

        private SqlConnection GetConnection()
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
            {
                _connection = new SqlConnection(_connectionString);
                _connection.Open();
            }
            return _connection;
        }

        private SqlCommand CreateCommand(string sql, object parameters)
        {
            var cmd = new SqlCommand(sql, GetConnection());

            if (parameters != null)
            {
                foreach (var prop in parameters.GetType().GetProperties())
                {
                    var value = prop.GetValue(parameters);
                    cmd.Parameters.AddWithValue($"@{prop.Name}", value ?? DBNull.Value);
                }
            }

            return cmd;
        }

        private List<T> MapToList<T>(SqlDataReader reader) where T : class, new()
        {
            var results = new List<T>();

            while (reader.Read())
            {
                results.Add(MapToObject<T>(reader));
            }

            return results;
        }

        private T MapToObject<T>(SqlDataReader reader) where T : class, new()
        {
            var item = new T();
            var properties = typeof(T).GetProperties();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                var fieldName = reader.GetName(i);
                var property = Array.Find(properties, p =>
                    string.Equals(p.Name, fieldName, StringComparison.OrdinalIgnoreCase));

                if (property != null && property.CanWrite && !reader.IsDBNull(i))
                {
                    var value = reader.GetValue(i);
                    property.SetValue(item, ConvertValue(value, property.PropertyType));
                }
            }

            return item;
        }

        private object ConvertValue(object value, Type targetType)
        {
            if (value == null || value == DBNull.Value)
                return null;

            if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
                targetType = Nullable.GetUnderlyingType(targetType);

            if (targetType == typeof(bool))
                return Convert.ToBoolean(value);
            else if (targetType == typeof(int))
                return Convert.ToInt32(value);
            else if (targetType == typeof(decimal))
                return Convert.ToDecimal(value);
            else if (targetType == typeof(DateTime))
                return Convert.ToDateTime(value);
            else if (targetType == typeof(double))
                return Convert.ToDouble(value);
            else if (targetType == typeof(float))
                return Convert.ToSingle(value);
            else if (targetType == typeof(long))
                return Convert.ToInt64(value);
            else if (targetType == typeof(short))
                return Convert.ToInt16(value);
            else if (targetType == typeof(byte))
                return Convert.ToByte(value);
            else if (targetType.IsEnum)
                return Enum.Parse(targetType, value.ToString());
            else
                return value;
        }

        public void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }

    // ============================================
    // 4. РЕПОЗИТОРИИ ДЛЯ КОНКРЕТНЫХ СУЩНОСТЕЙ
    // ============================================

    /// <summary>
    /// Репозиторий для работы с пользователями
    /// </summary>
    public class UserRepository : IDisposable
    {
        private readonly DataAccess _db;

        public UserRepository(DataAccess db)
        {
            _db = db;
        }

        public UserRepository(string connectionString)
        {
            _db = new DataAccess(connectionString);
        }

        /// <summary>
        /// Получить пользователя по логину
        /// </summary>
        public User GetByLogin(string login)
        {
            var sql = @"
                SELECT UserId, Login, PasswordHash, Role, DepartmentId, 
                       FullName, IsActive, Email, Phone, CreatedDate
                FROM Users 
                WHERE Login = @Login";

            var dbUser = _db.QuerySingle<DbUser>(sql, new { Login = login });

            return ConvertToUser(dbUser);
        }

        /// <summary>
        /// Получить всех пользователей
        /// </summary>
        public List<User> GetAll()
        {
            var sql = @"
                SELECT u.*, d.DepartmentName
                FROM Users u
                LEFT JOIN Departments d ON u.DepartmentId = d.DepartmentId
                ORDER BY u.FullName";

            var dbUsers = _db.Query<DbUser>(sql);
            var users = new List<User>();

            foreach (var dbUser in dbUsers)
            {
                users.Add(ConvertToUser(dbUser));
            }

            return users;
        }

        /// <summary>
        /// Получить пользователей по роли
        /// </summary>
        public List<User> GetByRole(string role)
        {
            var sql = @"
                SELECT u.*, d.DepartmentName
                FROM Users u
                LEFT JOIN Departments d ON u.DepartmentId = d.DepartmentId
                WHERE u.Role = @Role
                ORDER BY u.FullName";

            var dbUsers = _db.Query<DbUser>(sql, new { Role = role });
            var users = new List<User>();

            foreach (var dbUser in dbUsers)
            {
                users.Add(ConvertToUser(dbUser));
            }

            return users;
        }

        /// <summary>
        /// Обновить дату последнего входа
        /// </summary>
        public void UpdateLastLogin(int userId)
        {
            _db.Execute(
                "UPDATE Users SET LastLoginDate = GETDATE() WHERE UserId = @UserId",
                new { UserId = userId });
        }

        private User ConvertToUser(DbUser dbUser)
        {
            if (dbUser == null) return null;

            User user;

            // Старый синтаксис для C# 7.3
            if (dbUser.Role == "Admin")
                user = new Administrator();
            else if (dbUser.Role == "Manager")
                user = new Manager();
            else
                user = new Employee();

            user.Id = dbUser.UserId;
            user.Login = dbUser.Login;
            user.PasswordHash = dbUser.PasswordHash;

            // Старый синтаксис для Enum.Parse
            user.Role = (UserRole)Enum.Parse(typeof(UserRole), dbUser.Role);

            user.FullName = dbUser.FullName;
            user.IsActive = dbUser.IsActive;
            user.DepartmentId = dbUser.DepartmentId;
            user.CreatedDate = dbUser.CreatedDate;
            user.DepartmentName = dbUser.DepartmentName;

            // Добавляем свойства через reflection (если они есть в модели User)
            var userType = user.GetType();
            var emailProp = userType.GetProperty("Email");
            var phoneProp = userType.GetProperty("Phone");

            if (emailProp != null && emailProp.CanWrite)
                emailProp.SetValue(user, dbUser.Email);

            if (phoneProp != null && phoneProp.CanWrite)
                phoneProp.SetValue(user, dbUser.Phone);

            return user;
        }

        public void Dispose()
        {
            _db?.Dispose();
        }
    }

    /// <summary>
    /// Репозиторий для работы с ресурсами
    /// </summary>
    public class ResourceRepository : IDisposable
    {
        private readonly DataAccess _db;

        public ResourceRepository(DataAccess db)
        {
            _db = db;
        }

        public ResourceRepository(string connectionString)
        {
            _db = new DataAccess(connectionString);
        }

        /// <summary>
        /// Получить все ресурсы с информацией о доступности
        /// </summary>
        public List<AvailableResource> GetAvailableResources()
        {
            var sql = @"
                SELECT 
                    r.ResourceId,
                    r.ResourceName,
                    r.Category,
                    r.Price,
                    r.QuantityInStock,
                    (r.QuantityInStock - ISNULL(SUM(CASE WHEN rr.Status = 'Reserved' THEN rr.Quantity ELSE 0 END), 0)) as AvailableQuantity,
                    r.Description,
                    r.Unit,
                    s.SupplierName,
                    r.MinQuantity
                FROM Resources r
                LEFT JOIN Suppliers s ON r.SupplierId = s.SupplierId
                LEFT JOIN ResourceReservations rr ON r.ResourceId = rr.ResourceId AND rr.Status = 'Reserved'
                WHERE r.IsAvailable = 1
                GROUP BY r.ResourceId, r.ResourceName, r.Category, r.Price, 
                         r.QuantityInStock, r.Description, r.Unit, s.SupplierName, r.MinQuantity
                ORDER BY r.ResourceName";

            var dbResources = _db.Query<DbResource>(sql);
            var resources = new List<AvailableResource>();

            foreach (var dbRes in dbResources)
            {
                resources.Add(new AvailableResource
                {
                    Id = dbRes.ResourceId,
                    Name = dbRes.ResourceName,
                    Category = dbRes.Category,
                    Price = dbRes.Price,
                    TotalQuantity = dbRes.QuantityInStock,
                    AvailableQuantity = CalculateAvailableQuantity(dbRes),
                    Description = dbRes.Description,
                    Unit = dbRes.Unit,
                    SupplierName = dbRes.SupplierName,
                    MinQuantity = dbRes.MinQuantity
                });
            }

            return resources;
        }

        private int CalculateAvailableQuantity(DbResource resource)
        {
            // В реальном приложении здесь будет расчет с учетом бронирований
            // Пока возвращаем просто количество на складе
            return resource.QuantityInStock;
        }

        /// <summary>
        /// Получить ресурс по ID
        /// </summary>
        public DatabaseResource GetById(int resourceId)
        {
            var sql = @"
                SELECT ResourceId, ResourceName, Category, Price, 
                       QuantityInStock, Description, Unit, MinQuantity
                FROM Resources 
                WHERE ResourceId = @ResourceId";

            var dbRes = _db.QuerySingle<DbResource>(sql, new { ResourceId = resourceId });

            if (dbRes == null) return null;

            return new DatabaseResource
            {
                Id = dbRes.ResourceId,
                Name = dbRes.ResourceName,
                Category = dbRes.Category,
                Price = dbRes.Price,
                TotalQuantity = dbRes.QuantityInStock,
                AvailableQuantity = dbRes.QuantityInStock
            };
        }

        /// <summary>
        /// Получить ресурсы с низким запасом
        /// </summary>
        public List<DatabaseResource> GetLowStockResources()
        {
            var sql = @"
                SELECT ResourceId, ResourceName, Category, Price, 
                       QuantityInStock, Description, Unit, MinQuantity
                FROM Resources 
                WHERE QuantityInStock <= MinQuantity 
                  AND IsAvailable = 1
                ORDER BY QuantityInStock ASC";

            var dbResources = _db.Query<DbResource>(sql);
            var resources = new List<DatabaseResource>();

            foreach (var dbRes in dbResources)
            {
                resources.Add(new DatabaseResource
                {
                    Id = dbRes.ResourceId,
                    Name = dbRes.ResourceName,
                    Category = dbRes.Category,
                    Price = dbRes.Price,
                    TotalQuantity = dbRes.QuantityInStock,
                    AvailableQuantity = dbRes.QuantityInStock
                });
            }

            return resources;
        }

        /// <summary>
        /// Обновить количество на складе
        /// </summary>
        public void UpdateStock(int resourceId, int newQuantity)
        {
            _db.Execute(
                "UPDATE Resources SET QuantityInStock = @Quantity WHERE ResourceId = @ResourceId",
                new { Quantity = newQuantity, ResourceId = resourceId });
        }

        public void Dispose()
        {
            _db?.Dispose();
        }
    }

    /// <summary>
    /// Репозиторий для работы с заказами
    /// </summary>
    public class OrderRepository : IDisposable
    {
        private readonly DataAccess _db;

        public OrderRepository(DataAccess db)
        {
            _db = db;
        }

        public OrderRepository(string connectionString)
        {
            _db = new DataAccess(connectionString);
        }

        /// <summary>
        /// Получить все заказы
        /// </summary>
        public List<DbOrder> GetAll()
        {
            var sql = @"
                SELECT OrderId, ResourceId, ReservationId, QuantityOrdered,
                       OrderDate, RequesterName, Department, Status, Notes, UserId
                FROM Orders 
                ORDER BY OrderDate DESC";

            return _db.Query<DbOrder>(sql);
        }

        /// <summary>
        /// Получить заказы пользователя
        /// </summary>
        public List<DbOrder> GetByUser(int userId)
        {
            var sql = @"
                SELECT OrderId, ResourceId, ReservationId, QuantityOrdered,
                       OrderDate, RequesterName, Department, Status, Notes, UserId
                FROM Orders 
                WHERE UserId = @UserId
                ORDER BY OrderDate DESC";

            return _db.Query<DbOrder>(sql, new { UserId = userId });
        }

        /// <summary>
        /// Получить заказы по статусу
        /// </summary>
        public List<DbOrder> GetByStatus(string status)
        {
            var sql = @"
                SELECT OrderId, ResourceId, ReservationId, QuantityOrdered,
                       OrderDate, RequesterName, Department, Status, Notes, UserId
                FROM Orders 
                WHERE Status = @Status
                ORDER BY OrderDate DESC";

            return _db.Query<DbOrder>(sql, new { Status = status });
        }

        /// <summary>
        /// Получить заказ по ID
        /// </summary>
        public DbOrder GetById(int orderId)
        {
            var sql = @"
                SELECT OrderId, ResourceId, ReservationId, QuantityOrdered,
                       OrderDate, RequesterName, Department, Status, Notes, UserId
                FROM Orders 
                WHERE OrderId = @OrderId";

            return _db.QuerySingle<DbOrder>(sql, new { OrderId = orderId });
        }

        /// <summary>
        /// Создать новый заказ
        /// </summary>
        public int Create(Order order)
        {
            var sql = @"
                INSERT INTO Orders (ResourceId, QuantityOrdered, RequesterName, Department, Status, Notes, UserId, OrderDate)
                VALUES (@ResourceId, @Quantity, @RequesterName, @Department, @Status, @Notes, @UserId, @OrderDate);
                SELECT CAST(SCOPE_IDENTITY() as int)";

            var parameters = new
            {
                order.ResourceId,
                order.Quantity,
                order.RequesterName,
                order.Department,
                Status = order.Status.ToString(),
                order.Notes,
                order.UserId,
                OrderDate = DateTime.Now
            };

            return (int)_db.Scalar(sql, parameters);
        }

        /// <summary>
        /// Обновить статус заказа
        /// </summary>
        public void UpdateStatus(int orderId, string status)
        {
            _db.Execute(
                "UPDATE Orders SET Status = @Status WHERE OrderId = @OrderId",
                new { Status = status, OrderId = orderId });
        }

        /// <summary>
        /// Связать заказ с бронированием
        /// </summary>
        public void LinkToReservation(int orderId, int reservationId)
        {
            _db.Execute(
                "UPDATE Orders SET ReservationId = @ReservationId WHERE OrderId = @OrderId",
                new { ReservationId = reservationId, OrderId = orderId });
        }

        public void Dispose()
        {
            _db?.Dispose();
        }
    }

    // ============================================
    // 5. СЕРВИСЫ ДЛЯ БИЗНЕС-ЛОГИКИ
    // ============================================

    /// <summary>
    /// Сервис для работы с аутентификацией
    /// </summary>
    public class AuthService : IDisposable
    {
        private readonly DataAccess _db;

        public AuthService(string connectionString)
        {
            _db = new DataAccess(connectionString);
        }

        /// <summary>
        /// Аутентификация пользователя
        /// </summary>
        public User Authenticate(string login, string password)
        {
            var sql = @"
                SELECT UserId, Login, PasswordHash, Role, DepartmentId, 
                       FullName, IsActive, Email, Phone, CreatedDate
                FROM Users 
                WHERE Login = @Login";

            var dbUser = _db.QuerySingle<DbUser>(sql, new { Login = login });

            if (dbUser == null || !dbUser.IsActive)
                return null;

            // Проверка пароля (SHA256)
            string inputHash = ComputeSHA256Hash(password);
            if (inputHash == dbUser.PasswordHash)
            {
                // Обновляем дату последнего входа
                _db.Execute(
                    "UPDATE Users SET LastLoginDate = GETDATE() WHERE UserId = @UserId",
                    new { UserId = dbUser.UserId });

                return ConvertToUser(dbUser);
            }

            return null;
        }

        private string ComputeSHA256Hash(string input)
        {
            using (System.Security.Cryptography.SHA256 sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private User ConvertToUser(DbUser dbUser)
        {
            if (dbUser == null) return null;

            User user;

            if (dbUser.Role == "Admin")
                user = new Administrator();
            else if (dbUser.Role == "Manager")
                user = new Manager();
            else
                user = new Employee();

            user.Id = dbUser.UserId;
            user.Login = dbUser.Login;
            user.PasswordHash = dbUser.PasswordHash;
            user.Role = (UserRole)Enum.Parse(typeof(UserRole), dbUser.Role);
            user.FullName = dbUser.FullName;
            user.IsActive = dbUser.IsActive;
            user.DepartmentId = dbUser.DepartmentId;
            user.CreatedDate = dbUser.CreatedDate;

            // Добавляем свойства через reflection
            var userType = user.GetType();
            var emailProp = userType.GetProperty("Email");
            var phoneProp = userType.GetProperty("Phone");

            if (emailProp != null && emailProp.CanWrite)
                emailProp.SetValue(user, dbUser.Email);

            if (phoneProp != null && phoneProp.CanWrite)
                phoneProp.SetValue(user, dbUser.Phone);

            return user;
        }

        public void Dispose()
        {
            _db?.Dispose();
        }
    }

    // ============================================
    // 6. УТИЛИТЫ ДЛЯ РАБОТЫ С ДАННЫМИ
    // ============================================

    /// <summary>
    /// Утилиты для преобразования данных
    /// </summary>
    public static class DataUtils
    {
        /// <summary>
        /// Конвертирует список объектов в DataTable
        /// </summary>
        public static DataTable ToDataTable<T>(IEnumerable<T> items) where T : class
        {
            var table = new DataTable();

            if (items == null) return table;

            var properties = typeof(T).GetProperties();
            foreach (var prop in properties)
            {
                Type propType = prop.PropertyType;
                if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    propType = Nullable.GetUnderlyingType(propType);
                }

                table.Columns.Add(prop.Name, propType ?? typeof(string));
            }

            foreach (var item in items)
            {
                var row = table.NewRow();
                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item, null);
                    row[prop.Name] = value ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }
    }

    // ============================================
    // 7. СЕРВИСЫ ДЛЯ ФОРМ (Business Logic Layer)
    // ============================================

    /// <summary>
    /// Репозиторий для работы с бронированиями
    /// </summary>
    public class ReservationRepository : IDisposable
    {
        private readonly DataAccess _db;

        public ReservationRepository(DataAccess db)
        {
            _db = db;
        }

        public ReservationRepository(string connectionString)
        {
            _db = new DataAccess(connectionString);
        }

        public List<ResourceReservation> GetByOrder(int orderId)
        {
            var sql = "SELECT * FROM ResourceReservations WHERE OrderId = @OrderId";
            return _db.Query<ResourceReservation>(sql, new { OrderId = orderId });
        }

        public List<ReservationWithDetails> GetUserReservations(int userId)
        {
            var sql = @"
            SELECT 
                rr.Id as ReservationId,
                r.ResourceName,
                rr.Quantity,
                rr.Status,
                rr.CreatedDate,
                o.OrderId,
                o.Status as OrderStatus
            FROM ResourceReservations rr
            INNER JOIN Resources r ON rr.ResourceId = r.ResourceId
            INNER JOIN Orders o ON rr.OrderId = o.OrderId
            WHERE o.UserId = @UserId
            ORDER BY rr.CreatedDate DESC";

            return _db.Query<ReservationWithDetails>(sql, new { UserId = userId });
        }

        public int Create(ResourceReservation reservation)
        {
            var sql = @"
            INSERT INTO ResourceReservations (ResourceId, OrderId, Quantity, Status, CreatedDate)
            VALUES (@ResourceId, @OrderId, @Quantity, @Status, GETDATE());
            SELECT CAST(SCOPE_IDENTITY() as int)";

            var parameters = new
            {
                reservation.ResourceId,
                reservation.OrderId,
                reservation.Quantity,
                Status = reservation.Status.ToString() // Исправлено: преобразование enum в string
            };

            return (int)_db.Scalar(sql, parameters);
        }

        public void UpdateStatus(int reservationId, ReservationStatus status)
        {
            var sql = @"
            UPDATE ResourceReservations 
            SET Status = @Status, 
                CompletedDate = CASE WHEN @Status IN ('Committed', 'Released') THEN GETDATE() ELSE NULL END
            WHERE Id = @ReservationId";

            _db.Execute(sql, new { Status = status.ToString(), ReservationId = reservationId });
        }

        public void Dispose()
        {
            _db?.Dispose();
        }

        public class ReservationWithDetails
        {
            public int ReservationId { get; set; }
            public string ResourceName { get; set; }
            public int Quantity { get; set; }
            public string Status { get; set; }
            public DateTime CreatedDate { get; set; }
            public int OrderId { get; set; }
            public string OrderStatus { get; set; }
        }
    }

    /// <summary>
    /// Сервис для работы с созданием заказов
    /// </summary>
    public class OrderCreationService : IDisposable
    {
        private readonly DataAccess _db;
        private readonly ResourceRepository _resourceRepo;
        private readonly OrderRepository _orderRepo;
        private readonly ReservationRepository _reservationRepo;

        public OrderCreationService(string connectionString)
        {
            _db = new DataAccess(connectionString);
            _resourceRepo = new ResourceRepository(_db);
            _orderRepo = new OrderRepository(_db);
            _reservationRepo = new ReservationRepository(_db);
        }

        /// <summary>
        /// Получить все доступные ресурсы
        /// </summary>
        public List<AvailableResource> GetAvailableResources()
        {
            return _resourceRepo.GetAvailableResources();
        }

        /// <summary>
        /// Получить заказы пользователя
        /// </summary>
        public List<OrderWithDetails> GetUserOrders(int userId)
        {
            var orders = _orderRepo.GetByUser(userId);
            var result = new List<OrderWithDetails>();

            foreach (var order in orders)
            {
                var resource = _resourceRepo.GetById(order.ResourceId);
                var reservations = _reservationRepo.GetByOrder(order.OrderId);

                result.Add(new OrderWithDetails
                {
                    OrderId = order.OrderId,
                    ResourceName = resource?.Name ?? "Неизвестно",
                    QuantityOrdered = order.QuantityOrdered,
                    OrderDate = order.OrderDate,
                    Status = order.Status,
                    Department = order.Department,
                    Notes = order.Notes,
                    HasReservation = reservations.Count > 0,
                    ReservationStatus = reservations.Count > 0 ? reservations[0].Status.ToString() : null
                });
            }

            return result;
        }

        /// <summary>
        /// Получить бронирования пользователя
        /// </summary>
        public List<ReservationRepository.ReservationWithDetails> GetUserReservations(int userId)
        {
            return _reservationRepo.GetUserReservations(userId);
        }

        /// <summary>
        /// Создать заказ с бронированием
        /// </summary>
        public CreateOrderResult CreateOrderWithReservation(CreateOrderRequest request)
        {
            // Начинаем транзакцию
            using (var connection = new SqlConnection(_db.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Проверяем доступность ресурса
                        var availableResources = _resourceRepo.GetAvailableResources();
                        var resource = availableResources.FirstOrDefault(r => r.Id == request.ResourceId);

                        if (resource == null || resource.AvailableQuantity < request.Quantity)
                        {
                            return new CreateOrderResult
                            {
                                Success = false,
                                Message = $"Недостаточно доступных ресурсов. Доступно: {resource?.AvailableQuantity ?? 0}"
                            };
                        }

                        // 2. Создаем заказ
                        var order = new Order
                        {
                            ResourceId = request.ResourceId,
                            Quantity = request.Quantity,
                            RequesterName = request.RequesterName,
                            Department = request.Department,
                            Status = OrderStatus.Pending,
                            Notes = request.Notes,
                            UserId = request.UserId
                        };

                        int orderId = _orderRepo.Create(order);

                        // 3. Создаем бронирование
                        var reservation = new ResourceReservation
                        {
                            ResourceId = request.ResourceId,
                            OrderId = orderId,
                            Quantity = request.Quantity,
                            Status = ReservationStatus.Reserved
                        };

                        int reservationId = _reservationRepo.Create(reservation);

                        // 4. Связываем заказ с бронированием
                        _orderRepo.LinkToReservation(orderId, reservationId);

                        transaction.Commit();

                        return new CreateOrderResult
                        {
                            Success = true,
                            OrderId = orderId,
                            ReservationId = reservationId,
                            Message = $"Заказ #{orderId} успешно создан с бронированием #{reservationId}"
                        };
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return new CreateOrderResult
                        {
                            Success = false,
                            Message = $"Ошибка создания заказа: {ex.Message}"
                        };
                    }
                }
            }
        }

        public void Dispose()
        {
            _db?.Dispose();
            _resourceRepo?.Dispose();
            _orderRepo?.Dispose();
            _reservationRepo?.Dispose();
        }

        // Классы запросов и результатов
        public class CreateOrderRequest
        {
            public int ResourceId { get; set; }
            public int Quantity { get; set; }
            public string RequesterName { get; set; }
            public string Department { get; set; }
            public string Notes { get; set; }
            public int UserId { get; set; }
        }

        public class CreateOrderResult
        {
            public bool Success { get; set; }
            public int OrderId { get; set; }
            public int ReservationId { get; set; }
            public string Message { get; set; }
        }

        public class OrderWithDetails
        {
            public int OrderId { get; set; }
            public string ResourceName { get; set; }
            public int QuantityOrdered { get; set; }
            public DateTime OrderDate { get; set; }
            public string Status { get; set; }
            public string Department { get; set; }
            public string Notes { get; set; }
            public bool HasReservation { get; set; }
            public string ReservationStatus { get; set; }
        }
    }

    /// <summary>
    /// Сервис для управления заказами (менеджер/админ)
    /// </summary>
    public class OrderManagementService : IDisposable
    {
        private readonly DataAccess _db;
        private readonly OrderRepository _orderRepo;
        private readonly ResourceRepository _resourceRepo;
        private readonly ReservationRepository _reservationRepo;

        public OrderManagementService(string connectionString)
        {
            _db = new DataAccess(connectionString);
            _orderRepo = new OrderRepository(_db);
            _resourceRepo = new ResourceRepository(_db);
            _reservationRepo = new ReservationRepository(_db);
        }

        /// <summary>
        /// Получить все заказы с детальной информацией
        /// </summary>
        public List<OrderFullDetails> GetAllOrdersWithDetails()
        {
            var sql = @"
            SELECT 
                o.OrderId,
                r.ResourceName,
                r.Category,
                r.Description,
                o.QuantityOrdered,
                r.Price,
                CAST(o.QuantityOrdered * r.Price AS DECIMAL(10,2)) as TotalCost,
                o.OrderDate,
                o.RequesterName,
                o.Department,
                o.Status,
                u.FullName as UserFullName,
                u.Login as UserLogin,
                o.Notes,
                rr.Status as ReservationStatus,
                rr.Id as ReservationId
            FROM Orders o
            INNER JOIN Resources r ON o.ResourceId = r.ResourceId
            INNER JOIN Users u ON o.UserId = u.UserId
            LEFT JOIN ResourceReservations rr ON o.ReservationId = rr.Id
            ORDER BY o.OrderDate DESC";

            return _db.Query<OrderFullDetails>(sql);
        }

        /// <summary>
        /// Получить все бронирования с деталями
        /// </summary>
        public List<ReservationFullDetails> GetAllReservationsWithDetails()
        {
            var sql = @"
            SELECT 
                rr.Id as ReservationId,
                r.ResourceName,
                rr.Quantity,
                rr.Status,
                rr.CreatedDate,
                o.OrderId,
                o.Status as OrderStatus,
                u.FullName as UserName,
                u.DepartmentId,
                d.DepartmentName
            FROM ResourceReservations rr
            INNER JOIN Resources r ON rr.ResourceId = r.ResourceId
            INNER JOIN Orders o ON rr.OrderId = o.OrderId
            INNER JOIN Users u ON o.UserId = u.UserId
            LEFT JOIN Departments d ON u.DepartmentId = d.DepartmentId
            WHERE rr.Status IN ('Reserved', 'Committed', 'Released')
            ORDER BY rr.CreatedDate DESC";

            return _db.Query<ReservationFullDetails>(sql);
        }

        /// <summary>
        /// Утвердить заказ
        /// </summary>
        public bool ApproveOrder(int orderId)
        {
            using (var connection = new SqlConnection(_db.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Обновляем статус заказа
                        _orderRepo.UpdateStatus(orderId, "Approved");

                        // 2. Находим бронирование
                        var reservations = _reservationRepo.GetByOrder(orderId);
                        if (reservations.Count > 0)
                        {
                            // 3. Подтверждаем бронирование
                            _reservationRepo.UpdateStatus(reservations[0].Id, ReservationStatus.Committed);

                            // 4. Списываем ресурсы со склада
                            var order = _orderRepo.GetById(orderId);
                            if (order != null)
                            {
                                var resource = _resourceRepo.GetById(order.ResourceId);
                                if (resource != null)
                                {
                                    int newStock = resource.TotalQuantity - order.QuantityOrdered;
                                    _resourceRepo.UpdateStock(resource.Id, newStock);
                                }
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        /// <summary>
        /// Отменить заказ
        /// </summary>
        public bool CancelOrder(int orderId)
        {
            using (var connection = new SqlConnection(_db.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Обновляем статус заказа
                        _orderRepo.UpdateStatus(orderId, "Cancelled");

                        // 2. Находим и освобождаем бронирование
                        var reservations = _reservationRepo.GetByOrder(orderId);
                        if (reservations.Count > 0)
                        {
                            _reservationRepo.UpdateStatus(reservations[0].Id, ReservationStatus.Released);
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        /// <summary>
        /// Завершить заказ
        /// </summary>
        public bool CompleteOrder(int orderId)
        {
            try
            {
                _orderRepo.UpdateStatus(orderId, "Completed");
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Получить статистику по заказам
        /// </summary>
        public OrderStatistics GetOrderStatistics()
        {
            var sql = @"
            SELECT 
                COUNT(*) as TotalOrders,
                SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) as PendingOrders,
                SUM(CASE WHEN Status = 'Approved' THEN 1 ELSE 0 END) as ApprovedOrders,
                SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) as CompletedOrders,
                SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END) as CancelledOrders,
                SUM(o.QuantityOrdered * r.Price) as TotalAmount
            FROM Orders o
            INNER JOIN Resources r ON o.ResourceId = r.ResourceId";

            return _db.QuerySingle<OrderStatistics>(sql);
        }

        public void Dispose()
        {
            _db?.Dispose();
            _orderRepo?.Dispose();
            _resourceRepo?.Dispose();
            _reservationRepo?.Dispose();
        }

        // Классы для данных
        public class OrderFullDetails
        {
            public int OrderId { get; set; }
            public string ResourceName { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
            public int QuantityOrdered { get; set; }
            public decimal Price { get; set; }
            public decimal TotalCost { get; set; }
            public DateTime OrderDate { get; set; }
            public string RequesterName { get; set; }
            public string Department { get; set; }
            public string Status { get; set; }
            public string UserFullName { get; set; }
            public string UserLogin { get; set; }
            public string Notes { get; set; }
            public string ReservationStatus { get; set; }
            public int? ReservationId { get; set; }
        }

        public class ReservationFullDetails
        {
            public int ReservationId { get; set; }
            public string ResourceName { get; set; }
            public int Quantity { get; set; }
            public string Status { get; set; }
            public DateTime CreatedDate { get; set; }
            public int OrderId { get; set; }
            public string OrderStatus { get; set; }
            public string UserName { get; set; }
            public int? DepartmentId { get; set; }
            public string DepartmentName { get; set; }
        }

        public class OrderStatistics
        {
            public int TotalOrders { get; set; }
            public int PendingOrders { get; set; }
            public int ApprovedOrders { get; set; }
            public int CompletedOrders { get; set; }
            public int CancelledOrders { get; set; }
            public decimal TotalAmount { get; set; }
        }
    }

    /// <summary>
    /// Сервис для административной панели
    /// </summary>
    public class AdminService : IDisposable
    {
        private readonly DataAccess _db;

        public AdminService(string connectionString)
        {
            _db = new DataAccess(connectionString);
        }

        /// <summary>
        /// Получить все ресурсы
        /// </summary>
        public List<AdminResourceInfo> GetAllResources()
        {
            var sql = @"
            SELECT ResourceId, ResourceName, Category, Price, 
                   QuantityInStock, Unit, IsAvailable
            FROM Resources 
            ORDER BY ResourceName";

            return _db.Query<AdminResourceInfo>(sql);
        }

        /// <summary>
        /// Получить всех пользователей
        /// </summary>
        public List<AdminUserInfo> GetAllUsers()
        {
            var sql = @"
            SELECT u.UserId, u.Login, u.FullName, u.Role, u.IsActive, 
                   u.CreatedDate, d.DepartmentName
            FROM Users u
            LEFT JOIN Departments d ON u.DepartmentId = d.DepartmentId
            ORDER BY u.FullName";

            return _db.Query<AdminUserInfo>(sql);
        }

        /// <summary>
        /// Получить все заказы
        /// </summary>
        public List<AdminOrderInfo> GetAllOrders()
        {
            var sql = @"
            SELECT o.OrderId, r.ResourceName, o.QuantityOrdered, 
                   o.OrderDate, o.RequesterName, o.Department, o.Status,
                   (o.QuantityOrdered * r.Price) as TotalCost
            FROM Orders o
            INNER JOIN Resources r ON o.ResourceId = r.ResourceId
            ORDER BY o.OrderDate DESC";

            return _db.Query<AdminOrderInfo>(sql);
        }

        /// <summary>
        /// Получить все отделы
        /// </summary>
        public List<AdminDepartmentInfo> GetAllDepartments()
        {
            var sql = "SELECT DepartmentId, DepartmentName, Description FROM Departments";
            return _db.Query<AdminDepartmentInfo>(sql);
        }

        /// <summary>
        /// Получить всех поставщиков
        /// </summary>
        public List<AdminSupplierInfo> GetAllSuppliers()
        {
            var sql = "SELECT SupplierId, SupplierName, ContactPerson, Phone, Email, Address FROM Suppliers";
            return _db.Query<AdminSupplierInfo>(sql);
        }

        public void Dispose()
        {
            _db?.Dispose();
        }

        // Классы для административных данных
        public class AdminResourceInfo
        {
            public int ResourceId { get; set; }
            public string ResourceName { get; set; }
            public string Category { get; set; }
            public decimal Price { get; set; }
            public int QuantityInStock { get; set; }
            public string Unit { get; set; }
            public bool IsAvailable { get; set; }
        }

        public class AdminUserInfo
        {
            public int UserId { get; set; }
            public string Login { get; set; }
            public string FullName { get; set; }
            public string Role { get; set; }
            public bool IsActive { get; set; }
            public DateTime CreatedDate { get; set; }
            public string DepartmentName { get; set; }
        }

        public class AdminOrderInfo
        {
            public int OrderId { get; set; }
            public string ResourceName { get; set; }
            public int QuantityOrdered { get; set; }
            public DateTime OrderDate { get; set; }
            public string RequesterName { get; set; }
            public string Department { get; set; }
            public string Status { get; set; }
            public decimal TotalCost { get; set; }
        }

        public class AdminDepartmentInfo
        {
            public int DepartmentId { get; set; }
            public string DepartmentName { get; set; }
            public string Description { get; set; }
        }

        public class AdminSupplierInfo
        {
            public int SupplierId { get; set; }
            public string SupplierName { get; set; }
            public string ContactPerson { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string Address { get; set; }
        }
    }
}