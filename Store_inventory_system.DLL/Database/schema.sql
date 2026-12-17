-- Store inventory database (MySQL 8 / MariaDB 10.5+)
-- The app creates the database and runs this script automatically on start-up.
-- To run it by hand in MySQL Workbench or the mysql client:
--     CREATE DATABASE IF NOT EXISTS store_inventory CHARACTER SET utf8mb4;
--     USE store_inventory;
--     then run this script.

CREATE TABLE IF NOT EXISTS Categories (
    Id          INT           NOT NULL AUTO_INCREMENT,
    Name        VARCHAR(100)  NOT NULL,
    Description VARCHAR(255)  NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (Id),
    CONSTRAINT UQ_Categories_Name UNIQUE (Name),
    CONSTRAINT CK_Categories_Name CHECK (CHAR_LENGTH(TRIM(Name)) > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS Suppliers (
    Id          INT           NOT NULL AUTO_INCREMENT,
    Name        VARCHAR(100)  NOT NULL,
    ContactName VARCHAR(100)  NULL,
    Email       VARCHAR(150)  NULL,
    Phone       VARCHAR(30)   NULL,
    Address     VARCHAR(255)  NULL,
    CONSTRAINT PK_Suppliers PRIMARY KEY (Id),
    CONSTRAINT UQ_Suppliers_Name UNIQUE (Name),
    CONSTRAINT CK_Suppliers_Name CHECK (CHAR_LENGTH(TRIM(Name)) > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS Products (
    Id            INT           NOT NULL AUTO_INCREMENT,
    Name          VARCHAR(100)  NOT NULL,
    Price         DECIMAL(12,2) NOT NULL,
    StockQuantity INT           NOT NULL DEFAULT 0,
    ReorderLevel  INT           NOT NULL DEFAULT 10,
    CategoryId    INT           NULL,
    SupplierId    INT           NULL,
    ExpirationDate DATE         NULL,
    CONSTRAINT PK_Products PRIMARY KEY (Id),
    CONSTRAINT UQ_Products_Name UNIQUE (Name),
    CONSTRAINT CK_Products_Name CHECK (CHAR_LENGTH(TRIM(Name)) > 0),
    CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0),
    CONSTRAINT CK_Products_Reorder CHECK (ReorderLevel >= 0),
    KEY IX_Products_StockQuantity (StockQuantity),
    KEY IX_Products_CategoryId (CategoryId),
    KEY IX_Products_SupplierId (SupplierId),
    KEY IX_Products_ExpirationDate (ExpirationDate),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories (Id) ON DELETE SET NULL,
    CONSTRAINT FK_Products_Suppliers  FOREIGN KEY (SupplierId) REFERENCES Suppliers (Id)  ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Upgrade for databases whose Products table already existed (CREATE TABLE above is then a no-op).
-- Each step runs only if the column / key is missing, so the script stays safe to re-run.
SET @sql = (SELECT IF(COUNT(*) = 0,
    'ALTER TABLE Products ADD COLUMN CategoryId INT NULL',
    'SELECT 1')
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Products' AND COLUMN_NAME = 'CategoryId');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(COUNT(*) = 0,
    'ALTER TABLE Products ADD COLUMN SupplierId INT NULL',
    'SELECT 1')
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Products' AND COLUMN_NAME = 'SupplierId');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(COUNT(*) = 0,
    'ALTER TABLE Products ADD COLUMN ExpirationDate DATE NULL',
    'SELECT 1')
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Products' AND COLUMN_NAME = 'ExpirationDate');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(COUNT(*) = 0,
    'ALTER TABLE Products ADD CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories (Id) ON DELETE SET NULL',
    'SELECT 1')
    FROM information_schema.TABLE_CONSTRAINTS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Products'
      AND CONSTRAINT_NAME = 'FK_Products_Categories' AND CONSTRAINT_TYPE = 'FOREIGN KEY');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(COUNT(*) = 0,
    'ALTER TABLE Products ADD CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierId) REFERENCES Suppliers (Id) ON DELETE SET NULL',
    'SELECT 1')
    FROM information_schema.TABLE_CONSTRAINTS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Products'
      AND CONSTRAINT_NAME = 'FK_Products_Suppliers' AND CONSTRAINT_TYPE = 'FOREIGN KEY');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(COUNT(*) = 0,
    'ALTER TABLE Products ADD KEY IX_Products_ExpirationDate (ExpirationDate)',
    'SELECT 1')
    FROM information_schema.STATISTICS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Products' AND INDEX_NAME = 'IX_Products_ExpirationDate');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

CREATE OR REPLACE VIEW vw_LowStockProducts AS
SELECT Id, Name, Price, StockQuantity, ReorderLevel
FROM   Products
WHERE  StockQuantity <= ReorderLevel
ORDER  BY StockQuantity;

-- Stock movement / audit log: one row for every change to a product's stock.
CREATE TABLE IF NOT EXISTS stock_transactions (
    TransactionId   INT           NOT NULL AUTO_INCREMENT,
    ProductId       INT           NOT NULL,
    ProductName     VARCHAR(100)  NOT NULL,
    `Type`          ENUM('Restock', 'Sale', 'Adjustment', 'Return') NOT NULL,
    QuantityChanged INT           NOT NULL,
    `Timestamp`     DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),   -- stored in UTC
    CONSTRAINT PK_StockTransactions PRIMARY KEY (TransactionId),
    CONSTRAINT CK_StockTransactions_Quantity CHECK (QuantityChanged <> 0),
    KEY IX_StockTransactions_Product (ProductId, `Timestamp`),
    KEY IX_StockTransactions_Timestamp (`Timestamp`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- User accounts for login & role-based access (Admin / Staff).
-- Passwords are stored as SHA-256 hex hashes, never plain text.
CREATE TABLE IF NOT EXISTS Users (
    Id           INT                NOT NULL AUTO_INCREMENT,
    Username     VARCHAR(50)        NOT NULL,
    PasswordHash VARCHAR(128)       NOT NULL,
    Role         ENUM('Admin', 'Staff') NOT NULL DEFAULT 'Staff',
    CreatedAt    DATETIME           NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CONSTRAINT PK_Users PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Username UNIQUE (Username)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Default accounts created on first run (if they don't already exist):
--   admin / admin123  (Role: Admin)
--   staff / staff123  (Role: Staff)
INSERT IGNORE INTO Users (Username, PasswordHash, Role)
VALUES
    ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin'),
    ('staff', '10176e7b7b24d317acfcf8d2064cfd2f24e154f7b5a96603077d5ef813d6a6b6', 'Staff');
