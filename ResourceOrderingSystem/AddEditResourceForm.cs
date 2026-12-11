using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ResourceOrderingSystem
{
    #region Класс AddEditResourceForm

    // Форма добавления и редактирования ресурсов
    public partial class AddEditResourceForm : Form
    {
        #region Поля

        private object _resourceId;
        private string _connectionString;

        #endregion

        #region Конструктор

        // Конструктор: принимает ID ресурса для редактирования или null для создания нового
        public AddEditResourceForm(object resourceId)
        {
            InitializeComponent();
            _resourceId = resourceId;
            _connectionString = ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString;

            // Инициализация формы
            LoadCategories();
            LoadSuppliers();

            // Настройка заголовка формы
            if (resourceId != null)
            {
                Text = "Редактирование ресурса";
                LoadResourceData();
            }
            else
            {
                Text = "Добавление ресурса";
            }
        }

        #endregion

        #region Инициализация

        // Загрузка списка категорий
        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new[] { "Канцелярия", "Оргтехника", "Мебель", "Оборудование" });
            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }

        // Загрузка списка поставщиков
        private void LoadSuppliers()
        {
            try
            {
                cmbSupplier.Items.Clear();
                cmbSupplier.Items.Add(new ComboBoxItem("Не выбран", null));

                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT SupplierId, SupplierName FROM Suppliers ORDER BY SupplierName", connection);
                    var reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        cmbSupplier.Items.Add(new ComboBoxItem(
                            reader["SupplierName"].ToString(),
                            reader["SupplierId"]
                        ));
                    }
                }

                if (cmbSupplier.Items.Count > 0)
                    cmbSupplier.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка данных ресурса для редактирования
        private void LoadResourceData()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(
                        "SELECT ResourceName, Category, Price, QuantityInStock, SupplierId FROM Resources WHERE ResourceId = @Id",
                        connection);
                    command.Parameters.AddWithValue("@Id", _resourceId);

                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        // Заполнение полей формы данными ресурса
                        txtName.Text = reader["ResourceName"].ToString();
                        cmbCategory.Text = reader["Category"].ToString();
                        txtPrice.Text = reader["Price"].ToString();
                        txtQuantity.Text = reader["QuantityInStock"].ToString();

                        // Установка поставщика, если он указан
                        var supplierId = reader["SupplierId"];
                        if (supplierId != DBNull.Value)
                        {
                            for (int i = 0; i < cmbSupplier.Items.Count; i++)
                            {
                                var item = cmbSupplier.Items[i] as ComboBoxItem;
                                if (item != null && item.Value != null &&
                                    Convert.ToInt32(item.Value) == Convert.ToInt32(supplierId))
                                {
                                    cmbSupplier.SelectedIndex = i;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Обработчики событий

        // Обработка нажатия кнопки "Сохранить"
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    if (_resourceId == null)
                    {
                        // Создание команды для добавления нового ресурса
                        var insertCommand = new SqlCommand(
                            @"INSERT INTO Resources (ResourceName, Category, Price, QuantityInStock, SupplierId, IsAvailable) 
                      VALUES (@Name, @Category, @Price, @Quantity, @SupplierId, 1)",
                            connection);

                        insertCommand.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        insertCommand.Parameters.AddWithValue("@Category", cmbCategory.Text);
                        insertCommand.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                        insertCommand.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));

                        var supplierItem = cmbSupplier.SelectedItem as ComboBoxItem;
                        if (supplierItem?.Value != null)
                        {
                            insertCommand.Parameters.AddWithValue("@SupplierId", supplierItem.Value);
                        }
                        else
                        {
                            insertCommand.Parameters.AddWithValue("@SupplierId", DBNull.Value);
                        }

                        insertCommand.ExecuteNonQuery();
                    }
                    else
                    {
                        // Создание команды для обновления существующего ресурса
                        var updateCommand = new SqlCommand(
                            @"UPDATE Resources SET 
                        ResourceName = @Name,
                        Category = @Category,
                        Price = @Price,
                        QuantityInStock = @Quantity,
                        SupplierId = @SupplierId
                      WHERE ResourceId = @Id",
                            connection);

                        updateCommand.Parameters.AddWithValue("@Id", _resourceId);
                        updateCommand.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        updateCommand.Parameters.AddWithValue("@Category", cmbCategory.Text);
                        updateCommand.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                        updateCommand.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));

                        var supplierItem = cmbSupplier.SelectedItem as ComboBoxItem;
                        if (supplierItem?.Value != null)
                        {
                            updateCommand.Parameters.AddWithValue("@SupplierId", supplierItem.Value);
                        }
                        else
                        {
                            updateCommand.Parameters.AddWithValue("@SupplierId", DBNull.Value);
                        }

                        updateCommand.ExecuteNonQuery();
                    }

                    MessageBox.Show("Данные успешно сохранены", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Валидация введенных данных
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название ресурса", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("Выберите категорию", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену (больше 0)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество (0 или больше)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return false;
            }

            return true;
        }

        // Обработка нажатия кнопки "Отмена"
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        #endregion
    }

    #endregion
}