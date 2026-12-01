-- Chọn CRM_DB2 trong SSMS trước khi chạy. Bản script này chỉ tạo bảng còn thiếu.
IF OBJECT_ID(N'dbo.nhan_vien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.nhan_vien (
        ma_nhan_vien INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_nhan_vien PRIMARY KEY,
        ten_dang_nhap VARCHAR(50) NOT NULL
            CONSTRAINT UQ_nv_ten_dang_nhap UNIQUE,
        email VARCHAR(100) NOT NULL
            CONSTRAINT UQ_nv_email UNIQUE,
        mat_khau VARCHAR(255) NOT NULL,
        ho_ten NVARCHAR(100) NOT NULL,
        so_dien_thoai VARCHAR(10) NOT NULL,
        vai_tro NVARCHAR(20) NOT NULL,
        dang_hoat_dong BIT NOT NULL
            CONSTRAINT DF_nv_hoat_dong DEFAULT 1,
        ngay_tao DATETIME NOT NULL
            CONSTRAINT DF_nv_ngay_tao DEFAULT GETDATE(),
        CONSTRAINT CK_nv_email CHECK (email LIKE '%_@_%._%'),
        CONSTRAINT CK_nv_sdt CHECK (
            LEN(so_dien_thoai) = 10 AND so_dien_thoai NOT LIKE '%[^0-9]%'
        ),
        CONSTRAINT CK_nv_vai_tro CHECK (vai_tro IN (N'Quản trị viên', N'Nhân viên'))
    );
END;
GO

IF (
    SELECT COUNT(*)
    FROM dbo.nhan_vien
    WHERE vai_tro = N'Quản trị viên'
) > 1
    THROW 50001, 'CRM_DB2 has multiple administrator accounts; resolve them before applying the single-admin constraint.', 1;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.nhan_vien') AND name = N'UX_nhan_vien_single_admin'
)
    CREATE UNIQUE INDEX UX_nhan_vien_single_admin
        ON dbo.nhan_vien(vai_tro)
        WHERE vai_tro = N'Quản trị viên';
GO

IF OBJECT_ID(N'dbo.khach_hang', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.khach_hang (
        ma_khach_hang INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_khach_hang PRIMARY KEY,
        ten_dang_nhap VARCHAR(50) NOT NULL
            CONSTRAINT UQ_kh_ten_dang_nhap UNIQUE,
        email VARCHAR(100) NOT NULL
            CONSTRAINT UQ_kh_email UNIQUE,
        mat_khau VARCHAR(255) NOT NULL,
        ho_ten NVARCHAR(100) NOT NULL,
        so_dien_thoai VARCHAR(10) NOT NULL,
        CONSTRAINT CK_kh_email CHECK (email LIKE '%_@_%._%'),
        CONSTRAINT CK_kh_sdt CHECK (
            LEN(so_dien_thoai) = 10 AND so_dien_thoai NOT LIKE '%[^0-9]%'
        )
    );
END;
GO

IF OBJECT_ID(N'dbo.phieu_tu_van', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.phieu_tu_van (
        ma_phieu INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_phieu PRIMARY KEY,
        ma_khach_hang INT NOT NULL,
        ma_nhan_vien_phu_trach INT NULL,
        dich_vu NVARCHAR(100) NOT NULL,
        ho_ten_lien_he NVARCHAR(100) NOT NULL,
        sdt_lien_he VARCHAR(10) NOT NULL,
        noi_dung NVARCHAR(1000) NOT NULL,
        trang_thai NVARCHAR(20) NOT NULL
            CONSTRAINT DF_phieu_trang_thai DEFAULT N'Chưa tư vấn',
        ngay_gui DATETIME NOT NULL
            CONSTRAINT DF_phieu_ngay_gui DEFAULT GETDATE(),
        CONSTRAINT FK_phieu_khach_hang FOREIGN KEY (ma_khach_hang)
            REFERENCES dbo.khach_hang(ma_khach_hang) ON DELETE CASCADE,
        CONSTRAINT FK_phieu_nhan_vien FOREIGN KEY (ma_nhan_vien_phu_trach)
            REFERENCES dbo.nhan_vien(ma_nhan_vien),
        CONSTRAINT CK_phieu_sdt CHECK (
            LEN(sdt_lien_he) = 10 AND sdt_lien_he NOT LIKE '%[^0-9]%'
        ),
        CONSTRAINT CK_phieu_trang_thai CHECK (
            trang_thai IN (N'Chưa tư vấn', N'Đang tư vấn', N'Đã chốt', N'Khách hủy')
        )
    );
END;
GO

IF OBJECT_ID(N'dbo.ghi_chu_cham_soc', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ghi_chu_cham_soc (
        ma_ghi_chu INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_ghi_chu PRIMARY KEY,
        ma_phieu INT NOT NULL,
        ma_nhan_vien INT NOT NULL,
        noi_dung_ghi_chu NVARCHAR(1000) NOT NULL,
        ngay_ghi DATETIME NOT NULL
            CONSTRAINT DF_gc_ngay_ghi DEFAULT GETDATE(),
        CONSTRAINT FK_gc_phieu FOREIGN KEY (ma_phieu)
            REFERENCES dbo.phieu_tu_van(ma_phieu) ON DELETE CASCADE,
        CONSTRAINT FK_gc_nhan_vien FOREIGN KEY (ma_nhan_vien)
            REFERENCES dbo.nhan_vien(ma_nhan_vien)
    );
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.phieu_tu_van') AND name = N'IX_phieu_khach_hang'
)
    CREATE INDEX IX_phieu_khach_hang ON dbo.phieu_tu_van(ma_khach_hang);
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.phieu_tu_van') AND name = N'IX_phieu_nhan_vien'
)
    CREATE INDEX IX_phieu_nhan_vien ON dbo.phieu_tu_van(ma_nhan_vien_phu_trach);
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.phieu_tu_van') AND name = N'IX_phieu_trang_thai'
)
    CREATE INDEX IX_phieu_trang_thai ON dbo.phieu_tu_van(trang_thai);
GO
