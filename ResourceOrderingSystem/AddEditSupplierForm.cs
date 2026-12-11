using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ResourceOrderingSystem
{
    #region Класс AddEditSupplierForm

    // Форма добавления и редактирования поставщиков
    public partial class AddEditSupplierForm : Form
    {
        #region Поля

        private object _supplierId;

        #endregion

        #region Конструктор

        // Конструктор: принимает ID поставщика для редактирования или null для создания нового
        public AddEditSupplierForm(object supplierId)
        {
            InitializeComponent();
            _supplierId = supplierId;

            // Настройка заголовка формы
            if (supplierId != null)
            {
                Text = "Редактирование поставщика";
                LoadSupplierData();
            }
            else
            {
                Text = "Добавление поставщика";
            }
        }

        #endregion

        #region Инициализация

        // Загрузка данных поставщика для редактирования
        private void LoadSupplierData()
        {
            try
            {
                using (var connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(
                        "SELECT SupplierName AS Name, ContactPerson, Phone, Email, Address FROM Suppliers WHERE SupplierId = @Id",
                        connection);
                    command.Parameters.AddWithValue("@Id", _supplierId);

                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        // Заполнение полей формы данными поставщика
                        txtName.Text = reader["Name"].ToString();
                        txtContactPerson.Text = reader["ContactPerson"].ToString();
                        txtPhone.Text = reader["Phone"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtAddress.Text = reader["Address"].ToString();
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
                using (var connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString))
                {
                    connection.Open();
                    SqlCommand command;

                    if (_supplierId == null)
                    {
                        // Создание команды для добавления нового поставщика
                        command = new SqlCommand(
                            @"INSERT INTO Suppliers (SupplierName, ContactPerson, Phone, Email, Address) 
                      VALUES (@Name, @ContactPerson, @Phone, @Email, @Address)",
                            connection);
                    }
                    else
                    {
                        // Создание команды для обновления существующего поставщика
                        command = new SqlCommand(
                            @"UPDATE Suppliers SET 
                        SupplierName = @Name,
                        ContactPerson = @ContactPerson,
                        Phone = @Phone,
                        Email = @Email,
                        Address = @Address
                      WHERE SupplierId = @Id",
                            connection);
                        command.Parameters.AddWithValue("@Id", _supplierId);
                    }

                    // Установка параметров команды
                    command.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    command.Parameters.AddWithValue("@ContactPerson", txtContactPerson.Text.Trim());
                    command.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    command.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    command.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());

                    command.ExecuteNonQuery();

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
                MessageBox.Show("Введите название поставщика", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContactPerson.Text))
            {
                MessageBox.Show("Введите контактное лицо", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactPerson.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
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