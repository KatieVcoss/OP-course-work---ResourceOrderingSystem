using ResourceOrdering.Core.Models;
using ResourceOrdering.Core.Services;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResourceOrderingSystem
{
    #region Класс AdminPanelForm

    // Форма панели администратора для управления системой
    public partial class AdminPanelForm : Form
    {
        #region Поля

        private User _currentUser;
        private DatabaseService _dbService;
        private DataSet _dataSet;
        private bool _isEditMode = false;

        // Дополнительные элементы управления
        private Button btnEditSave;
        private Button btnAddResource;
        private Button btnDeleteResource;
        private Button btnAddUser;
        private Button btnDeleteUser;
        private Button btnAddSupplier;
        private Button btnDeleteSupplier;

        #endregion

        #region Конструктор и инициализация

        // Конструктор: принимает текущего пользователя-администратора
        public AdminPanelForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _dbService = new DatabaseService();
            _dataSet = new DataSet();

            CreateAdditionalControls();

            this.Load += AdminPanelForm_Load;
        }

        // Создание дополнительных элементов управления
        private void CreateAdditionalControls()
        {
            // Кнопка "Редактировать/Сохранить"
            btnEditSave = new Button
            {
                Text = "Редактировать",
                Location = new Point(820, 12),
                Size = new Size(100, 30),
                Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204)
            };
            btnEditSave.Click += BtnEditSave_Click;
            this.Controls.Add(btnEditSave);

            // Панель для кнопок действий
            var actionPanel = new Panel
            {
                Location = new Point(12, 590),
                Size = new Size(1345, 50),
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Кнопки для управления ресурсами
            btnAddResource = new Button
            {
                Text = "Добавить ресурс",
                Location = new Point(10, 10),
                Size = new Size(120, 30),
                Font = new Font("Microsoft Sans Serif", 8.5F),
                Tag = "Resources"
            };
            btnAddResource.Click += BtnAddResource_Click;
            btnAddResource.Visible = false;

            btnDeleteResource = new Button
            {
                Text = "Удалить ресурс",
                Location = new Point(140, 10),
                Size = new Size(120, 30),
                Font = new Font("Microsoft Sans Serif", 8.5F),
                Tag = "Resources"
            };
            btnDeleteResource.Click += BtnDeleteResource_Click;
            btnDeleteResource.Visible = false;

            // Кнопки для управления пользователями
            btnAddUser = new Button
            {
                Text = "Добавить пользователя",
                Location = new Point(10, 10),
                Size = new Size(150, 30),
                Font = new Font("Microsoft Sans Serif", 8.5F),
                Tag = "Users"
            };
            btnAddUser.Click += BtnAddUser_Click;
            btnAddUser.Visible = false;

            btnDeleteUser = new Button
            {
                Text = "Удалить пользователя",
                Location = new Point(170, 10),
                Size = new Size(150, 30),
                Font = new Font("Microsoft Sans Serif", 8.5F),
                Tag = "Users"
            };
            btnDeleteUser.Click += BtnDeleteUser_Click;
            btnDeleteUser.Visible = false;

            // Кнопки для управления поставщиками
            btnAddSupplier = new Button
            {
                Text = "Добавить поставщика",
                Location = new Point(10, 10),
                Size = new Size(150, 30),
                Font = new Font("Microsoft Sans Serif", 8.5F),
                Tag = "Suppliers"
            };
            btnAddSupplier.Click += BtnAddSupplier_Click;
            btnAddSupplier.Visible = false;

            btnDeleteSupplier = new Button
            {
                Text = "Удалить поставщика",
                Location = new Point(170, 10),
                Size = new Size(150, 30),
                Font = new Font("Microsoft Sans Serif", 8.5F),
                Tag = "Suppliers"
            };
            btnDeleteSupplier.Click += BtnDeleteSupplier_Click;
            btnDeleteSupplier.Visible = false;

            // Добавление кнопок на панель
            actionPanel.Controls.Add(btnAddResource);
            actionPanel.Controls.Add(btnDeleteResource);
            actionPanel.Controls.Add(btnAddUser);
            actionPanel.Controls.Add(btnDeleteUser);
            actionPanel.Controls.Add(btnAddSupplier);
            actionPanel.Controls.Add(btnDeleteSupplier);

            this.Controls.Add(actionPanel);

            // Настройка позиций кнопок
            btnRefresh.Location = new Point(930, 12);
            btnBack.Location = new Point(1016, 12);

            // Регистрация обработчиков событий
            tabControlAdmin.SelectedIndexChanged += TabControlAdmin_SelectedIndexChanged;

            txtSearchResource.TextChanged += txtSearchResource_TextChanged;
            comboResourceCategory.SelectedIndexChanged += comboResourceCategory_SelectedIndexChanged;
            txtSearchUser.TextChanged += txtSearchUser_TextChanged;
            comboUserRole.SelectedIndexChanged += comboUserRole_SelectedIndexChanged;
            txtSearchOrder.TextChanged += txtSearchOrder_TextChanged;
            comboOrderStatus.SelectedIndexChanged += comboOrderStatus_SelectedIndexChanged;
            txtSearchDepartment.TextChanged += txtSearchDepartment_TextChanged;
            txtSearchSupplier.TextChanged += txtSearchSupplier_TextChanged;

            btnRefresh.Click += btnRefresh_Click;
            btnBack.Click += btnBack_Click;

            dataGridViewUsers.CellValueChanged += dataGridViewUsers_CellValueChanged;
        }

        #endregion

        #region События формы

        // Обработка загрузки формы
        private async void AdminPanelForm_Load(object sender, EventArgs e)
        {
            Text = $"Панель администратора - {_currentUser.FullName}";
            lblAdminInfo.Text = $"Администратор: {_currentUser.FullName}";

            try
            {
                await LoadAllDataAsync();
                SetReadOnlyMode(true);
                PopulateFilterComboBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке формы: {ex.Message}\n\nПроверьте подключение к базе данных и существование таблиц.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка загрузки данных";
                lblStatus.ForeColor = Color.Red;
            }
        }

        // Обработка изменения выбранной вкладки
        private void TabControlAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Скрытие всех кнопок действий
            btnAddResource.Visible = false;
            btnDeleteResource.Visible = false;
            btnAddUser.Visible = false;
            btnDeleteUser.Visible = false;
            btnAddSupplier.Visible = false;
            btnDeleteSupplier.Visible = false;

            // Отображение кнопок для текущей вкладки
            switch (tabControlAdmin.SelectedIndex)
            {
                case 0: // Вкладка "Ресурсы"
                    btnAddResource.Visible = true;
                    btnDeleteResource.Visible = true;
                    break;
                case 1: // Вкладка "Пользователи"
                    btnAddUser.Visible = true;
                    btnDeleteUser.Visible = true;
                    break;
                case 4: // Вкладка "Поставщики"
                    btnAddSupplier.Visible = true;
                    btnDeleteSupplier.Visible = true;
                    break;
            }
        }

        #endregion

        #region Загрузка и фильтрация данных

        // Заполнение комбобоксов фильтрации
        private void PopulateFilterComboBoxes()
        {
            // Настройка фильтра категорий ресурсов
            comboResourceCategory.Items.Clear();
            comboResourceCategory.Items.Add("Все");

            if (_dataSet.Tables.Contains("Resources"))
            {
                var categories = _dataSet.Tables["Resources"]
                    .AsEnumerable()
                    .Select(r => r.Field<string>("Category"))
                    .Distinct()
                    .Where(c => !string.IsNullOrEmpty(c))
                    .ToArray();

                comboResourceCategory.Items.AddRange(categories);
            }

            // Настройка фильтра ролей пользователей
            comboUserRole.Items.Clear();
            comboUserRole.Items.Add("Все");
            comboUserRole.Items.AddRange(new[] { "Employee", "Manager", "Admin" });

            // Настройка фильтра статусов заказов
            comboOrderStatus.Items.Clear();
            comboOrderStatus.Items.Add("Все");
            comboOrderStatus.Items.AddRange(Enum.GetNames(typeof(ResourceOrdering.Core.Enums.OrderStatus)));

            // Установка значений по умолчанию
            comboResourceCategory.SelectedIndex = 0;
            comboUserRole.SelectedIndex = 0;
            comboOrderStatus.SelectedIndex = 0;
        }

        // Асинхронная загрузка всех данных
        private async Task LoadAllDataAsync()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Загрузка данных...";
                lblStatus.ForeColor = Color.Blue;

                // Очистка DataSet
                _dataSet.Clear();

                // Загрузка таблиц
                await LoadResourcesAsync();
                await LoadUsersAsync();
                await LoadOrdersAsync();
                await LoadDepartmentsAsync();
                await LoadSuppliersAsync();

                // Привязка данных к таблицам
                BindDataGridViews();

                // Форматирование таблиц
                FormatDataGridViews();

                lblStatus.Text = $"Данные успешно загружены ({_dataSet.Tables.Count} таблиц)";
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}\n\nДетали:\n{ex.InnerException?.Message}",
                    "Ошибка загрузки данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка загрузки данных";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Загрузка таблицы ресурсов
        private async Task LoadResourcesAsync()
        {
            try
            {
                if (!_dataSet.Tables.Contains("Resources"))
                {
                    _dataSet.Tables.Add("Resources");
                }

                var resourcesTable = await _dbService.GetResourcesDataTableAsync(false);
                _dataSet.Tables["Resources"].Merge(resourcesTable);
                Console.WriteLine($"Загружено Resources: {_dataSet.Tables["Resources"].Rows.Count} строк");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ресурсов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка таблицы пользователей
        private async Task LoadUsersAsync()
        {
            try
            {
                if (!_dataSet.Tables.Contains("Users"))
                {
                    _dataSet.Tables.Add("Users");
                }

                var usersTable = await _dbService.GetUsersDataTableAsync();
                _dataSet.Tables["Users"].Merge(usersTable);
                Console.WriteLine($"Загружено Users: {_dataSet.Tables["Users"].Rows.Count} строк");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка таблицы заказов
        private async Task LoadOrdersAsync()
        {
            try
            {
                if (!_dataSet.Tables.Contains("Orders"))
                {
                    _dataSet.Tables.Add("Orders");
                }

                var ordersTable = await _dbService.GetAllOrdersDataTableAsync();
                _dataSet.Tables["Orders"].Merge(ordersTable);
                Console.WriteLine($"Загружено Orders: {_dataSet.Tables["Orders"].Rows.Count} строк");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка таблицы отделов
        private async Task LoadDepartmentsAsync()
        {
            try
            {
                if (!_dataSet.Tables.Contains("Departments"))
                {
                    _dataSet.Tables.Add("Departments");
                }

                var departmentsTable = await _dbService.GetDepartmentsDataTableAsync();
                _dataSet.Tables["Departments"].Merge(departmentsTable);
                Console.WriteLine($"Загружено Departments: {_dataSet.Tables["Departments"].Rows.Count} строк");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отделов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка таблицы поставщиков
        private async Task LoadSuppliersAsync()
        {
            try
            {
                if (!_dataSet.Tables.Contains("Suppliers"))
                {
                    _dataSet.Tables.Add("Suppliers");
                }

                var suppliersTable = await _dbService.GetSuppliersDataTableAsync();
                _dataSet.Tables["Suppliers"].Merge(suppliersTable);
                Console.WriteLine($"Загружено Suppliers: {_dataSet.Tables["Suppliers"].Rows.Count} строк");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Привязка и форматирование данных

        // Привязка данных к DataGridView
        private void BindDataGridViews()
        {
            try
            {
                // Привязка таблицы ресурсов
                if (_dataSet.Tables.Contains("Resources"))
                {
                    dataGridViewResources.DataSource = _dataSet.Tables["Resources"];
                    dataGridViewResources.Refresh();
                }

                // Привязка таблицы пользователей
                if (_dataSet.Tables.Contains("Users"))
                {
                    dataGridViewUsers.DataSource = _dataSet.Tables["Users"];
                    dataGridViewUsers.Refresh();
                }

                // Привязка таблицы заказов
                if (_dataSet.Tables.Contains("Orders"))
                {
                    dataGridViewOrders.DataSource = _dataSet.Tables["Orders"];
                    dataGridViewOrders.Refresh();
                }

                // Привязка таблицы отделов
                if (_dataSet.Tables.Contains("Departments"))
                {
                    dataGridViewDepartments.DataSource = _dataSet.Tables["Departments"];
                    dataGridViewDepartments.Refresh();
                }

                // Привязка таблицы поставщиков
                if (_dataSet.Tables.Contains("Suppliers"))
                {
                    dataGridViewSuppliers.DataSource = _dataSet.Tables["Suppliers"];
                    dataGridViewSuppliers.Refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка привязки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Форматирование DataGridView
        private void FormatDataGridViews()
        {
            foreach (DataGridView dgv in new[] {
            dataGridViewResources, dataGridViewUsers, dataGridViewOrders,
            dataGridViewDepartments, dataGridViewSuppliers
            })
            {
                if (dgv != null && dgv.Columns.Count > 0)
                {
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.RowHeadersVisible = true;
                    dgv.AllowUserToAddRows = false;
                    dgv.AllowUserToDeleteRows = false;
                    dgv.ReadOnly = true;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    // Настройка отображения хэшей паролей
                    if (dgv == dataGridViewUsers && dgv.Columns.Contains("PasswordHash"))
                    {
                        dgv.Columns["PasswordHash"].Visible = true;
                        dgv.Columns["PasswordHash"].HeaderText = "Пароль (хэш)";
                        dgv.Columns["PasswordHash"].DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                }
            }

            // Защита идентификаторов от редактирования
            ProtectIdColumns();
        }

        // Обработка изменения значения пароля
        private void dataGridViewUsers_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var dgv = sender as DataGridView;
                if (dgv != null && dgv.Columns[e.ColumnIndex].Name == "PasswordHash")
                {
                    var cellValue = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();

                    // Хэширование введенного пароля
                    if (!string.IsNullOrEmpty(cellValue) && !cellValue.StartsWith("AQAAAAEAACcQAAAAE"))
                    {
                        var passwordHash = ResourceOrdering.Core.Security.PasswordHasher.HashPassword(cellValue);
                        dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = passwordHash;

                        if (dgv.IsCurrentCellInEditMode)
                        {
                            dgv.EndEdit();
                        }

                        MessageBox.Show("Пароль хэширован и сохранен", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        // Настройка режима чтения/редактирования
        private void SetReadOnlyMode(bool readOnly)
        {
            _isEditMode = !readOnly;

            // Обновление текста кнопки
            btnEditSave.Text = readOnly ? "Редактировать" : "Сохранить";

            // Настройка всех таблиц
            foreach (DataGridView dgv in new[] {
                dataGridViewResources, dataGridViewUsers, dataGridViewOrders,
                dataGridViewDepartments, dataGridViewSuppliers
            })
            {
                if (dgv != null)
                {
                    dgv.ReadOnly = readOnly;
                }
            }
        }

        #endregion

        #region Работа с данными

        // Асинхронное сохранение изменений
        private async Task SaveAllChangesAsync()
        {
            if (_dataSet == null || _dataSet.Tables.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Сохранение изменений...";
                lblStatus.ForeColor = Color.Blue;

                // Имитация асинхронной обработки
                await Task.Delay(100);

                // Проверка наличия изменений
                bool hasChanges = false;
                foreach (DataTable table in _dataSet.Tables)
                {
                    if (table.GetChanges() != null)
                    {
                        hasChanges = true;
                        break;
                    }
                }

                if (!hasChanges)
                {
                    MessageBox.Show("Нет изменений для сохранения", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = "Нет изменений для сохранения";
                    lblStatus.ForeColor = Color.Blue;
                    return;
                }

                // Информационное сообщение о функционале
                var result = MessageBox.Show("Функционал сохранения через UI в режиме редактирования требует реализации сервисов обновления.\n" +
                    "Используйте формы добавления/редактирования для изменения данных.\n\n" +
                    "Откатить все изменения?",
                    "Информация", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    // Откат изменений
                    _dataSet.RejectChanges();
                    lblStatus.Text = "Изменения отменены";
                    lblStatus.ForeColor = Color.Orange;
                }
                else
                {
                    lblStatus.Text = "Изменения ожидают сохранения";
                    lblStatus.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка сохранения";
                lblStatus.ForeColor = Color.Red;

                // Откат изменений при ошибке
                if (_dataSet != null)
                {
                    _dataSet.RejectChanges();
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Защита колонок идентификаторов
        private void ProtectIdColumns()
        {
            foreach (DataGridView dgv in new[] {
                dataGridViewResources, dataGridViewUsers, dataGridViewOrders,
                dataGridViewDepartments, dataGridViewSuppliers
            })
            {
                if (dgv != null && dgv.Columns.Count > 0)
                {
                    // Поиск и защита колонок с идентификаторами
                    foreach (DataGridViewColumn column in dgv.Columns)
                    {
                        if (column.Name.ToLower().Contains("id") &&
                            (column.Name.ToLower().EndsWith("id") ||
                             column.Name.Equals("ResourceId") ||
                             column.Name.Equals("UserId") ||
                             column.Name.Equals("OrderId") ||
                             column.Name.Equals("DepartmentId") ||
                             column.Name.Equals("SupplierId")))
                        {
                            column.ReadOnly = true;
                            column.DefaultCellStyle.BackColor = Color.LightGray;
                            column.DefaultCellStyle.ForeColor = Color.DarkGray;
                        }
                    }
                }
            }
        }

        #endregion

        #region Обработчики кнопок управления

        // Обработка кнопки "Редактировать/Сохранить"
        private async void BtnEditSave_Click(object sender, EventArgs e)
        {
            if (_isEditMode)
            {
                // Режим сохранения
                await SaveAllChangesAsync();
                SetReadOnlyMode(true);
                await LoadAllDataAsync();
            }
            else
            {
                // Режим редактирования
                SetReadOnlyMode(false);
            }
        }

        // Обработка добавления ресурса
        private async void BtnAddResource_Click(object sender, EventArgs e)
        {
            var form = new AddEditResourceForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                await LoadAllDataAsync();
            }
        }

        // Обработка удаления ресурса
        private async void BtnDeleteResource_Click(object sender, EventArgs e)
        {
            if (dataGridViewResources.SelectedRows.Count > 0)
            {
                var row = dataGridViewResources.SelectedRows[0];
                var resourceId = row.Cells["ResourceId"].Value;

                if (resourceId != null && MessageBox.Show("Удалить выбранный ресурс?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        await _dbService.DeleteResourceAsync(Convert.ToInt32(resourceId));
                        MessageBox.Show("Ресурс успешно удален", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadAllDataAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите ресурс для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Обработка добавления пользователя
        private async void BtnAddUser_Click(object sender, EventArgs e)
        {
            var form = new AddEditUserForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                await LoadAllDataAsync();
            }
        }

        // Обработка удаления пользователя
        private async void BtnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                var row = dataGridViewUsers.SelectedRows[0];
                var userId = row.Cells["UserId"].Value;

                if (userId != null && MessageBox.Show("Удалить выбранного пользователя?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        await DeleteUserAsync(Convert.ToInt32(userId));
                        await LoadAllDataAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Обработка добавления поставщика
        private async void BtnAddSupplier_Click(object sender, EventArgs e)
        {
            var form = new AddEditSupplierForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                await LoadAllDataAsync();
            }
        }

        // Обработка удаления поставщика
        private async void BtnDeleteSupplier_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers.SelectedRows.Count > 0)
            {
                var row = dataGridViewSuppliers.SelectedRows[0];
                var supplierId = row.Cells["SupplierId"].Value;

                if (supplierId != null && MessageBox.Show("Удалить выбранного поставщика?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        await DeleteSupplierAsync(Convert.ToInt32(supplierId));
                        await LoadAllDataAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion

        #region Методы удаления

        // Асинхронное удаление пользователя
        private async Task DeleteUserAsync(int userId)
        {
            try
            {
                await _dbService.DeleteUserAsync(userId);
                MessageBox.Show("Пользователь успешно удален", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        // Асинхронное удаление поставщика
        private async Task DeleteSupplierAsync(int supplierId)
        {
            try
            {
                await _dbService.DeleteSupplierAsync(supplierId);
                MessageBox.Show("Поставщик успешно удален", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления поставщика: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        #endregion

        #region Методы фильтрации

        // Фильтрация ресурсов
        private void FilterResources()
        {
            if (_dataSet.Tables.Contains("Resources"))
            {
                var filter = new System.Text.StringBuilder();

                if (!string.IsNullOrWhiteSpace(txtSearchResource.Text))
                {
                    filter.Append($"Name LIKE '%{txtSearchResource.Text}%'");
                }

                if (comboResourceCategory.SelectedIndex > 0 && comboResourceCategory.SelectedItem.ToString() != "Все")
                {
                    if (filter.Length > 0) filter.Append(" AND ");
                    filter.Append($"Category = '{comboResourceCategory.SelectedItem}'");
                }

                _dataSet.Tables["Resources"].DefaultView.RowFilter = filter.ToString();
                dataGridViewResources.Refresh();
            }
        }

        // Фильтрация пользователей
        private void FilterUsers()
        {
            if (_dataSet.Tables.Contains("Users"))
            {
                var filter = new System.Text.StringBuilder();

                if (!string.IsNullOrWhiteSpace(txtSearchUser.Text))
                {
                    filter.Append($"(FullName LIKE '%{txtSearchUser.Text}%' OR Login LIKE '%{txtSearchUser.Text}%')");
                }

                if (comboUserRole.SelectedIndex > 0 && comboUserRole.SelectedItem.ToString() != "Все")
                {
                    if (filter.Length > 0) filter.Append(" AND ");
                    filter.Append($"Role = '{comboUserRole.SelectedItem}'");
                }

                _dataSet.Tables["Users"].DefaultView.RowFilter = filter.ToString();
                dataGridViewUsers.Refresh();
            }
        }

        // Фильтрация заказов
        private void FilterOrders()
        {
            if (_dataSet.Tables.Contains("Orders"))
            {
                var filter = new System.Text.StringBuilder();

                if (!string.IsNullOrWhiteSpace(txtSearchOrder.Text))
                {
                    filter.Append($"RequesterName LIKE '%{txtSearchOrder.Text}%'");
                }

                if (comboOrderStatus.SelectedIndex > 0 && comboOrderStatus.SelectedItem.ToString() != "Все")
                {
                    if (filter.Length > 0) filter.Append(" AND ");
                    filter.Append($"Status = '{comboOrderStatus.SelectedItem}'");
                }

                _dataSet.Tables["Orders"].DefaultView.RowFilter = filter.ToString();
                dataGridViewOrders.Refresh();
            }
        }

        // Фильтрация отделов
        private void FilterDepartments()
        {
            if (_dataSet.Tables.Contains("Departments"))
            {
                if (!string.IsNullOrWhiteSpace(txtSearchDepartment.Text))
                {
                    _dataSet.Tables["Departments"].DefaultView.RowFilter = $"Name LIKE '%{txtSearchDepartment.Text}%'";
                }
                else
                {
                    _dataSet.Tables["Departments"].DefaultView.RowFilter = "";
                }
                dataGridViewDepartments.Refresh();
            }
        }

        // Фильтрация поставщиков
        private void FilterSuppliers()
        {
            if (_dataSet.Tables.Contains("Suppliers"))
            {
                if (!string.IsNullOrWhiteSpace(txtSearchSupplier.Text))
                {
                    _dataSet.Tables["Suppliers"].DefaultView.RowFilter =
                        $"Name LIKE '%{txtSearchSupplier.Text}%' OR ContactPerson LIKE '%{txtSearchSupplier.Text}%'";
                }
                else
                {
                    _dataSet.Tables["Suppliers"].DefaultView.RowFilter = "";
                }
                dataGridViewSuppliers.Refresh();
            }
        }

        #endregion

        #region Обработчики событий фильтрации

        private void txtSearchResource_TextChanged(object sender, EventArgs e)
        {
            FilterResources();
        }

        private void comboResourceCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterResources();
        }

        private void txtSearchUser_TextChanged(object sender, EventArgs e)
        {
            FilterUsers();
        }

        private void comboUserRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterUsers();
        }

        private void txtSearchOrder_TextChanged(object sender, EventArgs e)
        {
            FilterOrders();
        }

        private void comboOrderStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterOrders();
        }

        private void txtSearchDepartment_TextChanged(object sender, EventArgs e)
        {
            FilterDepartments();
        }

        private void txtSearchSupplier_TextChanged(object sender, EventArgs e)
        {
            FilterSuppliers();
        }

        #endregion

        #region Общие обработчики событий

        // Обработка обновления данных
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadAllDataAsync();

            // Сброс фильтров
            txtSearchResource.Text = "";
            comboResourceCategory.SelectedIndex = 0;
            txtSearchUser.Text = "";
            comboUserRole.SelectedIndex = 0;
            txtSearchOrder.Text = "";
            comboOrderStatus.SelectedIndex = 0;
            txtSearchDepartment.Text = "";
            txtSearchSupplier.Text = "";
        }

        // Обработка возврата назад
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_isEditMode && _dataSet.HasChanges())
            {
                var result = MessageBox.Show("Есть несохранённые изменения. Выйти без сохранения?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                    return;
            }
            this.Close();
        }

        // Обработка кликов по таблице ресурсов
        private void dataGridViewResources_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Заглушка для обработки кликов по ячейкам
        }

        #endregion
    }

    #endregion
}