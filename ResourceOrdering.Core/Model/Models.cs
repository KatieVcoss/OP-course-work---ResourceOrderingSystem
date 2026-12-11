using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResourceOrdering.Core.Enums;
using ResourceOrdering.Core.Events;
using ResourceOrdering.Core.Interfaces;

namespace ResourceOrdering.Core.Models
{
    #region Абстрактный класс пользователя

    // Базовый абстрактный класс для всех пользователей системы
    public abstract class User : IAuditable
    {
        // Основные свойства пользователя
        public int Id { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public int? DepartmentId { get; set; }
        public string FullName { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string DepartmentName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime? LastLoginDate { get; set; }

        // Абстрактные методы для проверки прав доступа
        public abstract bool CanCreateOrder();
        public abstract bool CanViewOrders();
        public abstract bool CanManageSystem();
        public abstract bool CanManageOrders(); // для менеджеров

        // Реализация интерфейса IAuditable
        public virtual string GetAuditInfo() =>
            $"Пользователь: {FullName} ({Role}), Активен: {(IsActive ? "Да" : "Нет")}";
    }

    #endregion

    #region Конкретные классы пользователей

    // Класс сотрудника (обычный пользователь)
    public class Employee : User
    {
        // Конструктор: устанавливает роль "Employee"
        public Employee()
        {
            Role = UserRole.Employee;
        }

        public override bool CanManageOrders() => false;

        // Права сотрудника
        public override bool CanCreateOrder() => IsActive;
        public override bool CanViewOrders() => IsActive;
        public override bool CanManageSystem() => false;

        // Переопределение метода аудита
        public override string GetAuditInfo() =>
            base.GetAuditInfo() + $", Может создавать заказы: {(CanCreateOrder() ? "Да" : "Нет")}";
    }

    // Класс менеджера
    public class Manager : User
    {
        // Конструктор: устанавливает роль "Manager"
        public Manager()
        {
            Role = UserRole.Manager;
        }

        public override bool CanManageOrders() => IsActive;

        // Права менеджера
        public override bool CanCreateOrder() => IsActive;
        public override bool CanViewOrders() => IsActive;
        public override bool CanManageSystem() => false;

        // Переопределение метода аудита
        public override string GetAuditInfo() =>
            base.GetAuditInfo() + ", Может управлять заказами: Да";
    }

    // Класс администратора
    public class Administrator : User
    {
        // Конструктор: устанавливает роль "Admin"
        public Administrator()
        {
            Role = UserRole.Admin;
        }

        public override bool CanManageOrders() => false;

        // Права администратора
        public override bool CanCreateOrder() => IsActive;
        public override bool CanViewOrders() => IsActive;
        public override bool CanManageSystem() => IsActive;

        // Переопределение метода аудита
        public override string GetAuditInfo() =>
            base.GetAuditInfo() + ", Администратор системы: Да";
    }

    #endregion

    #region Абстрактный класс ресурса

    // Базовый абстрактный класс для всех типов ресурсов
    public abstract class Resource : IOrderable
    {
        // Основные свойства ресурса
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public int? SupplierId { get; set; }

        // КОМПОЗИЦИЯ: Resource владеет списком бронирований
        public List<ResourceReservation> Reservations { get; private set; } = new List<ResourceReservation>();

        // Событие изменения запасов
        public event EventHandler<StockChangedEventArgs> StockChanged;

        // Событие критического уровня запасов
        public event EventHandler<CriticalStockEventArgs> CriticalStockLevel;

        // Конструктор: устанавливает доступное количество равным общему
        public Resource()
        {
            AvailableQuantity = TotalQuantity;
        }

        // Реализация интерфейса IOrderable
        public virtual bool CanBeOrdered(int quantity) => AvailableQuantity >= quantity;
        #region Перегрузка
        //// БАЗОВАЯ версия: проверка только по количеству
        //public virtual bool CanBeOrdered(int quantity)
        //{
        //    // Базовая проверка: достаточно ли доступных ресурсов
        //    if (AvailableQuantity < quantity)
        //    {
        //        return false;
        //    }

        //    // Общие ограничения
        //    if (quantity <= 0)
        //    {
        //        return false;
        //    }

        //    // Проверка максимального заказа для категории
        //    if (Category == "Оргтехника" && quantity > 5)
        //    {
        //        return false; // Максимум 5 единиц оргтехники за раз
        //    }

        //    if (Category == "Канцелярия" && quantity > 1000)
        //    {
        //        return false; // Максимум 1000 единиц канцелярии
        //    }

        //    return true;
        //}

        //// ПЕРЕГРУЖЕННАЯ версия 1: с датой доставки
        //public virtual bool CanBeOrdered(int quantity, DateTime deliveryDate)
        //{
        //    // Сначала выполняем базовую проверку
        //    if (!CanBeOrdered(quantity))
        //    {
        //        return false;
        //    }

        //    // Дополнительные проверки с учетом даты доставки

        //    // 1. Проверка: заказ на прошлую дату невозможен
        //    if (deliveryDate.Date < DateTime.Today)
        //    {
        //        return false;
        //    }

        //    // 2. Проверка: заказ на выходной день (если ресурс требует рабочего дня)
        //    if (Category == "Оргтехника" &&
        //        (deliveryDate.DayOfWeek == DayOfWeek.Saturday ||
        //         deliveryDate.DayOfWeek == DayOfWeek.Sunday))
        //    {
        //        return false; // Оргтехнику не доставляют в выходные
        //    }

        //    // 3. Проверка: минимальное время на подготовку
        //    int minPreparationDays = GetMinPreparationDays();
        //    if ((deliveryDate.Date - DateTime.Today).TotalDays < minPreparationDays)
        //    {
        //        return false;
        //    }

        //    return true;
        //}

        //// ПЕРЕГРУЖЕННАЯ версия 2: с датой доставки и приоритетом
        //public virtual bool CanBeOrdered(int quantity, DateTime deliveryDate, bool isHighPriority)
        //{
        //    // Проверяем базовые условия
        //    if (!CanBeOrdered(quantity, deliveryDate))
        //    {
        //        return false;
        //    }

        //    // Если это срочный заказ (высокий приоритет)
        //    if (isHighPriority)
        //    {
        //        // Для срочных заказов уменьшаем минимальное время подготовки
        //        int minPrepDays = GetMinPreparationDays();
        //        int urgentPrepDays = Math.Max(1, minPrepDays / 2); // В 2 раза быстрее

        //        if ((deliveryDate.Date - DateTime.Today).TotalDays < urgentPrepDays)
        //        {
        //            // Но проверяем, есть ли ресурсы для срочного заказа
        //            return CheckUrgentAvailability(quantity);
        //        }
        //    }

        //    return true;
        //}
        #endregion
        public virtual decimal CalculateTotal(int quantity) => Price * quantity;

        // Метод бронирования ресурса
        public virtual ResourceReservation Reserve(int quantity, int orderId)
        {
            // Проверка доступности ресурсов
            if (!CanBeOrdered(quantity))
                throw new InvalidOperationException($"Недостаточно ресурсов. Доступно: {AvailableQuantity}");

            // Создание объекта бронирования
            var reservation = new ResourceReservation
            {
                Id = GenerateReservationId(),
                ResourceId = Id,
                OrderId = orderId,
                Quantity = quantity,
                Status = ReservationStatus.Reserved,
                CreatedDate = DateTime.Now
            };

            // Добавление бронирования в список
            Reservations.Add(reservation);
            AvailableQuantity -= quantity;

            // Проверка критического уровня запасов
            CheckCriticalStockLevel();

            // Вызов события изменения запасов
            OnStockChanged($"Забронировано {quantity} шт.", quantity);
            return reservation;
        }

        // Метод проверки критического уровня запасов
        protected virtual void CheckCriticalStockLevel()
        {
            // Если количество упало ниже 10% от общего
            if (AvailableQuantity <= TotalQuantity * 0.1m)
            {
                OnCriticalStockLevel();
            }
        }

        // Вызов события критического уровня запасов
        protected virtual void OnCriticalStockLevel()
        {
            CriticalStockLevel?.Invoke(this, new CriticalStockEventArgs
            {
                ResourceId = Id,
                ResourceName = Name,
                CurrentQuantity = AvailableQuantity,
                MinQuantity = (int)(TotalQuantity * 0.1m),
                Category = Category,
                Timestamp = DateTime.Now,
                Message = $"Критический уровень запасов: {AvailableQuantity} шт. (минимум: {(int)(TotalQuantity * 0.1m)} шт.)"
            });
        }

        // Генерация ID для нового бронирования
        private int GenerateReservationId()
        {
            return Reservations.Count > 0 ? Reservations.Max(r => r.Id) + 1 : 1;
        }

        // Фиксация бронирования (окончательное списание)
        public virtual void CommitReservation(int reservationId)
        {
            var reservation = Reservations.Find(r => r.Id == reservationId);
            if (reservation == null)
                throw new ArgumentException("Бронь не найдена");

            if (reservation.Status == ReservationStatus.Reserved)
            {
                reservation.Status = ReservationStatus.Committed;
                reservation.CompletedDate = DateTime.Now;
                TotalQuantity -= reservation.Quantity;

                OnStockChanged($"Зафиксировано {reservation.Quantity} шт.", reservation.Quantity);
            }
        }

        // Освобождение бронирования
        public virtual void ReleaseReservation(int reservationId)
        {
            var reservation = Reservations.Find(r => r.Id == reservationId);
            if (reservation == null)
                throw new ArgumentException("Бронь не найдена");

            if (reservation.Status == ReservationStatus.Reserved)
            {
                reservation.Status = ReservationStatus.Released;
                reservation.CompletedDate = DateTime.Now;
                AvailableQuantity += reservation.Quantity;

                OnStockChanged($"Освобождено {reservation.Quantity} шт.", reservation.Quantity);
            }
        }

        // Вызов события изменения запасов
        protected virtual void OnStockChanged(string message, int quantityChanged)
        {
            StockChanged?.Invoke(this, new StockChangedEventArgs
            {
                ResourceId = Id,
                ResourceName = Name,
                QuantityChanged = quantityChanged,
                NewAvailableQuantity = AvailableQuantity,
                Message = message,
                Timestamp = DateTime.Now
            });
        }
    }

    #endregion

    #region Конкретные классы ресурсов

    // Класс канцелярских принадлежностей
    public class OfficeSupply : Resource
    {
        // Специфические свойства канцелярии
        public bool IsConsumable { get; set; } = true;
        public string Unit { get; set; } = "шт.";

        // Конструктор: устанавливает категорию
        public OfficeSupply()
        {
            Category = "Канцелярия";
        }

        // Переопределение проверки возможности заказа
        public override bool CanBeOrdered(int quantity)
        {
            return AvailableQuantity >= quantity && quantity <= 1000;
        }
    }

    // Класс оргтехники
    public class Electronics : Resource
    {
        // Специфические свойства оргтехники
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public int WarrantyMonths { get; set; } = 12;

        // Конструктор: устанавливает категорию
        public Electronics()
        {
            Category = "Оргтехника";
        }

        // Переопределение проверки возможности заказа
        public override bool CanBeOrdered(int quantity)
        {
            return AvailableQuantity >= quantity && quantity <= 10;
        }
    }

    #endregion

    #region Вспомогательные классы

    // Класс бронирования ресурса
    public class ResourceReservation
    {
        public int Id { get; set; }
        public int ResourceId { get; set; }
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
    }

    // Класс заказа
    public class Order
    {
        // Основные свойства заказа
        public int Id { get; set; }
        public int ResourceId { get; set; }
        public int? ReservationId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string RequesterName { get; set; }
        public string Department { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public string Notes { get; set; }

        // АССОЦИАЦИЯ с пользователем
        public int UserId { get; set; }

        // Событие изменения статуса заказа
        public event EventHandler<OrderStatusChangedEventArgs> StatusChanged;

        // Метод изменения статуса
        public void ChangeStatus(OrderStatus newStatus)
        {
            if (Status == newStatus) return;

            var oldStatus = Status;
            Status = newStatus;
            OnStatusChanged(oldStatus, newStatus);
        }

        // Вызов события изменения статуса
        protected virtual void OnStatusChanged(OrderStatus oldStatus, OrderStatus newStatus)
        {
            StatusChanged?.Invoke(this, new OrderStatusChangedEventArgs
            {
                OrderId = Id,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedBy = Environment.UserName,
                Timestamp = DateTime.Now
            });
        }
    }

    // Класс отдела
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? HeadId { get; set; }

        // АГРЕГАЦИЯ: отдел содержит пользователей
        public List<User> Users { get; set; } = new List<User>();

        // Метод добавления пользователя в отдел
        public void AddUser(User user)
        {
            if (!Users.Contains(user))
            {
                Users.Add(user);
                user.DepartmentId = Id;
            }
        }

        // Метод удаления пользователя из отдела
        public void RemoveUser(User user)
        {
            if (Users.Contains(user))
            {
                Users.Remove(user);
                user.DepartmentId = null;
            }
        }
    }

    // Класс поставщика
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }

    #endregion
}