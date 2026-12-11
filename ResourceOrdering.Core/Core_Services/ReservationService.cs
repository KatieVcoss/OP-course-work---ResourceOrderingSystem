using ResourceOrdering.Core.Events;
using ResourceOrdering.Core.Interfaces;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace ResourceOrdering.Core.Services
{
    // Сервис для управления бронированиями ресурсов
    public class ReservationService : INotifier
    {
        #region Поля и события

        private readonly DatabaseService _dbService;

        // Событие для отправки уведомлений
        public event EventHandler<string> NotificationReceived;

        #endregion

        #region Конструктор

        // Конструктор: принимает экземпляр DatabaseService
        public ReservationService(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        #endregion

        #region Основные методы бронирования

        // Подтверждение бронирования (фиксация)
        public async Task CommitReservationAsync(int reservationId, int orderId)
        {
            try
            {
                // Обновление статуса бронирования на "Подтверждено"
                await _dbService.UpdateReservationStatusAsync(reservationId, "Committed");

                // Списание ресурсов со склада
                await _dbService.UpdateStockQuantityAsync(
                    await GetResourceIdByReservationId(reservationId),
                    -await GetReservationQuantity(reservationId));

                // Обновление статуса заказа на "Утверждено"
                await UpdateOrderStatusAsync(orderId, "Approved");

                // Отправка уведомления об успехе
                SendNotification($"Бронирование #{reservationId} подтверждено");
            }
            catch (Exception ex)
            {
                SendNotification($"Ошибка подтверждения брони: {ex.Message}");
                throw;
            }
        }

        // Освобождение бронирования
        public async Task ReleaseReservationAsync(int reservationId, int orderId)
        {
            try
            {
                // Обновление статуса бронирования на "Освобождено"
                await _dbService.UpdateReservationStatusAsync(reservationId, "Released");

                // Обновление статуса заказа на "Отменено"
                await UpdateOrderStatusAsync(orderId, "Cancelled");

                // Отправка уведомления об успехе
                SendNotification($"Бронирование #{reservationId} освобождено");
            }
            catch (Exception ex)
            {
                SendNotification($"Ошибка освобождения брони: {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Вспомогательные методы для работы с базой данных

        // Получение ID ресурса по ID бронирования
        private async Task<int> GetResourceIdByReservationId(int reservationId)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT ResourceId FROM ResourceReservations WHERE Id = @ReservationId",
                    connection);
                command.Parameters.AddWithValue("@ReservationId", reservationId);
                return Convert.ToInt32(await command.ExecuteScalarAsync());
            }
        }

        // Получение количества ресурсов в бронировании
        private async Task<int> GetReservationQuantity(int reservationId)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT Quantity FROM ResourceReservations WHERE Id = @ReservationId",
                    connection);
                command.Parameters.AddWithValue("@ReservationId", reservationId);
                return Convert.ToInt32(await command.ExecuteScalarAsync());
            }
        }

        // Обновление статуса заказа в базе данных
        private async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "UPDATE Orders SET Status = @Status WHERE OrderId = @OrderId AND Status = 'Pending'",
                    connection);
                command.Parameters.AddWithValue("@OrderId", orderId);
                command.Parameters.AddWithValue("@Status", status);
                await command.ExecuteNonQueryAsync();
            }
        }

        #endregion

        #region Метод отправки уведомлений INVOKE

        // Отправка текстового уведомления INVOKE
        public void SendNotification(string message)
        {
            NotificationReceived?.Invoke(this, message);
        }

        #endregion
    }
}