

-- Tạo Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AttendanceDB')
BEGIN
    CREATE DATABASE AttendanceDB;
END
GO

USE AttendanceDB;
GO

-- =====================================================
-- 1. BẢNG PHÒNG BAN (Departments)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'Departments' AND xtype = 'U')
BEGIN
    CREATE TABLE Departments (
        DepartmentId    INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentCode  NVARCHAR(20) NOT NULL UNIQUE,
        DepartmentName  NVARCHAR(100) NOT NULL,
        Description     NVARCHAR(255),
        ManagerId       INT NULL,
        Phone           NVARCHAR(20),
        IsActive        BIT DEFAULT 1,
        CreatedAt       DATETIME DEFAULT GETDATE(),
        UpdatedAt       DATETIME DEFAULT GETDATE()
    );
END
GO

-- =====================================================
-- 2. BẢNG CHỨC VỤ (Positions)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'Positions' AND xtype = 'U')
BEGIN
    CREATE TABLE Positions (
        PositionId      INT IDENTITY(1,1) PRIMARY KEY,
        PositionCode    NVARCHAR(20) NOT NULL UNIQUE,
        PositionName    NVARCHAR(100) NOT NULL,
        Description     NVARCHAR(255),
        BaseSalary      DECIMAL(18,0) NOT NULL DEFAULT 0,
        Level           INT NOT NULL DEFAULT 1,
        IsActive        BIT DEFAULT 1,
        CreatedAt       DATETIME DEFAULT GETDATE(),
        UpdatedAt       DATETIME DEFAULT GETDATE()
    );
END
GO

-- =====================================================
-- 3. BẢNG NHÂN VIÊN (Employees)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'Employees' AND xtype = 'U')
BEGIN
    CREATE TABLE Employees (
        EmployeeId      INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeCode    NVARCHAR(20) NOT NULL UNIQUE,
        FullName        NVARCHAR(100) NOT NULL,
        Email           NVARCHAR(150) UNIQUE,
        Phone           NVARCHAR(20),
        Gender          NVARCHAR(10) CHECK (Gender IN (N'Nam', N'Nữ', N'Khác')),
        DateOfBirth     DATE,
        Address         NVARCHAR(255),
        DepartmentId    INT NOT NULL,
        PositionId      INT NOT NULL,
        Salary          DECIMAL(18,0) NOT NULL DEFAULT 0,
        HireDate        DATE NOT NULL,
        IsActive        BIT DEFAULT 1,
        Avatar          NVARCHAR(255),
        Username        NVARCHAR(50),
        PasswordHash    NVARCHAR(255),
        Role            NVARCHAR(20) DEFAULT 'employee',
        RefreshToken    NVARCHAR(255),
        RefreshTokenExpiryTime DATETIME,
        CreatedAt       DATETIME DEFAULT GETDATE(),
        UpdatedAt       DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Employees_Department FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId),
        CONSTRAINT FK_Employees_Position FOREIGN KEY (PositionId) REFERENCES Positions(PositionId)
    );
END
GO

-- =====================================================
-- 4. BẢNG QUY ĐỊNH TRỪ LƯƠNG KHI ĐI TRỄ (SalaryDeductions)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'SalaryDeductions' AND xtype = 'U')
BEGIN
    CREATE TABLE SalaryDeductions (
        DeductionId     INT IDENTITY(1,1) PRIMARY KEY,
        DeductionName   NVARCHAR(100) NOT NULL,
        MinLateMinutes  INT NOT NULL,
        MaxLateMinutes  INT NOT NULL,
        DeductionAmount DECIMAL(18,0) NOT NULL,
        Description     NVARCHAR(255),
        IsActive        BIT DEFAULT 1,
        CreatedAt       DATETIME DEFAULT GETDATE()
    );
END
GO

-- =====================================================
-- 5. BẢNG CHẤM CÔNG (AttendanceRecords)
-- =====================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'AttendanceRecords' AND xtype = 'U')
BEGIN
    CREATE TABLE AttendanceRecords (
        AttendanceId    INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeId      INT NOT NULL,
        WorkDate        DATE NOT NULL,
        CheckInTime     TIME,
        CheckOutTime    TIME,
        Status          NVARCHAR(30) CHECK (Status IN (N'Đúng giờ', N'Đi trễ', N'Đang làm việc', N'Vắng mặt', N'Nghỉ phép')),
        LateMinutes     INT DEFAULT 0,
        EarlyLeaveMinutes INT DEFAULT 0,
        DeductionAmount DECIMAL(18,0) DEFAULT 0,
        Note            NVARCHAR(255),
        CreatedAt       DATETIME DEFAULT GETDATE(),
        UpdatedAt       DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Attendance_Employee FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
        CONSTRAINT UQ_Employee_WorkDate UNIQUE (EmployeeId, WorkDate)
    );
END
GO

-- =====================================================
-- 6. BẢNG HỆ THỐNG YÊU CẦU ĐA NĂNG (Requests) - Tuần 13
-- Thay thế cho LeaveRequests cũ
-- =====================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'Requests' AND xtype = 'U')
BEGIN
    CREATE TABLE Requests (
        RequestId       INT IDENTITY(1,1) PRIMARY KEY,
        RequestCode     NVARCHAR(20) NOT NULL UNIQUE,
        EmployeeId      INT NOT NULL,
        RequestType     NVARCHAR(30) NOT NULL CHECK (RequestType IN (N'Leave', N'AssetFix', N'AssetNew')),
        Title           NVARCHAR(200) NOT NULL,
        Description     NVARCHAR(1000),
        StartDate       DATE NULL,
        EndDate         DATE NULL,
        AssetId         INT NULL,
        Status          NVARCHAR(20) DEFAULT N'Pending' CHECK (Status IN (N'Pending', N'Approved', N'Rejected', N'InProgress', N'Completed')),
        Priority        NVARCHAR(20) DEFAULT N'Medium',
        ReviewerId      INT NULL,
        ReviewNote      NVARCHAR(500),
        ReviewedAt      DATETIME NULL,
        CreatedAt       DATETIME DEFAULT GETDATE(),
        UpdatedAt       DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Requests_Employee FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
        CONSTRAINT FK_Requests_Reviewer FOREIGN KEY (ReviewerId) REFERENCES Employees(EmployeeId)
    );
END
GO

-- =====================================================
-- THÊM DỮ LIỆU MẪU
-- =====================================================

-- ===== 1. Phòng ban =====
INSERT INTO Departments (DepartmentCode, DepartmentName, Description, Phone) VALUES
(N'PB-KT', N'Phòng Kỹ Thuật', N'Phụ trách phát triển phần mềm và hệ thống IT', N'028-1234-5601'),
(N'PB-NS', N'Phòng Nhân Sự', N'Quản lý tuyển dụng, đào tạo và phúc lợi nhân viên', N'028-1234-5602'),
(N'PB-MKT', N'Phòng Marketing', N'Chiến lược marketing và truyền thông thương hiệu', N'028-1234-5603'),
(N'PB-KeTo', N'Phòng Kế Toán', N'Quản lý tài chính, kế toán và thuế', N'028-1234-5604'),
(N'PB-KD', N'Phòng Kinh Doanh', N'Phát triển kinh doanh và chăm sóc khách hàng', N'028-1234-5605'),
(N'PB-HC', N'Phòng Hành Chính', N'Quản lý hành chính, văn phòng và hậu cần', N'028-1234-5606');
GO

-- ===== 2. Chức vụ =====
INSERT INTO Positions (PositionCode, PositionName, Description, BaseSalary, Level) VALUES
(N'CV-GD', N'Giám Đốc', N'Lãnh đạo cấp cao, quản lý điều hành toàn công ty', 50000000, 5),
(N'CV-PGD', N'Phó Giám Đốc', N'Hỗ trợ Giám đốc quản lý các hoạt động công ty', 40000000, 4),
(N'CV-TP', N'Trưởng Phòng', N'Quản lý và điều hành hoạt động phòng ban', 30000000, 3),
(N'CV-PP', N'Phó Phòng', N'Hỗ trợ Trưởng phòng quản lý công việc phòng ban', 22000000, 2),
(N'CV-NV', N'Nhân Viên', N'Thực hiện công việc chuyên môn theo phân công', 15000000, 1),
(N'CV-TTS', N'Thực Tập Sinh', N'Học việc và hỗ trợ công việc tại phòng ban', 5000000, 0);
GO

