using ResourceOrdering.Core.Models;
using ResourceOrdering.Core.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace ResourceOrderingSystem
{
    // Главная форма системы заказа ресурсов
    public partial class MainForm : Form
    {
        #region Поля

        private User _currentUser;
        private DatabaseService _dbService;

        #endregion

        #region Конструктор и инициализация

        // Конструктор: принимает авторизованного пользователя
        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _dbService = new DatabaseService();
            SetupMainForm();
        }

        // Настройка главной формы
        private void SetupMainForm()
        {
            // Установка заголовка формы
            Text = $"Система заказа ресурсов - {_currentUser.FullName} ({_currentUser.Role})";

            // Отображение информации о пользователе
            lblUserName.Text = $"Пользователь: {_currentUser.FullName}";
            lblUserRole.Text = $"Роль: {_currentUser.Role}";
            lblDepartment.Text = $"Отдел: {_currentUser.DepartmentName ?? "Не указан"}";

            // Настройка видимости кнопок по роли
            ConfigureButtonsByRole();

            // Загрузка данных пользователя
            LoadUserData();
        }

        // Настройка кнопок в зависимости от роли пользователя
        private void ConfigureButtonsByRole()
        {
            bool isAdmin = _currentUser.Role == ResourceOrdering.Core.Enums.UserRole.Admin;
            bool isManager = _currentUser.Role == ResourceOrdering.Core.Enums.UserRole.Manager;
            bool isEmployee = _currentUser.Role == ResourceOrdering.Core.Enums.UserRole.Employee;

            // Видимость кнопок
            btnCreateOrder.Visible = isEmployee || isManager || isAdmin;
            btnManageOrders.Visible = isManager;
            btnAdminPanel.Visible = isAdmin;

            // Настройка приветственного сообщения
            if (isAdmin)
            {
                lblWelcome.Text = $"Добро пожаловать, Администратор {_currentUser.FullName}!";
                lblWelcome.ForeColor = System.Drawing.Color.Red;
            }
            else if (isManager)
            {
                lblWelcome.Text = $"Добро пожаловать, Менеджер {_currentUser.FullName}!";
                lblWelcome.ForeColor = System.Drawing.Color.Orange;
            }
            else
            {
                lblWelcome.Text = $"Добро пожаловать, {_currentUser.FullName}!";
                lblWelcome.ForeColor = System.Drawing.Color.Blue;
            }
        }

        // Загрузка данных пользователя
        private void LoadUserData()
        {
            // Отображение основной информации
            lblUserInfo.Text = $"ID: {_currentUser.Id}, Активен: {(_currentUser.IsActive ? "Да" : "Нет")}";

            // Формирование списка возможностей пользователя
            string capabilities = "Возможности пользователя:\n\n";
            if (_currentUser.CanCreateOrder()) capabilities += "✓ Создавать заказы\n";
            if (_currentUser.CanViewOrders()) capabilities += "✓ Просматривать заказы\n";
            if (_currentUser.CanManageSystem()) capabilities += "✓ Управлять системой\n";

            txtCapabilities.Text = capabilities;
        }

        #endregion

        #region Обработчики событий кнопок

        // Нажатие кнопки "Создать заказ"
        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            var createOrderForm = new CreateOrderForm(_currentUser);
            createOrderForm.ShowDialog();
        }

        // Нажатие кнопки "Управление заказами"
        private void btnManageOrders_Click(object sender, EventArgs e)
        {
            // Проверка прав доступа
            if (_currentUser.Role != ResourceOrdering.Core.Enums.UserRole.Manager &&
                _currentUser.Role != ResourceOrdering.Core.Enums.UserRole.Admin)
            {
                MessageBox.Show("У вас недостаточно прав для доступа к управлению заказами",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ordersForm = new OrdersManagementForm(_currentUser);
            ordersForm.ShowDialog();
        }

        // Нажатие кнопки "Панель администратора"
        private void btnAdminPanel_Click(object sender, EventArgs e)
        {
            // Проверка прав доступа
            if (_currentUser.Role != ResourceOrdering.Core.Enums.UserRole.Admin)
            {
                MessageBox.Show("У вас недостаточно прав для доступа к панели администратора",
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var adminForm = new AdminPanelForm(_currentUser);
            adminForm.ShowDialog();
        }

        // Нажатие кнопки "Выйти"
        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из системы?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // Нажатие кнопки "Показать аудит"
        private void btnShowAuditInfo_Click(object sender, EventArgs e)
        {
            // Демонстрация работы интерфейса IAuditable
            MessageBox.Show(_currentUser.GetAuditInfo(),
                "Информация для аудита (IAuditable)",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region События формы

        // Событие загрузки формы
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Загрузка последних заказов пользователя
            LoadUserRecentOrders();
        }

        // Событие закрытия формы
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // При закрытии главной формы возвращаемся к форме входа
        }

        // Переопределение метода закрытия формы
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _dbService?.Dispose();
        }

        #endregion

        #region Вспомогательные методы

        // Загрузка последних заказов пользователя
        private async void LoadUserRecentOrders()
        {
            try
            {
                // Только для сотрудников
                if (_currentUser.Role == ResourceOrdering.Core.Enums.UserRole.Employee)
                {
                    var ordersTable = await _dbService.GetUserOrdersDataTableAsync(_currentUser.Id);

                    // Подсчет статистики
                    int pendingCount = 0;
                    int approvedCount = 0;
                    int totalCount = ordersTable.Rows.Count;

                    foreach (DataRow row in ordersTable.Rows)
                    {
                        string status = row["Status"].ToString();
                        if (status == "Pending") pendingCount++;
                        if (status == "Approved") approvedCount++;
                    }

                    // Здесь можно обновить интерфейс с информацией о статистике
                    // Например, добавить Label для отображения статистики
                }
            }
            catch (Exception ex)
            {
                // Логирование ошибки без прерывания работы
                Console.WriteLine($"Ошибка загрузки статистики: {ex.Message}");
            }
        }

        #endregion
    }
}