-- =====================================================================
-- Database Name : MotorcycleDB (Motorcycle Sales and Inventory System)
-- Author        : Jon Rohnbert Biong (BSIT-3D)
-- Business      : WARDOS AUTOMOT
-- Target DBMS   : Microsoft SQL Server (SSMS)
-- Description   : Creates the database, the five tables from SQLQuery1.sql
--                 (structure unchanged) and inserts starter data.
--                 Safe to run more than once: existing tables and data are kept.
-- Default logins: admin / admin123   (Admin)
--                 cashier / cashier123 (Staff)
-- =====================================================================

IF DB_ID('MotorcycleDB') IS NULL
    CREATE DATABASE MotorcycleDB;
GO

USE MotorcycleDB;
GO

-- =====================================================================
-- 1. TABLE: USERS
-- =====================================================================
IF OBJECT_ID('dbo.USERS', 'U') IS NULL
CREATE TABLE USERS (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Role VARCHAR(20) NOT NULL
);
GO

-- =====================================================================
-- 2. TABLE: CATEGORIES
-- =====================================================================
IF OBJECT_ID('dbo.CATEGORIES', 'U') IS NULL
CREATE TABLE CATEGORIES (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName VARCHAR(50) NOT NULL UNIQUE
);
GO

-- =====================================================================
-- 3. TABLE: PRODUCTS
-- =====================================================================
IF OBJECT_ID('dbo.PRODUCTS', 'U') IS NULL
CREATE TABLE PRODUCTS (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryID INT NOT NULL,
    ProductName VARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    Stock INT NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    CONSTRAINT FK_PRODUCTS_CATEGORIES FOREIGN KEY (CategoryID)
        REFERENCES CATEGORIES(CategoryID)
);
GO

-- =====================================================================
-- 4. TABLE: ORDERS
-- =====================================================================
IF OBJECT_ID('dbo.ORDERS', 'U') IS NULL
CREATE TABLE ORDERS (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(10,2) NOT NULL CHECK (TotalAmount >= 0),
    CONSTRAINT FK_ORDERS_USERS FOREIGN KEY (UserID)
        REFERENCES USERS(UserID)
);
GO

-- =====================================================================
-- 5. TABLE: ORDER_DETAILS
-- =====================================================================
IF OBJECT_ID('dbo.ORDER_DETAILS', 'U') IS NULL
CREATE TABLE ORDER_DETAILS (
    OrderDetailID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    Subtotal DECIMAL(10,2) NOT NULL CHECK (Subtotal >= 0),
    CONSTRAINT FK_ORDER_DETAILS_ORDERS FOREIGN KEY (OrderID)
        REFERENCES ORDERS(OrderID),
    CONSTRAINT FK_ORDER_DETAILS_PRODUCTS FOREIGN KEY (ProductID)
        REFERENCES PRODUCTS(ProductID)
);
GO

-- =====================================================================
-- STARTER DATA (inserted only when the table is empty)
-- Passwords are stored as SHA-256 hashes, never as plain text.
-- =====================================================================
IF NOT EXISTS (SELECT 1 FROM USERS)
BEGIN
    INSERT INTO USERS (Username, Password, FullName, Role) VALUES
    ('admin',   '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'System Administrator', 'Admin'),
    ('cashier', 'b4c94003c562bb0d89535eca77f07284fe560fd48a7cc1ed99f0a56263d616ba', 'Sample Cashier', 'Staff');
END
GO

IF NOT EXISTS (SELECT 1 FROM CATEGORIES)
BEGIN
    INSERT INTO CATEGORIES (CategoryName) VALUES
    ('Scooter'), ('Underbone'), ('Sport Bike'),
    ('Parts and Accessories'), ('Helmets and Gear'), ('Oils and Lubricants');
END
GO

IF NOT EXISTS (SELECT 1 FROM PRODUCTS)
BEGIN
    INSERT INTO PRODUCTS (CategoryID, ProductName, Price, Stock)
    SELECT c.CategoryID, v.ProductName, v.Price, v.Stock
    FROM (VALUES
        ('Scooter',               'Honda Click 160',             118900.00, 8),
        ('Scooter',               'Yamaha Aerox 155',            149900.00, 5),
        ('Scooter',               'Suzuki Burgman Street 125',    99900.00, 4),
        ('Underbone',             'Honda TMX 125 Alpha',          56900.00, 10),
        ('Underbone',             'Yamaha Sniper 155',           139900.00, 6),
        ('Underbone',             'Suzuki Raider R150',          108900.00, 3),
        ('Sport Bike',            'Honda CBR150R',               168900.00, 3),
        ('Sport Bike',            'Yamaha YZF-R15M',             247000.00, 2),
        ('Sport Bike',            'Kawasaki Ninja 400',          399000.00, 1),
        ('Parts and Accessories', 'Front Brake Pad Set',            450.00, 40),
        ('Parts and Accessories', 'Drive Belt',                    1250.00, 15),
        ('Parts and Accessories', 'Spark Plug',                     180.00, 60),
        ('Parts and Accessories', 'Chain and Sprocket Kit',        1850.00, 4),
        ('Helmets and Gear',      'Half-Face Helmet',              1450.00, 25),
        ('Helmets and Gear',      'Full-Face Helmet',              3200.00, 12),
        ('Helmets and Gear',      'Riding Gloves',                  650.00, 20),
        ('Oils and Lubricants',   'Engine Oil 4T 1L',               550.00, 50),
        ('Oils and Lubricants',   'Gear Oil 120ml',                 120.00, 70),
        ('Oils and Lubricants',   'Chain Lube 300ml',               320.00, 30)
    ) AS v(CategoryName, ProductName, Price, Stock)
    INNER JOIN CATEGORIES c ON c.CategoryName = v.CategoryName;
END
GO
