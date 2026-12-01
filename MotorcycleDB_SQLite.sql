-- =====================================================================
-- Database Name : MotorcycleDB (Motorcycle Sales and Inventory System)
-- Author        : Jon Rohnbert Biong (BSIT-3D)
-- Business      : WARDOS AUTOMOT
-- Target DBMS   : SQLite 3
-- Description   : SQLite version of the five tables from SQLQuery1.sql
--                 (same columns, keys and CHECK rules) plus starter data.
-- Default logins: admin / admin123 (Admin), cashier / cashier123 (Staff)
-- =====================================================================
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS USERS (
    UserID    INTEGER PRIMARY KEY AUTOINCREMENT,
    Username  VARCHAR(50)  NOT NULL UNIQUE,
    Password  VARCHAR(255) NOT NULL,
    FullName  VARCHAR(100) NOT NULL,
    Role      VARCHAR(20)  NOT NULL
);

CREATE TABLE IF NOT EXISTS CATEGORIES (
    CategoryID   INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryName VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS PRODUCTS (
    ProductID   INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryID  INTEGER NOT NULL,
    ProductName VARCHAR(100) NOT NULL,
    Price       DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    Stock       INTEGER NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    CONSTRAINT FK_PRODUCTS_CATEGORIES FOREIGN KEY (CategoryID)
        REFERENCES CATEGORIES(CategoryID)
);

CREATE TABLE IF NOT EXISTS ORDERS (
    OrderID     INTEGER PRIMARY KEY AUTOINCREMENT,
    UserID      INTEGER NOT NULL,
    OrderDate   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TotalAmount DECIMAL(10,2) NOT NULL CHECK (TotalAmount >= 0),
    CONSTRAINT FK_ORDERS_USERS FOREIGN KEY (UserID)
        REFERENCES USERS(UserID)
);

CREATE TABLE IF NOT EXISTS ORDER_DETAILS (
    OrderDetailID INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderID       INTEGER NOT NULL,
    ProductID     INTEGER NOT NULL,
    Quantity      INTEGER NOT NULL CHECK (Quantity > 0),
    Subtotal      DECIMAL(10,2) NOT NULL CHECK (Subtotal >= 0),
    CONSTRAINT FK_ORDER_DETAILS_ORDERS   FOREIGN KEY (OrderID)   REFERENCES ORDERS(OrderID),
    CONSTRAINT FK_ORDER_DETAILS_PRODUCTS FOREIGN KEY (ProductID) REFERENCES PRODUCTS(ProductID)
);

-- Starter data (passwords are SHA-256 hashes)
INSERT OR IGNORE INTO USERS (Username, Password, FullName, Role) VALUES
 ('admin',   '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'System Administrator', 'Admin'),
 ('cashier', 'b4c94003c562bb0d89535eca77f07284fe560fd48a7cc1ed99f0a56263d616ba', 'Sample Cashier', 'Staff');

INSERT OR IGNORE INTO CATEGORIES (CategoryName) VALUES
 ('Scooter'), ('Underbone'), ('Sport Bike'),
 ('Parts and Accessories'), ('Helmets and Gear'), ('Oils and Lubricants');

INSERT INTO PRODUCTS (CategoryID, ProductName, Price, Stock)
SELECT c.CategoryID, v.ProductName, v.Price, v.Stock
FROM (
  SELECT 'Scooter' AS CategoryName, 'Honda Click 160' AS ProductName, 118900.00 AS Price, 8 AS Stock
  UNION ALL SELECT 'Scooter','Yamaha Aerox 155',149900.00,5
  UNION ALL SELECT 'Scooter','Suzuki Burgman Street 125',99900.00,4
  UNION ALL SELECT 'Underbone','Honda TMX 125 Alpha',56900.00,10
  UNION ALL SELECT 'Underbone','Yamaha Sniper 155',139900.00,6
  UNION ALL SELECT 'Underbone','Suzuki Raider R150',108900.00,3
  UNION ALL SELECT 'Sport Bike','Honda CBR150R',168900.00,3
  UNION ALL SELECT 'Sport Bike','Yamaha YZF-R15M',247000.00,2
  UNION ALL SELECT 'Sport Bike','Kawasaki Ninja 400',399000.00,1
  UNION ALL SELECT 'Parts and Accessories','Front Brake Pad Set',450.00,40
  UNION ALL SELECT 'Parts and Accessories','Drive Belt',1250.00,15
  UNION ALL SELECT 'Parts and Accessories','Spark Plug',180.00,60
  UNION ALL SELECT 'Parts and Accessories','Chain and Sprocket Kit',1850.00,4
  UNION ALL SELECT 'Helmets and Gear','Half-Face Helmet',1450.00,25
  UNION ALL SELECT 'Helmets and Gear','Full-Face Helmet',3200.00,12
  UNION ALL SELECT 'Helmets and Gear','Riding Gloves',650.00,20
  UNION ALL SELECT 'Oils and Lubricants','Engine Oil 4T 1L',550.00,50
  UNION ALL SELECT 'Oils and Lubricants','Gear Oil 120ml',120.00,70
  UNION ALL SELECT 'Oils and Lubricants','Chain Lube 300ml',320.00,30
) AS v
JOIN CATEGORIES c ON c.CategoryName = v.CategoryName
WHERE NOT EXISTS (SELECT 1 FROM PRODUCTS);