-- ===== 3. Nhân viên (25 người) =====
-- Password default: 123456 -> Hash: 123456
INSERT INTO Employees (EmployeeCode, FullName, Email, Phone, Gender, DateOfBirth, Address, DepartmentId, PositionId, Salary, HireDate, Username, PasswordHash, Role) VALUES
-- Phòng Kỹ Thuật (6 người)
(N'KT-001', N'Trần Văn Minh', N'minh.tv@attendpro.vn', N'0901234501', N'Nam', '1985-03-15', N'123 Nguyễn Huệ, Q1, TP.HCM', 1, 3, 32000000, '2020-01-10', N'kt-001', N'123456', N'admin'),
(N'KT-002', N'Nguyễn Bảo Hân', N'han.nb@attendpro.vn', N'0901234502', N'Nữ', '1995-07-22', N'456 Lê Lợi, Q3, TP.HCM', 1, 5, 15000000, '2024-06-15', N'kt-002', N'123456', N'employee'),
(N'KT-003', N'Lê Hoàng Nam', N'nam.lh@attendpro.vn', N'0901234503', N'Nam', '1992-11-08', N'789 Trần Hưng Đạo, Q5, TP.HCM', 1, 5, 18000000, '2023-03-01', N'kt-003', N'123456', N'employee'),
(N'KT-004', N'Phạm Thị Mai', N'mai.pt@attendpro.vn', N'0901234504', N'Nữ', '1998-04-12', N'321 Hai Bà Trưng, Q1, TP.HCM', 1, 6, 5000000, '2026-01-15', N'kt-004', N'123456', N'employee'),
(N'KT-005', N'Võ Đình Khoa', N'khoa.vd@attendpro.vn', N'0901234505', N'Nam', '1990-09-30', N'654 Nguyễn Trãi, Q5, TP.HCM', 1, 4, 24000000, '2021-07-01', N'kt-005', N'123456', N'employee'),
(N'KT-006', N'Đặng Minh Tuấn', N'tuan.dm@attendpro.vn', N'0901234506', N'Nam', '1993-01-25', N'987 Cách Mạng Tháng 8, Q10, TP.HCM', 1, 5, 17000000, '2023-09-01', N'kt-006', N'123456', N'employee'),

-- Phòng Nhân Sự (4 người)
(N'NS-001', N'Nguyễn Thị Lan', N'lan.nt@attendpro.vn', N'0912345601', N'Nữ', '1988-06-20', N'111 Võ Văn Tần, Q3, TP.HCM', 2, 3, 30000000, '2019-05-01', N'ns-001', N'123456', N'employee'),
(N'NS-002', N'Hoàng Văn Đức', N'duc.hv@attendpro.vn', N'0912345602', N'Nam', '1994-12-05', N'222 Pasteur, Q1, TP.HCM', 2, 5, 16000000, '2023-08-15', N'ns-002', N'123456', N'employee'),
(N'NS-003', N'Trịnh Thanh Hà', N'ha.tt@attendpro.vn', N'0912345603', N'Nữ', '1996-02-14', N'333 Lý Tự Trọng, Q1, TP.HCM', 2, 5, 15000000, '2024-02-01', N'ns-003', N'123456', N'employee'),
(N'NS-004', N'Bùi Quang Huy', N'huy.bq@attendpro.vn', N'0912345604', N'Nam', '1991-08-08', N'444 Điện Biên Phủ, Q3, TP.HCM', 2, 4, 22000000, '2021-11-01', N'ns-004', N'123456', N'employee'),

-- Phòng Marketing (4 người)
(N'MK-001', N'Lý Thị Ngọc', N'ngoc.lt@attendpro.vn', N'0923456701', N'Nữ', '1989-10-10', N'555 Lê Duẩn, Q1, TP.HCM', 3, 3, 28000000, '2020-03-15', N'mk-001', N'123456', N'employee'),
(N'MK-002', N'Phan Minh Quân', N'quan.pm@attendpro.vn', N'0923456702', N'Nam', '1997-05-18', N'666 Nguyễn Đình Chiểu, Q3, TP.HCM', 3, 5, 14000000, '2025-01-10', N'mk-002', N'123456', N'employee'),
(N'MK-003', N'Ngô Thùy Dương', N'duong.nt@attendpro.vn', N'0923456703', N'Nữ', '1995-03-28', N'777 Bùi Thị Xuân, Q1, TP.HCM', 3, 5, 16000000, '2023-06-01', N'mk-003', N'123456', N'employee'),
(N'MK-004', N'Hồ Tấn Phát', N'phat.ht@attendpro.vn', N'0923456704', N'Nam', '1999-07-07', N'888 Nam Kỳ Khởi Nghĩa, Q3, TP.HCM', 3, 6, 5000000, '2026-03-01', N'mk-004', N'123456', N'employee'),

-- Phòng Kế Toán (4 người)
(N'KTO-001', N'Dương Thị Kim', N'kim.dt@attendpro.vn', N'0934567801', N'Nữ', '1987-04-25', N'100 Nguyễn Thị Minh Khai, Q1, TP.HCM', 4, 3, 31000000, '2019-08-01', N'kto-001', N'123456', N'employee'),
(N'KTO-002', N'Cao Văn Long', N'long.cv@attendpro.vn', N'0934567802', N'Nam', '1993-09-12', N'200 Trần Quốc Thảo, Q3, TP.HCM', 4, 5, 17000000, '2022-04-15', N'kto-002', N'123456', N'employee'),
(N'KTO-003', N'Mai Thị Hương', N'huong.mt@attendpro.vn', N'0934567803', N'Nữ', '1996-11-30', N'300 Cống Quỳnh, Q1, TP.HCM', 4, 5, 15000000, '2024-01-10', N'kto-003', N'123456', N'employee'),
(N'KTO-004', N'Tạ Minh Đức', N'duc.tm@attendpro.vn', N'0934567804', N'Nam', '1991-06-18', N'400 Phạm Ngũ Lão, Q1, TP.HCM', 4, 4, 23000000, '2021-03-01', N'kto-004', N'123456', N'employee'),

-- Phòng Kinh Doanh (4 người)
(N'KD-001', N'Vương Văn Thắng', N'thang.vv@attendpro.vn', N'0945678901', N'Nam', '1986-12-01', N'500 Lê Văn Sỹ, Q3, TP.HCM', 5, 3, 33000000, '2018-10-01', N'kd-001', N'123456', N'employee'),
(N'KD-002', N'Lưu Thị Thanh', N'thanh.lt@attendpro.vn', N'0945678902', N'Nữ', '1994-08-22', N'600 Nguyễn Văn Cừ, Q5, TP.HCM', 5, 5, 16000000, '2023-05-01', N'kd-002', N'123456', N'employee'),
(N'KD-003', N'Đinh Quốc Bảo', N'bao.dq@attendpro.vn', N'0945678903', N'Nam', '1992-02-10', N'700 Trần Bình Trọng, Q5, TP.HCM', 5, 5, 19000000, '2022-09-15', N'kd-003', N'123456', N'employee'),
(N'KD-004', N'Châu Thị Yến', N'yen.ct@attendpro.vn', N'0945678904', N'Nữ', '1998-10-05', N'800 Lý Chính Thắng, Q3, TP.HCM', 5, 6, 5000000, '2026-02-15', N'kd-004', N'123456', N'employee'),

-- Phòng Hành Chính (3 người)
(N'HC-001', N'Nguyễn Hữu Phước', N'phuoc.nh@attendpro.vn', N'0956789001', N'Nam', '1990-05-15', N'900 Võ Thị Sáu, Q3, TP.HCM', 6, 3, 27000000, '2020-06-01', N'hc-001', N'123456', N'employee'),
(N'HC-002', N'Trương Thị Mỹ', N'my.tt@attendpro.vn', N'0956789002', N'Nữ', '1997-01-20', N'1000 Phan Đình Phùng, QPN, TP.HCM', 6, 5, 14000000, '2024-04-01', N'hc-002', N'123456', N'employee'),
(N'HC-003', N'Lâm Quốc Việt', N'viet.lq@attendpro.vn', N'0956789003', N'Nam', '1995-07-07', N'1100 Hoàng Sa, Q1, TP.HCM', 6, 5, 15000000, '2023-10-15', N'hc-003', N'123456', N'employee');
GO

