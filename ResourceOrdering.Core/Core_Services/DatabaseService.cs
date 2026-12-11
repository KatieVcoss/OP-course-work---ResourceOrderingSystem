using ResourceOrdering.Core.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace ResourceOrdering.Core.Services
{
    // Сервис для работы с базой данных SQL Server
    public class DatabaseService : IDisposable
    {
        #region Поля и конструктор

        private readonly string _connectionString;
        private SqlConnection _connection;

        // Конструктор: инициализация строки подключения
        public DatabaseService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["DBResource"]?.ConnectionString
                ?? throw new InvalidOperationException("Строка подключения не найдена");
        }

        #endregion

        #region Методы управления подключением

        // Обеспечение открытого подключения к базе данных
        private async Task EnsureConnectionOpen()
        {
            if (_connection == null)
            {
                _connection = new SqlConnection(_connectionString);
            }

            if (_connection.State != ConnectionState.Open)
            {
                await _connection.OpenAsync();
            }
        }

        #endregion

        #region Методы работы с ресурсами

        //Добавлено: GetResourceByIdAsync

        // Получение списка ресурсов из базы данных
        public async Task<List<Resource>> GetResourcesAsync(bool availableOnly = false)
        {
            await EnsureConnectionOpen();

            var query = @"
                SELECT 
                    r.ResourceId,
                    r.ResourceName,
                    r.Category,
                    r.Description,
                    r.Price,
                    r.QuantityInStock as TotalQuantity,
                    (r.QuantityInStock - ISNULL(SUM(CASE WHEN rr.Status = 'Reserved' THEN rr.Quantity ELSE 0 END), 0)) as AvailableQuantity,
                    r.Unit,
                    s.SupplierName,
                    r.MinQuantity
                FROM Resources r
                LEFT JOIN Suppliers s ON r.SupplierId = s.SupplierId
                LEFT JOIN ResourceReservations rr ON r.ResourceId = rr.ResourceId AND rr.Status = 'Reserved'
                WHERE r.IsAvailable = 1" + (availableOnly ? " AND r.QuantityInStock > 0" : "") + @"
                GROUP BY r.ResourceId, r.ResourceName, r.Category, r.Description, r.Price, 
                         r.QuantityInStock, r.Unit, s.SupplierName, r.MinQuantity
                ORDER BY r.ResourceName";

            var resources = new List<Resource>();

            using (var command = new SqlCommand(query, _connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var resource = CreateResourceFromReader(reader);
                    resources.Add(resource);
                }
            }

            return resources;
        }

        // Получение DataTable с ресурсами
        public async Task<DataTable> GetResourcesDataTableAsync(bool availableOnly = false)
        {
            await EnsureConnectionOpen();

            var query = @"
                SELECT 
                    r.ResourceId,
                    r.ResourceName,
                    r.Category,
                    r.Description,
                    r.Price,
                    r.QuantityInStock as TotalQuantity,
                    (r.QuantityInStock - ISNULL(SUM(CASE WHEN rr.Status = 'Reserved' THEN rr.Quantity ELSE 0 END), 0)) as AvailableQuantity,
                    r.Unit,
                    s.SupplierName,
                    r.MinQuantity
                FROM Resources r
                LEFT JOIN Suppliers s ON r.SupplierId = s.SupplierId
                LEFT JOIN ResourceReservations rr ON r.ResourceId = rr.ResourceId AND rr.Status = 'Reserved'
                WHERE r.IsAvailable = 1" + (availableOnly ? " AND r.QuantityInStock > 0" : "") + @"
                GROUP BY r.ResourceId, r.ResourceName, r.Category, r.Description, r.Price, 
                         r.QuantityInStock, r.Unit, s.SupplierName, r.MinQuantity
                ORDER BY r.ResourceName";

            var dataTable = new DataTable();

            using (var command = new SqlCommand(query, _connection))
            {
                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        // !!! Новый метод получает ресурс по ID из базы данных.
        public async Task<Resource> GetResourceByIdAsync(int resourceId)
        {
            await EnsureConnectionOpen();

            var query = @"
        SELECT ResourceId, ResourceName, Category, Price, 
               QuantityInStock as TotalQuantity,
               (QuantityInStock - ISNULL(SUM(CASE WHEN rr.Status = 'Reserved' 
                   THEN rr.Quantity ELSE 0 END), 0)) as AvailableQuantity,
               SupplierId, MinQuantity, Description, Unit
        FROM Resources r
        LEFT JOIN ResourceReservations rr ON r.ResourceId = rr.ResourceId 
            AND rr.Status = 'Reserved'
        WHERE r.ResourceId = @ResourceId
        GROUP BY r.ResourceId, r.ResourceName, r.Category, r.Price, 
                 r.QuantityInStock, r.SupplierId, r.MinQuantity, r.Description, r.Unit";

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@ResourceId", resourceId);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return CreateResourceFromReader(reader);
                    }
                }
            }
            return null;
        }

        // Создание объекта Resource из SqlDataReader
        private Resource CreateResourceFromReader(SqlDataReader reader)
        {
            var category = reader["Category"].ToString();
            Resource resource;

            // Создание конкретного типа ресурса в зависимости от категории
            if (category == "Канцелярия")
            {
                resource = new OfficeSupply();
            }
            else if (category == "Оргтехника")
            {
                resource = new Electronics();
            }
            else
            {
                resource = new OfficeSupply(); // Значение по умолчанию
            }

            // Заполнение свойств ресурса из данных базы
            resource.Id = (int)reader["ResourceId"];
            resource.Name = reader["ResourceName"].ToString();
            resource.Category = category;
            resource.Price = Convert.ToDecimal(reader["Price"]);
            resource.TotalQuantity = Convert.ToInt32(reader["TotalQuantity"]);
            resource.AvailableQuantity = Convert.ToInt32(reader["AvailableQuantity"]);

            return resource;
        }

        // Добавление нового ресурса в базу данных
        public async Task<int> AddResourceAsync(Resource resource, int? supplierId)
        {
            await EnsureConnectionOpen();

            var query = @"
                INSERT INTO Resources (ResourceName, Category, Price, QuantityInStock, SupplierId, IsAvailable, Unit, MinQuantity, Description)
                VALUES (@Name, @Category, @Price, @TotalQuantity, @SupplierId, 1, @Unit, @MinQuantity, @Description);
                SELECT SCOPE_IDENTITY();";

            using (var command = new SqlCommand(query, _connection))
            {
                // Параметры запроса
                command.Parameters.AddWithValue("@Name", resource.Name);
                command.Parameters.AddWithValue("@Category", resource.Category);
                command.Parameters.AddWithValue("@Price", resource.Price);
                command.Parameters.AddWithValue("@TotalQuantity", resource.TotalQuantity);
                command.Parameters.AddWithValue("@Unit", (resource as OfficeSupply)?.Unit ?? "шт.");
                command.Parameters.AddWithValue("@MinQuantity", 1);
                command.Parameters.AddWithValue("@Description", "");

                // Обработка nullable параметра supplierId
                if (supplierId.HasValue)
                    command.Parameters.AddWithValue("@SupplierId", supplierId.Value);
                else
                    command.Parameters.AddWithValue("@SupplierId", DBNull.Value);

                // Возврат ID созданной записи
                return Convert.ToInt32(await command.ExecuteScalarAsync());
            }
        }

        // Обновление существующего ресурса
        public async Task UpdateResourceAsync(Resource resource, int? supplierId)
        {
            await EnsureConnectionOpen();

            var query = @"
                UPDATE Resources SET 
                    ResourceName = @Name,
                    Category = @Category,
                    Price = @Price,
                    QuantityInStock = @TotalQuantity,
                    SupplierId = @SupplierId
                WHERE ResourceId = @Id";

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@Id", resource.Id);
                command.Parameters.AddWithValue("@Name", resource.Name);
                command.Parameters.AddWithValue("@Category", resource.Category);
                command.Parameters.AddWithValue("@Price", resource.Price);
                command.Parameters.AddWithValue("@TotalQuantity", resource.TotalQuantity);

                if (supplierId.HasValue)
                    command.Parameters.AddWithValue("@SupplierId", supplierId.Value);
                else
                    command.Parameters.AddWithValue("@SupplierId", DBNull.Value);

                await command.ExecuteNonQueryAsync();
            }
        }

        // Удаление ресурса из базы данных
        public async Task DeleteResourceAsync(int resourceId)
        {
            await EnsureConnectionOpen();

            var query = "DELETE FROM Resources WHERE ResourceId = @Id";
            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@Id", resourceId);
                await command.ExecuteNonQueryAsync();
            }
        }

        #endregion

        #region Методы работы с заказами

        // Получение заказов конкретного пользователя
        public async Task<DataTable> GetUserOrdersDataTableAsync(int userId)
        {
            await EnsureConnectionOpen();

            var query = @"
                SELECT 
                    o.OrderId,
                    r.ResourceName,
                    o.QuantityOrdered,
                    o.OrderDate,
                    o.Status,
                    o.Department,
                    o.Notes,
                    CASE 
                        WHEN rr.Id IS NOT NULL THEN 'Да'
                        ELSE 'Нет'
                    END as HasReservation,
                    rr.Status as ReservationStatus
                FROM Orders o
                INNER JOIN Resources r ON o.ResourceId = r.ResourceId
                LEFT JOIN ResourceReservations rr ON o.ReservationId = rr.Id
                WHERE o.UserId = @UserId
                ORDER BY o.OrderDate DESC";

            var dataTable = new DataTable();

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        // Получение всех заказов системы
        public async Task<DataTable> GetAllOrdersDataTableAsync()
        {
            await EnsureConnectionOpen();

            var query = @"
                SELECT 
                    o.OrderId,
                    r.ResourceName,
                    r.Category,
                    o.QuantityOrdered,
                    r.Price,
                    o.OrderDate,
                    o.RequesterName,
                    o.Department,
                    o.Status,
                    u.FullName as UserFullName,
                    o.Notes,
                    rr.Status as ReservationStatus,
                    rr.Id as ReservationId
                FROM Orders o
                INNER JOIN Resources r ON o.ResourceId = r.ResourceId
                INNER JOIN Users u ON o.UserId = u.UserId
                LEFT JOIN ResourceReservations rr ON o.ReservationId = rr.Id
                ORDER BY o.OrderDate DESC";

            var dataTable = new DataTable();

            using (var command = new SqlCommand(query, _connection))
            {
                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        // Создание нового заказа
        public async Task<int> CreateOrderAsync(int resourceId, int quantity, string requesterName, string department, string notes, int userId)
        {
            await EnsureConnectionOpen();

            var query = @"
                INSERT INTO Orders (ResourceId, QuantityOrdered, RequesterName, Department, Status, Notes, UserId)
                VALUES (@ResourceId, @Quantity, @Requester, @Department, 'Pending', @Notes, @UserId);
                SELECT SCOPE_IDENTITY();";

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@ResourceId", resourceId);
                command.Parameters.AddWithValue("@Quantity", quantity);
                command.Parameters.AddWithValue("@Requester", requesterName);
                command.Parameters.AddWithValue("@Department", department);
                command.Parameters.AddWithValue("@Notes", notes ?? "");
                command.Parameters.AddWithValue("@UserId", userId);

                return Convert.ToInt32(await command.ExecuteScalarAsync());
            }
        }

        // Обновление статуса заказа
        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            await EnsureConnectionOpen();

            var query = "UPDATE Orders SET Status = @Status WHERE OrderId = @OrderId";

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);
                command.Parameters.AddWithValue("@Status", status);
                await command.ExecuteNonQueryAsync();
            }
        }

        #endregion

        #region Методы работы с бронированиями

        // Создание бронирования ресурса
        public async Task<int> CreateReservationAsync(int resourceId, int orderId, int quantity)
        {
            await EnsureConnectionOpen();

            var query = @"
                INSERT INTO ResourceReservations (ResourceId, OrderId, Quantity, Status, CreatedDate)
                VALUES (@ResourceId, @OrderId, @Quantity, 'Reserved', GETDATE());
                SELECT SCOPE_IDENTITY();";

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@ResourceId", resourceId);
                command.Parameters.AddWithValue("@OrderId", orderId);
                command.Parameters.AddWithValue("@Quantity", quantity);

                return Convert.ToInt32(await command.ExecuteScalarAsync());
            }
        }

        // Обновление статуса бронирования
        public async Task UpdateReservationStatusAsync(int reservationId, string status)
        {
            await EnsureConnectionOpen();

            var query = @"
                UPDATE ResourceReservations 
                SET Status = @Status, CompletedDate = GETDATE() 
                WHERE Id = @ReservationId";

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@ReservationId", reservationId);
                command.Parameters.AddWithValue("@Status", status);
                await command.ExecuteNonQueryAsync();
            }
        }

        // Получение бронирований пользователя
        public async Task<DataTable> GetUserReservationsDataTableAsync(int userId)
        {
            await EnsureConnectionOpen();

            var query = @"
                SELECT 
                    rr.Id as ReservationId,
                    r.ResourceName,
                    rr.Quantity,
                    rr.Status,
                    rr.CreatedDate,
                    o.OrderId,
                    o.Status as OrderStatus
                FROM ResourceReservations rr
                INNER JOIN Resources r ON rr.ResourceId = r.ResourceId
                INNER JOIN Orders o ON rr.OrderId = o.OrderId
                WHERE o.UserId = @UserId
                ORDER BY rr.CreatedDate DESC";

            var dataTable = new DataTable();

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        #endregion

        #region Методы работы с пользователями

        // Получение списка пользователей
        public async Task<DataTable> GetUsersDataTableAsync()
        {
            await EnsureConnectionOpen();

            var query = @"
                SELECT UserId, Login, PasswordHash, Role, DepartmentId, FullName, IsActive, CreatedDate, Email, Phone 
                FROM Users ORDER BY FullName";

            var dataTable = new DataTable();

            using (var command = new SqlCommand(query, _connection))
            {
                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        // Удаление пользователя
        public async Task<bool> DeleteUserAsync(int userId)
        {
            await EnsureConnectionOpen();

            var query = "DELETE FROM Users WHERE UserId = @UserId";
            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                int rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        #endregion

        #region Методы работы со складом

        // Обновление количества ресурсов на складе
        public async Task UpdateStockQuantityAsync(int resourceId, int quantityChange)
        {
            await EnsureConnectionOpen();

            var query = @"
                UPDATE Resources 
                SET QuantityInStock = QuantityInStock + @QuantityChange 
                WHERE ResourceId = @ResourceId";

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@ResourceId", resourceId);
                command.Parameters.AddWithValue("@QuantityChange", quantityChange);
                await command.ExecuteNonQueryAsync();
            }
        }

        #endregion

        #region Методы работы с поставщиками

        // Получение списка поставщиков
        public async Task<DataTable> GetSuppliersDataTableAsync()
        {
            await EnsureConnectionOpen();

            var query = @"
                SELECT SupplierId, SupplierName, ContactPerson, Phone, Email, Address 
                FROM Suppliers ORDER BY SupplierName";

            var dataTable = new DataTable();

            using (var command = new SqlCommand(query, _connection))
            {
                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        // Удаление поставщика
        public async Task<bool> DeleteSupplierAsync(int supplierId)
        {
            await EnsureConnectionOpen();

            var query = "DELETE FROM Suppliers WHERE SupplierId = @SupplierId";
            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@SupplierId", supplierId);
                int rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        #endregion

        #region Методы работы с отделами

        // Получение списка отделов
        public async Task<DataTable> GetDepartmentsDataTableAsync()
        {
            await EnsureConnectionOpen();

            var query = @"
                SELECT DepartmentId, DepartmentName, Description 
                FROM Departments ORDER BY DepartmentName";

            var dataTable = new DataTable();

            using (var command = new SqlCommand(query, _connection))
            {
                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        // Удаление отдела
        public async Task<bool> DeleteDepartmentAsync(int departmentId)
        {
            await EnsureConnectionOpen();

            var query = "DELETE FROM Departments WHERE DepartmentId = @DepartmentId";
            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@DepartmentId", departmentId);
                int rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        #endregion

        #region Методы поиска и фильтрации

        // Поиск ресурсов по тексту и категории
        public async Task<DataTable> SearchResourcesAsync(string searchText, string category = null)
        {
            await EnsureConnectionOpen();

            var query = @"
                SELECT 
                    r.ResourceId,
                    r.ResourceName,
                    r.Category,
                    r.Description,
                    r.Price,
                    r.QuantityInStock as TotalQuantity,
                    (r.QuantityInStock - ISNULL(SUM(CASE WHEN rr.Status = 'Reserved' THEN rr.Quantity ELSE 0 END), 0)) as AvailableQuantity,
                    s.SupplierName
                FROM Resources r
                LEFT JOIN Suppliers s ON r.SupplierId = s.SupplierId
                LEFT JOIN ResourceReservations rr ON r.ResourceId = rr.ResourceId AND rr.Status = 'Reserved'
                WHERE r.IsAvailable = 1 
                    AND (r.ResourceName LIKE @SearchText OR r.Description LIKE @SearchText)";

            // Добавление фильтра по категории при необходимости
            if (!string.IsNullOrEmpty(category))
            {
                query += " AND r.Category = @Category";
            }

            query += @" GROUP BY r.ResourceId, r.ResourceName, r.Category, r.Description, r.Price, 
                         r.QuantityInStock, s.SupplierName
                    ORDER BY r.ResourceName";

            var dataTable = new DataTable();

            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");
                if (!string.IsNullOrEmpty(category))
                {
                    command.Parameters.AddWithValue("@Category", category);
                }

                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        #endregion

        #region Универсальные методы

        // Выполнение произвольного SQL-запроса
        public async Task<DataTable> ExecuteQueryAsync(string query, params SqlParameter[] parameters)
        {
            await EnsureConnectionOpen();

            var dataTable = new DataTable();
            using (var command = new SqlCommand(query, _connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }
            return dataTable;
        }

        // Получение ID заказа по ID бронирования
        public async Task<int> GetReservationOrderIdAsync(int reservationId)
        {
            await EnsureConnectionOpen();

            var query = "SELECT OrderId FROM ResourceReservations WHERE Id = @ReservationId";
            using (var command = new SqlCommand(query, _connection))
            {
                command.Parameters.AddWithValue("@ReservationId", reservationId);
                var result = await command.ExecuteScalarAsync();
                return result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }

        #endregion

        #region Освобождение ресурсов

        // Освобождение подключения к базе данных
        public void Dispose()
        {
            _connection?.Dispose();
        }

        #endregion
    }
}