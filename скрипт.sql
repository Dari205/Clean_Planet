CREATE DATABASE Clean_Planeta
GO
USE Clean_Planeta
GO
-- 1. Таблица партнеров (из Partners_import.xlsx)
CREATE TABLE Partners (
    id INT IDENTITY(1,1) PRIMARY KEY,
    partner_type NVARCHAR(50) NOT NULL,
    name NVARCHAR(100) NOT NULL,
    director NVARCHAR(100) NOT NULL,
    email NVARCHAR(100),
    phone NVARCHAR(20),
    address NVARCHAR(200),
    inn NVARCHAR(20),
    rating INT DEFAULT 0
);

-- 2. Таблица типов услуг (из Service_type_import.xlsx)
CREATE TABLE Service_Types (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(50) NOT NULL,
    complexity_coefficient DECIMAL(10,2) NOT NULL
);

-- 3. Таблица услуг (из Services_import.xlsx)
CREATE TABLE Service (
    id INT IDENTITY(1,1) PRIMARY KEY,
    service_type NVARCHAR(50) NOT NULL,
    name NVARCHAR(100) NOT NULL,
    code NVARCHAR(20) NOT NULL,
    min_partner_price DECIMAL(10,2)
);

-- 4. Таблица типов материалов (из Material_type_import.xlsx)
CREATE TABLE Material_Types (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(50) NOT NULL,
    waste_percentage DECIMAL(5,2) NOT NULL
);

-- 5. Таблица истории услуг (из Partner_services_import.xlsx)
CREATE TABLE Partner_Services (
    id INT IDENTITY(1,1) PRIMARY KEY,
    service_name NVARCHAR(100) NOT NULL,
    partner_name NVARCHAR(100) NOT NULL,
    quantity INT NOT NULL,
    execution_date DATETIME NOT NULL
);


