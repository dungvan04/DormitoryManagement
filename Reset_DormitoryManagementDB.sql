/*
RESET FULL DATABASE - DormitoryManagementDB
CAUTION: This permanently deletes all existing objects and data in DormitoryManagementDB.
It does NOT delete DormitoryManagementSingleBuildingDB or other databases.
Run on the correct SQL Server instance after taking a backup if needed.
Creates 3 tables, 2 views, 20 rooms, 60 synthetic students, and 52 active assignments.
*/
USE master;
GO
IF DB_ID(N'DormitoryManagementDB') IS NOT NULL
BEGIN
    ALTER DATABASE DormitoryManagementDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE DormitoryManagementDB;
END;
GO
CREATE DATABASE DormitoryManagementDB;
GO
USE DormitoryManagementDB;
GO

-- RoomId auto-generated as identity and remains stable even after deletes.
IF OBJECT_ID(N'dbo.Rooms', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Rooms (
        RoomId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Rooms PRIMARY KEY,
        RoomNumber VARCHAR(20) NOT NULL,
        Capacity INT NOT NULL,
        CONSTRAINT UQ_Rooms_RoomNumber UNIQUE(RoomNumber),
        CONSTRAINT CK_Rooms_Capacity CHECK(Capacity BETWEEN 1 AND 20)
    );
END;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        StudentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
        StudentCode VARCHAR(20) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        Gender NVARCHAR(10) NOT NULL,
        DateOfBirth DATE NULL,
        Phone VARCHAR(15) NULL,
        Email VARCHAR(120) NULL,
        ClassName NVARCHAR(30) NULL,
        Major NVARCHAR(100) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Students_IsActive DEFAULT(1),
        CONSTRAINT UQ_Students_StudentCode UNIQUE(StudentCode),
        CONSTRAINT CK_Students_Gender CHECK (Gender IN (N'Nam', N'Nữ', N'Khác'))
    );
END;
GO

IF OBJECT_ID(N'dbo.RoomAssignments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RoomAssignments (
        AssignmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RoomAssignments PRIMARY KEY,
        StudentId INT NOT NULL,
        RoomId INT NOT NULL,
        AssignedDate DATE NOT NULL CONSTRAINT DF_RoomAssignments_AssignedDate DEFAULT(CONVERT(date, GETDATE())),
        EndDate DATE NULL,
        Notes NVARCHAR(200) NULL,
        CONSTRAINT FK_RoomAssignments_Students FOREIGN KEY(StudentId) REFERENCES dbo.Students(StudentId),
        CONSTRAINT FK_RoomAssignments_Rooms FOREIGN KEY(RoomId) REFERENCES dbo.Rooms(RoomId),
        CONSTRAINT CK_RoomAssignments_Dates CHECK (EndDate IS NULL OR EndDate >= AssignedDate)
    );
END;
GO

-- A student can have at most one active room assignment.
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.RoomAssignments') AND name = N'UX_RoomAssignments_Student_Active'
)
BEGIN
    CREATE UNIQUE INDEX UX_RoomAssignments_Student_Active
        ON dbo.RoomAssignments(StudentId) WHERE EndDate IS NULL;
END;
GO

