-- ========================================================
-- Database Creation Script for RP Apartment Management System
-- Based strictly on ER Diagram and Data Dictionary
-- ========================================================

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'RPApartmentDB')
BEGIN
    CREATE DATABASE RPApartmentDB;
END
GO

USE RPApartmentDB;
GO

-- 1. Table: ROOM (ข้อมูลห้องพัก)
IF OBJECT_ID('dbo.RENTAL_PAYMENT', 'U') IS NOT NULL DROP TABLE dbo.RENTAL_PAYMENT;
IF OBJECT_ID('dbo.RENTAL', 'U') IS NOT NULL DROP TABLE dbo.RENTAL;
IF OBJECT_ID('dbo.FACILITY', 'U') IS NOT NULL DROP TABLE dbo.FACILITY;
IF OBJECT_ID('dbo.FACILITY_TYPE', 'U') IS NOT NULL DROP TABLE dbo.FACILITY_TYPE;
IF OBJECT_ID('dbo.USER', 'U') IS NOT NULL DROP TABLE dbo.[USER];
IF OBJECT_ID('dbo.ROOM', 'U') IS NOT NULL DROP TABLE dbo.ROOM;
GO

CREATE TABLE ROOM (
    RoomNo VARCHAR(10) NOT NULL,
    [Floor] INT NOT NULL,
    IsVacant BIT NOT NULL, -- 1: ว่าง (Yes), 0: ไม่ว่าง (No)
    CONSTRAINT PK_ROOM PRIMARY KEY (RoomNo)
);
GO

-- 2. Table: FACILITY_TYPE (ประเภทสิ่งอำนวยความสะดวก)
CREATE TABLE FACILITY_TYPE (
    TypeID VARCHAR(10) NOT NULL,
    TypeName NVARCHAR(100) NOT NULL,
    OtherDetails NVARCHAR(MAX) NULL,
    CONSTRAINT PK_FACILITY_TYPE PRIMARY KEY (TypeID)
);
GO

-- 3. Table: FACILITY (สิ่งอำนวยความสะดวก)
CREATE TABLE FACILITY (
    FacilityID VARCHAR(10) NOT NULL,
    FacilityName NVARCHAR(100) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    [Image] VARCHAR(255) NULL,
    PurchaseDate DATE NULL,
    OtherDetails NVARCHAR(MAX) NULL,
    TypeID VARCHAR(10) NOT NULL,
    RoomNo VARCHAR(10) NULL,
    CONSTRAINT PK_FACILITY PRIMARY KEY (FacilityID),
    CONSTRAINT FK_FACILITY_TYPE FOREIGN KEY (TypeID) REFERENCES FACILITY_TYPE(TypeID) ON UPDATE CASCADE,
    CONSTRAINT FK_FACILITY_ROOM FOREIGN KEY (RoomNo) REFERENCES ROOM(RoomNo) ON UPDATE CASCADE ON DELETE SET NULL
);
GO

-- 4. Table: USER (ผู้เช่า)
CREATE TABLE [USER] (
    UserID VARCHAR(10) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    CitizenID VARCHAR(13) NOT NULL,
    Phone VARCHAR(10) NOT NULL,
    Address NVARCHAR(255) NOT NULL,
    ProfileImage VARCHAR(255) NULL,
    RegisterDate DATE NOT NULL,
    CONSTRAINT PK_USER PRIMARY KEY (UserID)
);
GO

-- 5. Table: RENTAL (การเช่าห้องพัก)
CREATE TABLE RENTAL (
    RentalID VARCHAR(10) NOT NULL,
    RoomNo VARCHAR(10) NOT NULL,
    UserID VARCHAR(10) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NULL,
    CONSTRAINT PK_RENTAL PRIMARY KEY (RentalID),
    CONSTRAINT FK_RENTAL_ROOM FOREIGN KEY (RoomNo) REFERENCES ROOM(RoomNo) ON UPDATE CASCADE,
    CONSTRAINT FK_RENTAL_USER FOREIGN KEY (UserID) REFERENCES [USER](UserID) ON UPDATE CASCADE
);
GO

-- 6. Table: RENTAL_PAYMENT (การชำระค่าเช่าห้อง)
CREATE TABLE RENTAL_PAYMENT (
    RentalID VARCHAR(10) NOT NULL,
    InstallmentNo INT NOT NULL,
    InstallmentMonth INT NOT NULL,
    PaymentYear DATE NOT NULL, -- วันที่ชำระ / ปีที่ชำระ
    AmountPaid DECIMAL(10, 2) NOT NULL,
    CONSTRAINT PK_RENTAL_PAYMENT PRIMARY KEY (RentalID, InstallmentNo),
    CONSTRAINT FK_PAYMENT_RENTAL FOREIGN KEY (RentalID) REFERENCES RENTAL(RentalID) ON UPDATE CASCADE ON DELETE CASCADE
);
GO

