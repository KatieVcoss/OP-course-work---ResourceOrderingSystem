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
    // Форма для создания новых заказов
    public partial class CreateOrderForm : Form
    {
        #region Поля

        private User _currentUser;
        private DatabaseService _dbService;
        private DataTable _resourcesTable;
        private DataTable _myOrdersTable;
        private DataTable _myReservationsTable;

        #endregion

        #region Конструктор

        // Конструктор: принимает авторизованного пользователя
        public CreateOrderForm(User user)
        {
            try
            {
                InitializeComponent();
                _currentUser = user;
                _dbService = new DatabaseService();
                _resourcesTable = new DataTable();
                _myOrdersTable = new DataTable();
                _myReservationsTable = new DataTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации формы: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        #endregion

        #region Инициализация формы

        // Событие загрузки формы
        private async void CreateOrderForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Настройка интерфейса
                SetupForm();

                // Загрузка данных из базы
                await LoadResourcesDataAsync();
                await LoadMyOrdersDataAsync();
                await LoadMyReservationsDataAsync();

                // Обновление информации о пользователе
                UpdateUserInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки формы: {ex.Message}\n\n" +
                               "Проверьте подключение к базе данных.",
                               "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        // Настройка внешнего вида формы
        private void SetupForm()
        {
            // Установка заголовка
            Text = $"Создание заказа - {_currentUser.FullName}";
            lblUserInfo.Text = $"Пользователь: {_currentUser.FullName} | Отдел: {_currentUser.DepartmentName}";

            // Настройка placeholder для текстового поля
            SetupPlaceholderText();

            // Настройка DataGridView
            ConfigureDataGridViews();
        }

        // Настройка текста-подсказки в поле примечаний
        private void SetupPlaceholderText()
        {
            txtNotes.GotFocus += (s, ev) =>
            {
                if (txtNotes.Text == "Введите дополнительную информацию...")
                {
                    txtNotes.Text = "";
                    txtNotes.ForeColor = SystemColors.WindowText;
                }
            };

            txtNotes.LostFocus += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtNotes.Text))
                {
                    txtNotes.Text = "Введите дополнительную информацию...";
                    txtNotes.ForeColor = SystemColors.GrayText;
                }
            };

            txtNotes.Text = "Введите дополнительную информацию...";
            txtNotes.ForeColor = SystemColors.GrayText;
        }

        // Настройка DataGridView
        private void ConfigureDataGridViews()
        {
            // Настройка таблицы ресурсов
            dataGridViewResources.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResources.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewResources.RowHeadersVisible = false;
            dataGridViewResources.AllowUserToAddRows = false;

            // Настройка таблицы заказов
            dataGridViewMyOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMyOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMyOrders.RowHeadersVisible = false;
            dataGridViewMyOrders.AllowUserToAddRows = false;

            // Настройка таблицы бронирований
            dataGridViewReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReservations.RowHeadersVisible = false;
            dataGridViewReservations.AllowUserToAddRows = false;
        }

        // Обновление информации о пользователе
        private void UpdateUserInfo()
        {
            lblUserInfo.Text = $"{_currentUser.FullName} ({_currentUser.DepartmentName})";

            // Цвет текста в зависимости от роли
            lblUserInfo.ForeColor = _currentUser.Role == ResourceOrdering.Core.Enums.UserRole.Admin ? Color.Red :
                                   _currentUser.Role == ResourceOrdering.Core.Enums.UserRole.Manager ? Color.Orange : Color.Blue;
        }

        #endregion

        #region Загрузка данных

        // Загрузка доступных ресурсов
        private async Task LoadResourcesDataAsync()
        {
            try
            {
                _resourcesTable = await _dbService.GetResourcesDataTableAsync(true);
                dataGridViewResources.DataSource = _resourcesTable;

                // Форматирование таблицы
                FormatResourcesGrid();

                // Заполнение ComboBox
                FillResourcesComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ресурсов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Создание пустой таблицы при ошибке
                _resourcesTable = new DataTable();
                dataGridViewResources.DataSource = _resourcesTable;
                FillResourcesComboBox();
            }
        }

        // Загрузка заказов пользователя
        private async Task LoadMyOrdersDataAsync()
        {
            try
            {
                _myOrdersTable = await _dbService.GetUserOrdersDataTableAsync(_currentUser.Id);
                dataGridViewMyOrders.DataSource = _myOrdersTable;

                // Форматирование таблицы
                FormatMyOrdersGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка бронирований пользователя
        private async Task LoadMyReservationsDataAsync()
        {
            try
            {
                _myReservationsTable = await _dbService.GetUserReservationsDataTableAsync(_currentUser.Id);
                dataGridViewReservations.DataSource = _myReservationsTable;

                // Форматирование таблицы
                FormatReservationsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Форматирование таблиц

        // Форматирование таблицы ресурсов
        private void FormatResourcesGrid()
        {
            if (dataGridViewResources.Columns.Count == 0) return;

            // Определение столбцов
            var columns = new[]
            {
                new { Name = "ResourceId", Header = "ID", Visible = false },
                new { Name = "ResourceName", Header = "Название", Visible = true },
                new { Name = "Category", Header = "Категория", Visible = true },
                new { Name = "AvailableQuantity", Header = "Доступно", Visible = true },
                new { Name = "TotalQuantity", Header = "Всего", Visible = true },
                new { Name = "Price", Header = "Цена", Visible = true },
                new { Name = "Unit", Header = "Ед.", Visible = true },
                new { Name = "SupplierName", Header = "Поставщик", Visible = true },
                new { Name = "MinQuantity", Header = "Мин. заказ", Visible = false },
                new { Name = "Description", Header = "Описание", Visible = false }
            };

            // Настройка каждого столбца
            foreach (var col in columns)
            {
                if (dataGridViewResources.Columns.Contains(col.Name))
                {
                    dataGridViewResources.Columns[col.Name].HeaderText = col.Header;
                    dataGridViewResources.Columns[col.Name].Visible = col.Visible;

                    // Форматирование для цены
                    if (col.Name == "Price")
                    {
                        dataGridViewResources.Columns[col.Name].DefaultCellStyle.Format = "N2 ₽";
                        dataGridViewResources.Columns[col.Name].DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleRight;
                    }

                    // Выравнивание для количеств
                    if (col.Name == "AvailableQuantity" || col.Name == "TotalQuantity")
                    {
                        dataGridViewResources.Columns[col.Name].DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }

            // Динамическая окраска строк по доступности
            dataGridViewResources.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    var row = dataGridViewResources.Rows[e.RowIndex];
                    if (row.Cells["AvailableQuantity"].Value != DBNull.Value)
                    {
                        int available = Convert.ToInt32(row.Cells["AvailableQuantity"].Value);
                        int minQuantity = row.Cells["MinQuantity"].Value != DBNull.Value ?
                            Convert.ToInt32(row.Cells["MinQuantity"].Value) : 0;

                        // Окраска в зависимости от доступности
                        if (available <= 0)
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGray;
                            row.DefaultCellStyle.ForeColor = Color.DarkGray;
                        }
                        else if (available < minQuantity)
                        {
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                        }
                        else
                        {
                            row.DefaultCellStyle.BackColor = Color.White;
                        }
                    }
                }
            };
        }

        // Форматирование таблицы заказов
        private void FormatMyOrdersGrid()
        {
            if (dataGridViewMyOrders.Columns.Count == 0) return;

            // Определение столбцов
            var columns = new[]
            {
                new { Name = "OrderId", Header = "№ заказа", Visible = true },
                new { Name = "ResourceName", Header = "Ресурс", Visible = true },
                new { Name = "QuantityOrdered", Header = "Кол-во", Visible = true },
                new { Name = "OrderDate", Header = "Дата заказа", Visible = true },
                new { Name = "Status", Header = "Статус", Visible = true },
                new { Name = "Department", Header = "Отдел", Visible = true },
                new { Name = "HasReservation", Header = "Бронь", Visible = true },
                new { Name = "ReservationStatus", Header = "Статус брони", Visible = true },
                new { Name = "Notes", Header = "Примечание", Visible = false }
            };

            // Настройка каждого столбца
            foreach (var col in columns)
            {
                if (dataGridViewMyOrders.Columns.Contains(col.Name))
                {
                    dataGridViewMyOrders.Columns[col.Name].HeaderText = col.Header;
                    dataGridViewMyOrders.Columns[col.Name].Visible = col.Visible;

                    // Форматирование даты
                    if (col.Name == "OrderDate")
                    {
                        dataGridViewMyOrders.Columns[col.Name].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    }

                    // Выравнивание количества
                    if (col.Name == "QuantityOrdered")
                    {
                        dataGridViewMyOrders.Columns[col.Name].DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }

            // Окраска строк по статусу заказа
            dataGridViewMyOrders.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                    dataGridViewMyOrders.Columns[e.ColumnIndex].Name == "Status")
                {
                    var cell = dataGridViewMyOrders.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (cell.Value != null)
                    {
                        string status = cell.Value.ToString();
                        switch (status)
                        {
                            case "Approved":
                                cell.Style.ForeColor = Color.Green;
                                cell.Style.Font = new Font(dataGridViewMyOrders.Font, FontStyle.Bold);
                                break;
                            case "Pending":
                                cell.Style.ForeColor = Color.Orange;
                                break;
                            case "Cancelled":
                                cell.Style.ForeColor = Color.Red;
                                break;
                            case "Completed":
                                cell.Style.ForeColor = Color.DarkGreen;
                                break;
                        }
                    }
                }
            };
        }

        // Форматирование таблицы бронирований
        private void FormatReservationsGrid()
        {
            if (dataGridViewReservations.Columns.Count == 0) return;

            // Определение столбцов
            var columns = new[]
            {
                new { Name = "ReservationId", Header = "№ брони", Visible = true },
                new { Name = "ResourceName", Header = "Ресурс", Visible = true },
                new { Name = "Quantity", Header = "Кол-во", Visible = true },
                new { Name = "Status", Header = "Статус", Visible = true },
                new { Name = "CreatedDate", Header = "Дата создания", Visible = true },
                new { Name = "OrderId", Header = "№ заказа", Visible = true },
                new { Name = "OrderStatus", Header = "Статус заказа", Visible = true }
            };

            // Настройка каждого столбца
            foreach (var col in columns)
            {
                if (dataGridViewReservations.Columns.Contains(col.Name))
                {
                    dataGridViewReservations.Columns[col.Name].HeaderText = col.Header;
                    dataGridViewReservations.Columns[col.Name].Visible = col.Visible;

                    // Форматирование даты
                    if (col.Name == "CreatedDate")
                    {
                        dataGridViewReservations.Columns[col.Name].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    }
                }
            }

            // Окраска строк по статусу бронирования
            dataGridViewReservations.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                    dataGridViewReservations.Columns[e.ColumnIndex].Name == "Status")
                {
                    var cell = dataGridViewReservations.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (cell.Value != null)
                    {
                        string status = cell.Value.ToString();
                        switch (status)
                        {
                            case "Reserved":
                                cell.Style.ForeColor = Color.Blue;
                                cell.Style.Font = new Font(dataGridViewReservations.Font, FontStyle.Bold);
                                break;
                            case "Committed":
                                cell.Style.ForeColor = Color.Green;
                                break;
                            case "Released":
                                cell.Style.ForeColor = Color.Gray;
                                break;
                        }
                    }
                }
            };
        }

        #endregion

        #region Работа с ComboBox

        // Заполнение ComboBox доступными ресурсами
        private void FillResourcesComboBox()
        {
            try
            {
                // Отключение обработчика перед изменением данных
                comboResource.SelectedIndexChanged -= ComboResource_SelectedIndexChanged;

                // Очистка ComboBox
                comboResource.DataSource = null;
                comboResource.Items.Clear();

                // Проверка наличия данных
                if (_resourcesTable == null || _resourcesTable.Rows.Count == 0)
                {
                    comboResource.Items.Add("-- Нет доступных ресурсов --");
                    comboResource.SelectedIndex = 0;
                    btnCreateOrder.Enabled = false;
                    ClearResourceInfo();
                    return;
                }

                // Фильтрация доступных ресурсов
                var availableRows = _resourcesTable.AsEnumerable()
                    .Where(row => row["AvailableQuantity"] != DBNull.Value &&
                                 Convert.ToInt32(row["AvailableQuantity"]) > 0)
                    .ToArray();

                if (availableRows.Length == 0)
                {
                    comboResource.Items.Add("-- Нет доступных ресурсов --");
                    comboResource.SelectedIndex = 0;
                    btnCreateOrder.Enabled = false;
                    ClearResourceInfo();
                    return;
                }

                // Создание таблицы доступных ресурсов
                DataTable availableTable = _resourcesTable.Clone();
                foreach (DataRow row in availableRows)
                {
                    availableTable.ImportRow(row);
                }

                // Настройка ComboBox
                comboResource.DisplayMember = "ResourceName";
                comboResource.ValueMember = "ResourceId";
                comboResource.DataSource = availableTable;

                // Настройка размеров выпадающего списка
                comboResource.DropDownWidth = 400;
                comboResource.DropDownHeight = 300;

                // Настройка кастомного отображения
                comboResource.DrawMode = DrawMode.OwnerDrawVariable;
                comboResource.DrawItem += ComboResource_DrawItem;
                comboResource.MeasureItem += ComboResource_MeasureItem;

                // Включение обработчика после установки данных
                comboResource.SelectedIndexChanged += ComboResource_SelectedIndexChanged;

                // Выбор первого элемента
                if (comboResource.Items.Count > 0)
                {
                    comboResource.SelectedIndex = 0;
                    btnCreateOrder.Enabled = true;
                    UpdateResourceInfo(); // Обновление информации
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка заполнения списка ресурсов: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Восстановление базового состояния
                comboResource.Items.Clear();
                comboResource.Items.Add("-- Ошибка загрузки --");
                comboResource.SelectedIndex = 0;
                btnCreateOrder.Enabled = false;
                ClearResourceInfo();
            }
        }

        // Отрисовка элементов в ComboBox
        private void ComboResource_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || comboResource.Items.Count == 0)
                return;

            e.DrawBackground();

            if (e.Index == 0 && comboResource.Items[0].ToString() == "-- Нет доступных ресурсов --")
            {
                // Отображение текста для пустого списка
                e.Graphics.DrawString("-- Нет доступных ресурсов --",
                    e.Font, Brushes.Gray, e.Bounds);
            }
            else if (comboResource.Items[e.Index] is DataRowView rowView)
            {
                try
                {
                    // Получение данных из строки
                    string resourceName = rowView["ResourceName"]?.ToString() ?? "";
                    string available = rowView["AvailableQuantity"]?.ToString() ?? "0";
                    string unit = rowView["Unit"]?.ToString() ?? "";
                    string category = rowView["Category"]?.ToString() ?? "";
                    string price = rowView["Price"]?.ToString() ?? "0";

                    // Формирование текста
                    string displayText;

                    if (e.State.HasFlag(DrawItemState.ComboBoxEdit))
                    {
                        // В основном поле - только название
                        displayText = resourceName;
                    }
                    else
                    {
                        // В выпадающем списке - подробная информация
                        displayText = $"{resourceName} | {category} | Доступно: {available} {unit} | Цена: {price} ₽";
                    }

                    // Отрисовка текста
                    Brush textBrush = e.State.HasFlag(DrawItemState.Selected) ?
                        SystemBrushes.HighlightText : SystemBrushes.ControlText;

                    e.Graphics.DrawString(displayText, e.Font, textBrush, e.Bounds);

                    // Отрисовка рамки фокуса
                    if (e.State.HasFlag(DrawItemState.Focus))
                    {
                        e.DrawFocusRectangle();
                    }
                }
                catch
                {
                    // Отображение ошибки
                    e.Graphics.DrawString("Ошибка отображения",
                        e.Font, Brushes.Red, e.Bounds);
                }
            }
            else
            {
                // Стандартное отображение
                e.Graphics.DrawString(comboResource.Items[e.Index].ToString(),
                    e.Font, Brushes.Black, e.Bounds);
            }
        }

        // Измерение высоты элементов в ComboBox
        private void ComboResource_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            if (e.Index < 0 || comboResource.Items.Count == 0)
                return;

            if (e.Index == 0 && comboResource.Items[0].ToString() == "-- Нет доступных ресурсов --")
            {
                e.ItemHeight = comboResource.Font.Height + 2;
            }
            else if (comboResource.Items[e.Index] is DataRowView)
            {
                // Увеличенная высота для отображения информации
                e.ItemHeight = comboResource.Font.Height + 4;
            }
            else
            {
                e.ItemHeight = comboResource.Font.Height + 2;
            }
        }

        // Обработчик изменения выбора в ComboBox
        private void ComboResource_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboResource.SelectedIndex < 0 ||
                    comboResource.Text == "-- Нет доступных ресурсов --" ||
                    comboResource.Text == "-- Ошибка загрузки --")
                {
                    ClearResourceInfo();
                    return;
                }

                if (comboResource.SelectedItem is DataRowView selectedRow)
                {
                    UpdateResourceInfo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выборе ресурса: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearResourceInfo();
            }
        }

        #endregion

        #region Управление информацией о ресурсах

        // Сброс информации о ресурсе
        private void ClearResourceInfo()
        {
            lblResourceName.Text = "-- Выберите ресурс --";
            lblCategory.Text = "Категория: --";
            lblPrice.Text = "Цена: --";
            lblStock.Text = "Доступно: --";
            lblSupplier.Text = "Поставщик: --";
            txtDescription.Text = "";

            // Настройка NumericUpDown
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 0;
            numQuantity.Value = 1;

            // Отключение кнопки создания заказа
            btnCreateOrder.Enabled = false;

            // Сброс стилей
            lblStock.ForeColor = SystemColors.ControlText;
            lblStock.Font = new Font(lblStock.Font, FontStyle.Regular);
        }

        // Обновление информации о выбранном ресурсе
        private void UpdateResourceInfo()
        {
            try
            {
                if (comboResource.SelectedIndex < 0 ||
                    comboResource.DataSource == null ||
                    comboResource.Text == "-- Нет доступных ресурсов --" ||
                    comboResource.Text == "-- Ошибка загрузки --")
                {
                    ClearResourceInfo();
                    return;
                }

                var selectedRow = (DataRowView)comboResource.SelectedItem;
                if (selectedRow != null && selectedRow.Row != null)
                {
                    int resourceId = (int)selectedRow["ResourceId"];
                    string resourceName = selectedRow["ResourceName"].ToString();
                    string category = selectedRow["Category"].ToString();
                    decimal price = Convert.ToDecimal(selectedRow["Price"]);
                    int available = Convert.ToInt32(selectedRow["AvailableQuantity"]);
                    int total = Convert.ToInt32(selectedRow["TotalQuantity"]);
                    string unit = selectedRow["Unit"].ToString();
                    string supplier = selectedRow["SupplierName"].ToString();
                    string description = selectedRow["Description"]?.ToString() ?? "";
                    int minQuantity = selectedRow["MinQuantity"] != DBNull.Value ?
                        Convert.ToInt32(selectedRow["MinQuantity"]) : 1;

                    // Обновление информации на форме
                    lblResourceName.Text = resourceName;
                    lblCategory.Text = $"Категория: {category}";
                    lblPrice.Text = $"Цена: {price:N2} ₽";
                    lblStock.Text = $"Доступно: {available} {unit} (Всего: {total})";
                    lblSupplier.Text = $"Поставщик: {supplier}";
                    txtDescription.Text = description;

                    // Настройка NumericUpDown
                    numQuantity.Minimum = 1;
                    numQuantity.Maximum = Math.Max(available, 1);
                    if (available > 0)
                    {
                        numQuantity.Value = Math.Max(1, Math.Min(minQuantity, available));
                        btnCreateOrder.Enabled = true;
                    }
                    else
                    {
                        numQuantity.Value = 1;
                        btnCreateOrder.Enabled = false;
                    }

                    // Подсветка в зависимости от доступности
                    if (available <= 0)
                    {
                        lblStock.ForeColor = Color.Red;
                        lblStock.Font = new Font(lblStock.Font, FontStyle.Bold);
                    }
                    else if (available <= minQuantity)
                    {
                        lblStock.ForeColor = Color.OrangeRed;
                        lblStock.Font = new Font(lblStock.Font, FontStyle.Bold);
                    }
                    else if (available < 10)
                    {
                        lblStock.ForeColor = Color.Orange;
                    }
                    else
                    {
                        lblStock.ForeColor = Color.DarkGreen;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления информации о ресурсе: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearResourceInfo();
            }
        }

        #endregion

        #region Создание заказа

        // Нажатие кнопки создания заказа
        private async void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (!ValidateOrder())
                return;

            try
            {
                var selectedRow = (DataRowView)comboResource.SelectedItem;
                int resourceId = (int)selectedRow["ResourceId"];
                string resourceName = selectedRow["ResourceName"].ToString();
                int quantity = (int)numQuantity.Value;
                string notes = txtNotes.Text == "Введите дополнительную информацию..." ?
                    "" : txtNotes.Text.Trim();

                // Проверка доступности
                int available = Convert.ToInt32(selectedRow["AvailableQuantity"]);
                if (available < quantity)
                {
                    MessageBox.Show($"Недостаточно доступных ресурсов!\n" +
                        $"Запрошено: {quantity}, Доступно: {available}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Создание заказа в базе данных
                int orderId = await _dbService.CreateOrderAsync(
                    resourceId, quantity, _currentUser.FullName,
                    _currentUser.DepartmentName, notes, _currentUser.Id);

                // Создание бронирования
                int reservationId = await _dbService.CreateReservationAsync(resourceId, orderId, quantity);

                // Отображение сообщения об успехе
                string message = $@"Заказ успешно создан!

Детали заказа:
• Номер заказа: #{orderId}
• Ресурс: {resourceName}
• Количество: {quantity}
• Статус: Ожидает утверждения
• Создана бронь: Да

Ресурс временно забронирован. После утверждения менеджером бронь будет подтверждена и ресурс списан со склада.";

                MessageBox.Show(message, "Заказ создан",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Обновление данных
                await LoadResourcesDataAsync();
                await LoadMyOrdersDataAsync();
                await LoadMyReservationsDataAsync();

                // Сброс формы
                ResetOrderForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заказа: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Валидация данных заказа
        private bool ValidateOrder()
        {
            // Проверка выбора ресурса
            if (comboResource.SelectedIndex < 0 ||
                comboResource.Text == "-- Нет доступных ресурсов --")
            {
                MessageBox.Show("Выберите ресурс для заказа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboResource.Focus();
                return false;
            }

            // Проверка количества
            if (numQuantity.Value <= 0)
            {
                MessageBox.Show("Укажите количество больше 0", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numQuantity.Focus();
                return false;
            }

            var selectedRow = (DataRowView)comboResource.SelectedItem;
            int minQuantity = selectedRow["MinQuantity"] != DBNull.Value ?
                Convert.ToInt32(selectedRow["MinQuantity"]) : 1;
            int available = Convert.ToInt32(selectedRow["AvailableQuantity"]);

            // Проверка минимального количества
            if (numQuantity.Value < minQuantity)
            {
                MessageBox.Show($"Минимальное количество для заказа: {minQuantity}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numQuantity.Focus();
                return false;
            }

            // Проверка доступности
            if (numQuantity.Value > available)
            {
                MessageBox.Show($"Недостаточно доступных ресурсов!\n" +
                    $"Запрошено: {numQuantity.Value}, Доступно: {available}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numQuantity.Focus();
                return false;
            }

            return true;
        }

        // Сброс формы заказа
        private void ResetOrderForm()
        {
            txtNotes.Text = "Введите дополнительную информацию...";
            txtNotes.ForeColor = SystemColors.GrayText;
            if (comboResource.Items.Count > 0 &&
                comboResource.Text != "-- Нет доступных ресурсов --")
            {
                var selectedRow = (DataRowView)comboResource.SelectedItem;
                int minQuantity = selectedRow["MinQuantity"] != DBNull.Value ?
                    Convert.ToInt32(selectedRow["MinQuantity"]) : 1;
                int available = Convert.ToInt32(selectedRow["AvailableQuantity"]);
                numQuantity.Value = Math.Max(1, Math.Min(minQuantity, available));
            }
            else
            {
                numQuantity.Value = 0;
            }
        }

        #endregion

        #region Обновление данных и навигация

        // Нажатие кнопки обновления
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadResourcesDataAsync();
            await LoadMyOrdersDataAsync();
            await LoadMyReservationsDataAsync();

            MessageBox.Show("Данные обновлены", "Обновление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Нажатие кнопки возврата
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Обработка событий таблиц

        // Изменение выбора в таблице ресурсов
        private void dataGridViewResources_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewResources.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewResources.SelectedRows[0];
                if (selectedRow.DataBoundItem is DataRowView rowView)
                {
                    int resourceId = (int)rowView["ResourceId"];

                    // Поиск ресурса в ComboBox
                    for (int i = 0; i < comboResource.Items.Count; i++)
                    {
                        var comboRow = (DataRowView)comboResource.Items[i];
                        if ((int)comboRow["ResourceId"] == resourceId)
                        {
                            comboResource.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        // Двойной клик по ячейке таблицы заказов
        private void dataGridViewMyOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridViewMyOrders.Rows[e.RowIndex];
                int orderId = Convert.ToInt32(row.Cells["OrderId"].Value);
                string resourceName = row.Cells["ResourceName"].Value.ToString();
                string status = row.Cells["Status"].Value.ToString();
                string hasReservation = row.Cells["HasReservation"].Value.ToString();

                string message = $@"Информация о заказе:

Номер заказа: #{orderId}
Ресурс: {resourceName}
Статус: {status}
Бронь: {hasReservation}

Для детальной информации обратитесь к менеджеру.";

                MessageBox.Show(message, "Детали заказа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Изменение выбранной вкладки
        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == tabPageMyOrders)
            {
                _ = LoadMyOrdersDataAsync();
            }
            else if (tabControlMain.SelectedTab == tabPageReservations)
            {
                _ = LoadMyReservationsDataAsync();
            }
        }

        #endregion

        #region Фильтрация ресурсов

        // Изменение текста поиска
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (_resourcesTable != null && _resourcesTable.Rows.Count > 0)
                {
                    string searchText = txtSearch.Text.Trim().ToLower();

                    if (!string.IsNullOrEmpty(searchText))
                    {
                        var filteredRows = _resourcesTable.AsEnumerable()
                            .Where(row =>
                                row["ResourceName"] != DBNull.Value &&
                                row["ResourceName"].ToString().ToLower().Contains(searchText) ||
                                row["Category"] != DBNull.Value &&
                                row["Category"].ToString().ToLower().Contains(searchText) ||
                                row["Description"] != DBNull.Value &&
                                row["Description"].ToString().ToLower().Contains(searchText));

                        // Применение фильтра
                        if (filteredRows.Any())
                        {
                            dataGridViewResources.DataSource = filteredRows.CopyToDataTable();
                        }
                        else
                        {
                            // Возврат оригинальной таблицы
                            dataGridViewResources.DataSource = _resourcesTable;
                        }
                    }
                    else
                    {
                        dataGridViewResources.DataSource = _resourcesTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Нажатие кнопки очистки поиска
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            if (_resourcesTable != null && _resourcesTable.Rows.Count > 0)
            {
                dataGridViewResources.DataSource = _resourcesTable;
            }
            else
            {
                // Создание пустой таблицы
                if (_resourcesTable != null)
                {
                    dataGridViewResources.DataSource = _resourcesTable.Clone();
                }
            }
            txtSearch.Focus();
        }

        #endregion

        #region Освобождение ресурсов

        // Обработчик закрытия формы
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _dbService?.Dispose();
        }

        #endregion
    }
}