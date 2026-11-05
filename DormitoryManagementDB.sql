/*
 DormitoryManagementDB — SQL Server Database First
 Execute in SQL Server Management Studio on the intended SQL Server instance.
 Designed for a new/empty database; rerunnable for the same schema and seed data.
 Do not mix with an existing incompatible dbo.Rooms table.
*/
IF DB_ID(N'DormitoryManagementDB') IS NULL
BEGIN
    CREATE DATABASE DormitoryManagementDB;
END;
GO
USE DormitoryManagementDB;
GO

-- 1. Buildings: dormitory buildings/blocks
IF OBJECT_ID(N'dbo.Buildings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Buildings (
        BuildingId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Buildings PRIMARY KEY,
        BuildingCode VARCHAR(10) NOT NULL CONSTRAINT UQ_Buildings_BuildingCode UNIQUE,
        BuildingName NVARCHAR(100) NOT NULL,
        Address NVARCHAR(255) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Buildings_IsActive DEFAULT (1)
    );
END;
GO

-- 2. Rooms: occupancy is calculated from active assignments, not stored here.
IF OBJECT_ID(N'dbo.Rooms', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Rooms (
        RoomId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Rooms PRIMARY KEY,
        BuildingId INT NOT NULL,
        RoomNumber VARCHAR(20) NOT NULL CONSTRAINT UQ_Rooms_RoomNumber UNIQUE,
        FloorNumber INT NOT NULL,
        Capacity INT NOT NULL,
        MonthlyFee DECIMAL(18,2) NOT NULL CONSTRAINT DF_Rooms_MonthlyFee DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Rooms_IsActive DEFAULT (1),
        CONSTRAINT FK_Rooms_Buildings FOREIGN KEY (BuildingId) REFERENCES dbo.Buildings(BuildingId),
        CONSTRAINT CK_Rooms_FloorNumber CHECK (FloorNumber >= 0),
        CONSTRAINT CK_Rooms_Capacity CHECK (Capacity > 0),
        CONSTRAINT CK_Rooms_MonthlyFee CHECK (MonthlyFee >= 0)
    );
END;
GO

-- 3. Students
IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        StudentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
        StudentCode VARCHAR(20) NOT NULL CONSTRAINT UQ_Students_StudentCode UNIQUE,
        FullName NVARCHAR(100) NOT NULL,
        DateOfBirth DATE NULL,
        Gender VARCHAR(10) NOT NULL,
        Phone VARCHAR(20) NULL,
        Email VARCHAR(255) NULL,
        Faculty NVARCHAR(100) NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Students_CreatedAt DEFAULT (SYSDATETIME()),
        IsActive BIT NOT NULL CONSTRAINT DF_Students_IsActive DEFAULT (1),
        CONSTRAINT CK_Students_Gender CHECK (Gender IN ('Male', 'Female', 'Other'))
    );
END;
GO

-- 4. RoomAssignments: a student can have only one currently active room.
IF OBJECT_ID(N'dbo.RoomAssignments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RoomAssignments (
        AssignmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RoomAssignments PRIMARY KEY,
        StudentId INT NOT NULL,
        RoomId INT NOT NULL,
        AssignedDate DATE NOT NULL CONSTRAINT DF_RoomAssignments_AssignedDate DEFAULT (CONVERT(date, GETDATE())),
        EndDate DATE NULL,
        Notes NVARCHAR(500) NULL,
        CONSTRAINT FK_RoomAssignments_Students FOREIGN KEY (StudentId) REFERENCES dbo.Students(StudentId),
        CONSTRAINT FK_RoomAssignments_Rooms FOREIGN KEY (RoomId) REFERENCES dbo.Rooms(RoomId),
        CONSTRAINT CK_RoomAssignments_Dates CHECK (EndDate IS NULL OR EndDate >= AssignedDate)
    );
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.RoomAssignments') AND name=N'UX_RoomAssignments_ActiveStudent')
    CREATE UNIQUE INDEX UX_RoomAssignments_ActiveStudent
        ON dbo.RoomAssignments(StudentId) WHERE EndDate IS NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.RoomAssignments') AND name=N'IX_RoomAssignments_ActiveRoom')
    CREATE INDEX IX_RoomAssignments_ActiveRoom
        ON dbo.RoomAssignments(RoomId) WHERE EndDate IS NULL;
GO

