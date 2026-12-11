using ResourceOrdering.Core.Models;
using ResourceOrdering.Core.Services;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ResourceOrderingSystem
{
    // Форма управления заказами для менеджера
    public partial class OrdersManagementForm : Form
    {
        #region Поля

        private User _currentUser;
        private string _connectionString;
        private DataTable _ordersTable;
        private DataTable _reservationsTable;
        private DataView _ordersView;

        #endregion

        #region Вспомогательные классы

        // Класс конфигурации колонок DataGridView
        private class ColumnConfig
        {
            public string Name { get; set; }
            public string Header { get; set; }
            public bool Visible { get; set; }
            public int Width { get; set; }
        }

        #endregion

        #region Конструктор и загрузка формы

        // Конструктор: принимает текущего пользователя
        public OrdersManagementForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _connectionString = ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString;
            _ordersTable = new DataTable();
            _reservationsTable = new DataTable();
            _ordersView = new DataView();
        }

        // Событие загрузки формы
        private void OrdersManagementForm_Load(object sender, EventArgs e)
        {
            try
            {
                SetupForm();
                LoadOrdersData();
                LoadReservationsData();
                LoadFilterComboBoxes();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки формы: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Настройка интерфейса

        // Базовая настройка формы
        private void SetupForm()
        {
            // Настройка заголовка и информации о пользователе
            Text = $"Управление заказами - {_currentUser.FullName}";
            lblManagerInfo.Text = $"Менеджер: {_currentUser.FullName}";

            // Настройка DataGridView
            ConfigureDataGridViews();

            // Настройка TabControl
            SetupTabControl();

            // Настройка начальных дат фильтрации
            dtpDateFrom.Value = DateTime.Today.AddDays(-30);
            dtpDateTo.Value = DateTime.Today;
        }

        // Настройка DataGridView
        private void ConfigureDataGridViews()
        {
            // Настройка ordersDataGridView
            ordersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ordersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ordersDataGridView.RowHeadersVisible = false;
            ordersDataGridView.AllowUserToAddRows = false;
            ordersDataGridView.MultiSelect = false;

            // Настройка reservationsDataGridView
            reservationsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reservationsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            reservationsDataGridView.RowHeadersVisible = false;
            reservationsDataGridView.AllowUserToAddRows = false;
        }

        // Настройка вкладок TabControl
        private void SetupTabControl()
        {
            // Устанавливаем режим отрисовки владельцем
            tabControlMain.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControlMain.DrawItem += TabControlMain_DrawItem;
        }

        // Отрисовка вкладок TabControl
        private void TabControlMain_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tabPage = tabControlMain.TabPages[e.Index];
            var tabRect = tabControlMain.GetTabRect(e.Index);

            // Определение цвета фона в зависимости от выбранной вкладки
            Color backColor = e.Index == tabControlMain.SelectedIndex ?
                Color.FromArgb(0, 123, 255) : SystemColors.Control;

            using (Brush brush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(brush, tabRect);
            }

            // Отрисовка текста вкладки
            TextRenderer.DrawText(e.Graphics, tabPage.Text, tabPage.Font,
                tabRect, Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        #endregion

        #region Загрузка данных

        // Загрузка данных заказов из базы данных
        private void LoadOrdersData()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    string query = @"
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

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    _ordersTable.Clear();
                    adapter.Fill(_ordersTable);

                    _ordersView = new DataView(_ordersTable);
                    ordersDataGridView.DataSource = _ordersView;

                    FormatOrdersGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка данных бронирований из базы данных
        private void LoadReservationsData()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    string query = @"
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

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    _reservationsTable.Clear();
                    adapter.Fill(_reservationsTable);

                    reservationsDataGridView.DataSource = _reservationsTable;
                    FormatReservationsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка фильтров в ComboBox
        private void LoadFilterComboBoxes()
        {
            // Статусы заказов
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("Все статусы");
            cmbStatusFilter.Items.Add("Pending");
            cmbStatusFilter.Items.Add("Approved");
            cmbStatusFilter.Items.Add("Completed");
            cmbStatusFilter.Items.Add("Cancelled");
            cmbStatusFilter.SelectedIndex = 0;

            // Статусы бронирований
            cmbReservationStatusFilter.Items.Clear();
            cmbReservationStatusFilter.Items.Add("Все статусы");
            cmbReservationStatusFilter.Items.Add("Reserved");
            cmbReservationStatusFilter.Items.Add("Committed");
            cmbReservationStatusFilter.Items.Add("Released");
            cmbReservationStatusFilter.SelectedIndex = 0;

            // Отделы
            LoadDepartmentsFilter();
        }

        // Загрузка списка отделов для фильтра
        private void LoadDepartmentsFilter()
        {
            cmbDepartmentFilter.Items.Clear();
            cmbDepartmentFilter.Items.Add("Все отделы");

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    string query = "SELECT DISTINCT DepartmentName FROM Departments";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        cmbDepartmentFilter.Items.Add(reader["DepartmentName"].ToString());
                    }
                    connection.Close();
                }
                cmbDepartmentFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отделов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region Форматирование таблиц

        // Форматирование таблицы заказов
        private void FormatOrdersGrid()
        {
            if (ordersDataGridView.Columns.Count == 0) return;

            // Конфигурация колонок
            var columns = new ColumnConfig[]
            {
                new ColumnConfig { Name = "OrderId", Header = "№ Заказа", Visible = true, Width = 80 },
                new ColumnConfig { Name = "ResourceName", Header = "Ресурс", Visible = true, Width = 150 },
                new ColumnConfig { Name = "Category", Header = "Категория", Visible = true, Width = 100 },
                new ColumnConfig { Name = "QuantityOrdered", Header = "Кол-во", Visible = true, Width = 70 },
                new ColumnConfig { Name = "Price", Header = "Цена", Visible = true, Width = 80 },
                new ColumnConfig { Name = "TotalCost", Header = "Сумма", Visible = true, Width = 90 },
                new ColumnConfig { Name = "OrderDate", Header = "Дата заказа", Visible = true, Width = 120 },
                new ColumnConfig { Name = "RequesterName", Header = "Заказчик", Visible = true, Width = 120 },
                new ColumnConfig { Name = "Department", Header = "Отдел", Visible = true, Width = 100 },
                new ColumnConfig { Name = "Status", Header = "Статус", Visible = true, Width = 100 },
                new ColumnConfig { Name = "UserFullName", Header = "Пользователь", Visible = true, Width = 120 },
                new ColumnConfig { Name = "ReservationStatus", Header = "Статус брони", Visible = true, Width = 100 },
                new ColumnConfig { Name = "Description", Header = "Описание", Visible = false, Width = 0 },
                new ColumnConfig { Name = "UserLogin", Header = "Логин", Visible = false, Width = 0 },
                new ColumnConfig { Name = "Notes", Header = "Примечание", Visible = false, Width = 0 },
                new ColumnConfig { Name = "ReservationId", Header = "ID брони", Visible = false, Width = 0 }
            };

            // Применение конфигурации к колонкам
            foreach (var col in columns)
            {
                if (ordersDataGridView.Columns.Contains(col.Name))
                {
                    var column = ordersDataGridView.Columns[col.Name];
                    column.HeaderText = col.Header;
                    column.Visible = col.Visible;
                    if (col.Width > 0) column.Width = col.Width;
                }
            }

            // Форматирование числовых колонок
            if (ordersDataGridView.Columns.Contains("Price"))
            {
                ordersDataGridView.Columns["Price"].DefaultCellStyle.Format = "N2 ₽";
                ordersDataGridView.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (ordersDataGridView.Columns.Contains("TotalCost"))
            {
                ordersDataGridView.Columns["TotalCost"].DefaultCellStyle.Format = "N2 ₽";
                ordersDataGridView.Columns["TotalCost"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (ordersDataGridView.Columns.Contains("OrderDate"))
            {
                ordersDataGridView.Columns["OrderDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }

            // Обработчик форматирования ячеек для окрашивания по статусу
            ordersDataGridView.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    var row = ordersDataGridView.Rows[e.RowIndex];
                    if (ordersDataGridView.Columns[e.ColumnIndex].Name == "Status")
                    {
                        string status = row.Cells["Status"].Value?.ToString() ?? "";
                        Color color = GetStatusColor(status);
                        row.Cells[e.ColumnIndex].Style.ForeColor = color;
                        row.Cells[e.ColumnIndex].Style.Font = new Font(ordersDataGridView.Font, FontStyle.Bold);
                    }

                    if (ordersDataGridView.Columns[e.ColumnIndex].Name == "ReservationStatus")
                    {
                        string status = row.Cells["ReservationStatus"].Value?.ToString() ?? "";
                        Color color = GetReservationStatusColor(status);
                        row.Cells[e.ColumnIndex].Style.ForeColor = color;
                    }
                }
            };
        }

        // Получение цвета для статуса заказа
        private Color GetStatusColor(string status)
        {
            switch (status)
            {
                case "Pending": return Color.Orange;
                case "Approved": return Color.Green;
                case "Completed": return Color.DarkGreen;
                case "Cancelled": return Color.Red;
                default: return Color.Black;
            }
        }

        // Получение цвета для статуса бронирования
        private Color GetReservationStatusColor(string status)
        {
            switch (status)
            {
                case "Reserved": return Color.Blue;
                case "Committed": return Color.Green;
                case "Released": return Color.Gray;
                default: return Color.Black;
            }
        }

        // Форматирование таблицы бронирований
        private void FormatReservationsGrid()
        {
            if (reservationsDataGridView.Columns.Count == 0) return;

            // Конфигурация колонок бронирований
            var columns = new[]
            {
                new { Name = "ReservationId", Header = "№ Брони", Visible = true },
                new { Name = "ResourceName", Header = "Ресурс", Visible = true },
                new { Name = "Quantity", Header = "Кол-во", Visible = true },
                new { Name = "Status", Header = "Статус брони", Visible = true },
                new { Name = "CreatedDate", Header = "Дата создания", Visible = true },
                new { Name = "OrderId", Header = "№ Заказа", Visible = true },
                new { Name = "OrderStatus", Header = "Статус заказа", Visible = true },
                new { Name = "UserName", Header = "Пользователь", Visible = true },
                new { Name = "DepartmentName", Header = "Отдел", Visible = true }
            };

            // Применение конфигурации
            foreach (var col in columns)
            {
                if (reservationsDataGridView.Columns.Contains(col.Name))
                {
                    reservationsDataGridView.Columns[col.Name].HeaderText = col.Header;
                    reservationsDataGridView.Columns[col.Name].Visible = col.Visible;
                }
            }

            // Обработчик форматирования для окрашивания статусов бронирований
            reservationsDataGridView.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                    reservationsDataGridView.Columns[e.ColumnIndex].Name == "Status")
                {
                    var cell = reservationsDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (cell.Value != null)
                    {
                        string status = cell.Value.ToString();
                        Color color = GetReservationStatusColor(status);
                        cell.Style.ForeColor = color;
                        cell.Style.Font = new Font(reservationsDataGridView.Font, FontStyle.Bold);
                    }
                }
            };
        }

        #endregion

        #region Фильтрация и статистика

        // Применение фильтров к данным
        private void ApplyFilters()
        {
            try
            {
                string filter = "";

                // Фильтр по статусу заказа
                if (cmbStatusFilter.SelectedIndex > 0)
                {
                    string status = cmbStatusFilter.SelectedItem.ToString();
                    filter += $"Status = '{status}'";
                }

                // Фильтр по отделу
                if (cmbDepartmentFilter.SelectedIndex > 0)
                {
                    string department = cmbDepartmentFilter.SelectedItem.ToString();
                    if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                    filter += $"Department = '{department}'";
                }

                // Фильтр по дате
                if (dtpDateFrom.Checked && dtpDateTo.Checked)
                {
                    if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                    filter += $"OrderDate >= '{dtpDateFrom.Value:yyyy-MM-dd}' AND OrderDate <= '{dtpDateTo.Value:yyyy-MM-dd} 23:59:59'";
                }

                // Фильтр по тексту поиска
                if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    string searchText = txtSearch.Text.Trim();
                    if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                    filter += $"(ResourceName LIKE '%{searchText}%' OR RequesterName LIKE '%{searchText}%' OR UserFullName LIKE '%{searchText}%')";
                }

                _ordersView.RowFilter = filter;
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения фильтра: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Фильтрация бронирований
        private void FilterReservations()
        {
            try
            {
                if (_reservationsTable != null)
                {
                    string filter = "";

                    if (cmbReservationStatusFilter.SelectedIndex > 0)
                    {
                        string status = cmbReservationStatusFilter.SelectedItem.ToString();
                        filter = $"Status = '{status}'";
                    }

                    var filteredView = new DataView(_reservationsTable);
                    filteredView.RowFilter = filter;
                    reservationsDataGridView.DataSource = filteredView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Обновление статистики
        private void UpdateStatistics()
        {
            try
            {
                int totalOrders = _ordersView.Count;
                int pendingOrders = _ordersView.Cast<DataRowView>()
                    .Count(row => row["Status"].ToString() == "Pending");
                int approvedOrders = _ordersView.Cast<DataRowView>()
                    .Count(row => row["Status"].ToString() == "Approved");
                int completedOrders = _ordersView.Cast<DataRowView>()
                    .Count(row => row["Status"].ToString() == "Completed");

                decimal totalAmount = _ordersView.Cast<DataRowView>()
                    .Sum(row => Convert.ToDecimal(row["TotalCost"]));

                // Обновление меток статистики
                lblTotalOrders.Text = $"Всего: {totalOrders}";
                lblPendingOrders.Text = $"Ожидают: {pendingOrders}";
                lblApprovedOrders.Text = $"Утверждены: {approvedOrders}";
                lblCompletedOrders.Text = $"Завершены: {completedOrders}";
                lblTotalAmount.Text = $"Сумма: {totalAmount:N2} ₽";

                // Статистика по бронированиям
                if (_reservationsTable != null)
                {
                    int activeReservations = _reservationsTable.AsEnumerable()
                        .Count(row => row["Status"].ToString() == "Reserved");
                    lblActiveReservations.Text = $"Активных броней: {activeReservations}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статистики: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region Управление заказами

        // Утверждение выбранного заказа
        private void btnApproveOrder_Click(object sender, EventArgs e)
        {
            if (ordersDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для утверждения", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = ordersDataGridView.CurrentRow;
            int orderId = (int)selectedRow.Cells["OrderId"].Value;
            int? reservationId = selectedRow.Cells["ReservationId"].Value != DBNull.Value ?
                (int?)selectedRow.Cells["ReservationId"].Value : null;
            string currentStatus = selectedRow.Cells["Status"].Value.ToString();

            if (currentStatus != "Pending")
            {
                MessageBox.Show("Можно утверждать только заказы со статусом 'Pending'", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Обновление статуса заказа
                            string updateOrderSql =
                                "UPDATE Orders SET Status = 'Approved' WHERE OrderId = @OrderId";
                            SqlCommand orderCmd = new SqlCommand(updateOrderSql, connection, transaction);
                            orderCmd.Parameters.AddWithValue("@OrderId", orderId);
                            orderCmd.ExecuteNonQuery();

                            // Если есть бронь, подтверждаем её
                            if (reservationId.HasValue)
                            {
                                string commitReservationSql = @"
                                    UPDATE ResourceReservations 
                                    SET Status = 'Committed', CompletedDate = GETDATE() 
                                    WHERE Id = @ReservationId";

                                SqlCommand reservationCmd = new SqlCommand(commitReservationSql, connection, transaction);
                                reservationCmd.Parameters.AddWithValue("@ReservationId", reservationId.Value);
                                reservationCmd.ExecuteNonQuery();

                                // Списание ресурсов со склада
                                string updateStockSql = @"
                                    UPDATE Resources 
                                    SET QuantityInStock = QuantityInStock - (
                                        SELECT Quantity FROM ResourceReservations WHERE Id = @ReservationId
                                    )
                                    WHERE ResourceId = (
                                        SELECT ResourceId FROM Orders WHERE OrderId = @OrderId
                                    )";

                                SqlCommand stockCmd = new SqlCommand(updateStockSql, connection, transaction);
                                stockCmd.Parameters.AddWithValue("@ReservationId", reservationId.Value);
                                stockCmd.Parameters.AddWithValue("@OrderId", orderId);
                                stockCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show($"Заказ #{orderId} успешно утвержден!\nРесурсы списаны со склада.",
                                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Обновление данных
                            LoadOrdersData();
                            LoadReservationsData();
                            UpdateStatistics();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception($"Ошибка утверждения заказа: {ex.Message}", ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Отмена выбранного заказа
        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (ordersDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для отмены", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = ordersDataGridView.CurrentRow;
            int orderId = (int)selectedRow.Cells["OrderId"].Value;
            int? reservationId = selectedRow.Cells["ReservationId"].Value != DBNull.Value ?
                (int?)selectedRow.Cells["ReservationId"].Value : null;
            string currentStatus = selectedRow.Cells["Status"].Value.ToString();

            if (currentStatus == "Completed" || currentStatus == "Cancelled")
            {
                MessageBox.Show($"Нельзя отменить заказ со статусом '{currentStatus}'", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите отменить заказ #{orderId}?\n" +
                "Бронь будет освобождена, ресурсы вернутся на склад.",
                "Подтверждение отмены", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = new SqlConnection(_connectionString))
                    {
                        connection.Open();
                        using (var transaction = connection.BeginTransaction())
                        {
                            try
                            {
                                // Обновление статуса заказа
                                string updateOrderSql =
                                    "UPDATE Orders SET Status = 'Cancelled' WHERE OrderId = @OrderId";
                                SqlCommand orderCmd = new SqlCommand(updateOrderSql, connection, transaction);
                                orderCmd.Parameters.AddWithValue("@OrderId", orderId);
                                orderCmd.ExecuteNonQuery();

                                // Если есть бронь, освобождаем её
                                if (reservationId.HasValue)
                                {
                                    string releaseReservationSql = @"
                                UPDATE ResourceReservations 
                                SET Status = 'Released', CompletedDate = GETDATE() 
                                WHERE Id = @ReservationId";

                                    SqlCommand reservationCmd = new SqlCommand(releaseReservationSql, connection, transaction);
                                    reservationCmd.Parameters.AddWithValue("@ReservationId", reservationId.Value);
                                    reservationCmd.ExecuteNonQuery();

                                    // QuantityInStock не трогаем, потому что при бронировании мы его не уменьшали
                                }

                                transaction.Commit();

                                MessageBox.Show($"Заказ #{orderId} успешно отменен!\nРесурсы возвращены на склад.",
                                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Обновление данных
                                LoadOrdersData();
                                LoadReservationsData();
                                UpdateStatistics();
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                throw new Exception($"Ошибка отмены заказа: {ex.Message}", ex);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Завершение выбранного заказа
        private void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            if (ordersDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для завершения", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = ordersDataGridView.CurrentRow;
            int orderId = (int)selectedRow.Cells["OrderId"].Value;
            string currentStatus = selectedRow.Cells["Status"].Value.ToString();

            if (currentStatus != "Approved")
            {
                MessageBox.Show("Можно завершить только утвержденные заказы", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    string updateSql =
                        "UPDATE Orders SET Status = 'Completed' WHERE OrderId = @OrderId";

                    SqlCommand cmd = new SqlCommand(updateSql, connection);
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show($"Заказ #{orderId} успешно завершен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadOrdersData();
                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Управление бронированиями

        // Открытие формы управления бронированием
        private void btnManageReservation_Click(object sender, EventArgs e)
        {
            if (reservationsDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите бронирование", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = reservationsDataGridView.CurrentRow;
            int reservationId = (int)selectedRow.Cells["ReservationId"].Value;
            string currentStatus = selectedRow.Cells["Status"].Value.ToString();

            // Получение orderId
            int orderId = 0;
            if (selectedRow.Cells["OrderId"].Value != null &&
                selectedRow.Cells["OrderId"].Value != DBNull.Value)
            {
                orderId = (int)selectedRow.Cells["OrderId"].Value;
            }
            else
            {
                // Если orderId не доступен, получаем его из БД
                orderId = GetOrderIdByReservationId(reservationId);
            }

            // Открытие формы управления бронированием
            using (var form = new ReservationManagementForm(reservationId, currentStatus, orderId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadReservationsData();
                    LoadOrdersData();
                    UpdateStatistics();
                }
            }
        }

        // Получение ID заказа по ID бронирования
        private int GetOrderIdByReservationId(int reservationId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = "SELECT OrderId FROM ResourceReservations WHERE Id = @ReservationId";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReservationId", reservationId);
                        var result = command.ExecuteScalar();
                        return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        #endregion

        #region Просмотр деталей

        // Просмотр деталей заказа по двойному клику
        private void ordersDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ShowOrderDetails(e.RowIndex);
            }
        }

        // Отображение деталей заказа
        private void ShowOrderDetails(int rowIndex)
        {
            var row = ordersDataGridView.Rows[rowIndex];

            string message = $@"ДЕТАЛЬНАЯ ИНФОРМАЦИЯ О ЗАКАЗЕ:

Номер заказа: #{row.Cells["OrderId"].Value}
Ресурс: {row.Cells["ResourceName"].Value}
Категория: {row.Cells["Category"].Value}
Количество: {row.Cells["QuantityOrdered"].Value} шт.
Цена: {row.Cells["Price"].Value} ₽
Сумма: {row.Cells["TotalCost"].Value} ₽

Дата заказа: {row.Cells["OrderDate"].Value}
Заказчик: {row.Cells["RequesterName"].Value}
Отдел: {row.Cells["Department"].Value}
Пользователь: {row.Cells["UserFullName"].Value}

Статус заказа: {row.Cells["Status"].Value}
Статус брони: {row.Cells["ReservationStatus"].Value}

Примечание: {(row.Cells["Notes"].Value != DBNull.Value ? row.Cells["Notes"].Value : "Нет")}";

            MessageBox.Show(message, "Детали заказа",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region События элементов управления

        // Событие изменения текста поиска
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Событие изменения фильтра статуса бронирования
        private void cmbReservationStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterReservations();
        }

        // Событие изменения выбранной вкладки
        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == tabPageReservations)
            {
                LoadReservationsData();
            }
        }

        // Нажатие кнопки применения фильтра
        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Нажатие кнопки сброса фильтров
        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cmbStatusFilter.SelectedIndex = 0;
            cmbDepartmentFilter.SelectedIndex = 0;
            cmbReservationStatusFilter.SelectedIndex = 0;
            dtpDateFrom.Value = DateTime.Today.AddDays(-30);
            dtpDateTo.Value = DateTime.Today;
            txtSearch.Text = "";
            _ordersView.RowFilter = "";

            // Сброс фильтра для бронирований
            if (_reservationsTable != null)
            {
                reservationsDataGridView.DataSource = _reservationsTable;
            }

            UpdateStatistics();
        }

        // Нажатие кнопки обновления данных
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrdersData();
            LoadReservationsData();
            UpdateStatistics();
            MessageBox.Show("Данные обновлены", "Обновление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Нажатие кнопки возврата
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}