-- Demo-level capacity enforcement. Lock affected rooms while checking occupancy.
CREATE OR ALTER TRIGGER dbo.TR_RoomAssignments_CheckCapacity
ON dbo.RoomAssignments
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM dbo.Rooms r WITH (UPDLOCK, HOLDLOCK)
        WHERE r.RoomId IN (SELECT RoomId FROM inserted)
          AND (
              SELECT COUNT(*) FROM dbo.RoomAssignments a
              WHERE a.RoomId = r.RoomId AND a.EndDate IS NULL
          ) > r.Capacity
    )
    BEGIN
        RAISERROR(N'Phòng đã đủ chỗ: không thể phân thêm sinh viên.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_Rooms_CheckCapacityOnUpdate
ON dbo.Rooms
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(Capacity) AND EXISTS (
        SELECT 1 FROM inserted r
        WHERE (SELECT COUNT(*) FROM dbo.RoomAssignments a
               WHERE a.RoomId=r.RoomId AND a.EndDate IS NULL) > r.Capacity
    )
    BEGIN
        RAISERROR(N'Không thể giảm sức chứa xuống dưới số sinh viên đang ở.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;
END;
GO

-- Read model for WPF: RoomId is the first column.
CREATE OR ALTER VIEW dbo.vw_RoomOccupancy
AS
SELECT
    r.RoomId,
    r.RoomNumber,
    r.Capacity,
    CAST(COUNT(a.AssignmentId) AS INT) AS CurrentOccupants,
    CASE WHEN COUNT(a.AssignmentId) >= r.Capacity
         THEN 'Full' ELSE 'Available' END AS Status
FROM dbo.Rooms AS r
LEFT JOIN dbo.RoomAssignments AS a
    ON a.RoomId = r.RoomId AND a.EndDate IS NULL
GROUP BY r.RoomId, r.RoomNumber, r.Capacity;
GO

CREATE OR ALTER VIEW dbo.vw_RoomStatistics
AS
SELECT
    COUNT(*) AS TotalRooms,
    COALESCE(SUM(CASE WHEN Status = 'Available' THEN 1 ELSE 0 END), 0) AS AvailableRooms,
    COALESCE(SUM(CASE WHEN Status = 'Full' THEN 1 ELSE 0 END), 0) AS FullRooms,
    COALESCE(SUM(CurrentOccupants), 0) AS TotalResidents
FROM dbo.vw_RoomOccupancy;
GO

-- Add demo rooms. Re-running the script will not duplicate them.
INSERT INTO dbo.Rooms(RoomNumber, Capacity)
SELECT src.RoomNumber, src.Capacity
FROM (VALUES
    ('A101', 4),
    ('A102', 4),
    ('A103', 6),
    ('A104', 4),
    ('A105', 6),
    ('A106', 4),
    ('A107', 6),
    ('A108', 4),
    ('A109', 6),
    ('A110', 4),
    ('B201', 6),
    ('B202', 4),
    ('B203', 6),
    ('B204', 4),
    ('B205', 6),
    ('B206', 4),
    ('B207', 6),
    ('B208', 4),
    ('B209', 6),
    ('B210', 4)
) AS src(RoomNumber, Capacity)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Rooms r WHERE r.RoomNumber = src.RoomNumber
);
GO

-- All student information is FICTIONAL training data. No real phone numbers.
INSERT INTO dbo.Students(StudentCode, FullName, Gender, DateOfBirth, Phone, Email, ClassName, Major)
SELECT src.StudentCode, src.FullName, src.Gender, CONVERT(date,src.DateOfBirth),
       src.Phone, src.Email, src.ClassName, src.Major
FROM (VALUES
    ('SV001', N'Nguyễn Minh Anh', N'Nữ', '2004-04-08', NULL, 'sv001@example.com', N'CNTT2-K17', N'Khoa học máy tính'),
    ('SV002', N'Trần Quoc Bao', N'Nam', '2005-07-15', NULL, 'sv002@example.com', N'CNTT3-K18', N'Hệ thống thông tin'),
    ('SV003', N'Lê Hoàng Nam', N'Nam', '2006-10-22', NULL, 'sv003@example.com', N'CNTT4-K16', N'Kỹ thuật phần mềm'),
    ('SV004', N'Phạm Thu Ha', N'Nữ', '2003-01-01', NULL, 'sv004@example.com', N'CNTT1-K17', N'An toàn thông tin'),
    ('SV005', N'Đỗ Gia Huy', N'Nam', '2004-04-08', NULL, 'sv005@example.com', N'CNTT2-K18', N'Công nghệ thông tin'),
    ('SV006', N'Vũ Thi Mai', N'Nam', '2005-07-15', NULL, 'sv006@example.com', N'CNTT3-K16', N'Khoa học máy tính'),
    ('SV007', N'Bùi Duc Anh', N'Nữ', '2006-10-22', NULL, 'sv007@example.com', N'CNTT4-K17', N'Hệ thống thông tin'),
    ('SV008', N'Hoàng Ngôc Linh', N'Nam', '2003-01-01', NULL, 'sv008@example.com', N'CNTT1-K18', N'Kỹ thuật phần mềm'),
    ('SV009', N'Đặng Tuan Kiet', N'Nữ', '2004-04-08', NULL, 'sv009@example.com', N'CNTT2-K16', N'An toàn thông tin'),
    ('SV010', N'Ngô Phuong Thao', N'Nam', '2005-07-15', NULL, 'sv010@example.com', N'CNTT3-K17', N'Công nghệ thông tin'),
    ('SV011', N'Phan Van Long', N'Nữ', '2006-10-22', NULL, 'sv011@example.com', N'CNTT4-K18', N'Khoa học máy tính'),
    ('SV012', N'Trương Khanh Vy', N'Nam', '2003-01-01', NULL, 'sv012@example.com', N'CNTT1-K16', N'Hệ thống thông tin'),
    ('SV013', N'Đinh Minh Quan', N'Nữ', '2004-04-08', NULL, 'sv013@example.com', N'CNTT2-K17', N'Kỹ thuật phần mềm'),
    ('SV014', N'Mai Thu Trầng', N'Nam', '2005-07-15', NULL, 'sv014@example.com', N'CNTT3-K18', N'An toàn thông tin'),
    ('SV015', N'Cao Thanh Tung', N'Nữ', '2006-10-22', NULL, 'sv015@example.com', N'CNTT4-K16', N'Công nghệ thông tin'),
    ('SV016', N'Hà Ngôc Han', N'Nam', '2003-01-01', NULL, 'sv016@example.com', N'CNTT1-K17', N'Khoa học máy tính'),
    ('SV017', N'Dương Viet Hoàng', N'Nữ', '2004-04-08', NULL, 'sv017@example.com', N'CNTT2-K18', N'Hệ thống thông tin'),
    ('SV018', N'Lý Bao Ngôc', N'Nam', '2005-07-15', NULL, 'sv018@example.com', N'CNTT3-K16', N'Kỹ thuật phần mềm'),
    ('SV019', N'Nguyễn Duc Manh', N'Nữ', '2006-10-22', NULL, 'sv019@example.com', N'CNTT4-K17', N'An toàn thông tin'),
    ('SV020', N'Trần Thuy Dương', N'Nam', '2003-01-01', NULL, 'sv020@example.com', N'CNTT1-K18', N'Công nghệ thông tin'),
    ('SV021', N'Lê Tien Dat', N'Nữ', '2004-04-08', NULL, 'sv021@example.com', N'CNTT2-K16', N'Khoa học máy tính'),
    ('SV022', N'Phạm Nhat Linh', N'Nam', '2005-07-15', NULL, 'sv022@example.com', N'CNTT3-K17', N'Hệ thống thông tin'),
    ('SV023', N'Đỗ Van Khang', N'Nữ', '2006-10-22', NULL, 'sv023@example.com', N'CNTT4-K18', N'Kỹ thuật phần mềm'),
    ('SV024', N'Vũ Quynh Anh', N'Nam', '2003-01-01', NULL, 'sv024@example.com', N'CNTT1-K16', N'An toàn thông tin'),
    ('SV025', N'Bùi Trung Hieu', N'Nữ', '2004-04-08', NULL, 'sv025@example.com', N'CNTT2-K17', N'Công nghệ thông tin'),
    ('SV026', N'Hoàng Thi Yen', N'Nam', '2005-07-15', NULL, 'sv026@example.com', N'CNTT3-K18', N'Khoa học máy tính'),
    ('SV027', N'Đặng Minh Tri', N'Nữ', '2006-10-22', NULL, 'sv027@example.com', N'CNTT4-K16', N'Hệ thống thông tin'),
    ('SV028', N'Ngô Hà My', N'Nam', '2003-01-01', NULL, 'sv028@example.com', N'CNTT1-K17', N'Kỹ thuật phần mềm'),
    ('SV029', N'Phan Anh Tuan', N'Nữ', '2004-04-08', NULL, 'sv029@example.com', N'CNTT2-K18', N'An toàn thông tin'),
    ('SV030', N'Trương Nhu Quynh', N'Nam', '2005-07-15', NULL, 'sv030@example.com', N'CNTT3-K16', N'Công nghệ thông tin'),
    ('SV031', N'Đinh Thanh Dat', N'Nữ', '2006-10-22', NULL, 'sv031@example.com', N'CNTT4-K17', N'Khoa học máy tính'),
    ('SV032', N'Mai Phuong Anh', N'Nam', '2003-01-01', NULL, 'sv032@example.com', N'CNTT1-K18', N'Hệ thống thông tin'),
    ('SV033', N'Cao Gia Bao', N'Nữ', '2004-04-08', NULL, 'sv033@example.com', N'CNTT2-K16', N'Kỹ thuật phần mềm'),
    ('SV034', N'Hà Lan Anh', N'Nam', '2005-07-15', NULL, 'sv034@example.com', N'CNTT3-K17', N'An toàn thông tin'),
    ('SV035', N'Dương Minh Hieu', N'Nữ', '2006-10-22', NULL, 'sv035@example.com', N'CNTT4-K18', N'Công nghệ thông tin'),
    ('SV036', N'Lý Thu Huyen', N'Nam', '2003-01-01', NULL, 'sv036@example.com', N'CNTT1-K16', N'Khoa học máy tính'),
    ('SV037', N'Nguyễn Huu Phuc', N'Nữ', '2004-04-08', NULL, 'sv037@example.com', N'CNTT2-K17', N'Hệ thống thông tin'),
    ('SV038', N'Trần Ngôc Anh', N'Nam', '2005-07-15', NULL, 'sv038@example.com', N'CNTT3-K18', N'Kỹ thuật phần mềm'),
    ('SV039', N'Lê Duy Khoa', N'Nữ', '2006-10-22', NULL, 'sv039@example.com', N'CNTT4-K16', N'An toàn thông tin'),
    ('SV040', N'Phạm Hong Nhung', N'Nam', '2003-01-01', NULL, 'sv040@example.com', N'CNTT1-K17', N'Công nghệ thông tin'),
    ('SV041', N'Đỗ Thanh Binh', N'Nữ', '2004-04-08', NULL, 'sv041@example.com', N'CNTT2-K18', N'Khoa học máy tính'),
    ('SV042', N'Vũ Minh Chau', N'Nam', '2005-07-15', NULL, 'sv042@example.com', N'CNTT3-K16', N'Hệ thống thông tin'),
    ('SV043', N'Bùi Quang Huy', N'Nữ', '2006-10-22', NULL, 'sv043@example.com', N'CNTT4-K17', N'Kỹ thuật phần mềm'),
    ('SV044', N'Hoàng Yen Nhi', N'Nam', '2003-01-01', NULL, 'sv044@example.com', N'CNTT1-K18', N'An toàn thông tin'),
    ('SV045', N'Đặng Huu Dat', N'Nữ', '2004-04-08', NULL, 'sv045@example.com', N'CNTT2-K16', N'Công nghệ thông tin'),
    ('SV046', N'Ngô Bao Trần', N'Nam', '2005-07-15', NULL, 'sv046@example.com', N'CNTT3-K17', N'Khoa học máy tính'),
    ('SV047', N'Phan Duc Huy', N'Nữ', '2006-10-22', NULL, 'sv047@example.com', N'CNTT4-K18', N'Hệ thống thông tin'),
    ('SV048', N'Trương Ngôc Mai', N'Nam', '2003-01-01', NULL, 'sv048@example.com', N'CNTT1-K16', N'Kỹ thuật phần mềm'),
    ('SV049', N'Đinh Gia Khanh', N'Nữ', '2004-04-08', NULL, 'sv049@example.com', N'CNTT2-K17', N'An toàn thông tin'),
    ('SV050', N'Mai Ngôc Diep', N'Nam', '2005-07-15', NULL, 'sv050@example.com', N'CNTT3-K18', N'Công nghệ thông tin'),
    ('SV051', N'Cao Duc Hieu', N'Nữ', '2006-10-22', NULL, 'sv051@example.com', N'CNTT4-K16', N'Khoa học máy tính'),
    ('SV052', N'Hà Tu Anh', N'Nam', '2003-01-01', NULL, 'sv052@example.com', N'CNTT1-K17', N'Hệ thống thông tin'),
    ('SV053', N'Dương Van Son', N'Nữ', '2004-04-08', NULL, 'sv053@example.com', N'CNTT2-K18', N'Kỹ thuật phần mềm'),
    ('SV054', N'Lý Bich Ngôc', N'Nam', '2005-07-15', NULL, 'sv054@example.com', N'CNTT3-K16', N'An toàn thông tin'),
    ('SV055', N'Nguyễn Hai Đặng', N'Nam', '2006-10-22', NULL, 'sv055@example.com', N'CNTT4-K17', N'Công nghệ thông tin'),
    ('SV056', N'Trần Phuong Linh', N'Nam', '2003-01-01', NULL, 'sv056@example.com', N'CNTT1-K18', N'Khoa học máy tính'),
    ('SV057', N'Lê Minh Duc', N'Nữ', '2004-04-08', NULL, 'sv057@example.com', N'CNTT2-K16', N'Hệ thống thông tin'),
    ('SV058', N'Phạm Thi Thu', N'Nam', '2005-07-15', NULL, 'sv058@example.com', N'CNTT3-K17', N'Kỹ thuật phần mềm'),
    ('SV059', N'Đỗ Tuan Anh', N'Nữ', '2006-10-22', NULL, 'sv059@example.com', N'CNTT4-K18', N'An toàn thông tin'),
    ('SV060', N'Vũ Bao Chau', N'Nam', '2003-01-01', NULL, 'sv060@example.com', N'CNTT1-K16', N'Công nghệ thông tin')
) AS src(StudentCode, FullName, Gender, DateOfBirth, Phone, Email, ClassName, Major)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Students s WHERE s.StudentCode = src.StudentCode
);
GO