-- 5. Contracts, associated with an assignment
IF OBJECT_ID(N'dbo.Contracts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Contracts (
        ContractId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Contracts PRIMARY KEY,
        ContractNumber VARCHAR(30) NOT NULL CONSTRAINT UQ_Contracts_Number UNIQUE,
        AssignmentId INT NOT NULL,
        StartDate DATE NOT NULL,
        EndDate DATE NOT NULL,
        SignedDate DATE NOT NULL CONSTRAINT DF_Contracts_SignedDate DEFAULT (CONVERT(date, GETDATE())),
        Deposit DECIMAL(18,2) NOT NULL CONSTRAINT DF_Contracts_Deposit DEFAULT (0),
        Status VARCHAR(12) NOT NULL CONSTRAINT DF_Contracts_Status DEFAULT ('Active'),
        CONSTRAINT FK_Contracts_Assignments FOREIGN KEY (AssignmentId) REFERENCES dbo.RoomAssignments(AssignmentId),
        CONSTRAINT CK_Contracts_Dates CHECK (EndDate >= StartDate),
        CONSTRAINT CK_Contracts_Deposit CHECK (Deposit >= 0),
        CONSTRAINT CK_Contracts_Status CHECK (Status IN ('Draft','Active','Expired','Cancelled'))
    );
END;
GO

-- 6. Invoices, one invoice per assignment and billing month
IF OBJECT_ID(N'dbo.Invoices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Invoices (
        InvoiceId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Invoices PRIMARY KEY,
        AssignmentId INT NOT NULL,
        BillingMonth DATE NOT NULL,
        RoomFee DECIMAL(18,2) NOT NULL,
        ElectricityFee DECIMAL(18,2) NOT NULL CONSTRAINT DF_Invoices_Electricity DEFAULT (0),
        WaterFee DECIMAL(18,2) NOT NULL CONSTRAINT DF_Invoices_Water DEFAULT (0),
        OtherFee DECIMAL(18,2) NOT NULL CONSTRAINT DF_Invoices_Other DEFAULT (0),
        TotalAmount AS (RoomFee + ElectricityFee + WaterFee + OtherFee) PERSISTED,
        DueDate DATE NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Invoices_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT FK_Invoices_Assignments FOREIGN KEY (AssignmentId) REFERENCES dbo.RoomAssignments(AssignmentId),
        CONSTRAINT UQ_Invoices_AssignmentMonth UNIQUE (AssignmentId,BillingMonth),
        CONSTRAINT CK_Invoices_Month CHECK (DAY(BillingMonth)=1),
        CONSTRAINT CK_Invoices_Fees CHECK (RoomFee >= 0 AND ElectricityFee >= 0 AND WaterFee >= 0 AND OtherFee >= 0),
        CONSTRAINT CK_Invoices_Due CHECK (DueDate >= BillingMonth)
    );
END;
GO

-- 7. Payments: multiple partial payments per invoice supported
IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments (
        PaymentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payments PRIMARY KEY,
        InvoiceId INT NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        PaidAt DATETIME2 NOT NULL CONSTRAINT DF_Payments_PaidAt DEFAULT (SYSDATETIME()),
        PaymentMethod VARCHAR(20) NOT NULL,
        ReferenceNumber VARCHAR(100) NULL,
        CONSTRAINT FK_Payments_Invoices FOREIGN KEY (InvoiceId) REFERENCES dbo.Invoices(InvoiceId),
        CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
        CONSTRAINT CK_Payments_Method CHECK (PaymentMethod IN ('Cash','BankTransfer','Card'))
    );
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Payments') AND name=N'IX_Payments_InvoiceId')
    CREATE INDEX IX_Payments_InvoiceId ON dbo.Payments(InvoiceId);
GO

-- Capacity validation when assignments change. The row lock serializes assignments into each room.
CREATE OR ALTER TRIGGER dbo.TR_RoomAssignments_EnforceCapacity
ON dbo.RoomAssignments
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Hold room locks until transaction completion; all room assignment writers pass this trigger.
    DECLARE @lockedRooms INT;
    SELECT @lockedRooms = COUNT(*)
    FROM dbo.Rooms WITH (UPDLOCK, HOLDLOCK)
    WHERE RoomId IN (SELECT RoomId FROM inserted);

    IF EXISTS (
        SELECT 1
        FROM dbo.Rooms r
        JOIN (SELECT DISTINCT RoomId FROM inserted) affected ON affected.RoomId = r.RoomId
        WHERE r.IsActive = 0
          AND EXISTS (SELECT 1 FROM dbo.RoomAssignments a WHERE a.RoomId = r.RoomId AND a.EndDate IS NULL)
    )
    BEGIN
        THROW 50001, N'Cannot assign students to an inactive room.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM dbo.Rooms r
        JOIN (SELECT DISTINCT RoomId FROM inserted) affected ON affected.RoomId = r.RoomId
        CROSS APPLY (
            SELECT COUNT(*) AS Occupants
            FROM dbo.RoomAssignments a
            WHERE a.RoomId = r.RoomId AND a.EndDate IS NULL
        ) x
        WHERE x.Occupants > r.Capacity
    )
    BEGIN
        THROW 50002, N'Room capacity exceeded.', 1;
    END;
