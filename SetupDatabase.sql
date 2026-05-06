-- =============================================
-- Question (c): Create the ProductsDB database
-- and Products table for the WinForms application
-- =============================================

-- Step 1: Create the database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ProductsDB')
BEGIN
    CREATE DATABASE ProductsDB;
    PRINT 'Database ProductsDB created successfully.';
END
ELSE
    PRINT 'Database ProductsDB already exists.';
GO

-- Step 2: Switch to the new database
USE ProductsDB;
GO

-- Step 3: Create the Products table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'Products')
BEGIN
    CREATE TABLE Products
    (
        ProductID   INT PRIMARY KEY IDENTITY(1,1),
        ProductName NVARCHAR(100)  NOT NULL,
        Price       DECIMAL(10, 2) NOT NULL,
        Quantity    INT            NOT NULL
    );
    PRINT 'Table Products created successfully.';
END
ELSE
    PRINT 'Table Products already exists.';
GO

-- Step 4: Insert sample data
INSERT INTO Products (ProductName, Price, Quantity) VALUES
('Laptop',          75000.00,  10),
('Smartphone',      45000.00,  25),
('Wireless Mouse',     1500.00,  50),
('Keyboard',           2500.00,  40),
('Monitor',        35000.00,  15),
('USB Cable',           500.00, 100),
('Headphones',       8500.00,  30),
('External SSD',    12000.00,  20),
('Webcam',           4500.00,  35),
('Printer',         22000.00,  12);
GO

PRINT 'Sample data inserted into Products table.';
GO
