using ResourceOrdering.Core.Enums;
using ResourceOrdering.Core.Events;
using ResourceOrdering.Core.Models;
using ResourceOrdering.Core.Services;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResourceOrderingSystem
{
    public partial class LoginForm : Form
    {
        #region Поля и свойства

        private readonly string _connectionString;
        private readonly AuthService _authService;

        #endregion

        #region Конструктор и инициализация

        // Конструктор формы
        public LoginForm()
        {
            InitializeComponent();
            _connectionString = ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString;

            _authService = new AuthService();
            SubscribeToAuthServiceEvents();

            SetupForm();
        }

        // Настройка элементов формы
        private void SetupForm()
        {
            txtPassword.PasswordChar = '●';
            txtPassword.UseSystemPasswordChar = false;
            txtUsername.Focus();

            txtUsername.TabIndex = 1;
            txtPassword.TabIndex = 2;
            btnLogin.TabIndex = 3;
            btnExit.TabIndex = 4;

            AddDebugButtonToForm();

            txtUsername.KeyDown += TxtUsername_KeyDown;
            txtPassword.KeyDown += TxtPassword_KeyDown;
        }

        // Добавление отладочной кнопки для исправления хэшей
        private void AddDebugButtonToForm()
        {
            var btnFixHashes = new Button
            {
                Text = "Исправить хэши",
                Location = new Point(150, 180),
                Size = new Size(120, 25),
                TabIndex = 5,
                BackColor = Color.LightYellow,
                FlatStyle = FlatStyle.Flat
            };

            btnFixHashes.Click += (s, e) =>
            {
                if (MessageBox.Show("Это обновит все пароли в базе данных.\n" +
                                   "Продолжить?",
                                   "Подтверждение",
                                   MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    FixPasswordHashesInDatabase();
                }
            };

            this.Controls.Add(btnFixHashes);

            var lblDebugInfo = new Label
            {
                Text = "Используйте эту кнопку только если не можете войти",
                Location = new Point(20, 210),
                Size = new Size(300, 30),
                ForeColor = Color.Gray,
                Font = new Font("Arial", 8)
            };

            this.Controls.Add(lblDebugInfo);
        }

        // Подписка на события сервиса аутентификации
        private void SubscribeToAuthServiceEvents()
        {
            _authService.UserAuthenticated += (sender, e) =>
            {
                Console.WriteLine($"Пользователь {e.Login} успешно аутентифицирован в {e.LoginTime}");
            };

            _authService.UserBlocked += (sender, e) =>
            {
                LogBlockedAttempt(e);
                NotifyAdminAboutBlock(e);
                ShowBlockedMessageToUser(e);
            };

            _authService.NotificationReceived += (sender, message) =>
            {
                Console.WriteLine($"AuthService notification: {message}");
            };
        }

        #endregion

        #region Обработчики событий интерфейса

        // Обработка клавиши Enter в поле логина
        private void TxtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        // Обработка клавиши Enter в поле пароля
        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        // Нажатие кнопки "Войти"
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            await PerformLoginAsync();
        }

        // Нажатие кнопки "Выход"
        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти из программы?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Показать/скрыть пароль
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        #endregion

        #region Логика аутентификации

        // Выполнение входа
        private async Task PerformLoginAsync()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                SetControlsEnabled(false);

                User currentUser = await _authService.AuthenticateAsync(username, password);

                if (currentUser != null)
                {
                    MessageBox.Show($"Успешный вход!\nДобро пожаловать, {currentUser.FullName}!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    OpenMainForm(currentUser);
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{sqlEx.Message}\n\n" +
                               "Проверьте:\n" +
                               "1. Запущен ли SQL Server\n" +
                               "2. Существует ли база данных DBResource\n" +
                               "3. Правильность строки подключения в App.config",
                               "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetControlsEnabled(true);
            }
        }

        #endregion

        #region Вспомогательные методы работы с паролями

        // Вызов метода исправления хэшей паролей
        private void FixPasswordHashesInDatabase()
        {
            _authService.FixPasswordHashesInDatabase();

            MessageBox.Show("Хэши паролей обновлены!\n\n" +
                          "Теперь можно войти с паролями:\n" +
                          "• admin / admin123\n" +
                          "• manager / manager1\n" +
                          "• user1 / 1\n" +
                          "• user2 / 12\n" +
                          "• user3 / 123\n" +
                          "• user4 / 1234",
                          "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Управление формой и навигация

        // Открытие главной формы после успешного входа
        private void OpenMainForm(User user)
        {
            MainForm mainForm = new MainForm(user);

            mainForm.FormClosed += (s, args) =>
            {
                this.Show();
                ClearForm();
            };

            this.Hide();
            mainForm.Show();
        }

        // Очистка полей формы
        private void ClearForm()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtUsername.Focus();
        }

        // Блокировка/разблокировка элементов управления во время аутентификации
        private void SetControlsEnabled(bool enabled)
        {
            txtUsername.Enabled = enabled;
            txtPassword.Enabled = enabled;
            btnLogin.Enabled = enabled;
            btnExit.Enabled = enabled;
            chkShowPassword.Enabled = enabled;
            btnLogin.Text = enabled ? "Войти" : "Подключение...";
        }

        #endregion

        #region Вспомогательные методы логирования и уведомлений

        // Получение IP-адреса клиента
        private string GetClientIpAddress()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch { }
            return "127.0.0.1";
        }

        // Получение информации о пользовательском агенте
        private string GetUserAgent()
        {
            return $"Windows {Environment.OSVersion.Version} | .NET {Environment.Version}";
        }

        // Логирование блокировки аккаунта
        private void LogBlockedAttempt(UserBlockedEventArgs e)
        {
            string logEntry = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] [SECURITY] [USER_BLOCKED] " +
                            $"UserID: {e.UserId}, Login: {e.Login}, " +
                            $"Reason: {e.Reason}, IP: {GetClientIpAddress()}, " +
                            $"Message: {e.Message}";

            Console.WriteLine(logEntry);

            try
            {
                System.IO.File.AppendAllText("security_log.txt", logEntry + Environment.NewLine);
            }
            catch { }
        }

        // Уведомление администратора о блокировке
        private void NotifyAdminAboutBlock(UserBlockedEventArgs e)
        {
            Console.WriteLine($"Уведомление администратору: {e.Message}");
        }

        // Показ сообщения пользователю о блокировке
        private void ShowBlockedMessageToUser(UserBlockedEventArgs e)
        {
            if (e.IsPermanent)
            {
                string message = $"Пользователь '{e.FullName}' ({e.Login}) заблокирован.\n\n" +
                               "Причина: аккаунт деактивирован администратором\n" +
                               "Для восстановления доступа обратитесь к администратору.";

                MessageBox.Show(message, "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (e.UnlockDate.HasValue)
            {
                string message = $"Аккаунт '{e.Login}' временно заблокирован до {e.UnlockDate:dd.MM.yyyy HH:mm}.\n\n" +
                               $"Причина: {e.Reason}\n" +
                               "Попробуйте войти позже или обратитесь к администратору.";

                MessageBox.Show(message, "Временная блокировка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}