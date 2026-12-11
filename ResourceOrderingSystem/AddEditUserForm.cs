using ResourceOrdering.Core.Security;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ResourceOrderingSystem
{
    #region Класс AddEditUserForm

    // Форма добавления и редактирования пользователей
    public partial class AddEditUserForm : Form
    {
        #region Поля

        private object _userId;
        private bool _isNewUser;

        #endregion

        #region Конструктор

        // Конструктор: принимает ID пользователя для редактирования или null для создания нового
        public AddEditUserForm(object userId)
        {
            InitializeComponent();
            _userId = userId;
            _isNewUser = userId == null;

            // Инициализация формы
            InitializePasswordFields();
            LoadRoles();
            LoadDepartments();

            // Настройка заголовка формы
            if (userId != null)
            {
                Text = "Редактирование пользователя";
                LoadUserData();
            }
            else
            {
                Text = "Добавление пользователя";
                chkActive.Checked = true;
            }
        }

        #endregion

        #region Инициализация

        // Инициализация полей пароля в зависимости от режима
        private void InitializePasswordFields()
        {
            if (_isNewUser)
            {
                // Режим создания нового пользователя
                lblPassword.Visible = true;
                txtPassword.Visible = true;
                chkGeneratePassword.Checked = true;
                txtPassword.Text = "password123"; // Пароль по умолчанию
                txtPassword.Enabled = false;
            }
            else
            {
                // Режим редактирования существующего пользователя
                lblChangePassword.Visible = true;
                txtNewPassword.Visible = true;
                txtConfirmPassword.Visible = true;
                lblPasswordHint.Text = "Оставьте пустым, чтобы не менять пароль";
                lblPasswordHint.Visible = true;
            }
        }

        // Загрузка списка ролей
        private void LoadRoles()
        {
            cmbRole.Items.AddRange(new[] { "Employee", "Manager", "Admin" });
            if (cmbRole.Items.Count > 0)
                cmbRole.SelectedIndex = 0;
        }

        // Загрузка списка отделов из базы данных
        private void LoadDepartments()
        {
            try
            {
                using (var connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT DepartmentId, DepartmentName FROM Departments ORDER BY DepartmentName", connection);
                    var reader = command.ExecuteReader();

                    // Добавление элемента "Не выбран"
                    cmbDepartment.Items.Add(new ComboBoxItem("Не выбран", null));

                    // Загрузка отделов из базы данных
                    while (reader.Read())
                    {
                        cmbDepartment.Items.Add(new ComboBoxItem(
                            reader["DepartmentName"].ToString(),
                            reader["DepartmentId"]
                        ));
                    }

                    // Установка значения по умолчанию
                    if (cmbDepartment.Items.Count > 0)
                        cmbDepartment.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отделов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Загрузка данных пользователя для редактирования
        private void LoadUserData()
        {
            try
            {
                using (var connection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(
                        "SELECT Login, FullName, Role, DepartmentId, IsActive, Email, Phone FROM Users WHERE UserId = @Id",
                        connection);
                    command.Parameters.AddWithValue("@Id", _userId);

                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        // Заполнение полей формы данными пользователя
                        txtLogin.Text = reader["Login"].ToString();
                        txtFullName.Text = reader["FullName"].ToString();
                        cmbRole.Text = reader["Role"].ToString();
                        chkActive.Checked = Convert.ToBoolean(reader["IsActive"]);

                        // Установка отдела, если он указан
                        var departmentId = reader["DepartmentId"];
                        if (departmentId != DBNull.Value)
                        {
                            foreach (ComboBoxItem item in cmbDepartment.Items)
                            {
                                if (item.Value?.ToString() == departmentId.ToString())
                                {
                                    cmbDepartment.SelectedItem = item;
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

        // Обработка изменения состояния чекбокса генерации пароля
        private void chkGeneratePassword_CheckedChanged(object sender, EventArgs e)
        {
            if (_isNewUser)
            {
                txtPassword.Enabled = !chkGeneratePassword.Checked;
                if (chkGeneratePassword.Checked)
                {
                    txtPassword.Text = "password123";
                }
                else
                {
                    txtPassword.Text = "";
                    txtPassword.Focus();
                }
            }
        }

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

                    if (_isNewUser)
                    {
                        // Создание команды для добавления нового пользователя
                        command = new SqlCommand(
                            @"INSERT INTO Users (Login, PasswordHash, FullName, Role, DepartmentId, IsActive, CreatedDate) 
                      VALUES (@Login, @PasswordHash, @FullName, @Role, @DepartmentId, @IsActive, GETDATE())",
                            connection);

                        // Хэширование пароля
                        string password = chkGeneratePassword.Checked ? "password123" : txtPassword.Text;
                        var passwordHash = PasswordHasher.HashPassword(password);
                        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    }
                    else
                    {
                        // Создание команды для обновления существующего пользователя
                        var updateSql = @"UPDATE Users SET 
                        Login = @Login,
                        FullName = @FullName,
                        Role = @Role,
                        DepartmentId = @DepartmentId,
                        IsActive = @IsActive
                        ";

                        // Добавление параметра пароля, если он указан
                        if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
                        {
                            if (txtNewPassword.Text != txtConfirmPassword.Text)
                            {
                                MessageBox.Show("Пароли не совпадают", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            updateSql += ", PasswordHash = @PasswordHash ";
                        }

                        updateSql += " WHERE UserId = @Id";

                        command = new SqlCommand(updateSql, connection);
                        command.Parameters.AddWithValue("@Id", _userId);

                        // Хэширование нового пароля, если он указан
                        if (!string.IsNullOrWhiteSpace(txtNewPassword.Text))
                        {
                            var passwordHash = PasswordHasher.HashPassword(txtNewPassword.Text);
                            command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        }
                    }

                    // Установка общих параметров
                    command.Parameters.AddWithValue("@Login", txtLogin.Text.Trim());
                    command.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    command.Parameters.AddWithValue("@Role", cmbRole.Text);
                    command.Parameters.AddWithValue("@IsActive", chkActive.Checked);

                    // Установка параметра отдела
                    var departmentItem = cmbDepartment.SelectedItem as ComboBoxItem;
                    if (departmentItem?.Value != null)
                    {
                        command.Parameters.AddWithValue("@DepartmentId", departmentItem.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@DepartmentId", DBNull.Value);
                    }

                    int rowsAffected = command.ExecuteNonQuery();

                    // Вывод результата операции
                    if (_isNewUser)
                    {
                        MessageBox.Show($"Пользователь добавлен.\nЛогин: {txtLogin.Text}\nПароль: {(chkGeneratePassword.Checked ? "password123" : "установленный вами")}",
                            "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (rowsAffected > 0)
                    {
                        MessageBox.Show("Данные пользователя обновлены", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627) // Ошибка нарушения уникальности
                {
                    MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Ошибка сохранения: {sqlEx.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogin.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbRole.Text))
            {
                MessageBox.Show("Выберите роль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            // Проверка пароля для нового пользователя
            if (_isNewUser && !chkGeneratePassword.Checked && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль или выберите опцию генерации пароля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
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