-- Assign SV001..SV052 to rooms. SV053..SV060 remain without a room.
INSERT INTO dbo.RoomAssignments(StudentId, RoomId, AssignedDate, EndDate, Notes)
SELECT s.StudentId, r.RoomId, CONVERT(date,src.AssignedDate),
       NULL, src.Notes
FROM (VALUES
    ('SV001', 'A101', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV002', 'A101', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV003', 'A101', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV004', 'A101', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV005', 'A102', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV006', 'A102', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV007', 'A102', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV008', 'A102', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV009', 'A103', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV010', 'A103', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV011', 'A103', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV012', 'A104', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV013', 'A104', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV014', 'A105', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV015', 'A105', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV016', 'A105', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV017', 'A105', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV018', 'A106', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV019', 'A106', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV020', 'A106', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV021', 'A107', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV022', 'A107', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV023', 'A107', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV024', 'A107', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV025', 'A108', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV026', 'A109', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV027', 'A109', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV028', 'A109', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV029', 'A109', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV030', 'A110', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV031', 'A110', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV032', 'B201', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV033', 'B201', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV034', 'B201', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV035', 'B201', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV036', 'B202', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV037', 'B202', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV038', 'B202', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV039', 'B203', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV040', 'B203', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV041', 'B204', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV042', 'B205', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV043', 'B205', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV044', 'B205', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV045', 'B206', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV046', 'B206', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV047', 'B207', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV048', 'B207', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV049', 'B208', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV050', 'B209', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV051', 'B209', '2026-09-01', NULL, N'Phân phòng ban đầu'),
    ('SV052', 'B210', '2026-09-01', NULL, N'Phân phòng ban đầu')
) AS src(StudentCode, RoomNumber, AssignedDate, EndDate, Notes)
JOIN dbo.Students s ON s.StudentCode = src.StudentCode
JOIN dbo.Rooms r ON r.RoomNumber = src.RoomNumber
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.RoomAssignments a
    WHERE a.StudentId = s.StudentId AND a.EndDate IS NULL
);
GO

-- Verify actual table and view data.
SELECT COUNT(*) AS TotalRooms FROM dbo.Rooms;
SELECT COUNT(*) AS TotalStudents FROM dbo.Students;
SELECT COUNT(*) AS ActiveAssignments FROM dbo.RoomAssignments WHERE EndDate IS NULL;
SELECT * FROM dbo.vw_RoomOccupancy ORDER BY RoomId;
SELECT * FROM dbo.vw_RoomStatistics;
SELECT s.StudentId, s.StudentCode, s.FullName, s.Gender, s.ClassName,
       r.RoomNumber AS CurrentRoom
FROM dbo.Students s
LEFT JOIN dbo.RoomAssignments a ON a.StudentId = s.StudentId AND a.EndDate IS NULL
LEFT JOIN dbo.Rooms r ON r.RoomId = a.RoomId
ORDER BY s.StudentId;
GO