END;
GO

-- Prevent reducing room capacity below current occupancy and disabling an occupied room.
CREATE OR ALTER TRIGGER dbo.TR_Rooms_ValidateCapacity
ON dbo.Rooms
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        CROSS APPLY (
            SELECT COUNT(*) AS Occupants
            FROM dbo.RoomAssignments a
            WHERE a.RoomId = i.RoomId AND a.EndDate IS NULL
        ) x
        WHERE x.Occupants > i.Capacity OR (i.IsActive = 0 AND x.Occupants > 0)
    )
    BEGIN
        THROW 50003, N'Cannot reduce room capacity below occupancy or deactivate occupied room.', 1;
    END;
END;
GO

-- View for WPF Room Management DataGrid and status cards.
CREATE OR ALTER VIEW dbo.vw_RoomOccupancy
AS
SELECT
    r.RoomId,
    r.RoomNumber,
    b.BuildingCode,
    r.FloorNumber,
    r.Capacity,
    COUNT(a.AssignmentId) AS CurrentOccupants,
    CASE WHEN COUNT(a.AssignmentId) >= r.Capacity THEN 'Full' ELSE 'Available' END AS Status,
    r.MonthlyFee,
    r.IsActive
FROM dbo.Rooms r
JOIN dbo.Buildings b ON b.BuildingId = r.BuildingId
LEFT JOIN dbo.RoomAssignments a ON a.RoomId = r.RoomId AND a.EndDate IS NULL
GROUP BY r.RoomId,r.RoomNumber,b.BuildingCode,r.FloorNumber,r.Capacity,r.MonthlyFee,r.IsActive;
GO
CREATE OR ALTER VIEW dbo.vw_RoomStatistics
AS
SELECT
    COUNT(*) AS TotalRooms,
    COALESCE(SUM(CASE WHEN Status = 'Available' THEN 1 ELSE 0 END),0) AS AvailableRooms,
    COALESCE(SUM(CASE WHEN Status = 'Full' THEN 1 ELSE 0 END),0) AS FullRooms
FROM dbo.vw_RoomOccupancy
WHERE IsActive = 1;
GO

CREATE OR ALTER VIEW dbo.vw_InvoiceBalances
AS
SELECT i.InvoiceId, i.AssignmentId, i.BillingMonth, i.TotalAmount,
       COALESCE(p.PaidAmount,CONVERT(DECIMAL(18,2),0)) AS PaidAmount,
       i.TotalAmount - COALESCE(p.PaidAmount,CONVERT(DECIMAL(18,2),0)) AS Balance,
       CASE WHEN COALESCE(p.PaidAmount,0) >= i.TotalAmount THEN 'Paid'
            WHEN i.DueDate < CONVERT(date,GETDATE()) THEN 'Overdue'
            ELSE 'Unpaid' END AS PaymentStatus
FROM dbo.Invoices i
OUTER APPLY (SELECT SUM(Amount) AS PaidAmount FROM dbo.Payments WHERE InvoiceId = i.InvoiceId) p;
GO

-- Seed basic rooms and students; idempotent by business key.
IF NOT EXISTS (SELECT 1 FROM dbo.Buildings WHERE BuildingCode='A')
    INSERT INTO dbo.Buildings(BuildingCode,BuildingName,Address)
    VALUES ('A',N'Building A',N'Dormitory Campus');
IF NOT EXISTS (SELECT 1 FROM dbo.Buildings WHERE BuildingCode='B')
    INSERT INTO dbo.Buildings(BuildingCode,BuildingName,Address)
    VALUES ('B',N'Building B',N'Dormitory Campus');
