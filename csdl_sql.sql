-- Kiểm tra và tạo cơ sở dữ liệu FruitStoreDB
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'FruitStoreDB')
BEGIN
    CREATE DATABASE FruitStoreDB; -- Tạo database mới
END
GO
-- Sử dụng database FruitStoreDB
USE FruitStoreDB;
GO

-- Kiểm tra và tạo bảng IDSequence lưu số thứ tự ID
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'IDSequence')
BEGIN
    CREATE TABLE IDSequence (
        EntityType NVARCHAR(50) PRIMARY KEY, -- Loại thực thể
        LastSequence INT NOT NULL DEFAULT 0 -- Số thứ tự cuối cùng
    );
END
GO

-- Chèn dữ liệu khởi tạo cho IDSequence
INSERT INTO IDSequence (EntityType, LastSequence)
SELECT EntityType, LastSequence
FROM (VALUES
    ('Supplier', 0), -- Số thứ tự cho Supplier
    ('Product', 0), -- Số thứ tự cho Product
    ('Customer', 0), -- Số thứ tự cho Customer
    ('Order', 0), -- Số thứ tự cho Order
    ('OrderDetail', 0), -- Số thứ tự cho OrderDetail
    ('User', 0), -- Số thứ tự cho User
    ('Category', 0), -- Số thứ tự cho Category
    ('InventoryTransaction', 0) -- Số thứ tự cho InventoryTransaction
) AS Source (EntityType, LastSequence)
WHERE NOT EXISTS (SELECT 1 FROM IDSequence WHERE EntityType = Source.EntityType);
GO

-- Kiểm tra và tạo bảng Suppliers lưu thông tin nhà cung cấp
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Suppliers')
BEGIN
    CREATE TABLE Suppliers (
        SupplierID NVARCHAR(10) PRIMARY KEY, -- Mã nhà cung cấp
        Name NVARCHAR(100) NOT NULL, -- Tên nhà cung cấp
        Phone NVARCHAR(15) NOT NULL, -- Số điện thoại
        Address NVARCHAR(200) NOT NULL, -- Địa chỉ
        Email NVARCHAR(100) UNIQUE, -- Email duy nhất
        IsActive BIT NOT NULL DEFAULT 1, -- Trạng thái hoạt động
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(), -- Ngày tạo
        UpdatedAt DATETIME -- Ngày cập nhật
    );
END
GO

-- Tạo trigger tự động sinh SupplierID
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'GenerateSupplierID')
BEGIN
    EXEC('
    CREATE TRIGGER GenerateSupplierID
    ON Suppliers
    INSTEAD OF INSERT -- Thay vì chèn trực tiếp
    AS
    BEGIN
        SET NOCOUNT ON; -- Tăng hiệu suất
        DECLARE @TempTable TABLE (
            RowNum INT IDENTITY(1,1), -- Số thứ tự dòng
            Name NVARCHAR(100), Phone NVARCHAR(15), Address NVARCHAR(200),
            Email NVARCHAR(100), IsActive BIT, CreatedAt DATETIME, UpdatedAt DATETIME,
            NewSupplierID NVARCHAR(10) -- ID mới
        );
        INSERT INTO @TempTable (Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt)
        SELECT Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt FROM inserted;
        DECLARE @RowCount INT = (SELECT COUNT(*) FROM @TempTable);
        DECLARE @LastSequence INT;
        UPDATE IDSequence WITH (UPDLOCK)
        SET @LastSequence = LastSequence = LastSequence + @RowCount
        WHERE EntityType = ''Supplier'';
        UPDATE @TempTable
        SET NewSupplierID = ''S'' + RIGHT(''000000'' + CAST((@LastSequence - @RowCount + RowNum) AS NVARCHAR), 6);
        INSERT INTO Suppliers (SupplierID, Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt)
        SELECT NewSupplierID, Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt FROM @TempTable;
    END;
    ');
END
GO

-- Kiểm tra và tạo bảng Categories lưu danh mục sản phẩm
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
BEGIN
    CREATE TABLE Categories (
        CategoryID NVARCHAR(10) PRIMARY KEY, -- Mã danh mục
        CategoryName NVARCHAR(50) NOT NULL UNIQUE, -- Tên danh mục
        Description NVARCHAR(200), -- Mô tả
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(), -- Ngày tạo
        UpdatedAt DATETIME -- Ngày cập nhật
    );
END
GO

-- Tạo trigger tự động sinh CategoryID
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'GenerateCategoryID')
BEGIN
    EXEC('
    CREATE TRIGGER GenerateCategoryID
    ON Categories
    INSTEAD OF INSERT
    AS
    BEGIN
        SET NOCOUNT ON;
        DECLARE @TempTable TABLE (
            RowNum INT IDENTITY(1,1), CategoryName NVARCHAR(50), Description NVARCHAR(200),
            CreatedAt DATETIME, UpdatedAt DATETIME, NewCategoryID NVARCHAR(10)
        );
        INSERT INTO @TempTable (CategoryName, Description, CreatedAt, UpdatedAt)
        SELECT CategoryName, Description, CreatedAt, UpdatedAt FROM inserted;
        DECLARE @RowCount INT = (SELECT COUNT(*) FROM @TempTable);
        DECLARE @LastSequence INT;
        UPDATE IDSequence WITH (UPDLOCK)
        SET @LastSequence = LastSequence = LastSequence + @RowCount
        WHERE EntityType = ''Category'';
        UPDATE @TempTable
        SET NewCategoryID = ''C'' + RIGHT(''000000'' + CAST((@LastSequence - @RowCount + RowNum) AS NVARCHAR), 6);
        INSERT INTO Categories (CategoryID, CategoryName, Description, CreatedAt, UpdatedAt)
        SELECT NewCategoryID, CategoryName, Description, CreatedAt, UpdatedAt FROM @TempTable;
    END;
    ');
END
GO

-- Kiểm tra và tạo bảng Products lưu thông tin sản phẩm
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE Products (
        ProductID NVARCHAR(10) PRIMARY KEY, -- Mã sản phẩm
        Name NVARCHAR(100) NOT NULL, -- Tên sản phẩm
        CategoryID NVARCHAR(10), -- Mã danh mục
        Unit NVARCHAR(50) NOT NULL DEFAULT N'kg', -- Đơn vị
        PurchasePrice DECIMAL(18,2) NOT NULL, -- Giá nhập
        Price DECIMAL(18,2) NOT NULL, -- Giá bán
        StockQuantity INT NOT NULL, -- Số lượng tồn kho
        SupplierID NVARCHAR(10), -- Mã nhà cung cấp
        ImportDate DATE, -- Ngày nhập
        ExpirationDate DATE, -- Ngày hết hạn
        ImagePath NVARCHAR(200), -- Đường dẫn ảnh
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(), -- Ngày tạo
        UpdatedAt DATETIME, -- Ngày cập nhật
        CONSTRAINT CHK_StockQuantity CHECK (StockQuantity >= 0), -- Ràng buộc tồn kho >= 0
        CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID), -- Khóa ngoại tới Categories
        CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierID) REFERENCES Suppliers(SupplierID) -- Khóa ngoại tới Suppliers
    );
END
GO

