-- ============================================
-- ПРЕДСТАВЛЕНИЯ ДЛЯ СИСТЕМЫ ЗАКАЗА РЕСУРСОВ
-- ============================================

-- Представление для детального просмотра заказов
IF OBJECT_ID('vw_OrdersWithDetails', 'V') IS NOT NULL
    DROP VIEW vw_OrdersWithDetails;
GO

CREATE VIEW vw_OrdersWithDetails AS
SELECT 
    o.OrderId,
    r.ResourceName,
    r.Category,
    r.Description,
    o.QuantityOrdered,
    r.Price,
    CAST(o.QuantityOrdered * r.Price AS DECIMAL(10,2)) as TotalCost,
    o.OrderDate,
    o.RequesterName,
    o.Department,
    o.Status,
    u.FullName as UserFullName,
    u.Login as UserLogin,
    u.Email as UserEmail,
    u.Phone as UserPhone,
    o.Notes,
    rr.Status as ReservationStatus,
    rr.Id as ReservationId,
    rr.CreatedDate as ReservationDate,
    s.SupplierName,
    s.ContactPerson as SupplierContact,
    d.DepartmentName as UserDepartment
FROM Orders o
INNER JOIN Resources r ON o.ResourceId = r.ResourceId
INNER JOIN Users u ON o.UserId = u.UserId
LEFT JOIN ResourceReservations rr ON o.ReservationId = rr.Id
LEFT JOIN Suppliers s ON r.SupplierId = s.SupplierId
LEFT JOIN Departments d ON u.DepartmentId = d.DepartmentId;
GO

PRINT 'Представление vw_OrdersWithDetails создано';
GO

-- Представление для статистики ресурсов
IF OBJECT_ID('vw_ResourceStatistics', 'V') IS NOT NULL
    DROP VIEW vw_ResourceStatistics;
GO

CREATE VIEW vw_ResourceStatistics AS
SELECT 
    r.ResourceId,
    r.ResourceName,
    r.Category,
    r.Unit,
    r.Price,
    r.QuantityInStock as CurrentStock,
    r.MinQuantity as MinRequired,
    CASE 
        WHEN r.QuantityInStock < r.MinQuantity THEN 'Низкий запас'
        WHEN r.QuantityInStock < r.MinQuantity * 2 THEN 'Средний запас'
        ELSE 'Достаточный запас'
    END as StockStatus,
    s.SupplierName,
    s.Rating as SupplierRating,
    COALESCE(SUM(o.QuantityOrdered), 0) as TotalOrdered,
    COALESCE(COUNT(o.OrderId), 0) as TotalOrders,
    r.CreatedDate,
    r.IsAvailable
FROM Resources r
LEFT JOIN Suppliers s ON r.SupplierId = s.SupplierId
LEFT JOIN Orders o ON r.ResourceId = o.ResourceId AND o.Status IN ('Approved', 'Completed')
GROUP BY 
    r.ResourceId, r.ResourceName, r.Category, r.Unit, r.Price, 
    r.QuantityInStock, r.MinQuantity, s.SupplierName, s.Rating,
    r.CreatedDate, r.IsAvailable;
GO

PRINT 'Представление vw_ResourceStatistics создано';
GO

-- Представление для пользователей с деталями
IF OBJECT_ID('vw_UsersWithDetails', 'V') IS NOT NULL
    DROP VIEW vw_UsersWithDetails;
GO

CREATE VIEW vw_UsersWithDetails AS
SELECT 
    u.UserId,
    u.Login,
    u.FullName,
    u.Role,
    u.Email,
    u.Phone,
    u.IsActive,
    u.CreatedDate,
    u.LastLoginDate,
    d.DepartmentName,
    d.Description as DepartmentDescription,
    COALESCE(o.TotalOrders, 0) as TotalOrders,
    COALESCE(o.PendingOrders, 0) as PendingOrders,
    COALESCE(o.CompletedOrders, 0) as CompletedOrders
