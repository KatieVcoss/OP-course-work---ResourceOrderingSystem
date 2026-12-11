using ResourceOrdering.Core.Enums;
using ResourceOrdering.Core.Interfaces;
using ResourceOrdering.Core.Models;
using ResourceOrdering.Core.Services;
using System;
using System.Data;
using System.Threading.Tasks;

namespace ResourceOrdering.Core.Presenter
{
    public class MainPresenter
    {
        // 1. Ссылка на View (интерфейс, не конкретная форма!)
        private readonly IMainView _view;

        // 2. Сервисы для работы с данными
        private readonly DatabaseService _dbService;
        private readonly OrderService _orderService;

        // 3. Текущий пользователь (из аутентификации)
        private readonly User _currentUser;

        // 4. Конструктор — внедрение зависимостей (Dependency Injection)
        public MainPresenter(IMainView view, DatabaseService dbService,
                            OrderService orderService, User currentUser)
        {
            _view = view;
            _dbService = dbService;
            _orderService = orderService;
            _currentUser = currentUser;

            // 5. Подписка на события View
            _view.LoadDataRequested += OnLoadData;
            _view.CreateOrderRequested += OnCreateOrder;
            _view.OrderSelected += OnOrderSelected;
            _view.LogoutRequested += OnLogout;

            // 6. Отображение информации о пользователе
            _view.SetUserInfo($"Пользователь: {_currentUser.FullName} ({GetRoleName()})");

            // 7. Настройка UI в зависимости от роли
            ConfigureUIBasedOnRole();

            // 8. Загрузка начальных данных
            OnLoadData(null, null);
        }

        // ========== ОБРАБОТЧИКИ СОБЫТИЙ ==========

        private async void OnLoadData(object sender, EventArgs e)
        {
            try
            {
                // Загрузка ресурсов
                var resources = await _dbService.GetResourcesDataTableAsync();
                _view.ResourcesTable = resources;

                // Загрузка заказов (для сотрудника — только свои, для менеджера/админа — все)
                DataTable orders;
                if (_currentUser.Role == UserRole.Employee)
                {
                    orders = await _dbService.GetUserOrdersDataTableAsync(_currentUser.Id);
                }
                else
                {
                    orders = await _dbService.GetAllOrdersDataTableAsync();
                }
                _view.OrdersTable = orders;

                // Подсчет статистики
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private async void OnCreateOrder(object sender, CreateOrderEventArgs e)
        {
            try
            {
                // ВАЛИДАЦИЯ (бизнес-логика в презентере!)
                if (!_currentUser.CanCreateOrder())
                {
                    _view.ShowMessage("У вас нет прав на создание заказа");
                    return;
                }

                if (e.Quantity <= 0)
                {
                    _view.ShowMessage("Количество должно быть больше 0");
                    return;
                }

                // Проверка доступности ресурса (можно вынести в сервис)
                var resource = await _dbService.GetResourceByIdAsync(e.ResourceId);
                if (resource == null)
                {
                    _view.ShowMessage("Ресурс не найден");
                    return;
                }

                if (!resource.CanBeOrdered(e.Quantity))
                {
                    _view.ShowMessage($"Недостаточно ресурса. Доступно: {resource.AvailableQuantity}");
                    return;
                }

                // СОЗДАНИЕ ЗАКАЗА (вызов сервиса)
                int orderId = await _orderService.CreateOrderAsync(
                    e.ResourceId,
                    e.Quantity,
                    _currentUser.FullName,
                    _currentUser.DepartmentName ?? "Не указан",
                    e.Notes,
                    _currentUser.Id
                );

                _view.ShowMessage($"Заказ №{orderId} успешно создан!");

                // ОБНОВЛЕНИЕ ДАННЫХ
                OnLoadData(null, null);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка создания заказа: {ex.Message}");
            }
        }

        private void OnOrderSelected(object sender, int orderId)
        {
            // Можно открыть детали заказа или передать в другую форму
            _view.ShowOrderDetails(orderId);
        }

        private void OnLogout(object sender, EventArgs e)
        {
            // Закрытие формы, возврат к окну входа
            _view.CloseForm();
        }

        // ========== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==========

        private void ConfigureUIBasedOnRole()
        {
            // Настройка видимости элементов в зависимости от роли
            if (_currentUser.Role == UserRole.Employee)
            {
                _view.SetCreateOrderVisible(true);
                _view.SetAdminPanelVisible(false);
                _view.SetOrdersManagementVisible(false);
            }
            else if (_currentUser.Role == UserRole.Manager)
            {
                _view.SetCreateOrderVisible(true);
                _view.SetAdminPanelVisible(false);
                _view.SetOrdersManagementVisible(true);
            }
            else if (_currentUser.Role == UserRole.Admin)
            {
                _view.SetCreateOrderVisible(true);
                _view.SetAdminPanelVisible(true);
                _view.SetOrdersManagementVisible(true);
            }
        }

        private void UpdateStatistics()
        {
            // Можно реализовать подсчет статистики через сервис
            // и передать в View для отображения
        }

        private string GetRoleName()
        {
            switch (_currentUser.Role)
            {
                case UserRole.Employee: return "Сотрудник";
                case UserRole.Manager: return "Менеджер";
                case UserRole.Admin: return "Администратор";
                default: return "Неизвестно";
            }
        }
    }
}