GO
INSERT INTO dbo.Rooms(BuildingId,RoomNumber,FloorNumber,Capacity,MonthlyFee)
SELECT b.BuildingId, s.RoomNumber, s.FloorNumber, s.Capacity, s.MonthlyFee
FROM (VALUES ('A','A101',1,4,450000.00),('A','A102',1,4,450000.00),('B','B201',2,6,500000.00)) s(BuildingCode,RoomNumber,FloorNumber,Capacity,MonthlyFee)
JOIN dbo.Buildings b ON b.BuildingCode=s.BuildingCode
WHERE NOT EXISTS (SELECT 1 FROM dbo.Rooms r WHERE r.RoomNumber=s.RoomNumber);
GO
INSERT INTO dbo.Students(StudentCode,FullName,Gender,Faculty)
SELECT s.StudentCode,s.FullName,s.Gender,s.Faculty
FROM (VALUES
('SV001',N'Nguyễn Văn An','Male',N'Công nghệ thông tin'),
('SV002',N'Trần Minh Anh','Female',N'Công nghệ thông tin'),
('SV003',N'Lê Đức Bình','Male',N'Kinh tế'),
('SV004',N'Phạm Quốc Cường','Male',N'Công nghệ thông tin'),
('SV005',N'Hoàng Thu Hà','Female',N'Kinh tế'),
('SV006',N'Đỗ Thanh Huyền','Female',N'Ngoại ngữ'),
('SV007',N'Vũ Trung Kiên','Male',N'Công nghệ thông tin'),
('SV008',N'Bùi Khánh Linh','Female',N'Ngoại ngữ'),
('SV009',N'Ngô Việt Nam','Male',N'Kinh tế')) s(StudentCode,FullName,Gender,Faculty)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Students st WHERE st.StudentCode=s.StudentCode);
GO
INSERT INTO dbo.RoomAssignments(StudentId,RoomId,AssignedDate)
SELECT st.StudentId,r.RoomId,CONVERT(date,'2026-09-01')
FROM (VALUES
('SV001','A101'),('SV002','A101'),
('SV003','A102'),('SV004','A102'),('SV005','A102'),('SV006','A102'),
('SV007','B201'),('SV008','B201'),('SV009','B201')) s(StudentCode,RoomNumber)
JOIN dbo.Students st ON st.StudentCode=s.StudentCode
JOIN dbo.Rooms r ON r.RoomNumber=s.RoomNumber
WHERE NOT EXISTS (SELECT 1 FROM dbo.RoomAssignments a WHERE a.StudentId=st.StudentId AND a.EndDate IS NULL);
GO
-- One example contract, invoice and partial payment.
IF NOT EXISTS (SELECT 1 FROM dbo.Contracts WHERE ContractNumber='HD-2026-001')
BEGIN
    INSERT INTO dbo.Contracts(ContractNumber,AssignmentId,StartDate,EndDate,Deposit,Status)
    SELECT 'HD-2026-001',a.AssignmentId,'2026-09-01','2027-06-30',500000,'Active'
    FROM dbo.RoomAssignments a
    JOIN dbo.Students st ON st.StudentId=a.StudentId
    WHERE st.StudentCode='SV001' AND a.EndDate IS NULL;
END;
GO
IF NOT EXISTS (
    SELECT 1 FROM dbo.Invoices i
    JOIN dbo.RoomAssignments a ON a.AssignmentId=i.AssignmentId
    JOIN dbo.Students s ON s.StudentId=a.StudentId
    WHERE s.StudentCode='SV001' AND i.BillingMonth='2026-11-01'
)
BEGIN
    INSERT INTO dbo.Invoices(AssignmentId,BillingMonth,RoomFee,ElectricityFee,WaterFee,OtherFee,DueDate)
    SELECT a.AssignmentId,'2026-11-01',450000,35000,25000,0,'2026-11-15'
    FROM dbo.RoomAssignments a
    JOIN dbo.Students st ON st.StudentId=a.StudentId
    WHERE st.StudentCode='SV001' AND a.EndDate IS NULL;
END;
GO
IF NOT EXISTS (
    SELECT 1 FROM dbo.Payments p
    JOIN dbo.Invoices i ON i.InvoiceId=p.InvoiceId
    JOIN dbo.RoomAssignments a ON a.AssignmentId=i.AssignmentId
    JOIN dbo.Students st ON st.StudentId=a.StudentId
    WHERE st.StudentCode='SV001' AND i.BillingMonth='2026-11-01'
)
BEGIN
    INSERT INTO dbo.Payments(InvoiceId,Amount,PaymentMethod,ReferenceNumber)
    SELECT i.InvoiceId,200000,'BankTransfer','DEMO-PAY-001'
    FROM dbo.Invoices i
    JOIN dbo.RoomAssignments a ON a.AssignmentId=i.AssignmentId
    JOIN dbo.Students st ON st.StudentId=a.StudentId
    WHERE st.StudentCode='SV001' AND i.BillingMonth='2026-11-01';
END;
GO

-- Sanity checks
SELECT * FROM dbo.vw_RoomOccupancy ORDER BY RoomNumber;
SELECT * FROM dbo.vw_RoomStatistics;
SELECT * FROM dbo.vw_InvoiceBalances;
GO
