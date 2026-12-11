using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceOrdering.Core.Enums;

// Events.cs - события системы
namespace ResourceOrdering.Core.Events
{
    // Аргументы события изменения запасов
    public class StockChangedEventArgs : EventArgs
    {
        public int ResourceId { get; set; }            // Идентификатор ресурса
        public string ResourceName { get; set; }       // Название ресурса
        public int QuantityChanged { get; set; }       // Измененное количество
        public int NewAvailableQuantity { get; set; }  // Новое доступное количество
        public string Message { get; set; }            // Сообщение об изменении
        public DateTime Timestamp { get; set; }        // Время события
    }

    // Аргументы события изменения статуса заказа
    public class OrderStatusChangedEventArgs : EventArgs
    {
        public int OrderId { get; set; }               // Идентификатор заказа
        public OrderStatus OldStatus { get; set; }     // Старый статус
        public OrderStatus NewStatus { get; set; }     // Новый статус
        public string ChangedBy { get; set; }          // Кто изменил статус
        public DateTime Timestamp { get; set; }        // Время изменения
    }

    // Аргументы события аутентификации пользователя
    public class UserAuthenticatedEventArgs : EventArgs
    {
        public int UserId { get; set; }                // Идентификатор пользователя
        public string Login { get; set; }              // Логин пользователя
        public string FullName { get; set; }           // Полное имя
        public string Role { get; set; }               // Роль пользователя
        public DateTime LoginTime { get; set; }        // Время входа
    }

    // Аргументы события критического уровня запасов
    public class CriticalStockEventArgs : EventArgs
    {
        public int ResourceId { get; set; }            // Идентификатор ресурса
        public string ResourceName { get; set; }       // Название ресурса
        public int CurrentQuantity { get; set; }       // Текущее количество
        public int MinQuantity { get; set; }           // Минимальное количество
        public string Category { get; set; }           // Категория ресурса
        public DateTime Timestamp { get; set; }        // Время события
        public string Message { get; set; }            // Сообщение
    }

    // Аргументы события блокировки пользователя
    public class UserBlockedEventArgs : EventArgs
    {
        public int UserId { get; set; }                // Идентификатор пользователя
        public string Login { get; set; }              // Логин пользователя
        public string FullName { get; set; }           // Полное имя
        public DateTime BlockedTime { get; set; }      // Время блокировки
        public string Message { get; set; }            // Сообщение о блокировке
        public string BlockedBy { get; set; } = "System";  // Кто заблокировал
        public string Reason { get; set; } = "Неактивный аккаунт";  // Причина
        public string IpAddress { get; set; } = "Неизвестно";  // IP-адрес
        public string UserAgent { get; set; } = "Неизвестно";  // Информация о клиенте
        public bool IsPermanent { get; set; } = false;         // Постоянная блокировка?
        public DateTime? UnlockDate { get; set; }              // Дата разблокировки
    }
}