-- Tạo trigger tự động sinh ProductID
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'GenerateProductID')
BEGIN
    EXEC('
    CREATE TRIGGER GenerateProductID
    ON Products
    INSTEAD OF INSERT
    AS
    BEGIN
        SET NOCOUNT ON;
        DECLARE @TempTable TABLE (
            RowNum INT IDENTITY(1,1), Name NVARCHAR(100), CategoryID NVARCHAR(10),
            Unit NVARCHAR(50), PurchasePrice DECIMAL(18,2), Price DECIMAL(18,2),
            StockQuantity INT, SupplierID NVARCHAR(10), ImportDate DATE, ExpirationDate DATE,
            ImagePath NVARCHAR(200), CreatedAt DATETIME, UpdatedAt DATETIME, NewProductID NVARCHAR(10)
        );
        INSERT INTO @TempTable (Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath, CreatedAt, UpdatedAt)
        SELECT Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath, CreatedAt, UpdatedAt FROM inserted;
        DECLARE @RowCount INT = (SELECT COUNT(*) FROM @TempTable);
        DECLARE @LastSequence INT;
        UPDATE IDSequence WITH (UPDLOCK)
        SET @LastSequence = LastSequence = LastSequence + @RowCount
        WHERE EntityType = ''Product'';
        UPDATE @TempTable
        SET NewProductID = ''P'' + RIGHT(''000000'' + CAST((@LastSequence - @RowCount + RowNum) AS NVARCHAR), 6);
        INSERT INTO Products (ProductID, Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath, CreatedAt, UpdatedAt)
        SELECT NewProductID, Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath, CreatedAt, UpdatedAt FROM @TempTable;
    END;
    ');
END
GO
ALTER TRIGGER GenerateProductID
ON Products
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TempTable TABLE (
        RowNum INT IDENTITY(1,1), 
        Name NVARCHAR(100), 
        CategoryID NVARCHAR(10),
        Unit NVARCHAR(50), 
        PurchasePrice DECIMAL(18,2), 
        Price DECIMAL(18,2),
        StockQuantity INT, 
        SupplierID NVARCHAR(10), 
        ImportDate DATE, 
        ExpirationDate DATE,
        ImagePath NVARCHAR(200), 
        CreatedAt DATETIME, 
        UpdatedAt DATETIME, 
        NewProductID NVARCHAR(10)
    );
    INSERT INTO @TempTable (Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath, CreatedAt, UpdatedAt)
    SELECT Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath, GETDATE(), GETDATE() 
    FROM inserted;
    
    DECLARE @RowCount INT = (SELECT COUNT(*) FROM @TempTable);
    DECLARE @LastSequence INT;
    UPDATE IDSequence WITH (UPDLOCK)
    SET @LastSequence = LastSequence = LastSequence + @RowCount
    WHERE EntityType = 'Product';
    
    UPDATE @TempTable
    SET NewProductID = 'P' + RIGHT('000000' + CAST((@LastSequence - @RowCount + RowNum) AS NVARCHAR), 6);
    
    INSERT INTO Products (ProductID, Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath, CreatedAt, UpdatedAt)
    SELECT NewProductID, Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath, CreatedAt, UpdatedAt 
    FROM @TempTable;
END;
GO

-- Kiểm tra và tạo bảng Customers lưu thông tin khách hàng
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customers')
BEGIN
    CREATE TABLE Customers (
        CustomerID NVARCHAR(10) PRIMARY KEY, -- Mã khách hàng
        Name NVARCHAR(100) NOT NULL, -- Tên khách hàng
        Phone NVARCHAR(15) NOT NULL, -- Số điện thoại
        Address NVARCHAR(200) NOT NULL, -- Địa chỉ
        Email NVARCHAR(100) UNIQUE, -- Email duy nhất
        IsActive BIT NOT NULL DEFAULT 1, -- Trạng thái hoạt động
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(), -- Ngày tạo
        UpdatedAt DATETIME -- Ngày cập nhật
    );
END
GO

-- Tạo trigger tự động sinh CustomerID
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'GenerateCustomerID')
BEGIN
    EXEC('
    CREATE TRIGGER GenerateCustomerID
    ON Customers
    INSTEAD OF INSERT
    AS
    BEGIN
        SET NOCOUNT ON;
        DECLARE @TempTable TABLE (
            RowNum INT IDENTITY(1,1), Name NVARCHAR(100), Phone NVARCHAR(15),
            Address NVARCHAR(200), Email NVARCHAR(100), IsActive BIT,
            CreatedAt DATETIME, UpdatedAt DATETIME, NewCustomerID NVARCHAR(10)
        );
        INSERT INTO @TempTable (Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt)
        SELECT Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt FROM inserted;
        DECLARE @RowCount INT = (SELECT COUNT(*) FROM @TempTable);
        DECLARE @LastSequence INT;
        UPDATE IDSequence WITH (UPDLOCK)
        SET @LastSequence = LastSequence = LastSequence + @RowCount
        WHERE EntityType = ''Customer'';
        UPDATE @TempTable
        SET NewCustomerID = ''CU'' + RIGHT(''000000'' + CAST((@LastSequence - @RowCount + RowNum) AS NVARCHAR), 6);
        INSERT INTO Customers (CustomerID, Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt)
        SELECT NewCustomerID, Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt FROM @TempTable;
    END;
    ');
END
GO

-- Kiểm tra và tạo bảng Users lưu thông tin người dùng
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserID NVARCHAR(10) PRIMARY KEY, -- Mã người dùng
        Username NVARCHAR(50) NOT NULL UNIQUE, -- Tên đăng nhập
        HashedPassword NVARCHAR(256) NOT NULL, -- Mật khẩu mã hóa
        Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Employee')), -- Vai trò
        FullName NVARCHAR(100) NOT NULL, -- Họ tên
        Email NVARCHAR(100) NOT NULL UNIQUE, -- Email duy nhất
        PhoneNumber NVARCHAR(15), -- Số điện thoại
        HireDate DATE NOT NULL, -- Ngày tuyển dụng
        IsActive BIT NOT NULL DEFAULT 1, -- Trạng thái hoạt động
        LastLogin DATETIME, -- Đăng nhập cuối
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(), -- Ngày tạo
        UpdatedAt DATETIME, -- Ngày cập nhật
        CreatedBy NVARCHAR(10), -- Người tạo
        CONSTRAINT FK_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users(UserID) -- Khóa ngoại tới Users
    );
END
GO

-- Tạo trigger tự động sinh UserID
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'GenerateUserID')
BEGIN
    EXEC('
    CREATE TRIGGER GenerateUserID
    ON Users
    INSTEAD OF INSERT
    AS
    BEGIN
        SET NOCOUNT ON;
        DECLARE @TempTable TABLE (
            RowNum INT IDENTITY(1,1), Username NVARCHAR(50), HashedPassword NVARCHAR(256),
            Role NVARCHAR(20), FullName NVARCHAR(100), Email NVARCHAR(100), PhoneNumber NVARCHAR(15),
            HireDate DATE, IsActive BIT, LastLogin DATETIME, CreatedAt DATETIME, UpdatedAt DATETIME,
            CreatedBy NVARCHAR(10), NewUserID NVARCHAR(10)
        );
        INSERT INTO @TempTable (Username, HashedPassword, Role, FullName, Email, PhoneNumber, HireDate, IsActive, LastLogin, CreatedAt, UpdatedAt, CreatedBy)
        SELECT Username, HashedPassword, Role, FullName, Email, PhoneNumber, HireDate, IsActive, LastLogin, CreatedAt, UpdatedAt, CreatedBy FROM inserted;
        DECLARE @RowCount INT = (SELECT COUNT(*) FROM @TempTable);
        DECLARE @LastSequence INT;
        UPDATE IDSequence WITH (UPDLOCK)
        SET @LastSequence = LastSequence = LastSequence + @RowCount
        WHERE EntityType = ''User'';
        UPDATE @TempTable
        SET NewUserID = ''U'' + RIGHT(''000000'' + CAST((@LastSequence - @RowCount + RowNum) AS NVARCHAR), 6);
        INSERT INTO Users (UserID, Username, HashedPassword, Role, FullName, Email, PhoneNumber, HireDate, IsActive, LastLogin, CreatedAt, UpdatedAt, CreatedBy)
        SELECT NewUserID, Username, HashedPassword, Role, FullName, Email, PhoneNumber, HireDate, IsActive, LastLogin, CreatedAt, UpdatedAt, CreatedBy FROM @TempTable;
    END;
    ');
END
GO

-- Chèn dữ liệu mẫu cho Users / mã hóa BCrypt / MK: @Traicay123
INSERT INTO Users (Username, HashedPassword, Role, FullName, Email, PhoneNumber, HireDate, IsActive)
SELECT Username, HashedPassword, Role, FullName, Email, PhoneNumber, HireDate, IsActive
FROM (VALUES
    ('Tandat221761', '$2a$11$lKNn4gh4Aq6KvnLOX0HnZ.EbWhgoCchGCrv1qV5K95fTeRY0R0rMi', 'Admin', N'Trần Tấn Đạt', 'trandat@fruitstore.com', '0911234567', '2025-01-01', 1),
    ('Ngocdiem223319', '$2a$11$lKNn4gh4Aq6KvnLOX0HnZ.EbWhgoCchGCrv1qV5K95fTeRY0R0rMi', 'Employee', N'Nguyễn Thị Ngọc Diễm', 'ngocdiem@fruitstore.com', '0921234567', '2025-01-01', 1)
) AS Source (Username, HashedPassword, Role, FullName, Email, PhoneNumber, HireDate, IsActive)
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = Source.Username);
GO

