using ResourceOrdering.Core.Models;
using ResourceOrdering.Core.Services;
using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResourceOrderingSystem
{
    #region Класс ReservationManagementForm

    // Форма управления бронированиями ресурсов
    public partial class ReservationManagementForm : Form
    {
        #region Поля

        private int _reservationId;
        private int _orderId;
        private string _currentStatus;
        private ReservationService _reservationService;

        #endregion

        #region Конструктор

        // Конструктор: принимает ID бронирования, текущий статус и ID заказа
        public ReservationManagementForm(int reservationId, string currentStatus, int orderId)
        {
            InitializeComponent();
            _reservationId = reservationId;
            _orderId = orderId;
            _currentStatus = currentStatus;

            // Инициализация сервиса бронирований
            var dbService = new DatabaseService();
            _reservationService = new ReservationService(dbService);
            _reservationService.NotificationReceived += OnNotificationReceived;

            SetupForm();
        }

        #endregion

        #region Настройка интерфейса

        // Настройка формы в зависимости от текущего статуса
        private void SetupForm()
        {
            Text = $"Управление бронированием #{_reservationId}";

            // Настройка доступности кнопок в зависимости от статуса
            switch (_currentStatus)
            {
                case "Reserved":
                    btnCommit.Enabled = true;
                    btnRelease.Enabled = true;
                    break;
                case "Committed":
                    btnCommit.Enabled = false;
                    btnRelease.Enabled = false;
                    lblInfo.Text = "Бронь уже подтверждена и ресурсы списаны";
                    break;
                case "Released":
                    btnCommit.Enabled = false;
                    btnRelease.Enabled = false;
                    lblInfo.Text = "Бронь уже освобождена";
                    break;
            }
        }

        #endregion

        #region Обработчики событий кнопок

        // Обработка нажатия кнопки "Подтвердить бронирование"
        private async void btnCommit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Подтвердить бронирование?\n\nРесурсы будут окончательно списаны со склада.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    await _reservationService.CommitReservationAsync(_reservationId, _orderId);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Обработка нажатия кнопки "Освободить бронирование"
        private async void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Освободить бронирование?\n\nРесурсы вернутся на склад.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    await _reservationService.ReleaseReservationAsync(_reservationId, _orderId);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Обработка нажатия кнопки "Отмена"
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        #region Обработчики событий

        // Обработка полученных уведомлений от сервиса
        private void OnNotificationReceived(object sender, string message)
        {
            MessageBox.Show(message, "Уведомление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Обработка закрытия формы
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_reservationService != null)
            {
                _reservationService.NotificationReceived -= OnNotificationReceived;
            }
            base.OnFormClosing(e);
        }

        #endregion
    }

    #endregion
}