FROM Users u
LEFT JOIN Departments d ON u.DepartmentId = d.DepartmentId
LEFT JOIN (
    SELECT 
        UserId,
        COUNT(*) as TotalOrders,
        SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) as PendingOrders,
        SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) as CompletedOrders
    FROM Orders
    GROUP BY UserId
) o ON u.UserId = o.UserId;
GO

PRINT 'Представление vw_UsersWithDetails создано';
GO

-- Представление для ежемесячной статистики
IF OBJECT_ID('vw_MonthlyStatistics', 'V') IS NOT NULL
    DROP VIEW vw_MonthlyStatistics;
GO

CREATE VIEW vw_MonthlyStatistics AS
SELECT 
    YEAR(o.OrderDate) as OrderYear,
    MONTH(o.OrderDate) as OrderMonth,
    DATENAME(MONTH, o.OrderDate) as MonthName,
    COUNT(*) as TotalOrders,
    SUM(o.QuantityOrdered) as TotalQuantity,
    SUM(o.QuantityOrdered * r.Price) as TotalAmount,
    AVG(o.QuantityOrdered * r.Price) as AverageOrderAmount,
    COUNT(DISTINCT o.UserId) as UniqueUsers,
    COUNT(DISTINCT o.Department) as UniqueDepartments
FROM Orders o
INNER JOIN Resources r ON o.ResourceId = r.ResourceId
WHERE o.Status IN ('Approved', 'Completed')
GROUP BY YEAR(o.OrderDate), MONTH(o.OrderDate), DATENAME(MONTH, o.OrderDate);
GO

PRINT 'Представление vw_MonthlyStatistics создано';
GO

-- Представление для поставщиков с деталями
IF OBJECT_ID('vw_SuppliersWithDetails', 'V') IS NOT NULL
    DROP VIEW vw_SuppliersWithDetails;
GO

CREATE VIEW vw_SuppliersWithDetails AS
SELECT 
    s.SupplierId,
    s.SupplierName,
    s.ContactPerson,
    s.Phone,
    s.Email,
    s.Address,
    s.Rating,
    COUNT(r.ResourceId) as TotalProducts,
    SUM(r.QuantityInStock) as TotalStock,
    AVG(r.Price) as AveragePrice,
    MIN(r.CreatedDate) as FirstSupplyDate,
    MAX(r.CreatedDate) as LastSupplyDate
FROM Suppliers s
LEFT JOIN Resources r ON s.SupplierId = r.SupplierId
GROUP BY 
    s.SupplierId, s.SupplierName, s.ContactPerson, s.Phone, 
    s.Email, s.Address, s.Rating;
GO

PRINT 'Представление vw_SuppliersWithDetails создано';
GO

-- Представление для активных бронирований
IF OBJECT_ID('vw_ActiveReservations', 'V') IS NOT NULL
    DROP VIEW vw_ActiveReservations;
GO

CREATE VIEW vw_ActiveReservations AS
SELECT 
    rr.Id as ReservationId,
    r.ResourceName,
    rr.Quantity,
    rr.Status,
    rr.CreatedDate,
    o.OrderId,
    o.Status as OrderStatus,
    u.FullName as UserName,
    u.DepartmentId,
    d.DepartmentName,
    DATEDIFF(HOUR, rr.CreatedDate, GETDATE()) as HoursSinceCreation
FROM ResourceReservations rr
INNER JOIN Resources r ON rr.ResourceId = r.ResourceId
INNER JOIN Orders o ON rr.OrderId = o.OrderId
INNER JOIN Users u ON o.UserId = u.UserId
LEFT JOIN Departments d ON u.DepartmentId = d.DepartmentId
WHERE rr.Status = 'Reserved'
AND o.Status = 'Pending';
GO

PRINT 'Представление vw_ActiveReservations создано';
GO