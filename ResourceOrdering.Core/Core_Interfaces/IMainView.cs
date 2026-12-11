using System;
using System.Data;

namespace ResourceOrdering.Core.Interfaces
{
    public interface IMainView
    {
        // Свойства для отображения данных
        DataTable ResourcesTable { set; }
        DataTable OrdersTable { set; }

        // События (View уведомляет Presenter)
        event EventHandler LoadDataRequested;
        event EventHandler<CreateOrderEventArgs> CreateOrderRequested;
        event EventHandler<int> OrderSelected;
        event EventHandler LogoutRequested;

        // Методы для управления UI
        void ShowMessage(string message);
        void SetUserInfo(string userInfo);
        void ShowOrderDetails(int orderId);
        void CloseForm();

        // Настройка видимости элементов
        void SetCreateOrderVisible(bool visible);
        void SetAdminPanelVisible(bool visible);
        void SetOrdersManagementVisible(bool visible);
    }

    public class CreateOrderEventArgs : EventArgs
    {
        public int ResourceId { get; set; }
        public string ResourceName { get; set; }
        public int Quantity { get; set; }
        public string Notes { get; set; }
    }
}