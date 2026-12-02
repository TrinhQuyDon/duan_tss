using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SimpleERP.API.Data;
#nullable disable
namespace SimpleERP.API.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260805064723_AddAssetTables")]
    partial class AddAssetTables
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.9")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);
            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);
            modelBuilder.Entity("SimpleERP.API.Data.Entities.AssetCategoryEntity", b =>
                {
                    b.Property<int>("CategoryId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("CategoryId"));
                    b.Property<string>("CategoryCode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<string>("CategoryName")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");
                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");
                    b.Property<string>("Description")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");
                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");
                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");
                    b.HasKey("CategoryId");
                    b.HasIndex("CategoryCode")
                        .IsUnique();
                    b.ToTable("AssetCategories");
                    b.HasData(
                        new
                        {
                            CategoryId = 1,
                            CategoryCode = "DM-IT",
                            CategoryName = "Thiết bị IT",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Laptop, PC, màn hình, chuột, bàn phím",
                            IsActive = true,
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            CategoryId = 2,
                            CategoryCode = "DM-NT",
                            CategoryName = "Nội thất",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Bàn, ghế, tủ, kệ văn phòng",
                            IsActive = true,
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            CategoryId = 3,
                            CategoryCode = "DM-VP",
                            CategoryName = "Văn phòng phẩm",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Giấy, bút, sổ, mực in",
                            IsActive = true,
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            CategoryId = 4,
                            CategoryCode = "DM-DT",
                            CategoryName = "Điện thoại",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Điện thoại bàn, điện thoại di động công ty",
                            IsActive = true,
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        });
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.AssetEntity", b =>
                {
                    b.Property<int>("AssetId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("AssetId"));
                    b.Property<string>("AssetCode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<string>("AssetName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");
                    b.Property<int?>("AssignedToEmployeeId")
                        .HasColumnType("int");
                    b.Property<int>("CategoryId")
                        .HasColumnType("int");
                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");
                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");
                    b.Property<string>("ImageUrl")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");
                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");
                    b.Property<DateOnly?>("PurchaseDate")
                        .HasColumnType("date");
                    b.Property<decimal>("PurchasePrice")
                        .HasColumnType("decimal(18,2)");
                    b.Property<string>("SerialNumber")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");
                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");
                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");
                    b.HasKey("AssetId");
                    b.HasIndex("AssetCode")
                        .IsUnique();
                    b.HasIndex("AssignedToEmployeeId");
                    b.HasIndex("CategoryId");
                    b.ToTable("Assets");
                    b.HasData(
                        new
                        {
                            AssetId = 1,
                            AssetCode = "TS-001",
                            AssetName = "Laptop Dell XPS 15",
                            AssignedToEmployeeId = 2,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Laptop cao cấp cho lập trình viên",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2026, 1, 15),
                            PurchasePrice = 35000000m,
                            SerialNumber = "DL-XPS15-2026-001",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 2,
                            AssetCode = "TS-002",
                            AssetName = "Màn hình LG 27 inch 4K",
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Màn hình phụ cho thiết kế",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2026, 2, 10),
                            PurchasePrice = 12000000m,
                            SerialNumber = "LG-27UK850-002",
                            Status = "Sẵn sàng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 3,
                            AssetCode = "TS-003",
                            AssetName = "Ghế công thái học Ergohuman",
                            AssignedToEmployeeId = 1,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Ghế văn phòng cao cấp",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2026, 1, 5),
                            PurchasePrice = 8500000m,
                            SerialNumber = "EH-V2-003",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 4,
                            AssetCode = "TS-004",
                            AssetName = "Bàn nâng hạ FlexiSpot",
                            AssignedToEmployeeId = 3,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Bàn đứng điện tử cho sức khỏe",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2026, 3, 1),
                            PurchasePrice = 6000000m,
                            SerialNumber = "FS-E7-004",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 5,
                            AssetCode = "TS-005",
                            AssetName = "Máy in HP LaserJet Pro",
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Máy in laser đen trắng cho phòng HC",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2026, 2, 20),
                            PurchasePrice = 4500000m,
                            SerialNumber = "HP-LJ-PRO-005",
                            Status = "Bảo trì",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        });
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.AttendanceRecordEntity", b =>
                {
                    b.Property<int>("AttendanceId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("AttendanceId"));
                    b.Property<TimeOnly?>("CheckInTime")
                        .HasColumnType("time");
                    b.Property<TimeOnly?>("CheckOutTime")
                        .HasColumnType("time");
                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");
                    b.Property<decimal>("DeductionAmount")
                        .HasColumnType("decimal(18,0)");
                    b.Property<int>("EarlyLeaveMinutes")
                        .HasColumnType("int");
                    b.Property<int>("EmployeeId")
                        .HasColumnType("int");
                    b.Property<int>("LateMinutes")
                        .HasColumnType("int");
                    b.Property<string>("Note")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");
                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");
                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");
                    b.Property<DateOnly>("WorkDate")
                        .HasColumnType("date");
                    b.HasKey("AttendanceId");
                    b.HasIndex("EmployeeId", "WorkDate")
                        .IsUnique();
                    b.ToTable("AttendanceRecords");
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.DepartmentEntity", b =>
                {
                    b.Property<int>("DepartmentId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("DepartmentId"));
                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");
                    b.Property<string>("DepartmentCode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<string>("DepartmentName")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");
                    b.Property<string>("Description")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");
                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");
                    b.Property<int?>("ManagerId")
                        .HasColumnType("int");
                    b.Property<string>("Phone")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");
                    b.HasKey("DepartmentId");
                    b.HasIndex("DepartmentCode")
                        .IsUnique();
                    b.HasIndex("ManagerId");
                    b.ToTable("Departments");
                    b.HasData(
                        new
                        {
                            DepartmentId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DepartmentCode = "PB-KT",
                            DepartmentName = "Phòng Kỹ Thuật",
                            Description = "Phụ trách phát triển phần mềm và hệ thống IT",
                            IsActive = true,
                            Phone = "028-1234-5601",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            DepartmentId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DepartmentCode = "PB-NS",
                            DepartmentName = "Phòng Nhân Sự",
                            Description = "Quản lý tuyển dụng, đào tạo và phúc lợi nhân viên",
                            IsActive = true,
                            Phone = "028-1234-5602",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            DepartmentId = 3,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DepartmentCode = "PB-MKT",
                            DepartmentName = "Phòng Marketing",
                            Description = "Chiến lược marketing và truyền thông thương hiệu",
                            IsActive = true,
                            Phone = "028-1234-5603",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            DepartmentId = 4,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DepartmentCode = "PB-KeTo",
                            DepartmentName = "Phòng Kế Toán",
                            Description = "Quản lý tài chính, kế toán và thuế",
                            IsActive = true,
                            Phone = "028-1234-5604",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            DepartmentId = 5,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DepartmentCode = "PB-KD",
                            DepartmentName = "Phòng Kinh Doanh",
                            Description = "Phát triển kinh doanh và chăm sóc khách hàng",
                            IsActive = true,
                            Phone = "028-1234-5605",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            DepartmentId = 6,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DepartmentCode = "PB-HC",
                            DepartmentName = "Phòng Hành Chính",
                            Description = "Quản lý hành chính, văn phòng và hậu cần",
                            IsActive = true,
                            Phone = "028-1234-5606",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        });
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.EmployeeEntity", b =>
                {
                    b.Property<int>("EmployeeId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("EmployeeId"));
                    b.Property<string>("Address")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");
                    b.Property<string>("Avatar")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");
                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");
                    b.Property<DateOnly?>("DateOfBirth")
                        .HasColumnType("date");
                    b.Property<int>("DepartmentId")
                        .HasColumnType("int");
                    b.Property<string>("Email")
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");
                    b.Property<string>("EmployeeCode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<string>("FullName")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");
                    b.Property<string>("Gender")
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");
                    b.Property<DateOnly>("HireDate")
                        .HasColumnType("date");
                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");
                    b.Property<string>("PasswordHash")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");
                    b.Property<string>("Phone")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<int>("PositionId")
                        .HasColumnType("int");
                    b.Property<string>("RefreshToken")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");
                    b.Property<DateTime?>("RefreshTokenExpiryTime")
                        .HasColumnType("datetime2");
                    b.Property<string>("Role")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<decimal>("Salary")
                        .HasColumnType("decimal(18,0)");
                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");
                    b.Property<string>("Username")
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");
                    b.HasKey("EmployeeId");
                    b.HasIndex("DepartmentId");
                    b.HasIndex("Email")
                        .IsUnique()
                        .HasFilter("[Email] IS NOT NULL");
                    b.HasIndex("EmployeeCode")
                        .IsUnique();
                    b.HasIndex("PositionId");
                    b.HasIndex("Username")
                        .IsUnique()
                        .HasFilter("[Username] IS NOT NULL");
                    b.ToTable("Employees");
                    b.HasData(
                        new
                        {
                            EmployeeId = 1,
                            Address = "123 Nguyễn Huệ, Q.1, TP.HCM",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DateOfBirth = new DateOnly(1985, 3, 15),
                            DepartmentId = 1,
                            Email = "an.tran@attendpro.vn",
                            EmployeeCode = "NV-001",
                            FullName = "Trần Văn An",
                            Gender = "Nam",
                            HireDate = new DateOnly(2020, 1, 15),
                            IsActive = true,
                            PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=",
                            Phone = "0901234567",
                            PositionId = 1,
                            Role = "admin",
                            Salary = 50000000m,
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Username = "admin"
                        },
                        new
                        {
                            EmployeeId = 2,
                            Address = "456 Lê Lợi, Q.3, TP.HCM",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DateOfBirth = new DateOnly(1998, 7, 22),
                            DepartmentId = 1,
                            Email = "han.nguyen@attendpro.vn",
                            EmployeeCode = "NV-002",
                            FullName = "Nguyễn Bảo Hân",
                            Gender = "Nữ",
                            HireDate = new DateOnly(2024, 6, 1),
                            IsActive = true,
                            PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=",
                            Phone = "0912345678",
                            PositionId = 5,
                            Role = "employee",
                            Salary = 15000000m,
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Username = "hannguyen"
                        },
                        new
                        {
                            EmployeeId = 3,
                            Address = "789 Trần Hưng Đạo, Q.5, TP.HCM",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DateOfBirth = new DateOnly(1995, 11, 8),
                            DepartmentId = 2,
                            Email = "tu.le@attendpro.vn",
                            EmployeeCode = "NV-003",
                            FullName = "Lê Thị Cẩm Tú",
                            Gender = "Nữ",
                            HireDate = new DateOnly(2021, 3, 1),
                            IsActive = true,
                            PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=",
                            Phone = "0923456789",
                            PositionId = 3,
                            Role = "employee",
                            Salary = 30000000m,
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Username = "tule"
                        },
                        new
                        {
                            EmployeeId = 4,
                            Address = "321 Võ Văn Tần, Q.3, TP.HCM",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DateOfBirth = new DateOnly(1992, 5, 30),
                            DepartmentId = 3,
                            Email = "duc.pham@attendpro.vn",
                            EmployeeCode = "NV-004",
                            FullName = "Phạm Minh Đức",
                            Gender = "Nam",
                            HireDate = new DateOnly(2022, 8, 15),
                            IsActive = true,
                            PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=",
                            Phone = "0934567890",
                            PositionId = 3,
                            Role = "employee",
                            Salary = 30000000m,
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Username = "ducpham"
                        },
                        new
                        {
                            EmployeeId = 5,
                            Address = "654 Hai Bà Trưng, Q.1, TP.HCM",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DateOfBirth = new DateOnly(1997, 9, 12),
                            DepartmentId = 4,
                            Email = "mai.hoang@attendpro.vn",
                            EmployeeCode = "NV-005",
                            FullName = "Hoàng Thị Mai",
                            Gender = "Nữ",
                            HireDate = new DateOnly(2023, 1, 10),
                            IsActive = true,
                            PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=",
                            Phone = "0945678901",
                            PositionId = 5,
                            Role = "employee",
                            Salary = 15000000m,
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Username = "maihoang"
                        });
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.PositionEntity", b =>
                {
                    b.Property<int>("PositionId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("PositionId"));
                    b.Property<decimal>("BaseSalary")
                        .HasColumnType("decimal(18,0)");
                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");
                    b.Property<string>("Description")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");
                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");
                    b.Property<int>("Level")
                        .HasColumnType("int");
                    b.Property<string>("PositionCode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<string>("PositionName")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");
                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");
                    b.HasKey("PositionId");
                    b.HasIndex("PositionCode")
                        .IsUnique();
                    b.ToTable("Positions");
                    b.HasData(
                        new
                        {
                            PositionId = 1,
                            BaseSalary = 50000000m,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Lãnh đạo cấp cao, quản lý điều hành toàn công ty",
                            IsActive = true,
                            Level = 5,
                            PositionCode = "CV-GD",
                            PositionName = "Giám Đốc",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            PositionId = 2,
                            BaseSalary = 40000000m,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Hỗ trợ Giám đốc quản lý các hoạt động công ty",
                            IsActive = true,
                            Level = 4,
                            PositionCode = "CV-PGD",
                            PositionName = "Phó Giám Đốc",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            PositionId = 3,
                            BaseSalary = 30000000m,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Quản lý và điều hành hoạt động phòng ban",
                            IsActive = true,
                            Level = 3,
                            PositionCode = "CV-TP",
                            PositionName = "Trưởng Phòng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            PositionId = 4,
                            BaseSalary = 22000000m,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Hỗ trợ Trưởng phòng quản lý công việc phòng ban",
                            IsActive = true,
                            Level = 2,
                            PositionCode = "CV-PP",
                            PositionName = "Phó Phòng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            PositionId = 5,
                            BaseSalary = 15000000m,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Thực hiện công việc chuyên môn theo phân công",
                            IsActive = true,
                            Level = 1,
                            PositionCode = "CV-NV",
                            PositionName = "Nhân Viên",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        });
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.SalaryDeductionEntity", b =>
                {
                    b.Property<int>("DeductionId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("DeductionId"));
                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");
                    b.Property<decimal>("DeductionAmount")
                        .HasColumnType("decimal(18,0)");
                    b.Property<string>("DeductionName")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");
                    b.Property<string>("Description")
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");
                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");
                    b.Property<int>("MaxLateMinutes")
                        .HasColumnType("int");
                    b.Property<int>("MinLateMinutes")
                        .HasColumnType("int");
                    b.HasKey("DeductionId");
                    b.ToTable("SalaryDeductions");
                    b.HasData(
                        new
                        {
                            DeductionId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DeductionAmount = 50000m,
                            DeductionName = "Trễ dưới 15 phút",
                            Description = "Nhắc nhở",
                            IsActive = true,
                            MaxLateMinutes = 15,
                            MinLateMinutes = 1
                        },
                        new
                        {
                            DeductionId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DeductionAmount = 100000m,
                            DeductionName = "Trễ 15-30 phút",
                            Description = "Trừ lương nhẹ",
                            IsActive = true,
                            MaxLateMinutes = 30,
                            MinLateMinutes = 16
                        },
                        new
                        {
                            DeductionId = 3,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DeductionAmount = 200000m,
                            DeductionName = "Trễ 30-60 phút",
                            Description = "Trừ lương trung bình",
                            IsActive = true,
                            MaxLateMinutes = 60,
                            MinLateMinutes = 31
                        },
                        new
                        {
                            DeductionId = 4,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DeductionAmount = 500000m,
                            DeductionName = "Trễ trên 60 phút",
                            Description = "Trừ lương nặng",
                            IsActive = true,
                            MaxLateMinutes = 999,
                            MinLateMinutes = 61
                        },
                        new
                        {
                            DeductionId = 5,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            DeductionAmount = 1000000m,
                            DeductionName = "Bỏ ca",
                            Description = "Không chấm công cả ngày",
                            IsActive = true,
                            MaxLateMinutes = 9999,
                            MinLateMinutes = 9999
                        });
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.AssetEntity", b =>
                {
                    b.HasOne("SimpleERP.API.Data.Entities.EmployeeEntity", "AssignedEmployee")
                        .WithMany()
                        .HasForeignKey("AssignedToEmployeeId")
                        .OnDelete(DeleteBehavior.SetNull);
                    b.HasOne("SimpleERP.API.Data.Entities.AssetCategoryEntity", "Category")
                        .WithMany("Assets")
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                    b.Navigation("AssignedEmployee");
                    b.Navigation("Category");
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.AttendanceRecordEntity", b =>
                {
                    b.HasOne("SimpleERP.API.Data.Entities.EmployeeEntity", "Employee")
                        .WithMany("AttendanceRecords")
                        .HasForeignKey("EmployeeId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                    b.Navigation("Employee");
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.DepartmentEntity", b =>
                {
                    b.HasOne("SimpleERP.API.Data.Entities.EmployeeEntity", "Manager")
                        .WithMany()
                        .HasForeignKey("ManagerId")
                        .OnDelete(DeleteBehavior.SetNull);
                    b.Navigation("Manager");
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.EmployeeEntity", b =>
                {
                    b.HasOne("SimpleERP.API.Data.Entities.DepartmentEntity", "Department")
                        .WithMany("Employees")
                        .HasForeignKey("DepartmentId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                    b.HasOne("SimpleERP.API.Data.Entities.PositionEntity", "Position")
                        .WithMany("Employees")
                        .HasForeignKey("PositionId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                    b.Navigation("Department");
                    b.Navigation("Position");
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.AssetCategoryEntity", b =>
                {
                    b.Navigation("Assets");
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.DepartmentEntity", b =>
                {
                    b.Navigation("Employees");
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.EmployeeEntity", b =>
                {
                    b.Navigation("AttendanceRecords");
                });
            modelBuilder.Entity("SimpleERP.API.Data.Entities.PositionEntity", b =>
                {
                    b.Navigation("Employees");
                });
#pragma warning restore 612, 618
        }
    }
}
