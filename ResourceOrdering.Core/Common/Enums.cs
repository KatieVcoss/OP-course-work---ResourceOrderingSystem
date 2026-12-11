using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Enums.cs - перечисления системы
namespace ResourceOrdering.Core.Enums
{
    // Перечисление ролей пользователей
    public enum UserRole
    {
        Employee,   // Сотрудник
        Manager,    // Менеджер
        Admin       // Администратор
    }

    // Перечисление статусов заказа
    public enum OrderStatus
    {
        Pending,    // Ожидает обработки
        Approved,   // Утвержден
        Completed,  // Выполнен
        Cancelled   // Отменен
    }

    // Перечисление статусов бронирования
    public enum ReservationStatus
    {
        Reserved,   // Забронировано
        Committed,  // Зафиксировано
        Released    // Освобождено
    }
}