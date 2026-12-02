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
    [Migration("20260814023841_UpdateManagerRoles")]
    partial class UpdateManagerRoles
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
                        },
                        new
                        {
                            CategoryId = 5,
                            CategoryCode = "DM-PK",
                            CategoryName = "Phụ kiện",
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Chuột, bàn phím, tai nghe, sạc, cáp",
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
                            AssignedToEmployeeId = 1,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Laptop cao cấp cho Giám Đốc",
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
                            AssetName = "Màn hình Dell U2723QE 27\" 4K",
                            AssignedToEmployeeId = 1,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Màn hình 27 inch IPS 4K USB-C",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2026, 1, 15),
                            PurchasePrice = 14000000m,
                            SerialNumber = "DL-U2723QE-002",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 3,
                            AssetCode = "TS-003",
                            AssetName = "Ghế công thái học Ergohuman V2",
                            AssignedToEmployeeId = 1,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Ghế văn phòng cao cấp lưng lưới",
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
                            AssetName = "Bàn nâng hạ FlexiSpot E7",
                            AssignedToEmployeeId = 1,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Bàn đứng điện tử 140x70cm",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2026, 1, 5),
                            PurchasePrice = 6000000m,
                            SerialNumber = "FS-E7-004",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 5,
                            AssetCode = "TS-005",
                            AssetName = "Điện thoại bàn Yealink T46U",
                            AssignedToEmployeeId = 1,
                            CategoryId = 4,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "IP Phone cho Giám Đốc",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2026, 1, 10),
                            PurchasePrice = 3200000m,
                            SerialNumber = "YL-T46U-005",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 6,
                            AssetCode = "TS-006",
                            AssetName = "Bộ Logitech MX Keys + MX Master 3S",
                            AssignedToEmployeeId = 1,
                            CategoryId = 5,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Combo chuột phím cao cấp",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2026, 1, 15),
                            PurchasePrice = 4200000m,
                            SerialNumber = "LG-MXC-006",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 7,
                            AssetCode = "TS-007",
                            AssetName = "Laptop Lenovo ThinkPad T14s",
                            AssignedToEmployeeId = 2,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Laptop lập trình cho dev",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2024, 6, 20),
                            PurchasePrice = 25000000m,
                            SerialNumber = "LN-T14S-2024-007",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 8,
                            AssetCode = "TS-008",
                            AssetName = "Màn hình LG 27UK850 27\" 4K",
                            AssignedToEmployeeId = 2,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Màn hình phụ cho lập trình",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2024, 6, 20),
                            PurchasePrice = 12000000m,
                            SerialNumber = "LG-27UK850-008",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 9,
                            AssetCode = "TS-009",
                            AssetName = "Ghế công thái học SIHOO M57",
                            AssignedToEmployeeId = 2,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Ghế văn phòng lưng lưới",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2024, 6, 20),
                            PurchasePrice = 3500000m,
                            SerialNumber = "SH-M57-009",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 10,
                            AssetCode = "TS-010",
                            AssetName = "Bàn làm việc Hòa Phát 120x60",
                            AssignedToEmployeeId = 2,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Bàn nhân viên tiêu chuẩn",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2024, 6, 20),
                            PurchasePrice = 2500000m,
                            SerialNumber = "HP-BLV-010",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 11,
                            AssetCode = "TS-011",
                            AssetName = "Bộ chuột + bàn phím Logitech MK270",
                            AssignedToEmployeeId = 2,
                            CategoryId = 5,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Combo không dây",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2024, 6, 20),
                            PurchasePrice = 650000m,
                            SerialNumber = "LG-MK270-011",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 12,
                            AssetCode = "TS-012",
                            AssetName = "Laptop Dell Latitude 5540",
                            AssignedToEmployeeId = 3,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Laptop cho TP Nhân Sự",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2021, 3, 10),
                            PurchasePrice = 28000000m,
                            SerialNumber = "DL-L5540-012",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 13,
                            AssetCode = "TS-013",
                            AssetName = "Màn hình Dell P2422H 24\"",
                            AssignedToEmployeeId = 3,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Màn hình IPS FHD",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2021, 3, 10),
                            PurchasePrice = 6000000m,
                            SerialNumber = "DL-P2422H-013",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 14,
                            AssetCode = "TS-014",
                            AssetName = "Ghế công thái học Ergohuman V2",
                            AssignedToEmployeeId = 3,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Ghế cao cấp cho TP",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2021, 3, 10),
                            PurchasePrice = 8500000m,
                            SerialNumber = "EH-V2-014",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 15,
                            AssetCode = "TS-015",
                            AssetName = "Bàn nâng hạ FlexiSpot E7",
                            AssignedToEmployeeId = 3,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Bàn đứng điện tử",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2021, 3, 10),
                            PurchasePrice = 6000000m,
                            SerialNumber = "FS-E7-015",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 16,
                            AssetCode = "TS-016",
                            AssetName = "Điện thoại bàn Yealink T42U",
                            AssignedToEmployeeId = 3,
                            CategoryId = 4,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "IP Phone cho TP NS",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2021, 3, 15),
                            PurchasePrice = 2500000m,
                            SerialNumber = "YL-T42U-016",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 17,
                            AssetCode = "TS-017",
                            AssetName = "Laptop Apple MacBook Pro 16\" M3 Pro",
                            AssignedToEmployeeId = 4,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "MacBook cho TP Marketing",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2022, 8, 20),
                            PurchasePrice = 55000000m,
                            SerialNumber = "APL-MBP16-017",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 18,
                            AssetCode = "TS-018",
                            AssetName = "Màn hình Dell S2722QC 27\" 4K",
                            AssignedToEmployeeId = 4,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Màn hình 4K USB-C cho design",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2022, 8, 20),
                            PurchasePrice = 10000000m,
                            SerialNumber = "DL-S2722-018",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 19,
                            AssetCode = "TS-019",
                            AssetName = "Ghế công thái học Herman Miller Aeron",
                            AssignedToEmployeeId = 4,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Ghế cao cấp nhất",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2022, 8, 20),
                            PurchasePrice = 25000000m,
                            SerialNumber = "HM-AERON-019",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 20,
                            AssetCode = "TS-020",
                            AssetName = "Bàn nâng hạ IKEA BEKANT 160x80",
                            AssignedToEmployeeId = 4,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Bàn đứng lớn",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2022, 8, 20),
                            PurchasePrice = 8000000m,
                            SerialNumber = "IK-BEKANT-020",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 21,
                            AssetCode = "TS-021",
                            AssetName = "Tablet Wacom Intuos Pro M",
                            AssignedToEmployeeId = 4,
                            CategoryId = 5,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Bảng vẽ cho designer",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2022, 9, 1),
                            PurchasePrice = 8500000m,
                            SerialNumber = "WC-IPROM-021",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 22,
                            AssetCode = "TS-022",
                            AssetName = "Laptop HP ProBook 450 G10",
                            AssignedToEmployeeId = 5,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Laptop văn phòng kế toán",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2023, 1, 15),
                            PurchasePrice = 18000000m,
                            SerialNumber = "HP-PB450-022",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 23,
                            AssetCode = "TS-023",
                            AssetName = "Màn hình Samsung S24R350 24\"",
                            AssignedToEmployeeId = 5,
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Màn hình IPS FHD",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2023, 1, 15),
                            PurchasePrice = 4500000m,
                            SerialNumber = "SS-S24R-023",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 24,
                            AssetCode = "TS-024",
                            AssetName = "Ghế xoay văn phòng Hòa Phát SG669",
                            AssignedToEmployeeId = 5,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Ghế nhân viên",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2023, 1, 15),
                            PurchasePrice = 2200000m,
                            SerialNumber = "HP-SG669-024",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 25,
                            AssetCode = "TS-025",
                            AssetName = "Bàn làm việc Hòa Phát 120x60",
                            AssignedToEmployeeId = 5,
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Bàn nhân viên",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2023, 1, 15),
                            PurchasePrice = 2500000m,
                            SerialNumber = "HP-BLV-025",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 26,
                            AssetCode = "TS-026",
                            AssetName = "Máy in HP LaserJet Pro M404dn",
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Máy in laser đen trắng — Tầng 1",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2025, 6, 1),
                            PurchasePrice = 5500000m,
                            SerialNumber = "HP-LJ-M404-026",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 27,
                            AssetCode = "TS-027",
                            AssetName = "Máy in màu HP Color LaserJet Pro M255dw",
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Máy in laser màu — Tầng 2",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2025, 6, 1),
                            PurchasePrice = 8500000m,
                            SerialNumber = "HP-CLJ-M255-027",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 28,
                            AssetCode = "TS-028",
                            AssetName = "Điện thoại hội nghị Yealink CP920",
                            CategoryId = 4,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Speakerphone — Phòng họp",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2025, 3, 1),
                            PurchasePrice = 6500000m,
                            SerialNumber = "YL-CP920-028",
                            Status = "Đang sử dụng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 29,
                            AssetCode = "TS-029",
                            AssetName = "Laptop Dell Latitude 5440 (dự phòng)",
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Laptop dự phòng kho IT",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2025, 8, 1),
                            PurchasePrice = 22000000m,
                            SerialNumber = "DL-L5440-029",
                            Status = "Sẵn sàng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 30,
                            AssetCode = "TS-030",
                            AssetName = "Màn hình Dell E2422H 24\" (dự phòng)",
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Màn hình dự phòng",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2025, 8, 1),
                            PurchasePrice = 4000000m,
                            SerialNumber = "DL-E2422H-030",
                            Status = "Sẵn sàng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 31,
                            AssetCode = "TS-031",
                            AssetName = "Ghế xoay Hòa Phát SG550 (dự phòng)",
                            CategoryId = 2,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Ghế dự phòng kho HC",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2025, 8, 1),
                            PurchasePrice = 1500000m,
                            SerialNumber = "HP-SG550-031",
                            Status = "Sẵn sàng",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 32,
                            AssetCode = "TS-032",
                            AssetName = "Laptop Dell XPS 13 (bảo trì)",
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Đang sửa chữa tại TTBH Dell",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2023, 6, 1),
                            PurchasePrice = 28000000m,
                            SerialNumber = "DL-XPS13-032",
                            Status = "Bảo trì",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 33,
                            AssetCode = "TS-033",
                            AssetName = "Máy in HP LaserJet Pro (bảo trì)",
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Đang thay drum và mực",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2023, 1, 15),
                            PurchasePrice = 4500000m,
                            SerialNumber = "HP-LJ-PRO-033",
                            Status = "Bảo trì",
                            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            AssetId = 34,
                            AssetCode = "TS-034",
                            AssetName = "Laptop Lenovo ThinkPad T480 (thanh lý)",
                            CategoryId = 1,
                            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Máy cũ 5 năm — chờ thanh lý",
                            IsActive = true,
                            PurchaseDate = new DateOnly(2019, 6, 1),
                            PurchasePrice = 8000000m,
                            SerialNumber = "LN-T480-034",
                            Status = "Thanh lý",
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
                            Role = "manager",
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
                            Role = "manager",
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
            modelBuilder.Entity("SimpleERP.API.Data.Entities.RequestEntity", b =>
                {
                    b.Property<int>("RequestId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("RequestId"));
                    b.Property<int?>("AssetId")
                        .HasColumnType("int");
                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");
                    b.Property<string>("Description")
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");
                    b.Property<int>("EmployeeId")
                        .HasColumnType("int");
                    b.Property<DateOnly?>("EndDate")
                        .HasColumnType("date");
                    b.Property<string>("Priority")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<string>("RequestCode")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<string>("RequestType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");
                    b.Property<string>("ReviewNote")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");
                    b.Property<DateTime?>("ReviewedAt")
                        .HasColumnType("datetime2");
                    b.Property<int?>("ReviewerId")
                        .HasColumnType("int");
                    b.Property<DateOnly?>("StartDate")
                        .HasColumnType("date");
                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");
                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");
                    b.Property<DateTime>("UpdatedAt")
                        .HasColumnType("datetime2");
                    b.HasKey("RequestId");
                    b.HasIndex("AssetId");
                    b.HasIndex("EmployeeId");
                    b.HasIndex("RequestCode")
                        .IsUnique();
                    b.HasIndex("ReviewerId");
                    b.ToTable("Requests");
                    b.HasData(
                        new
                        {
                            RequestId = 1,
                            CreatedAt = new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Bị cảm cúm nên xin nghỉ 2 ngày",
                            EmployeeId = 2,
                            EndDate = new DateOnly(2026, 8, 11),
                            Priority = "Medium",
                            RequestCode = "REQ-2026-0001",
                            RequestType = "Leave",
                            ReviewNote = "Đồng ý, giữ gìn sức khỏe",
                            ReviewedAt = new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            ReviewerId = 1,
                            StartDate = new DateOnly(2026, 8, 10),
                            Status = "Approved",
                            Title = "Xin nghỉ ốm",
                            UpdatedAt = new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            RequestId = 2,
                            CreatedAt = new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Về quê thăm gia đình",
                            EmployeeId = 5,
                            EndDate = new DateOnly(2026, 8, 22),
                            Priority = "Medium",
                            RequestCode = "REQ-2026-0002",
                            RequestType = "Leave",
                            StartDate = new DateOnly(2026, 8, 20),
                            Status = "Pending",
                            Title = "Nghỉ phép năm",
                            UpdatedAt = new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            RequestId = 3,
                            AssetId = 11,
                            CreatedAt = new DateTime(2026, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Chuột Logitech MK270 bị hỏng nút cuộn giữa không xài được",
                            EmployeeId = 2,
                            Priority = "Low",
                            RequestCode = "REQ-2026-0003",
                            RequestType = "AssetFix",
                            Status = "Pending",
                            Title = "Chuột hỏng nút cuộn",
                            UpdatedAt = new DateTime(2026, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified)
                        },
                        new
                        {
                            RequestId = 4,
                            CreatedAt = new DateTime(2026, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            Description = "Cần màn hình phụ để xem báo cáo dễ hơn",
                            EmployeeId = 3,
                            Priority = "Medium",
                            RequestCode = "REQ-2026-0004",
                            RequestType = "AssetNew",
                            ReviewNote = "Hiện tại kho đang hết màn hình dự phòng",
                            ReviewedAt = new DateTime(2026, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            ReviewerId = 1,
                            Status = "Rejected",
                            Title = "Xin cấp thêm 1 màn hình phụ",
                            UpdatedAt = new DateTime(2026, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified)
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
            modelBuilder.Entity("SimpleERP.API.Data.Entities.RequestEntity", b =>
                {
                    b.HasOne("SimpleERP.API.Data.Entities.AssetEntity", "Asset")
                        .WithMany()
                        .HasForeignKey("AssetId")
                        .OnDelete(DeleteBehavior.SetNull);
                    b.HasOne("SimpleERP.API.Data.Entities.EmployeeEntity", "Employee")
                        .WithMany()
                        .HasForeignKey("EmployeeId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                    b.HasOne("SimpleERP.API.Data.Entities.EmployeeEntity", "Reviewer")
                        .WithMany()
                        .HasForeignKey("ReviewerId")
                        .OnDelete(DeleteBehavior.NoAction);
                    b.Navigation("Asset");
                    b.Navigation("Employee");
                    b.Navigation("Reviewer");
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
