using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Interfaces.cs - интерфейсы системы
namespace ResourceOrdering.Core.Interfaces
{
    // Интерфейс для объектов, которые можно заказывать
    public interface IOrderable
    {
        bool CanBeOrdered(int quantity);       // Проверка возможности заказа
        decimal CalculateTotal(int quantity);  // Расчет общей стоимости
    }

    // Интерфейс для аудируемых объектов
    public interface IAuditable
    {
        string GetAuditInfo();  // Получение аудиторской информации
    }

    // Интерфейс для объектов, отправляющих уведомления
    public interface INotifier
    {
        event EventHandler<string> NotificationReceived;  // Событие получения уведомления
        void SendNotification(string message);            // Отправка уведомления
    }
}