-- ========================================================
-- Sample Initial Data for RP Apartment
-- ========================================================

-- ROOMS
INSERT INTO ROOM (RoomNo, [Floor], IsVacant) VALUES
('101', 1, 0),
('102', 1, 1),
('103', 1, 1),
('201', 2, 0),
('202', 2, 1),
('301', 3, 1);

-- FACILITY TYPES
INSERT INTO FACILITY_TYPE (TypeID, TypeName, OtherDetails) VALUES
('FT01', N'ตู้เย็น', N'เครื่องทำความเย็นสำหรับถนอมอาหาร'),
('FT02', N'โทรทัศน์', N'สมาร์ททีวีพร้อมรีโมทคอนโทรล'),
('FT03', N'เครื่องทำน้ำอุ่น', N'เครื่องทำน้ำอุ่นไฟฟ้า'),
('FT04', N'เตียงนอน', N'เตียงนอนพร้อมที่นอนขนาด 5-6 ฟุต'),
('FT05', N'ตู้เสื้อผ้า', N'ตู้เสื้อผ้าบานเปิด 2-3 บาน'),
('FT06', N'โต๊ะทำงาน', N'โต๊ะทำงานไม้พร้อมเก้าอี้');

-- FACILITIES
INSERT INTO FACILITY (FacilityID, FacilityName, Price, [Image], PurchaseDate, OtherDetails, TypeID, RoomNo) VALUES
('F001', N'Samsung Refrigerator 6.5 คิว', 6500.00, '', '2024-01-15', N'ตู้เย็น 2 ประตู สภาพดี', 'FT01', '101'),
('F002', N'LG Smart TV 43 นิ้ว', 8900.00, '', '2024-01-20', N'ความละเอียด 4K', 'FT02', '101'),
('F003', N'Panasonic Water Heater 3500W', 3200.00, '', '2024-02-01', N'ระบบตัดไฟอัตโนมัติ', 'FT03', '101'),
('F004', N'เตียงนอนไม้สัก 6 ฟุต', 9500.00, '', '2023-11-10', N'พร้อมที่นอนสปริง', 'FT04', '101'),
('F005', N'Samsung Refrigerator 6.5 คิว', 6500.00, '', '2024-01-15', N'ตู้เย็น 2 ประตู สภาพดี', 'FT01', '102'),
('F006', N'LG Smart TV 43 นิ้ว', 8900.00, '', '2024-01-20', N'ความละเอียด 4K', 'FT02', '201'),
('F007', N'ตู้เสื้อผ้าไม้ 3 บาน', 5500.00, '', '2023-12-05', N'กระจกเงาด้านหน้า', 'FT05', '201');

-- USERS (TENANTS)
INSERT INTO [USER] (UserID, FirstName, LastName, CitizenID, Phone, Address, ProfileImage, RegisterDate) VALUES
('U001', N'สมชาย', N'สายลม', '1100200300401', '0812345678', N'123/45 ถนนสุขุมวิท แขวงคลองเตย เขตคลองเตย กรุงเทพมหานคร', '', '2024-03-01'),
('U002', N'วิภาดา', N'มีสุข', '1200300400502', '0898765432', N'456/78 ถนนพหลโยธิน แขวงลาดยาว เขตจตุจักร กรุงเทพมหานคร', '', '2024-04-10'),
('U003', N'ณัฐพล', N'ใจดี', '1300400500603', '0865554321', N'88/9 หมู่ 2 ตำบลบางกรวย อำเภอบางกรวย นนทบุรี', '', '2024-05-15');

-- RENTALS
INSERT INTO RENTAL (RentalID, RoomNo, UserID, StartDate, EndDate) VALUES
('R001', '101', 'U001', '2024-03-01', NULL),
('R002', '201', 'U002', '2024-04-10', NULL),
('R003', '102', 'U003', '2024-01-01', '2024-04-01');

-- RENTAL PAYMENTS
INSERT INTO RENTAL_PAYMENT (RentalID, InstallmentNo, InstallmentMonth, PaymentYear, AmountPaid) VALUES
('R001', 1, 3, '2024-03-05', 4500.00),
('R001', 2, 4, '2024-04-05', 4500.00),
('R001', 3, 5, '2024-05-05', 4500.00),
('R002', 1, 4, '2024-04-12', 5000.00),
('R002', 2, 5, '2024-05-10', 5000.00),
('R003', 1, 1, '2024-01-03', 4200.00),
('R003', 2, 2, '2024-02-03', 4200.00),
('R003', 3, 3, '2024-03-03', 4200.00);
GO