-- Cập nhật ManagerId cho phòng ban
UPDATE Departments SET ManagerId = 1 WHERE DepartmentCode = N'PB-KT';   -- Trần Văn Minh
UPDATE Departments SET ManagerId = 7 WHERE DepartmentCode = N'PB-NS';   -- Nguyễn Thị Lan
UPDATE Departments SET ManagerId = 11 WHERE DepartmentCode = N'PB-MKT'; -- Lý Thị Ngọc
UPDATE Departments SET ManagerId = 15 WHERE DepartmentCode = N'PB-KeTo';-- Dương Thị Kim
UPDATE Departments SET ManagerId = 19 WHERE DepartmentCode = N'PB-KD';  -- Vương Văn Thắng
UPDATE Departments SET ManagerId = 23 WHERE DepartmentCode = N'PB-HC';  -- Nguyễn Hữu Phước
GO

-- ===== 4. Quy định trừ lương khi đi trễ =====
INSERT INTO SalaryDeductions (DeductionName, MinLateMinutes, MaxLateMinutes, DeductionAmount, Description) VALUES
(N'Trễ nhẹ (1-15 phút)', 1, 15, 50000, N'Đi trễ từ 1 đến 15 phút, trừ 50,000 VNĐ'),
(N'Trễ trung bình (16-30 phút)', 16, 30, 100000, N'Đi trễ từ 16 đến 30 phút, trừ 100,000 VNĐ'),
(N'Trễ nặng (31-60 phút)', 31, 60, 200000, N'Đi trễ từ 31 đến 60 phút, trừ 200,000 VNĐ'),
(N'Trễ rất nặng (>60 phút)', 61, 480, 500000, N'Đi trễ hơn 60 phút, trừ 500,000 VNĐ');
GO