-- Kiểm tra và tạo bảng Orders lưu thông tin đơn hàng
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Orders')
BEGIN
    CREATE TABLE Orders (
        OrderID NVARCHAR(10) PRIMARY KEY, -- Mã đơn hàng
        OrderDate DATETIME NOT NULL, -- Ngày đặt hàng
        CustomerID NVARCHAR(10), -- Mã khách hàng
        TotalAmount DECIMAL(18,2) NOT NULL, -- Tổng tiền
        Status NVARCHAR(50) NOT NULL CHECK (Status IN (N'Đã giao', N'Đang xử lý', N'Đang giao', N'Đã hủy')), -- Trạng thái
        DeliveryAddress NVARCHAR(200), -- Địa chỉ giao
        Notes NVARCHAR(500), -- Ghi chú
        UserID NVARCHAR(10), -- Mã người xử lý
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(), -- Ngày tạo
        UpdatedAt DATETIME, -- Ngày cập nhật
        CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID), -- Khóa ngoại tới Customers
        CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) -- Khóa ngoại tới Users
    );
END
GO

-- Tạo trigger tự động sinh OrderID
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'GenerateOrderID')
BEGIN
    EXEC('
    CREATE TRIGGER GenerateOrderID
    ON Orders
    INSTEAD OF INSERT
    AS
    BEGIN
        SET NOCOUNT ON;
        BEGIN TRY
            DECLARE @TempTable TABLE (
                RowNum INT IDENTITY(1,1), OrderDate DATETIME, CustomerID NVARCHAR(10),
                TotalAmount DECIMAL(18,2), Status NVARCHAR(50), DeliveryAddress NVARCHAR(200),
                Notes NVARCHAR(500), UserID NVARCHAR(10), CreatedAt DATETIME, UpdatedAt DATETIME,
                NewOrderID NVARCHAR(10)
            );
            INSERT INTO @TempTable (OrderDate, CustomerID, TotalAmount, Status, DeliveryAddress, Notes, UserID, CreatedAt, UpdatedAt)
            SELECT OrderDate, CustomerID, TotalAmount, Status, DeliveryAddress, Notes, UserID, CreatedAt, UpdatedAt FROM inserted;
            DECLARE @RowCount INT = (SELECT COUNT(*) FROM @TempTable);
            DECLARE @LastSequence INT;
            UPDATE IDSequence WITH (UPDLOCK)
            SET @LastSequence = LastSequence = LastSequence + @RowCount
            WHERE EntityType = ''Order'';
            UPDATE @TempTable
            SET NewOrderID = ''O'' + RIGHT(''000000'' + CAST((@LastSequence - @RowCount + RowNum) AS NVARCHAR), 6);
            INSERT INTO Orders (OrderID, OrderDate, CustomerID, TotalAmount, Status, DeliveryAddress, Notes, UserID, CreatedAt, UpdatedAt)
            OUTPUT INSERTED.OrderID
            SELECT NewOrderID, OrderDate, CustomerID, TotalAmount, Status, DeliveryAddress, Notes, UserID, CreatedAt, UpdatedAt FROM @TempTable;
        END TRY
        BEGIN CATCH
            DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
            DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
            DECLARE @ErrorState INT = ERROR_STATE();
            RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState); -- Báo lỗi
        END CATCH
    END;
    ');
END
GO

-- Kiểm tra và tạo bảng OrderDetails lưu chi tiết đơn hàng
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OrderDetails')
BEGIN
    CREATE TABLE OrderDetails (
        OrderDetailID NVARCHAR(10) PRIMARY KEY, -- Mã chi tiết đơn hàng
        OrderID NVARCHAR(10), -- Mã đơn hàng
        ProductID NVARCHAR(10), -- Mã sản phẩm
        Quantity INT NOT NULL, -- Số lượng
        UnitPrice DECIMAL(18,2) NOT NULL, -- Đơn giá
        SubTotal AS (Quantity * UnitPrice) PERSISTED, -- Tổng phụ
        CONSTRAINT CHK_Quantity CHECK (Quantity > 0), -- Ràng buộc số lượng > 0
        CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderID) REFERENCES Orders(OrderID), -- Khóa ngoại tới Orders
        CONSTRAINT FK_OrderDetails_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID) -- Khóa ngoại tới Products
    );
END
GO

-- Tạo trigger tự động sinh OrderDetailID
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'GenerateOrderDetailID')
BEGIN
    EXEC('
    CREATE TRIGGER GenerateOrderDetailID
    ON OrderDetails
    INSTEAD OF INSERT
    AS
    BEGIN
        SET NOCOUNT ON;
        DECLARE @TempTable TABLE (
            RowNum INT IDENTITY(1,1), OrderID NVARCHAR(10), ProductID NVARCHAR(10),
            Quantity INT, UnitPrice DECIMAL(18,2), NewOrderDetailID NVARCHAR(10)
        );
        INSERT INTO @TempTable (OrderID, ProductID, Quantity, UnitPrice)
        SELECT OrderID, ProductID, Quantity, UnitPrice FROM inserted;
        DECLARE @RowCount INT = (SELECT COUNT(*) FROM @TempTable);
        DECLARE @LastSequence INT;
        UPDATE IDSequence WITH (UPDLOCK)
        SET @LastSequence = LastSequence = LastSequence + @RowCount
        WHERE EntityType = ''OrderDetail'';
        UPDATE @TempTable
        SET NewOrderDetailID = ''OD'' + RIGHT(''000000'' + CAST((@LastSequence - @RowCount + RowNum) AS NVARCHAR), 6);
        INSERT INTO OrderDetails (OrderDetailID, OrderID, ProductID, Quantity, UnitPrice)
        SELECT NewOrderDetailID, OrderID, ProductID, Quantity, UnitPrice FROM @TempTable;
    END;
    ');
END
GO

-- Tạo trigger đồng bộ UnitPrice từ Products
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'SyncUnitPrice')
BEGIN
    EXEC('
    CREATE TRIGGER SyncUnitPrice
    ON OrderDetails
    AFTER INSERT, UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;
        UPDATE od
        SET od.UnitPrice = p.Price
        FROM OrderDetails od
        INNER JOIN Products p ON od.ProductID = p.ProductID
        WHERE od.OrderDetailID IN (SELECT OrderDetailID FROM inserted); -- Cập nhật đơn giá
    END;
    ');
END
GO

-- Tạo trigger cập nhật TotalAmount cho Orders
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'CheckTotalAmount')
BEGIN
    EXEC('
    CREATE TRIGGER CheckTotalAmount
    ON OrderDetails
    AFTER INSERT, UPDATE, DELETE
    AS
    BEGIN
        SET NOCOUNT ON;
        UPDATE o
        SET o.TotalAmount = (
            SELECT COALESCE(SUM(SubTotal), 0)
            FROM OrderDetails od
            WHERE od.OrderID = o.OrderID
        )
        FROM Orders o
        WHERE o.OrderID IN (
            SELECT OrderID FROM inserted
            UNION
            SELECT OrderID FROM deleted
        ); -- Cập nhật tổng tiền đơn hàng
    END;
    ');
END
GO

-- Kiểm tra và tạo bảng InventoryTransactions lưu giao dịch kho
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'InventoryTransactions')
BEGIN
    CREATE TABLE InventoryTransactions (
        TransactionID NVARCHAR(10) PRIMARY KEY, -- Mã giao dịch
        ProductID NVARCHAR(10) NOT NULL, -- Mã sản phẩm
        TransactionType NVARCHAR(50) NOT NULL CHECK (TransactionType IN (N'Nhập kho', N'Xuất kho', N'Hủy hàng')), -- Loại giao dịch
        Quantity INT NOT NULL CHECK (Quantity > 0), -- Số lượng
        TransactionDate DATETIME NOT NULL DEFAULT GETDATE(), -- Ngày giao dịch
        Notes NVARCHAR(500), -- Ghi chú
        UserID NVARCHAR(10), -- Mã người thực hiện
        CONSTRAINT FK_InventoryTransactions_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID), -- Khóa ngoại tới Products
        CONSTRAINT FK_InventoryTransactions_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) -- Khóa ngoại tới Users
    );
