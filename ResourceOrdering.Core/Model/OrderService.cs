using ResourceOrdering.Core.Enums;
using ResourceOrdering.Core.Events;
using ResourceOrdering.Core.Interfaces;
using ResourceOrdering.Core.Models;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace ResourceOrdering.Core.Services
{
    // Сервис для управления заказами
    public class OrderService : INotifier
    {
        #region Поля и события

        private readonly DatabaseService _dbService;

        // События сервиса
        public event EventHandler<OrderStatusChangedEventArgs> OrderStatusChanged;
        public event EventHandler<string> NotificationReceived;
        public event EventHandler<CriticalStockEventArgs> CriticalStockLevel;

        #endregion

        #region Конструктор

        // Конструктор: принимает экземпляр DatabaseService
        public OrderService(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        #endregion

        #region Основные методы работы с заказами

        // Создание нового заказа
        public async Task<int> CreateOrderAsync(int resourceId, int quantity,
            string requesterName, string department, string notes, int userId)
        {
            try
            {
                // Создание записи заказа в базе данных
                int orderId = await _dbService.CreateOrderAsync(resourceId, quantity,
                    requesterName, department, notes, userId);

                // Создание бронирования ресурса
                int reservationId = await _dbService.CreateReservationAsync(resourceId, orderId, quantity);

                // Обновление заказа с ID бронирования
                await UpdateOrderReservationAsync(orderId, reservationId);

                // Отправка уведомления
                SendNotification($"Заказ #{orderId} создан успешно");
                return orderId;
            }
            catch (Exception ex)
            {
                SendNotification($"Ошибка создания заказа: {ex.Message}");
                throw;
            }
        }

        //Добавлено: методы ApproveOrderAsync и CancelOrderAsync


        // Утверждение заказа
        public async Task ApproveOrderAsync(int orderId, int? reservationId)
        {
            try
            {
                // Обновление статуса заказа
                await _dbService.UpdateOrderStatusAsync(orderId, "Approved");

                if (reservationId.HasValue)
                {
                    // Подтверждение бронирования
                    await _dbService.UpdateReservationStatusAsync(reservationId.Value, "Committed");

                    // Списание ресурсов со склада
                    await _dbService.UpdateStockQuantityAsync(
                        await GetResourceIdByOrderId(orderId),
                        -await GetReservationQuantity(reservationId.Value));
                }

                // Вызов события изменения статуса
                OnOrderStatusChanged(orderId, OrderStatus.Pending, OrderStatus.Approved);
                SendNotification($"Заказ #{orderId} утвержден");
            }
            catch (Exception ex)
            {
                SendNotification($"Ошибка утверждения заказа: {ex.Message}");
                throw;
            }
        }

        // Отмена заказа
        public async Task CancelOrderAsync(int orderId, int? reservationId)
        {
            try
            {
                // Обновление статуса заказа
                await _dbService.UpdateOrderStatusAsync(orderId, "Cancelled");

                if (reservationId.HasValue)
                {
                    // Освобождение бронирования
                    await _dbService.UpdateReservationStatusAsync(reservationId.Value, "Released");
                }

                // Вызов события изменения статуса
                OnOrderStatusChanged(orderId, OrderStatus.Pending, OrderStatus.Cancelled);
                SendNotification($"Заказ #{orderId} отменен");
            }
            catch (Exception ex)
            {
                SendNotification($"Ошибка отмены заказа: {ex.Message}");
                throw;
            }
        }

        // Завершение заказа
        public async Task CompleteOrderAsync(int orderId)
        {
            try
            {
                await _dbService.UpdateOrderStatusAsync(orderId, "Completed");
                OnOrderStatusChanged(orderId, OrderStatus.Approved, OrderStatus.Completed);
                SendNotification($"Заказ #{orderId} завершен");
            }
            catch (Exception ex)
            {
                SendNotification($"Ошибка завершения заказа: {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Вспомогательные методы

        // Обновление заказа с ID бронирования
        private async Task UpdateOrderReservationAsync(int orderId, int reservationId)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "UPDATE Orders SET ReservationId = @ReservationId WHERE OrderId = @OrderId",
                    connection);
                command.Parameters.AddWithValue("@ReservationId", reservationId);
                command.Parameters.AddWithValue("@OrderId", orderId);
                await command.ExecuteNonQueryAsync();
            }
        }

        // Получение ID ресурса по ID заказа
        private async Task<int> GetResourceIdByOrderId(int orderId)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBResource"].ConnectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand(
                    "SELECT ResourceId FROM Orders WHERE OrderId = @OrderId",
                    connection);
                command.Parameters.AddWithValue("@OrderId", orderId);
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

        #endregion

        #region Методы событий

        // Вызов события изменения статуса заказа
        protected virtual void OnOrderStatusChanged(int orderId, OrderStatus oldStatus, OrderStatus newStatus)
        {
            OrderStatusChanged?.Invoke(this, new OrderStatusChangedEventArgs
            {
                OrderId = orderId,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedBy = Environment.UserName,
                Timestamp = DateTime.Now
            });
        }

        // Вызов события критического уровня запасов
        protected virtual void OnCriticalStockLevel(CriticalStockEventArgs e)
        {
            CriticalStockLevel?.Invoke(this, e);
        }

        // Отправка текстового уведомления
        public void SendNotification(string message)
        {
            NotificationReceived?.Invoke(this, message);
        }

        #endregion
    }
}