-- ===== 5. Dữ liệu chấm công mẫu (Tháng 4-5-6/2026) =====
-- Nhân viên EMP-1002 (Nguyễn Bảo Hân - Phòng Kỹ Thuật - người dùng chính)
INSERT INTO AttendanceRecords (EmployeeId, WorkDate, CheckInTime, CheckOutTime, Status, LateMinutes, EarlyLeaveMinutes, DeductionAmount, Note) VALUES
-- Tháng 4/2026
(2, '2026-04-01', '07:55', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-02', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-03', '08:15', '17:45', N'Đi trễ', 15, 0, 50000, N'Kẹt xe đường Nguyễn Huệ'),
(2, '2026-04-06', '07:50', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-07', '08:00', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-08', '08:30', '17:30', N'Đi trễ', 30, 0, 100000, N'Xe hỏng giữa đường'),
(2, '2026-04-09', '07:58', '17:32', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-10', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-13', '07:45', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-14', '08:05', '17:30', N'Đi trễ', 5, 0, 50000, N''),
(2, '2026-04-15', '08:00', '17:15', N'Đi trễ', 0, 15, 50000, N'Ra sớm do có việc gia đình'),
(2, '2026-04-16', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-17', '08:00', '17:45', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-20', '07:50', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-21', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-22', '09:00', '18:00', N'Đi trễ', 60, 0, 200000, N'Đi khám bệnh buổi sáng'),
(2, '2026-04-23', '07:55', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-24', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-27', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-28', '07:58', '17:32', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-04-29', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),

-- Tháng 5/2026
(2, '2026-05-04', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-05', '08:00', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-06', '08:10', '17:30', N'Đi trễ', 10, 0, 50000, N''),
(2, '2026-05-07', '07:50', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-08', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-11', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-12', '08:00', '17:45', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-13', '08:20', '17:30', N'Đi trễ', 20, 0, 100000, N'Mưa lớn kẹt xe'),
(2, '2026-05-14', '07:58', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-15', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-18', '07:55', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-19', '08:00', '17:00', N'Đi trễ', 0, 30, 100000, N'Ra sớm đi khám nha khoa'),
(2, '2026-05-20', '07:45', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-21', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-22', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-25', '07:50', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-26', '08:05', '17:30', N'Đi trễ', 5, 0, 50000, N''),
(2, '2026-05-27', '08:00', '17:40', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-28', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-05-29', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),

-- Tháng 6/2026
(2, '2026-06-01', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-02', '08:00', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-03', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-04', '08:45', '17:30', N'Đi trễ', 45, 0, 200000, N'Đi làm CCCD buổi sáng'),
(2, '2026-06-05', '07:50', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-08', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-09', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-10', '08:00', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-11', '08:10', '17:30', N'Đi trễ', 10, 0, 50000, N''),
(2, '2026-06-12', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-15', '07:50', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-16', '08:00', '17:45', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-17', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-18', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-19', '08:00', '17:25', N'Đi trễ', 0, 5, 50000, N'Ra sớm 5 phút'),
(2, '2026-06-22', '07:58', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-23', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-24', '08:00', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-25', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-26', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-06-29', '08:15', '17:30', N'Đi trễ', 15, 0, 50000, N'Kẹt xe cao tốc'),
(2, '2026-06-30', '07:50', '17:30', N'Đúng giờ', 0, 0, 0, N''),

-- Tháng 7/2026 (chưa chấm ra)
(2, '2026-07-01', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-07-02', '08:00', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(2, '2026-07-03', '07:58', '17:30', N'Đúng giờ', 0, 0, 0, N'');
GO

-- Thêm chấm công cho các nhân viên khác (trích mẫu)
-- Trần Văn Minh (EMP-1001 - Trưởng phòng KT)
INSERT INTO AttendanceRecords (EmployeeId, WorkDate, CheckInTime, CheckOutTime, Status, LateMinutes, EarlyLeaveMinutes, DeductionAmount, Note) VALUES
(1, '2026-06-29', '07:45', '18:00', N'Đúng giờ', 0, 0, 0, N''),
(1, '2026-06-30', '07:50', '17:45', N'Đúng giờ', 0, 0, 0, N''),
(1, '2026-07-01', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(1, '2026-07-02', '08:00', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(1, '2026-07-03', '07:50', '17:30', N'Đúng giờ', 0, 0, 0, N'');
GO

-- Lê Hoàng Nam (EMP-1003)
INSERT INTO AttendanceRecords (EmployeeId, WorkDate, CheckInTime, CheckOutTime, Status, LateMinutes, EarlyLeaveMinutes, DeductionAmount, Note) VALUES
(3, '2026-06-29', '08:20', '17:30', N'Đi trễ', 20, 0, 100000, N''),
(3, '2026-06-30', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(3, '2026-07-01', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(3, '2026-07-02', '08:35', '17:30', N'Đi trễ', 35, 0, 200000, N'Kẹt xe'),
(3, '2026-07-03', '08:10', '17:30', N'Đi trễ', 10, 0, 50000, N'');
GO

-- Phạm Thị Mai (EMP-1004 - Thực tập sinh)
INSERT INTO AttendanceRecords (EmployeeId, WorkDate, CheckInTime, CheckOutTime, Status, LateMinutes, EarlyLeaveMinutes, DeductionAmount, Note) VALUES
(4, '2026-06-29', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(4, '2026-06-30', '08:05', '17:30', N'Đi trễ', 5, 0, 50000, N''),
(4, '2026-07-01', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(4, '2026-07-02', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(4, '2026-07-03', '08:00', '17:30', N'Đúng giờ', 0, 0, 0, N'');
GO

-- Nguyễn Thị Lan (EMP-2001 - TP Nhân Sự)
INSERT INTO AttendanceRecords (EmployeeId, WorkDate, CheckInTime, CheckOutTime, Status, LateMinutes, EarlyLeaveMinutes, DeductionAmount, Note) VALUES
(7, '2026-06-29', '07:50', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(7, '2026-06-30', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(7, '2026-07-01', '08:00', '17:35', N'Đúng giờ', 0, 0, 0, N''),
(7, '2026-07-02', '07:45', '17:30', N'Đúng giờ', 0, 0, 0, N''),
(7, '2026-07-03', '07:55', '17:30', N'Đúng giờ', 0, 0, 0, N'');
GO



-- =====================================================
-- STORED PROCEDURES
-- =====================================================

-- SP: Lấy danh sách chấm công của 1 nhân viên
IF OBJECT_ID('sp_GetAttendanceByEmployee', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetAttendanceByEmployee;
GO

CREATE PROCEDURE sp_GetAttendanceByEmployee
    @EmployeeId INT
AS
BEGIN
    SELECT 
        ar.AttendanceId AS id,
        FORMAT(ar.WorkDate, 'dd/MM/yyyy') AS date,
        FORMAT(ar.CheckInTime, 'hh\:mm') AS checkIn,
        ISNULL(FORMAT(ar.CheckOutTime, 'hh\:mm'), '') AS checkOut,
        ar.Status AS status,
        ar.LateMinutes,
        ar.EarlyLeaveMinutes,
        ar.DeductionAmount,
        ar.Note
    FROM AttendanceRecords ar
    WHERE ar.EmployeeId = @EmployeeId
    ORDER BY ar.WorkDate DESC;
END
GO

-- SP: Tính tổng lương bị trừ theo tháng
IF OBJECT_ID('sp_GetMonthlyDeductions', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetMonthlyDeductions;
GO

CREATE PROCEDURE sp_GetMonthlyDeductions
    @EmployeeId INT,
    @Month INT,
    @Year INT
AS
BEGIN
    SELECT 
        e.EmployeeCode,
        e.FullName,
        d.DepartmentName,
        p.PositionName,
        e.Salary AS BaseSalary,
        COUNT(ar.AttendanceId) AS TotalWorkDays,
        SUM(CASE WHEN ar.Status = N'Đúng giờ' THEN 1 ELSE 0 END) AS OnTimeDays,
        SUM(CASE WHEN ar.Status = N'Đi trễ' THEN 1 ELSE 0 END) AS LateDays,
        SUM(ar.LateMinutes) AS TotalLateMinutes,
        SUM(ar.DeductionAmount) AS TotalDeduction,
        e.Salary - SUM(ar.DeductionAmount) AS ActualSalary
    FROM Employees e
    INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
    INNER JOIN Positions p ON e.PositionId = p.PositionId
    LEFT JOIN AttendanceRecords ar ON e.EmployeeId = ar.EmployeeId 
        AND MONTH(ar.WorkDate) = @Month 
        AND YEAR(ar.WorkDate) = @Year
    WHERE e.EmployeeId = @EmployeeId
    GROUP BY e.EmployeeCode, e.FullName, d.DepartmentName, p.PositionName, e.Salary;
END
GO

-- SP: Tính tiền trừ lương dựa trên số phút trễ
IF OBJECT_ID('fn_GetDeductionAmount', 'FN') IS NOT NULL
    DROP FUNCTION fn_GetDeductionAmount;
GO

CREATE FUNCTION fn_GetDeductionAmount(@LateMinutes INT)
RETURNS DECIMAL(18,0)
AS
BEGIN
    DECLARE @Amount DECIMAL(18,0) = 0;
    
    SELECT TOP 1 @Amount = DeductionAmount 
    FROM SalaryDeductions 
    WHERE @LateMinutes BETWEEN MinLateMinutes AND MaxLateMinutes
        AND IsActive = 1;
    
    RETURN @Amount;
END
GO

-- =====================================================
-- VIEWS
-- =====================================================

-- View: Tổng hợp chấm công nhân viên
IF OBJECT_ID('vw_EmployeeAttendanceSummary', 'V') IS NOT NULL
    DROP VIEW vw_EmployeeAttendanceSummary;
GO

CREATE VIEW vw_EmployeeAttendanceSummary AS
SELECT 
    e.EmployeeId,
    e.EmployeeCode,
    e.FullName,
    d.DepartmentName,
    p.PositionName,
    e.Salary,
    COUNT(ar.AttendanceId) AS TotalAttendance,
    SUM(CASE WHEN ar.Status = N'Đúng giờ' THEN 1 ELSE 0 END) AS OnTimeDays,
    SUM(CASE WHEN ar.Status = N'Đi trễ' THEN 1 ELSE 0 END) AS LateDays,
    SUM(ISNULL(ar.DeductionAmount, 0)) AS TotalDeduction
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
INNER JOIN Positions p ON e.PositionId = p.PositionId
LEFT JOIN AttendanceRecords ar ON e.EmployeeId = ar.EmployeeId
WHERE e.IsActive = 1
GROUP BY e.EmployeeId, e.EmployeeCode, e.FullName, d.DepartmentName, p.PositionName, e.Salary;
GO

-- =====================================================
-- 7. BẢNG DANH MỤC TÀI SẢN (AssetCategories) — Tuần 12
-- =====================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'AssetCategories' AND xtype = 'U')
BEGIN
    CREATE TABLE AssetCategories (
        CategoryId      INT IDENTITY(1,1) PRIMARY KEY,
        CategoryCode    NVARCHAR(20) NOT NULL UNIQUE,
        CategoryName    NVARCHAR(100) NOT NULL,
        Description     NVARCHAR(255),
        IsActive        BIT DEFAULT 1,
        CreatedAt       DATETIME DEFAULT GETDATE(),
        UpdatedAt       DATETIME DEFAULT GETDATE()
    );
END
GO

-- =====================================================
-- 8. BẢNG TÀI SẢN (Assets) — Tuần 12
-- =====================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'Assets' AND xtype = 'U')
BEGIN
    CREATE TABLE Assets (
        AssetId                 INT IDENTITY(1,1) PRIMARY KEY,
        AssetCode               NVARCHAR(20) NOT NULL UNIQUE,
        AssetName               NVARCHAR(150) NOT NULL,
        Description             NVARCHAR(500),
        CategoryId              INT NOT NULL,
        AssignedToEmployeeId    INT NULL,
        SerialNumber            NVARCHAR(100),
        PurchasePrice           DECIMAL(18,2) NOT NULL DEFAULT 0,
        PurchaseDate            DATE NULL,
        Status                  NVARCHAR(30) NOT NULL DEFAULT N'Sẵn sàng' CHECK (Status IN (N'Sẵn sàng', N'Đang sử dụng', N'Bảo trì', N'Thanh lý')),
        ImageUrl                NVARCHAR(500),
        IsActive                BIT DEFAULT 1,
        CreatedAt               DATETIME DEFAULT GETDATE(),
        UpdatedAt               DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Assets_Category FOREIGN KEY (CategoryId) REFERENCES AssetCategories(CategoryId),
        CONSTRAINT FK_Assets_Employee FOREIGN KEY (AssignedToEmployeeId) REFERENCES Employees(EmployeeId) ON DELETE SET NULL
    );
END
GO

-- ===== 7. Danh mục tài sản (5 danh mục) =====
INSERT INTO AssetCategories (CategoryCode, CategoryName, Description) VALUES
(N'DM-IT', N'Thiết bị IT', N'Laptop, PC, màn hình, chuột, bàn phím'),
(N'DM-NT', N'Nội thất', N'Bàn, ghế, tủ, kệ văn phòng'),
(N'DM-VP', N'Văn phòng phẩm', N'Giấy, bút, sổ, mực in'),
(N'DM-DT', N'Điện thoại', N'Điện thoại bàn, điện thoại di động công ty'),
(N'DM-PK', N'Phụ kiện', N'Chuột, bàn phím, tai nghe, sạc, cáp');
GO

-- ===== 8. Tài sản cấp phát cho TOÀN BỘ 25 nhân viên =====
-- =====================================================
-- PHÒNG KỸ THUẬT (6 người: ID 1-6)
-- =====================================================

-- EMP-1001: Trần Văn Minh (Trưởng phòng KT) — Thiết bị cao cấp
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-001', N'Laptop Dell XPS 15', N'Laptop cao cấp cho Trưởng phòng KT', 1, 1, N'DL-XPS15-2026-001', 35000000, '2026-01-15', N'Đang sử dụng'),
(N'TS-002', N'Màn hình Dell U2723QE 27" 4K', N'Màn hình 27 inch IPS 4K USB-C', 1, 1, N'DL-U2723QE-002', 14000000, '2026-01-15', N'Đang sử dụng'),
(N'TS-003', N'Ghế công thái học Ergohuman V2', N'Ghế văn phòng cao cấp lưng lưới', 2, 1, N'EH-V2-003', 8500000, '2026-01-05', N'Đang sử dụng'),
(N'TS-004', N'Bàn nâng hạ FlexiSpot E7', N'Bàn đứng điện tử 140x70cm', 2, 1, N'FS-E7-004', 6000000, '2026-01-05', N'Đang sử dụng'),
(N'TS-005', N'Điện thoại bàn Yealink T46U', N'IP Phone cho Trưởng phòng', 4, 1, N'YL-T46U-005', 3200000, '2026-01-10', N'Đang sử dụng');
GO

-- EMP-1002: Nguyễn Bảo Hân (Nhân viên KT)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-006', N'Laptop Lenovo ThinkPad T14s', N'Laptop lập trình cho dev', 1, 2, N'LN-T14S-2026-006', 25000000, '2024-06-20', N'Đang sử dụng'),
(N'TS-007', N'Màn hình LG 27UK850 27" 4K', N'Màn hình phụ cho lập trình', 1, 2, N'LG-27UK850-007', 12000000, '2024-06-20', N'Đang sử dụng'),
(N'TS-008', N'Ghế công thái học SIHOO M57', N'Ghế văn phòng lưng lưới', 2, 2, N'SH-M57-008', 3500000, '2024-06-20', N'Đang sử dụng'),
(N'TS-009', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên tiêu chuẩn', 2, 2, N'HP-BLV-009', 2500000, '2024-06-20', N'Đang sử dụng'),
(N'TS-010', N'Bộ chuột + bàn phím Logitech MK270', N'Combo không dây', 5, 2, N'LG-MK270-010', 650000, '2024-06-20', N'Đang sử dụng');
GO

-- EMP-1003: Lê Hoàng Nam (Nhân viên KT)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-011', N'Laptop HP EliteBook 840 G9', N'Laptop lập trình cho dev', 1, 3, N'HP-EB840-2023-011', 22000000, '2023-03-10', N'Đang sử dụng'),
(N'TS-012', N'Màn hình Samsung S24A600 24"', N'Màn hình IPS FHD', 1, 3, N'SS-S24A-012', 7500000, '2023-03-10', N'Đang sử dụng'),
(N'TS-013', N'Ghế xoay văn phòng Hòa Phát SG669', N'Ghế nhân viên tiêu chuẩn', 2, 3, N'HP-SG669-013', 2200000, '2023-03-10', N'Đang sử dụng'),
(N'TS-014', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên tiêu chuẩn', 2, 3, N'HP-BLV-014', 2500000, '2023-03-10', N'Đang sử dụng'),
(N'TS-015', N'Tai nghe Jabra Evolve2 40', N'Tai nghe USB-C cho họp online', 5, 3, N'JB-E240-015', 2800000, '2023-04-01', N'Đang sử dụng');
GO

-- EMP-1004: Phạm Thị Mai (Thực tập sinh KT)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-016', N'PC Dell OptiPlex 3000', N'Máy bàn cho thực tập sinh', 1, 4, N'DL-OPT3K-016', 12000000, '2025-12-20', N'Đang sử dụng'),
(N'TS-017', N'Màn hình Dell E2222H 22"', N'Màn hình FHD cơ bản', 1, 4, N'DL-E2222H-017', 3500000, '2025-12-20', N'Đang sử dụng'),
(N'TS-018', N'Ghế xoay văn phòng Hòa Phát SG550', N'Ghế cơ bản', 2, 4, N'HP-SG550-018', 1500000, '2025-12-20', N'Đang sử dụng'),
(N'TS-019', N'Bàn làm việc Hòa Phát 100x60', N'Bàn nhỏ gọn cho TTS', 2, 4, N'HP-BLV-019', 1800000, '2025-12-20', N'Đang sử dụng');
GO

-- EMP-1005: Võ Đình Khoa (Phó Phòng KT)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-020', N'Laptop Apple MacBook Pro 14" M3', N'MacBook cho Phó Phòng KT', 1, 5, N'APL-MBP14-020', 42000000, '2021-07-15', N'Đang sử dụng'),
(N'TS-021', N'Màn hình LG 27GP850 27" QHD', N'Màn hình IPS 165Hz', 1, 5, N'LG-27GP850-021', 10000000, '2021-07-15', N'Đang sử dụng'),
(N'TS-022', N'Ghế công thái học Ergohuman Plus', N'Ghế cao cấp cho PP', 2, 5, N'EH-PLUS-022', 7500000, '2021-07-15', N'Đang sử dụng'),
(N'TS-023', N'Bàn nâng hạ FlexiSpot E5', N'Bàn đứng điện tử 120x60', 2, 5, N'FS-E5-023', 4500000, '2021-07-15', N'Đang sử dụng'),
(N'TS-024', N'Bộ Logitech MX Keys + MX Master 3S', N'Combo cao cấp không dây', 5, 5, N'LG-MXC-024', 4200000, '2021-08-01', N'Đang sử dụng');
GO

-- EMP-1006: Đặng Minh Tuấn (Nhân viên KT)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-025', N'Laptop ASUS ZenBook 14 OLED', N'Laptop dev ultrabook', 1, 6, N'AS-ZB14-025', 23000000, '2023-09-10', N'Đang sử dụng'),
(N'TS-026', N'Màn hình ASUS ProArt PA278QV 27"', N'Màn hình IPS WQHD', 1, 6, N'AS-PA278-026', 9500000, '2023-09-10', N'Đang sử dụng'),
(N'TS-027', N'Ghế công thái học SIHOO M18', N'Ghế văn phòng', 2, 6, N'SH-M18-027', 2800000, '2023-09-10', N'Đang sử dụng'),
(N'TS-028', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên tiêu chuẩn', 2, 6, N'HP-BLV-028', 2500000, '2023-09-10', N'Đang sử dụng'),
(N'TS-029', N'Chuột Logitech G304', N'Chuột không dây gaming', 5, 6, N'LG-G304-029', 890000, '2023-09-15', N'Đang sử dụng');
GO

-- =====================================================
-- PHÒNG NHÂN SỰ (4 người: ID 7-10)
-- =====================================================

-- EMP-2001: Nguyễn Thị Lan (Trưởng phòng NS)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-030', N'Laptop Dell Latitude 5540', N'Laptop cho TP Nhân Sự', 1, 7, N'DL-L5540-030', 28000000, '2019-05-10', N'Đang sử dụng'),
(N'TS-031', N'Màn hình Dell P2422H 24"', N'Màn hình IPS FHD', 1, 7, N'DL-P2422H-031', 6000000, '2019-05-10', N'Đang sử dụng'),
(N'TS-032', N'Ghế công thái học Ergohuman V2', N'Ghế cao cấp cho TP', 2, 7, N'EH-V2-032', 8500000, '2019-05-10', N'Đang sử dụng'),
(N'TS-033', N'Bàn nâng hạ FlexiSpot E7', N'Bàn đứng điện tử', 2, 7, N'FS-E7-033', 6000000, '2019-05-10', N'Đang sử dụng'),
(N'TS-034', N'Điện thoại bàn Yealink T42U', N'IP Phone cho TP', 4, 7, N'YL-T42U-034', 2500000, '2019-05-15', N'Đang sử dụng');
GO

-- EMP-2002: Hoàng Văn Đức (Nhân viên NS)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-035', N'Laptop HP ProBook 450 G10', N'Laptop văn phòng', 1, 8, N'HP-PB450-035', 18000000, '2023-08-20', N'Đang sử dụng'),
(N'TS-036', N'Màn hình Samsung S24R350 24"', N'Màn hình IPS FHD', 1, 8, N'SS-S24R-036', 4500000, '2023-08-20', N'Đang sử dụng'),
(N'TS-037', N'Ghế xoay văn phòng Hòa Phát SG669', N'Ghế nhân viên', 2, 8, N'HP-SG669-037', 2200000, '2023-08-20', N'Đang sử dụng'),
(N'TS-038', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên', 2, 8, N'HP-BLV-038', 2500000, '2023-08-20', N'Đang sử dụng');
GO

-- EMP-2003: Trịnh Thanh Hà (Nhân viên NS)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-039', N'Laptop Lenovo ThinkPad E14 Gen 5', N'Laptop văn phòng', 1, 9, N'LN-E14G5-039', 16000000, '2024-02-10', N'Đang sử dụng'),
(N'TS-040', N'Màn hình Dell E2422H 24"', N'Màn hình FHD cơ bản', 1, 9, N'DL-E2422H-040', 4000000, '2024-02-10', N'Đang sử dụng'),
(N'TS-041', N'Ghế xoay văn phòng Hòa Phát SG550', N'Ghế nhân viên', 2, 9, N'HP-SG550-041', 1500000, '2024-02-10', N'Đang sử dụng'),
(N'TS-042', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên', 2, 9, N'HP-BLV-042', 2500000, '2024-02-10', N'Đang sử dụng');
GO

-- EMP-2004: Bùi Quang Huy (Phó Phòng NS)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-043', N'Laptop Dell Latitude 7440', N'Laptop cho Phó Phòng NS', 1, 10, N'DL-L7440-043', 30000000, '2021-11-10', N'Đang sử dụng'),
(N'TS-044', N'Màn hình Dell U2422H 24" USB-C', N'Màn hình IPS USB-C', 1, 10, N'DL-U2422H-044', 8000000, '2021-11-10', N'Đang sử dụng'),
(N'TS-045', N'Ghế công thái học SIHOO M57', N'Ghế văn phòng', 2, 10, N'SH-M57-045', 3500000, '2021-11-10', N'Đang sử dụng'),
(N'TS-046', N'Bàn nâng hạ FlexiSpot E5', N'Bàn đứng điện tử', 2, 10, N'FS-E5-046', 4500000, '2021-11-10', N'Đang sử dụng'),
(N'TS-047', N'Bộ Logitech MX Keys Mini + Pebble 2', N'Combo nhỏ gọn', 5, 10, N'LG-MXM-047', 2800000, '2021-11-15', N'Đang sử dụng');
GO

-- =====================================================
-- PHÒNG MARKETING (4 người: ID 11-14)
-- =====================================================

-- EMP-3001: Lý Thị Ngọc (Trưởng phòng MKT)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-048', N'Laptop Apple MacBook Pro 16" M3 Pro', N'MacBook cho TP Marketing', 1, 11, N'APL-MBP16-048', 55000000, '2020-03-20', N'Đang sử dụng'),
(N'TS-049', N'Màn hình Apple Studio Display 27"', N'Màn hình 5K Retina', 1, 11, N'APL-SD27-049', 38000000, '2020-03-20', N'Đang sử dụng'),
(N'TS-050', N'Ghế công thái học Herman Miller Aeron', N'Ghế cao cấp nhất', 2, 11, N'HM-AERON-050', 25000000, '2020-03-20', N'Đang sử dụng'),
(N'TS-051', N'Bàn nâng hạ IKEA BEKANT 160x80', N'Bàn đứng lớn', 2, 11, N'IK-BEKANT-051', 8000000, '2020-03-20', N'Đang sử dụng'),
(N'TS-052', N'Điện thoại bàn Yealink T46U', N'IP Phone cho TP', 4, 11, N'YL-T46U-052', 3200000, '2020-03-25', N'Đang sử dụng');
GO

-- EMP-3002: Phan Minh Quân (Nhân viên MKT)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-053', N'Laptop Apple MacBook Air 15" M3', N'MacBook cho designer', 1, 12, N'APL-MBA15-053', 32000000, '2025-01-15', N'Đang sử dụng'),
(N'TS-054', N'Màn hình Dell S2722QC 27" 4K', N'Màn hình 4K USB-C', 1, 12, N'DL-S2722-054', 10000000, '2025-01-15', N'Đang sử dụng'),
(N'TS-055', N'Ghế công thái học SIHOO M57', N'Ghế văn phòng', 2, 12, N'SH-M57-055', 3500000, '2025-01-15', N'Đang sử dụng'),
(N'TS-056', N'Bàn làm việc Hòa Phát 140x70', N'Bàn lớn cho designer', 2, 12, N'HP-BLV-056', 3200000, '2025-01-15', N'Đang sử dụng');
GO

-- EMP-3003: Ngô Thùy Dương (Nhân viên MKT)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-057', N'Laptop Apple MacBook Air 13" M2', N'MacBook cho content', 1, 13, N'APL-MBA13-057', 28000000, '2023-06-10', N'Đang sử dụng'),
(N'TS-058', N'Màn hình BenQ PD2705Q 27" QHD', N'Màn hình chuyên thiết kế', 1, 13, N'BQ-PD2705-058', 12000000, '2023-06-10', N'Đang sử dụng'),
(N'TS-059', N'Ghế xoay văn phòng Hòa Phát SG669', N'Ghế nhân viên', 2, 13, N'HP-SG669-059', 2200000, '2023-06-10', N'Đang sử dụng'),
(N'TS-060', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên', 2, 13, N'HP-BLV-060', 2500000, '2023-06-10', N'Đang sử dụng'),
(N'TS-061', N'Tablet Wacom Intuos Pro M', N'Bảng vẽ cho designer', 5, 13, N'WC-IPROM-061', 8500000, '2023-07-01', N'Đang sử dụng');
GO

-- EMP-3004: Hồ Tấn Phát (Thực tập sinh MKT)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-062', N'PC Dell OptiPlex 3000', N'Máy bàn cho TTS', 1, 14, N'DL-OPT3K-062', 12000000, '2026-02-20', N'Đang sử dụng'),
(N'TS-063', N'Màn hình Dell E2222H 22"', N'Màn hình FHD cơ bản', 1, 14, N'DL-E2222H-063', 3500000, '2026-02-20', N'Đang sử dụng'),
(N'TS-064', N'Ghế xoay văn phòng Hòa Phát SG550', N'Ghế cơ bản', 2, 14, N'HP-SG550-064', 1500000, '2026-02-20', N'Đang sử dụng'),
(N'TS-065', N'Bàn làm việc Hòa Phát 100x60', N'Bàn nhỏ cho TTS', 2, 14, N'HP-BLV-065', 1800000, '2026-02-20', N'Đang sử dụng');
GO

-- =====================================================
-- PHÒNG KẾ TOÁN (4 người: ID 15-18)
-- =====================================================

-- EMP-4001: Dương Thị Kim (Trưởng phòng Kế toán)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-066', N'Laptop Dell Latitude 5540', N'Laptop cho TP Kế Toán', 1, 15, N'DL-L5540-066', 28000000, '2019-08-10', N'Đang sử dụng'),
(N'TS-067', N'Màn hình Dell P2722H 27" FHD', N'Màn hình lớn xem bảng tính', 1, 15, N'DL-P2722H-067', 7500000, '2019-08-10', N'Đang sử dụng'),
(N'TS-068', N'Ghế công thái học Ergohuman V2', N'Ghế cao cấp cho TP', 2, 15, N'EH-V2-068', 8500000, '2019-08-10', N'Đang sử dụng'),
(N'TS-069', N'Bàn nâng hạ FlexiSpot E7', N'Bàn đứng điện tử', 2, 15, N'FS-E7-069', 6000000, '2019-08-10', N'Đang sử dụng'),
(N'TS-070', N'Điện thoại bàn Yealink T42U', N'IP Phone cho TP', 4, 15, N'YL-T42U-070', 2500000, '2019-08-15', N'Đang sử dụng');
GO

-- EMP-4002: Cao Văn Long (Nhân viên Kế toán)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-071', N'Laptop HP ProBook 450 G10', N'Laptop văn phòng', 1, 16, N'HP-PB450-071', 18000000, '2022-04-20', N'Đang sử dụng'),
(N'TS-072', N'Màn hình Samsung S24R350 24"', N'Màn hình IPS FHD', 1, 16, N'SS-S24R-072', 4500000, '2022-04-20', N'Đang sử dụng'),
(N'TS-073', N'Ghế xoay văn phòng Hòa Phát SG669', N'Ghế nhân viên', 2, 16, N'HP-SG669-073', 2200000, '2022-04-20', N'Đang sử dụng'),
(N'TS-074', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên', 2, 16, N'HP-BLV-074', 2500000, '2022-04-20', N'Đang sử dụng');
GO

-- EMP-4003: Mai Thị Hương (Nhân viên Kế toán)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-075', N'Laptop Lenovo ThinkPad E14 Gen 5', N'Laptop văn phòng', 1, 17, N'LN-E14G5-075', 16000000, '2024-01-15', N'Đang sử dụng'),
(N'TS-076', N'Màn hình Dell E2422H 24"', N'Màn hình FHD cơ bản', 1, 17, N'DL-E2422H-076', 4000000, '2024-01-15', N'Đang sử dụng'),
(N'TS-077', N'Ghế xoay văn phòng Hòa Phát SG550', N'Ghế nhân viên', 2, 17, N'HP-SG550-077', 1500000, '2024-01-15', N'Đang sử dụng'),
(N'TS-078', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên', 2, 17, N'HP-BLV-078', 2500000, '2024-01-15', N'Đang sử dụng');
GO

-- EMP-4004: Tạ Minh Đức (Phó Phòng Kế toán)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-079', N'Laptop Dell Latitude 7440', N'Laptop cho PP Kế Toán', 1, 18, N'DL-L7440-079', 30000000, '2021-03-10', N'Đang sử dụng'),
(N'TS-080', N'Màn hình Dell U2422H 24" USB-C', N'Màn hình IPS USB-C', 1, 18, N'DL-U2422H-080', 8000000, '2021-03-10', N'Đang sử dụng'),
(N'TS-081', N'Ghế công thái học SIHOO M57', N'Ghế văn phòng', 2, 18, N'SH-M57-081', 3500000, '2021-03-10', N'Đang sử dụng'),
(N'TS-082', N'Bàn nâng hạ FlexiSpot E5', N'Bàn đứng điện tử', 2, 18, N'FS-E5-082', 4500000, '2021-03-10', N'Đang sử dụng');
GO

-- =====================================================
-- PHÒNG KINH DOANH (4 người: ID 19-22)
-- =====================================================

-- EMP-5001: Vương Văn Thắng (Trưởng phòng KD)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-083', N'Laptop Dell Latitude 7640', N'Laptop cao cấp cho TP KD', 1, 19, N'DL-L7640-083', 35000000, '2018-10-10', N'Đang sử dụng'),
(N'TS-084', N'Màn hình Dell U2723QE 27" 4K', N'Màn hình 4K USB-C', 1, 19, N'DL-U2723-084', 14000000, '2018-10-10', N'Đang sử dụng'),
(N'TS-085', N'Ghế công thái học Ergohuman Plus', N'Ghế cao cấp cho TP', 2, 19, N'EH-PLUS-085', 7500000, '2018-10-10', N'Đang sử dụng'),
(N'TS-086', N'Bàn nâng hạ FlexiSpot E7', N'Bàn đứng điện tử', 2, 19, N'FS-E7-086', 6000000, '2018-10-10', N'Đang sử dụng'),
(N'TS-087', N'Điện thoại bàn Yealink T46U', N'IP Phone cho TP', 4, 19, N'YL-T46U-087', 3200000, '2018-10-15', N'Đang sử dụng');
GO

-- EMP-5002: Lưu Thị Thanh (Nhân viên KD)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-088', N'Laptop HP EliteBook 840 G9', N'Laptop di động cho KD', 1, 20, N'HP-EB840-088', 22000000, '2023-05-10', N'Đang sử dụng'),
(N'TS-089', N'Màn hình Samsung S24A600 24"', N'Màn hình IPS FHD', 1, 20, N'SS-S24A-089', 7500000, '2023-05-10', N'Đang sử dụng'),
(N'TS-090', N'Ghế xoay văn phòng Hòa Phát SG669', N'Ghế nhân viên', 2, 20, N'HP-SG669-090', 2200000, '2023-05-10', N'Đang sử dụng'),
(N'TS-091', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên', 2, 20, N'HP-BLV-091', 2500000, '2023-05-10', N'Đang sử dụng');
GO

-- EMP-5003: Đinh Quốc Bảo (Nhân viên KD)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-092', N'Laptop Lenovo ThinkPad T14s', N'Laptop di động cho KD', 1, 21, N'LN-T14S-092', 25000000, '2022-09-20', N'Đang sử dụng'),
(N'TS-093', N'Màn hình Dell P2422H 24"', N'Màn hình IPS FHD', 1, 21, N'DL-P2422H-093', 6000000, '2022-09-20', N'Đang sử dụng'),
(N'TS-094', N'Ghế xoay văn phòng Hòa Phát SG669', N'Ghế nhân viên', 2, 21, N'HP-SG669-094', 2200000, '2022-09-20', N'Đang sử dụng'),
(N'TS-095', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên', 2, 21, N'HP-BLV-095', 2500000, '2022-09-20', N'Đang sử dụng');
GO

-- EMP-5004: Châu Thị Yến (Thực tập sinh KD)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-096', N'PC Dell OptiPlex 3000', N'Máy bàn cho TTS', 1, 22, N'DL-OPT3K-096', 12000000, '2026-02-20', N'Đang sử dụng'),
(N'TS-097', N'Màn hình Dell E2222H 22"', N'Màn hình FHD cơ bản', 1, 22, N'DL-E2222H-097', 3500000, '2026-02-20', N'Đang sử dụng'),
(N'TS-098', N'Ghế xoay văn phòng Hòa Phát SG550', N'Ghế cơ bản', 2, 22, N'HP-SG550-098', 1500000, '2026-02-20', N'Đang sử dụng'),
(N'TS-099', N'Bàn làm việc Hòa Phát 100x60', N'Bàn nhỏ cho TTS', 2, 22, N'HP-BLV-099', 1800000, '2026-02-20', N'Đang sử dụng');
GO

-- =====================================================
-- PHÒNG HÀNH CHÍNH (3 người: ID 23-25)
-- =====================================================

-- EMP-6001: Nguyễn Hữu Phước (Trưởng phòng HC)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-100', N'Laptop Dell Latitude 5540', N'Laptop cho TP Hành Chính', 1, 23, N'DL-L5540-100', 28000000, '2020-06-10', N'Đang sử dụng'),
(N'TS-101', N'Màn hình Dell P2422H 24"', N'Màn hình IPS FHD', 1, 23, N'DL-P2422H-101', 6000000, '2020-06-10', N'Đang sử dụng'),
(N'TS-102', N'Ghế công thái học Ergohuman V2', N'Ghế cao cấp cho TP', 2, 23, N'EH-V2-102', 8500000, '2020-06-10', N'Đang sử dụng'),
(N'TS-103', N'Bàn nâng hạ FlexiSpot E7', N'Bàn đứng điện tử', 2, 23, N'FS-E7-103', 6000000, '2020-06-10', N'Đang sử dụng'),
(N'TS-104', N'Điện thoại bàn Yealink T42U', N'IP Phone cho TP', 4, 23, N'YL-T42U-104', 2500000, '2020-06-15', N'Đang sử dụng');
GO

-- EMP-6002: Trương Thị Mỹ (Nhân viên HC)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-105', N'Laptop HP ProBook 450 G10', N'Laptop văn phòng', 1, 24, N'HP-PB450-105', 18000000, '2024-04-10', N'Đang sử dụng'),
(N'TS-106', N'Màn hình Samsung S24R350 24"', N'Màn hình IPS FHD', 1, 24, N'SS-S24R-106', 4500000, '2024-04-10', N'Đang sử dụng'),
(N'TS-107', N'Ghế xoay văn phòng Hòa Phát SG669', N'Ghế nhân viên', 2, 24, N'HP-SG669-107', 2200000, '2024-04-10', N'Đang sử dụng'),
(N'TS-108', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên', 2, 24, N'HP-BLV-108', 2500000, '2024-04-10', N'Đang sử dụng');
GO

-- EMP-6003: Lâm Quốc Việt (Nhân viên HC)
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
(N'TS-109', N'Laptop Lenovo ThinkPad E14 Gen 5', N'Laptop văn phòng', 1, 25, N'LN-E14G5-109', 16000000, '2023-10-20', N'Đang sử dụng'),
(N'TS-110', N'Màn hình Dell E2422H 24"', N'Màn hình FHD', 1, 25, N'DL-E2422H-110', 4000000, '2023-10-20', N'Đang sử dụng'),
(N'TS-111', N'Ghế xoay văn phòng Hòa Phát SG550', N'Ghế nhân viên', 2, 25, N'HP-SG550-111', 1500000, '2023-10-20', N'Đang sử dụng'),
(N'TS-112', N'Bàn làm việc Hòa Phát 120x60', N'Bàn nhân viên', 2, 25, N'HP-BLV-112', 2500000, '2023-10-20', N'Đang sử dụng');
GO

-- =====================================================
-- THIẾT BỊ DÙNG CHUNG + DỰ PHÒNG
-- =====================================================
INSERT INTO Assets (AssetCode, AssetName, Description, CategoryId, AssignedToEmployeeId, SerialNumber, PurchasePrice, PurchaseDate, Status) VALUES
-- Máy in dùng chung (không gán NV)
(N'TS-113', N'Máy in HP LaserJet Pro M404dn', N'Máy in laser đen trắng — Tầng 1', 1, NULL, N'HP-LJ-M404-113', 5500000, '2025-06-01', N'Đang sử dụng'),
(N'TS-114', N'Máy in màu HP Color LaserJet Pro M255dw', N'Máy in laser màu — Tầng 2', 1, NULL, N'HP-CLJ-M255-114', 8500000, '2025-06-01', N'Đang sử dụng'),
(N'TS-115', N'Máy in HP LaserJet Pro M428fdw', N'Máy in đa năng — Phòng HC', 1, NULL, N'HP-LJ-M428-115', 9000000, '2024-01-10', N'Đang sử dụng'),

-- Điện thoại bàn phòng họp (không gán NV)
(N'TS-116', N'Điện thoại hội nghị Yealink CP920', N'Speakerphone — Phòng họp lớn', 4, NULL, N'YL-CP920-116', 6500000, '2025-03-01', N'Đang sử dụng'),
(N'TS-117', N'Điện thoại hội nghị Poly Trio C60', N'Conference phone — Phòng họp nhỏ', 4, NULL, N'PL-TC60-117', 12000000, '2025-03-01', N'Đang sử dụng'),

-- Thiết bị dự phòng (Sẵn sàng — chưa gán)
(N'TS-118', N'Laptop Dell Latitude 5440 (dự phòng)', N'Laptop dự phòng kho IT', 1, NULL, N'DL-L5440-118', 22000000, '2025-08-01', N'Sẵn sàng'),
(N'TS-119', N'Laptop HP ProBook 440 G10 (dự phòng)', N'Laptop dự phòng kho IT', 1, NULL, N'HP-PB440-119', 17000000, '2025-08-01', N'Sẵn sàng'),
(N'TS-120', N'Màn hình Dell E2422H 24" (dự phòng)', N'Màn hình dự phòng', 1, NULL, N'DL-E2422H-120', 4000000, '2025-08-01', N'Sẵn sàng'),
(N'TS-121', N'Ghế xoay Hòa Phát SG550 (dự phòng)', N'Ghế dự phòng kho HC', 2, NULL, N'HP-SG550-121', 1500000, '2025-08-01', N'Sẵn sàng'),
(N'TS-122', N'Bàn làm việc Hòa Phát 120x60 (dự phòng)', N'Bàn dự phòng kho HC', 2, NULL, N'HP-BLV-122', 2500000, '2025-08-01', N'Sẵn sàng'),

-- Thiết bị đang bảo trì
(N'TS-123', N'Laptop Dell XPS 13 (bảo trì)', N'Đang sửa chữa tại TTBH Dell', 1, NULL, N'DL-XPS13-123', 28000000, '2023-06-01', N'Bảo trì'),
(N'TS-124', N'Máy in HP LaserJet Pro (bảo trì)', N'Đang thay drum và mực', 1, NULL, N'HP-LJ-PRO-124', 4500000, '2023-01-15', N'Bảo trì'),

-- Thiết bị thanh lý
(N'TS-125', N'Laptop Lenovo ThinkPad T480 (thanh lý)', N'Máy cũ 5 năm — chờ thanh lý', 1, NULL, N'LN-T480-125', 8000000, '2019-06-01', N'Thanh lý'),
(N'TS-126', N'Màn hình Samsung 22" (thanh lý)', N'Màn hình cũ hỏng panel', 1, NULL, N'SS-22-126', 2500000, '2019-06-01', N'Thanh lý');
GO

-- =====================================================
-- QUERIES MẪU ĐỂ KIỂM TRA DỮ LIỆU
-- =====================================================

-- Xem tất cả nhân viên kèm phòng ban và chức vụ
-- SELECT e.EmployeeCode, e.FullName, d.DepartmentName, p.PositionName, FORMAT(e.Salary, 'N0') AS Salary
-- FROM Employees e
-- INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
-- INNER JOIN Positions p ON e.PositionId = p.PositionId
-- ORDER BY d.DepartmentName, p.Level DESC;

-- Xem chấm công của Nguyễn Bảo Hân
-- EXEC sp_GetAttendanceByEmployee @EmployeeId = 2;

-- Xem tổng trừ lương tháng 6/2026
-- EXEC sp_GetMonthlyDeductions @EmployeeId = 2, @Month = 6, @Year = 2026;

-- Xem tổng hợp chấm công
-- SELECT * FROM vw_EmployeeAttendanceSummary ORDER BY TotalDeduction DESC;

-- Xem toàn bộ tài sản kèm thông tin NV và danh mục
-- SELECT a.AssetCode, a.AssetName, c.CategoryName, 
--        ISNULL(e.FullName, N'Chưa cấp phát') AS AssignedTo,
--        FORMAT(a.PurchasePrice, 'N0') AS Price, a.Status
-- FROM Assets a
-- INNER JOIN AssetCategories c ON a.CategoryId = c.CategoryId
-- LEFT JOIN Employees e ON a.AssignedToEmployeeId = e.EmployeeId
-- WHERE a.IsActive = 1
-- ORDER BY a.AssetCode;

-- Xem danh sách nhân viên chưa có tài sản
-- SELECT e.EmployeeCode, e.FullName, d.DepartmentName
-- FROM Employees e
-- INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
-- WHERE e.EmployeeId NOT IN (SELECT DISTINCT AssignedToEmployeeId FROM Assets WHERE AssignedToEmployeeId IS NOT NULL AND IsActive = 1)
--   AND e.IsActive = 1;

-- Thống kê tài sản theo trạng thái
-- SELECT Status, COUNT(*) AS Total, FORMAT(SUM(PurchasePrice), 'N0') AS TotalValue
-- FROM Assets WHERE IsActive = 1 GROUP BY Status;

-- =====================================================
-- 9. Dữ liệu Yêu cầu mẫu (Requests)
-- =====================================================
INSERT INTO Requests (RequestCode, EmployeeId, RequestType, Title, Description, StartDate, EndDate, AssetId, Status, Priority, ReviewerId, ReviewNote, ReviewedAt) VALUES
(N'REQ-2026-0001', 2, N'Leave', N'Xin nghỉ ốm', N'Bị cảm cúm nên xin nghỉ 2 ngày', '2026-08-10', '2026-08-11', NULL, N'Approved', N'Medium', 1, N'Đồng ý, giữ gìn sức khỏe', '2026-08-09'),
(N'REQ-2026-0002', 5, N'Leave', N'Nghỉ phép năm', N'Về quê thăm gia đình', '2026-08-20', '2026-08-22', NULL, N'Pending', N'Medium', NULL, NULL, NULL),
(N'REQ-2026-0003', 2, N'AssetFix', N'Chuột hỏng nút cuộn', N'Chuột Logitech MK270 bị hỏng nút cuộn giữa không xài được', NULL, NULL, 11, N'Pending', N'Low', NULL, NULL, NULL),
(N'REQ-2026-0004', 3, N'AssetNew', N'Xin cấp thêm 1 màn hình phụ', N'Cần màn hình phụ để xem báo cáo dễ hơn', NULL, NULL, NULL, N'Rejected', N'Medium', 1, N'Hiện tại kho đang hết màn hình dự phòng', '2026-08-13');
GO