END
GO

-- Cập nhật trigger UpdateStockQuantity để kiểm tra tồn kho âm
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'UpdateStockQuantity')
    DROP TRIGGER UpdateStockQuantity;
GO
CREATE TRIGGER UpdateStockQuantity
ON InventoryTransactions
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @ProductID NVARCHAR(10), @TransactionType NVARCHAR(50), @Quantity INT, @Stock INT;
    
    SELECT @ProductID = i.ProductID, @TransactionType = i.TransactionType, @Quantity = i.Quantity
    FROM inserted i;
    
    -- Kiểm tra tồn kho trước khi xuất/hủy
    IF @TransactionType IN (N'Xuất kho', N'Hủy hàng')
    BEGIN
        SELECT @Stock = StockQuantity FROM Products WHERE ProductID = @ProductID;
        IF @Stock < @Quantity
        BEGIN
            RAISERROR(N'Số lượng tồn kho không đủ để xuất hoặc hủy.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
    END
    
    -- Cập nhật tồn kho
    UPDATE p
    SET p.StockQuantity = p.StockQuantity + 
        CASE 
            WHEN i.TransactionType = N'Nhập kho' THEN i.Quantity
            WHEN i.TransactionType = N'Xuất kho' THEN -i.Quantity
            WHEN i.TransactionType = N'Hủy hàng' THEN -i.Quantity
            ELSE 0
        END
    FROM Products p
    INNER JOIN inserted i ON p.ProductID = i.ProductID;
END;
GO

-- Thêm trigger cho DELETE để điều chỉnh tồn kho khi xóa giao dịch
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'DeleteInventoryTransaction')
BEGIN
    EXEC('
    CREATE TRIGGER DeleteInventoryTransaction
    ON InventoryTransactions
    AFTER DELETE
    AS
    BEGIN
        SET NOCOUNT ON;
        UPDATE p
        SET p.StockQuantity = p.StockQuantity + 
            CASE 
                WHEN d.TransactionType = N''Nhập kho'' THEN -d.Quantity
                WHEN d.TransactionType = N''Xuất kho'' THEN d.Quantity
                WHEN d.TransactionType = N''Hủy hàng'' THEN d.Quantity
                ELSE 0
            END
        FROM Products p
        INNER JOIN deleted d ON p.ProductID = d.ProductID;
    END;
    ');
END
GO

-- Cập nhật procedure sp_GetInventoryStatus để thêm tổng giá trị tồn kho
IF OBJECT_ID('sp_GetInventoryStatus', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetInventoryStatus;
GO
CREATE PROCEDURE sp_GetInventoryStatus
    @SearchText NVARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.ProductID,
        p.Name AS ProductName,
        c.CategoryName,
        p.StockQuantity,
        p.Unit,
        p.ExpirationDate,
        CASE 
            WHEN p.ExpirationDate < GETDATE() THEN N'Hết hạn'
            WHEN p.ExpirationDate <= DATEADD(DAY, 7, GETDATE()) THEN N'Sắp hết hạn'
            ELSE N'Tươi'
        END AS Status,
        (p.PurchasePrice * p.StockQuantity) AS TotalValue -- Thêm cột tổng giá trị tồn kho
    FROM Products p
    JOIN Categories c ON p.CategoryID = c.CategoryID
    WHERE p.StockQuantity > 0
        AND (@SearchText = '' OR p.Name LIKE '%' + @SearchText + '%')
    ORDER BY p.ExpirationDate ASC;
END
GO

-- Thêm procedure mới để xóa giao dịch kho (sẽ gọi trigger để cập nhật tồn kho)
IF OBJECT_ID('sp_DeleteInventoryTransaction', 'P') IS NOT NULL
    DROP PROCEDURE sp_DeleteInventoryTransaction;
GO
CREATE PROCEDURE sp_DeleteInventoryTransaction
    @TransactionID NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM InventoryTransactions WHERE TransactionID = @TransactionID;
END
GO

-- Truy vấn lấy danh sách giao dịch kho
IF OBJECT_ID('sp_GetInventoryTransactions', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetInventoryTransactions;
GO
CREATE PROCEDURE sp_GetInventoryTransactions
    @SearchText NVARCHAR(100) = '',
    @ProductID NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        t.TransactionID,
        t.ProductID,
        p.Name AS ProductName,
        t.TransactionType,
        t.Quantity,
        t.TransactionDate,
        t.Notes,
        t.UserID,
        u.FullName AS UserName
    FROM InventoryTransactions t
    JOIN Products p ON t.ProductID = p.ProductID
    JOIN Users u ON t.UserID = u.UserID
    WHERE (@SearchText = '' OR p.Name LIKE '%' + @SearchText + '%' 
        OR t.TransactionType LIKE '%' + @SearchText + '%'
        OR t.Notes LIKE '%' + @SearchText + '%')
        AND (@ProductID IS NULL OR t.ProductID = @ProductID)
    ORDER BY t.TransactionDate DESC;
END
GO

-- Truy vấn lấy thông tin tồn kho
IF OBJECT_ID('sp_GetInventoryStatus', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetInventoryStatus;
GO
CREATE PROCEDURE sp_GetInventoryStatus
    @SearchText NVARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.ProductID,
        p.Name AS ProductName,
        c.CategoryName,
        p.StockQuantity,
        p.Unit,
        p.ExpirationDate,
        CASE 
            WHEN p.ExpirationDate < GETDATE() THEN N'Hết hạn'
            WHEN p.ExpirationDate <= DATEADD(DAY, 7, GETDATE()) THEN N'Sắp hết hạn'
            ELSE N'Tươi'
        END AS Status
    FROM Products p
    JOIN Categories c ON p.CategoryID = c.CategoryID
    WHERE p.StockQuantity > 0
        AND (@SearchText = '' OR p.Name LIKE '%' + @SearchText + '%')
    ORDER BY p.ExpirationDate ASC;
END
GO

-- Tạo trigger tự động sinh TransactionID
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'GenerateTransactionID')
BEGIN
    EXEC('
    CREATE TRIGGER GenerateTransactionID
    ON InventoryTransactions
    INSTEAD OF INSERT
    AS
    BEGIN
        SET NOCOUNT ON;
        DECLARE @TempTable TABLE (
            RowNum INT IDENTITY(1,1), ProductID NVARCHAR(10), TransactionType NVARCHAR(50),
            Quantity INT, TransactionDate DATETIME, Notes NVARCHAR(500), UserID NVARCHAR(10),
            NewTransactionID NVARCHAR(10)
        );
        INSERT INTO @TempTable (ProductID, TransactionType, Quantity, TransactionDate, Notes, UserID)
        SELECT ProductID, TransactionType, Quantity, TransactionDate, Notes, UserID FROM inserted;
        DECLARE @RowCount INT = (SELECT COUNT(*) FROM @TempTable);
        DECLARE @LastSequence INT;
        UPDATE IDSequence WITH (UPDLOCK)
        SET @LastSequence = LastSequence = LastSequence + @RowCount
        WHERE EntityType = ''InventoryTransaction'';
        UPDATE @TempTable
        SET NewTransactionID = ''T'' + RIGHT(''000000'' + CAST((@LastSequence - @RowCount + RowNum) AS NVARCHAR), 6);
        INSERT INTO InventoryTransactions (TransactionID, ProductID, TransactionType, Quantity, TransactionDate, Notes, UserID)
        SELECT NewTransactionID, ProductID, TransactionType, Quantity, TransactionDate, Notes, UserID FROM @TempTable;
    END;
    ');
END
GO

-- Tạo trigger cập nhật StockQuantity trong Products
IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name = 'UpdateStockQuantity')
BEGIN
    EXEC('
    CREATE TRIGGER UpdateStockQuantity
    ON InventoryTransactions
    AFTER INSERT
    AS
    BEGIN
        SET NOCOUNT ON;
        UPDATE p
        SET p.StockQuantity = p.StockQuantity + 
            CASE 
                WHEN i.TransactionType = N''Nhập kho'' THEN i.Quantity
                WHEN i.TransactionType = N''Xuất kho'' THEN -i.Quantity
                WHEN i.TransactionType = N''Hủy hàng'' THEN -i.Quantity
                ELSE 0
            END
        FROM Products p
        INNER JOIN inserted i ON p.ProductID = i.ProductID; -- Cập nhật tồn kho
    END;
    ');
END
GO

-- Chèn dữ liệu mẫu cho Suppliers
INSERT INTO Suppliers (Name, Phone, Address, Email)
SELECT Name, Phone, Address, Email
FROM (VALUES
    (N'Công ty Trái cây Nhập khẩu', '0901234567', N'123 Đường Lê Lợi, TP.HCM', 'supplier1@fruitstore.com'),
    (N'Nông trại Đà Lạt', '0912345678', N'456 Đường Trần Phú, Đà Lạt', 'supplier2@fruitstore.com'),
    (N'Công ty Trái cây Sài Gòn', '0901234561', N'101 Đường Nguyễn Văn Cừ, Quận 5, TP.HCM', 'supplier3@fruitstore.com'),
    (N'Nông trại Hữu cơ Tiền Giang', '0902345672', N'202 Đường Lê Đại Hành, Tiền Giang', 'supplier4@fruitstore.com'),
    (N'Vựa trái cây Cần Thơ', '0903456783', N'303 Đường Nguyễn Trãi, Cần Thơ', 'supplier5@fruitstore.com'),
    (N'Hợp tác xã Trái cây Đồng Tháp', '0904567894', N'404 Đường Lê Lợi, Đồng Tháp', 'supplier6@fruitstore.com'),
    (N'Công ty Nhập khẩu Trái cây Thái Bình', '0905678905', N'505 Đường Trần Phú, Thái Bình', 'supplier7@fruitstore.com'),
    (N'Nông trại Cam Vinh', '0906789016', N'606 Đường Nguyễn Huệ, Nghệ An', 'supplier8@fruitstore.com'),
    (N'Vựa trái cây Bạc Liêu', '0907890127', N'707 Đường Trần Hưng Đạo, Bạc Liêu', 'supplier9@fruitstore.com'),
    (N'Công ty Trái cây Toàn Cầu', '0908901238', N'808 Đường Cách Mạng Tháng Tám, TP.HCM', 'supplier10@fruitstore.com'),
    (N'Nông trại Táo Lạng Sơn', '0909012349', N'909 Đường Quang Trung, Lạng Sơn', 'supplier11@fruitstore.com'),
    (N'Hợp tác xã Dưa Hấu Bình Định', '0910123450', N'1010 Đường Nguyễn Đình Chiểu, Bình Định', 'supplier12@fruitstore.com'),
    (N'Công ty Trái cây Miền Bắc', '0911234561', N'111 Đường Lý Tự Trọng, Hà Nội', 'supplier13@fruitstore.com'),
    (N'Nông trại Xoài Cao Lãnh', '0912345672', N'222 Đường Phạm Hùng, Đồng Tháp', 'supplier14@fruitstore.com'),
    (N'Vựa trái cây An Giang', '0913456783', N'333 Đường Nguyễn Văn Linh, An Giang', 'supplier15@fruitstore.com'),
    (N'Hợp tác xã Chôm Chôm Long An', '0914567894', N'444 Đường Lê Văn Sỹ, Long An', 'supplier16@fruitstore.com'),
    (N'Công ty Nhập khẩu Trái cây Úc', '0915678905', N'555 Đường Võ Văn Tần, TP.HCM', 'supplier17@fruitstore.com'),
    (N'Nông trại Thanh Long Bình Thuận', '0916789016', N'666 Đường Nguyễn Thị Minh Khai, Bình Thuận', 'supplier18@fruitstore.com'),
    (N'Vựa trái cây Kiên Giang', '0917890127', N'777 Đường Nguyễn Trung Trực, Kiên Giang', 'supplier19@fruitstore.com'),
    (N'Công ty Trái cây Hữu cơ Đà Nẵng', '0918901238', N'888 Đường Ngô Quyền, Đà Nẵng', 'supplier20@fruitstore.com')
) AS Source (Name, Phone, Address, Email)
WHERE NOT EXISTS (SELECT 1 FROM Suppliers WHERE Email = Source.Email); -- Chỉ chèn nếu email chưa tồn tại
GO

-- Chèn dữ liệu mẫu cho Categories
INSERT INTO Categories (CategoryName, Description)
SELECT CategoryName, Description
FROM (VALUES
    (N'Trái cây nhập khẩu', N'Các loại trái cây nhập từ nước ngoài'),
    (N'Trái cây nội địa', N'Các loại trái cây trong nước')
) AS Source (CategoryName, Description)
WHERE NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName = Source.CategoryName); -- Chỉ chèn nếu danh mục chưa tồn tại
GO

-- Chèn dữ liệu mẫu cho Products
INSERT INTO Products (Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath)
SELECT Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath
FROM (VALUES
    (N'Táo Mỹ', 'C000001', N'kg', 30000, 50000, 100, 'S000001', '2025-07-01', '2025-08-31', N'Uploads\tao_my.jpg'),
    (N'Cam Sành', 'C000002', N'kg', 15000, 30000, 200, 'S000002', '2025-07-01', '2025-08-15', N'Uploads\cam_sanh.jpg'),
    (N'Chuối Ngự', 'C000002', N'kg', 15000, 28000, 350, 'S000002', '2025-07-01', '2025-08-20', N'Uploads\chuoi_ngu.jpg'),
    (N'Nho Xanh Úc', 'C000001', N'kg', 80000, 130000, 100, 'S000001', '2025-07-01', '2025-08-31', N'Uploads\nho_xanh_uc.jpg'),
    (N'Xoài Cát Chu', 'C000002', N'kg', 30000, 55000, 200, 'S000003', '2025-07-01', '2025-08-20', N'Uploads\xoai_cat_chu.jpg'),
    (N'Chôm Chôm Nhãn', 'C000002', N'kg', 20000, 38000, 250, 'S000004', '2025-07-01', '2025-08-15', N'Uploads\chom_chom_nhan.jpg'),
    (N'Thanh Long Ruột Đỏ', 'C000002', N'kg', 25000, 45000, 300, 'S000005', '2025-07-01', '2025-08-20', N'Uploads\thanh_long_do.jpg'),
    (N'Dưa Hấu Không Hạt', 'C000002', N'trái', 15000, 22000, 500, 'S000006', '2025-07-01', '2025-08-15', N'Uploads\dua_hau_khong_hat.jpg'),
    (N'Măng Cụt Lái Thiêu', 'C000002', N'kg', 35000, 60000, 150, 'S000007', '2025-07-01', '2025-08-20', N'Uploads\mang_cut_lai_thieu.jpg'),
    (N'Kiwi Vàng', 'C000001', N'kg', 60000, 95000, 120, 'S000008', '2025-07-01', '2025-08-31', N'Uploads\kiwi_vang.jpg'),
    (N'Vải Thiều Lục Ngạn', 'C000002', N'kg', 30000, 48000, 220, 'S000009', '2025-07-01', '2025-08-15', N'Uploads\vai_thieu_luc_ngan.jpg'),
    (N'Cam Sành Vinh', 'C000002', N'kg', 20000, 35000, 280, 'S000010', '2025-07-01', '2025-08-20', N'Uploads\cam_sanh_vinh.jpg'),
    (N'Dâu Tây Mộc Châu', 'C000002', N'kg', 50000, 85000, 130, 'S000011', '2025-07-01', '2025-08-15', N'Uploads\dau_tay_moc_chau.jpg'),
    (N'Lê Hàn Quốc', 'C000001', N'kg', 45000, 75000, 140, 'S000012', '2025-07-01', '2025-07-31', N'Uploads\le_han_quoc.jpg'),
    (N'Bưởi Diễn', 'C000002', N'trái', 30000, 52000, 180, 'S000013', '2025-07-01', '2025-09-20', N'Uploads\buoi_dien.jpg'),
    (N'Sầu Riêng Monthong', 'C000002', N'kg', 80000, 120000, 90, 'S000014', '2025-07-01', '2025-09-15', N'Uploads\sau_rieng_monthong.jpg'),
    (N'Ổi Nữ Hoàng', 'C000002', N'kg', 15000, 30000, 250, 'S000015', '2025-07-01', '2025-08-20', N'Uploads\oi_nu_hoang.jpg'),
    (N'Mít Thái', 'C000002', N'kg', 25000, 40000, 200, 'S000016', '2025-07-01', '2025-09-15', N'Uploads\mit_thai.jpg'),
    (N'Hồng Xiêm', 'C000002', N'kg', 20000, 32000, 230, 'S000017', '2025-07-01', '2025-08-20', N'Uploads\hong_xiem.jpg'),
    (N'Cherry Mỹ', 'C000001', N'kg', 120000, 180000, 80, 'S000018', '2025-07-01', '2025-08-31', N'Uploads\cherry_my.jpg')
) AS Source (Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath)
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE Name = Source.Name); -- Chỉ chèn nếu sản phẩm chưa tồn tại
GO
-- Thêm cột ExpirationDate vào bảng Products (nếu chưa có)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'ExpirationDate' AND Object_ID = Object_ID(N'Products'))
BEGIN
    ALTER TABLE Products
    ADD ExpirationDate DATE;
END
GO

-- Cập nhật ExpirationDate cho các sản phẩm
UPDATE Products
SET ExpirationDate = CASE ProductID
    WHEN 'P000001' THEN '2025-08-15' -- Táo Fuji (sắp hết hạn)
    WHEN 'P000002' THEN '2025-08-10' -- Chuối (hết hạn)
    WHEN 'P000003' THEN '2025-09-01' -- Xoài Cát Hòa Lộc
    WHEN 'P000004' THEN '2025-08-20' -- Nho mẫu đơn (sắp hết hạn)
    WHEN 'P000005' THEN '2025-08-05' -- Dứa (hết hạn)
    WHEN 'P000006' THEN '2025-09-10' -- Chôm chôm nhãn
    WHEN 'P000007' THEN '2025-08-18' -- Thanh long ruột đỏ (sắp hết hạn)
    WHEN 'P000008' THEN '2025-09-15' -- Dưa hấu không hạt
    WHEN 'P000009' THEN '2025-08-12' -- Măng cụt Lái Thiêu (hết hạn)
    WHEN 'P000010' THEN '2025-09-20' -- Kiwi vàng
    WHEN 'P000011' THEN '2025-08-17' -- Vải thiều Lục Ngạn (sắp hết hạn)
    WHEN 'P000012' THEN '2025-09-25' -- Cam Sành Vinh
    WHEN 'P000013' THEN '2025-08-14' -- Dâu tây Mộc Châu (sắp hết hạn)
    WHEN 'P000014' THEN '2025-09-30' -- Lê Hàn Quốc
    WHEN 'P000015' THEN '2025-08-11' -- Bưởi Diễn (hết hạn)
    WHEN 'P000016' THEN '2025-10-01' -- Sầu riêng Monthong
    WHEN 'P000017' THEN '2025-08-16' -- Ổi Nữ Hoàng (sắp hết hạn)
    WHEN 'P000018' THEN '2025-09-05' -- Mít Thái
    WHEN 'P000019' THEN '2025-08-09' -- Hồng xiêm (hết hạn)
    WHEN 'P000020' THEN '2025-10-10' -- Cherry Mỹ
END;
GO

-- Chèn dữ liệu mẫu cho Customers
INSERT INTO Customers (Name, Phone, Address, Email)
SELECT Name, Phone, Address, Email
FROM (VALUES
    (N'Nguyễn Văn A', '0981234567', N'789 Đường Nguyễn Huệ, TP.HCM', 'customer1@fruitstore.com'),
    (N'Trần Thị Minh', '0931234567', N'101 Đường Nguyễn Thị Minh Khai, TP.HCM', 'customer2@fruitstore.com'),
    (N'Lê Văn Hùng', '0971234567', N'202 Đường Lê Đại Hành, Hà Nội', 'customer3@fruitstore.com'),
    (N'Phạm Thị Lan', '0911234567', N'303 Đường Nguyễn Trãi, Đà Nẵng', 'customer4@fruitstore.com'),
    (N'Hoàng Văn Nam', '0941234567', N'404 Đường Lê Lợi, Cần Thơ', 'customer5@fruitstore.com'),
    (N'Nguyễn Thị Hoa', '0351234567', N'505 Đường Trần Phú, Nha Trang', 'customer6@fruitstore.com'),
    (N'Võ Văn Tâm', '0361234567', N'606 Đường Nguyễn Huệ, Huế', 'customer7@fruitstore.com'),
    (N'Bùi Thị Ngọc', '0371234567', N'707 Đường Trần Hưng Đạo, Vũng Tàu', 'customer8@fruitstore.com'),
    (N'Đặng Văn Long', '0381234567', N'808 Đường Cách Mạng Tháng Tám, Đà Lạt', 'customer9@fruitstore.com'),
    (N'Lý Thị Mai', '0391234567', N'909 Đường Quang Trung, Quy Nhơn', 'customer10@fruitstore.com'),
    (N'Ngô Văn Tuấn', '0701234567', N'1010 Đường Nguyễn Đình Chiểu, Hải Phòng', 'customer11@fruitstore.com'),
    (N'Trương Thị Thanh', '0711234567', N'111 Đường Lý Tự Trọng, TP.HCM', 'customer12@fruitstore.com'),
    (N'Phan Văn Bình', '0721234567', N'222 Đường Phạm Hùng, Hà Nội', 'customer13@fruitstore.com'),
    (N'Đỗ Thị Hạnh', '0731234567', N'333 Đường Nguyễn Văn Linh, Đà Nẵng', 'customer14@fruitstore.com'),
    (N'Lưu Văn Khánh', '0741234567', N'444 Đường Lê Văn Sỹ, Cần Thơ', 'customer15@fruitstore.com'),
    (N'Huỳnh Thị Thảo', '0751234567', N'555 Đường Võ Văn Tần, Nha Trang', 'customer16@fruitstore.com'),
    (N'Vương Văn Sơn', '0761234567', N'666 Đường Nguyễn Thị Minh Khai, Huế', 'customer17@fruitstore.com'),
    (N'Đoàn Thị Kim', '0771234567', N'777 Đường Nguyễn Trung Trực, Vũng Tàu', 'customer18@fruitstore.com'),
    (N'Nguyễn Văn Dũng', '0781234567', N'888 Đường Ngô Quyền, Đà Lạt', 'customer19@fruitstore.com'),
    (N'Trần Thị Cúc', '0791234567', N'999 Đường Lý Thường Kiệt, Quy Nhơn', 'customer20@fruitstore.com')
) AS Source (Name, Phone, Address, Email)
WHERE NOT EXISTS (SELECT 1 FROM Customers WHERE Email = Source.Email); -- Chỉ chèn nếu email chưa tồn tại
GO

-- Chèn dữ liệu mẫu cho Orders
INSERT INTO Orders (OrderDate, CustomerID, TotalAmount, Status, DeliveryAddress, UserID)
SELECT OrderDate, CustomerID, TotalAmount, Status, DeliveryAddress, UserID
FROM (VALUES
    ('2025-07-01 08:00:00', 'CU000001', 0, N'Đã giao', N'789 Đường Nguyễn Huệ, TP.HCM', 'U000001'),
    ('2025-07-02 09:00:00', 'CU000002', 0, N'Đang xử lý', N'101 Đường Nguyễn Thị Minh Khai, TP.HCM', 'U000002'),
    ('2025-07-03 10:15:00', 'CU000003', 0, N'Đã giao', N'202 Đường Lê Đại Hành, Hà Nội', 'U000001'),
    ('2025-07-04 11:00:00', 'CU000004', 0, N'Đang xử lý', N'303 Đường Nguyễn Trãi, Đà Nẵng', 'U000002'),
    ('2025-07-05 12:45:00', 'CU000005', 0, N'Đã giao', N'404 Đường Lê Lợi, Cần Thơ', 'U000001'),
    ('2025-07-06 13:30:00', 'CU000006', 0, N'Đang xử lý', N'505 Đường Trần Phú, Nha Trang', 'U000002'),
    ('2025-07-07 14:00:00', 'CU000007', 0, N'Đã giao', N'606 Đường Nguyễn Huệ, Huế', 'U000001'),
    ('2025-07-08 15:15:00', 'CU000008', 0, N'Đang giao', N'707 Đường Trần Hưng Đạo, Vũng Tàu', 'U000002'),
    ('2025-07-09 16:00:00', 'CU000009', 0, N'Đã giao', N'808 Đường Cách Mạng Tháng Tám, Đà Lạt', 'U000001'),
    ('2025-07-10 17:30:00', 'CU000010', 0, N'Đang xử lý', N'909 Đường Quang Trung, Quy Nhơn', 'U000002')
) AS Source (OrderDate, CustomerID, TotalAmount, Status, DeliveryAddress, UserID)
WHERE NOT EXISTS (SELECT 1 FROM Orders WHERE OrderDate = Source.OrderDate AND CustomerID = Source.CustomerID); -- Chỉ chèn nếu đơn hàng chưa tồn tại
GO

-- Kích hoạt trigger GenerateOrderDetailID
ALTER TABLE OrderDetails ENABLE TRIGGER GenerateOrderDetailID;
GO

-- Chèn dữ liệu mẫu cho OrderDetails
INSERT INTO OrderDetails (OrderID, ProductID, Quantity, UnitPrice)
SELECT OrderID, ProductID, Quantity, UnitPrice
FROM (VALUES
    ('O000001', 'P000001', 2, 50000),
    ('O000001', 'P000002', 1, 30000),
    ('O000002', 'P000001', 3, 50000),
    ('O000002', 'P000002', 2, 30000),
    ('O000003', 'P000003', 2, 28000),
    ('O000003', 'P000004', 2, 130000),
    ('O000004', 'P000005', 4, 55000),
    ('O000004', 'P000006', 4, 38000),
    ('O000005', 'P000007', 3, 45000),
    ('O000005', 'P000008', 5, 22000),
    ('O000006', 'P000009', 2, 60000),
    ('O000006', 'P000010', 2, 95000),
    ('O000007', 'P000011', 3, 48000),
    ('O000007', 'P000012', 4, 35000),
    ('O000008', 'P000013', 2, 85000),
    ('O000008', 'P000014', 3, 75000),
    ('O000009', 'P000015', 3, 52000),
    ('O000009', 'P000016', 1, 120000),
    ('O000010', 'P000017', 5, 30000),
    ('O000010', 'P000018', 3, 40000)
) AS Source (OrderID, ProductID, Quantity, UnitPrice)
WHERE EXISTS (SELECT 1 FROM Orders WHERE OrderID = Source.OrderID)
AND EXISTS (SELECT 1 FROM Products WHERE ProductID = Source.ProductID); -- Đảm bảo OrderID và ProductID tồn tại
GO

-- Chèn dữ liệu mẫu cho InventoryTransactions
INSERT INTO InventoryTransactions (ProductID, TransactionType, Quantity, Notes, UserID)
SELECT ProductID, TransactionType, Quantity, Notes, UserID
FROM (VALUES
    ('P000001', N'Nhập kho', 100, N'Nhập lô táo Mỹ mới', 'U000001'),
    ('P000002', N'Nhập kho', 200, N'Nhập cam Sành từ Đà Lạt', 'U000001'),
    ('P000003', N'Nhập kho', 350, N'Nhập chuối Ngự', 'U000001'),
    ('P000004', N'Nhập kho', 100, N'Nhập nho xanh Úc', 'U000001'),
    ('P000005', N'Nhập kho', 200, N'Nhập xoài Cát Chu', 'U000001'),
    ('P000001', N'Xuất kho', 50, N'Bán đơn hàng O000001', 'U000001'),
    ('P000002', N'Xuất kho', 30, N'Bán đơn hàng O000002', 'U000002')
) AS Source (ProductID, TransactionType, Quantity, Notes, UserID)
WHERE EXISTS (SELECT 1 FROM Products WHERE ProductID = Source.ProductID)
AND EXISTS (SELECT 1 FROM Users WHERE UserID = Source.UserID); -- Đảm bảo ProductID và UserID tồn tại
GO

-- Create a view for summarized inventory status
IF OBJECT_ID('vw_InventoryStatus', 'V') IS NOT NULL
    DROP VIEW vw_InventoryStatus;
GO
CREATE VIEW vw_InventoryStatus
AS
SELECT 
    p.ProductID,
    p.Name AS ProductName,
    c.CategoryName,
    p.StockQuantity,
    p.Unit,
    p.ExpirationDate,
    CASE 
        WHEN p.ExpirationDate < GETDATE() THEN N'Hết hạn'
        WHEN p.ExpirationDate <= DATEADD(DAY, 7, GETDATE()) THEN N'Sắp hết hạn'
        ELSE N'Tươi'
    END AS Status,
    (p.PurchasePrice * p.StockQuantity) AS TotalValue
FROM Products p
JOIN Categories c ON p.CategoryID = c.CategoryID
WHERE p.StockQuantity > 0;
GO

-- Enhanced sp_GetInventoryTransactions with date range and type filtering
IF OBJECT_ID('sp_GetInventoryTransactions', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetInventoryTransactions;
GO
CREATE PROCEDURE sp_GetInventoryTransactions
    @SearchText NVARCHAR(100) = '',
    @ProductID NVARCHAR(10) = NULL,
    @StartDate DATE = NULL,
    @EndDate DATE = NULL,
    @TransactionType NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        t.TransactionID,
        t.ProductID,
        p.Name AS ProductName,
        t.TransactionType,
        t.Quantity,
        t.TransactionDate,
        t.Notes,
        t.UserID,
        u.FullName AS UserName
    FROM InventoryTransactions t
    JOIN Products p ON t.ProductID = p.ProductID
    JOIN Users u ON t.UserID = u.UserID
    WHERE (@SearchText = '' OR p.Name LIKE '%' + @SearchText + '%' 
        OR t.TransactionType LIKE '%' + @SearchText + '%'
        OR t.Notes LIKE '%' + @SearchText + '%')
        AND (@ProductID IS NULL OR t.ProductID = @ProductID)
        AND (@StartDate IS NULL OR t.TransactionDate >= @StartDate)
        AND (@EndDate IS NULL OR t.TransactionDate <= @EndDate)
        AND (@TransactionType IS NULL OR t.TransactionType = @TransactionType)
    ORDER BY t.TransactionDate DESC;
END
GO

-- Procedure to validate stock availability
IF OBJECT_ID('sp_ValidateStockAvailability', 'P') IS NOT NULL
    DROP PROCEDURE sp_ValidateStockAvailability;
GO
CREATE PROCEDURE sp_ValidateStockAvailability
    @ProductID NVARCHAR(10),
    @Quantity INT,
    @TransactionType NVARCHAR(50),
    @IsValid BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @StockQuantity INT;
    
    SELECT @StockQuantity = StockQuantity 
    FROM Products 
    WHERE ProductID = @ProductID;
    
    IF @TransactionType IN (N'Xuất kho', N'Hủy hàng')
        AND (@StockQuantity IS NULL OR @StockQuantity < @Quantity)
    BEGIN
        SET @IsValid = 0;
    END
    ELSE
    BEGIN
        SET @IsValid = 1;
    END
END
GO

-- Chèn dữ liệu mẫu cho InventoryTransactions để đồng bộ với tất cả sản phẩm
INSERT INTO InventoryTransactions (ProductID, TransactionType, Quantity, Notes, UserID)
SELECT ProductID, TransactionType, Quantity, Notes, UserID
FROM (VALUES
    ('P000006', N'Nhập kho', 250, N'Nhập lô chôm chôm nhãn mới', 'U000001'),
    ('P000007', N'Nhập kho', 300, N'Nhập lô thanh long ruột đỏ mới', 'U000001'),
    ('P000008', N'Nhập kho', 500, N'Nhập lô dưa hấu không hạt mới', 'U000001'),
    ('P000009', N'Nhập kho', 150, N'Nhập lô măng cụt Lái Thiêu mới', 'U000001'),
    ('P000010', N'Nhập kho', 120, N'Nhập lô kiwi vàng mới', 'U000001'),
    ('P000011', N'Nhập kho', 220, N'Nhập lô vải thiều Lục Ngạn mới', 'U000001'),
    ('P000012', N'Nhập kho', 280, N'Nhập lô cam Sành Vinh mới', 'U000001'),
    ('P000013', N'Nhập kho', 130, N'Nhập lô dâu tây Mộc Châu mới', 'U000001'),
    ('P000014', N'Nhập kho', 140, N'Nhập lô lê Hàn Quốc mới', 'U000001'),
    ('P000015', N'Nhập kho', 180, N'Nhập lô bưởi Diễn mới', 'U000001'),
    ('P000016', N'Nhập kho', 90, N'Nhập lô sầu riêng Monthong mới', 'U000001'),
    ('P000017', N'Nhập kho', 250, N'Nhập lô ổi Nữ Hoàng mới', 'U000001'),
    ('P000018', N'Nhập kho', 200, N'Nhập lô mít Thái mới', 'U000001'),
    ('P000019', N'Nhập kho', 230, N'Nhập lô hồng xiêm mới', 'U000001'),
    ('P000020', N'Nhập kho', 80, N'Nhập lô cherry Mỹ mới', 'U000001')
) AS Source (ProductID, TransactionType, Quantity, Notes, UserID)
WHERE EXISTS (SELECT 1 FROM Products WHERE ProductID = Source.ProductID)
  AND EXISTS (SELECT 1 FROM Users WHERE UserID = Source.UserID)
  AND NOT EXISTS (SELECT 1 FROM InventoryTransactions 
                 WHERE ProductID = Source.ProductID 
                 AND TransactionType = Source.TransactionType 
                 AND Notes = Source.Notes); -- Tránh chèn trùng lặp
GO

-- Kiểm tra số lượng tồn kho
UPDATE Products
SET StockQuantity = (
    SELECT COALESCE(SUM(
        CASE 
            WHEN t.TransactionType = N'Nhập kho' THEN t.Quantity
            WHEN t.TransactionType IN (N'Xuất kho', N'Hủy hàng') THEN -t.Quantity
            ELSE 0
        END), 0)
    FROM InventoryTransactions t
    WHERE t.ProductID = Products.ProductID
)
WHERE EXISTS (SELECT 1 FROM InventoryTransactions WHERE ProductID = Products.ProductID);
GO



-- Tạo chỉ mục để tăng tốc truy vấn
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_SupplierID')
    CREATE INDEX IX_Products_SupplierID ON Products(SupplierID); -- Chỉ mục cho SupplierID
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_CategoryID')
    CREATE INDEX IX_Products_CategoryID ON Products(CategoryID); -- Chỉ mục cho CategoryID
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_CustomerID')
    CREATE INDEX IX_Orders_CustomerID ON Orders(CustomerID); -- Chỉ mục cho CustomerID
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_UserID')
    CREATE INDEX IX_Orders_UserID ON Orders(UserID); -- Chỉ mục cho UserID
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OrderDetails_OrderID')
    CREATE INDEX IX_OrderDetails_OrderID ON OrderDetails(OrderID); -- Chỉ mục cho OrderID
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OrderDetails_ProductID')
    CREATE INDEX IX_OrderDetails_ProductID ON OrderDetails(ProductID); -- Chỉ mục cho ProductID
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_InventoryTransactions_ProductID')
    CREATE INDEX IX_InventoryTransactions_ProductID ON InventoryTransactions(ProductID); -- Chỉ mục cho ProductID
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_InventoryTransactions_UserID')
    CREATE INDEX IX_InventoryTransactions_UserID ON InventoryTransactions(UserID); -- Chỉ mục cho UserID
GO

-- Kiểm tra dữ liệu
SELECT * FROM IDSequence; -- Xem dữ liệu IDSequence
SELECT * FROM Suppliers; -- Xem dữ liệu Suppliers
SELECT * FROM Categories; -- Xem dữ liệu Categories
SELECT * FROM Products; -- Xem dữ liệu Products
SELECT * FROM Customers; -- Xem dữ liệu Customers
SELECT * FROM Users; -- Xem dữ liệu Users
SELECT * FROM Orders; -- Xem dữ liệu Orders
SELECT * FROM OrderDetails; -- Xem dữ liệu OrderDetails
SELECT * FROM InventoryTransactions; -- Xem dữ liệu InventoryTransactions
