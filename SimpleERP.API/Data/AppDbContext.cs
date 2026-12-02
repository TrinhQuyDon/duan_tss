using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data.Entities;
namespace SimpleERP.API.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<DepartmentEntity> Departments { get; set; }
    public DbSet<PositionEntity> Positions { get; set; }
    public DbSet<EmployeeEntity> Employees { get; set; }
    public DbSet<AttendanceRecordEntity> AttendanceRecords { get; set; }
    public DbSet<SalaryDeductionEntity> SalaryDeductions { get; set; }
    public DbSet<AssetCategoryEntity> AssetCategories { get; set; }
    public DbSet<AssetEntity> Assets { get; set; }
    public DbSet<RequestEntity> Requests { get; set; }
    public DbSet<ChatMessageEntity> ChatMessages { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<DepartmentEntity>(entity =>
        {
            entity.HasIndex(d => d.DepartmentCode).IsUnique();
            entity.HasOne(d => d.Manager)
                  .WithMany()
                  .HasForeignKey(d => d.ManagerId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
        modelBuilder.Entity<PositionEntity>(entity =>
        {
            entity.HasIndex(p => p.PositionCode).IsUnique();
        });
        modelBuilder.Entity<EmployeeEntity>(entity =>
        {
            entity.HasIndex(e => e.EmployeeCode).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
            entity.HasIndex(e => e.Username).IsUnique().HasFilter("[Username] IS NOT NULL");
            entity.HasOne(e => e.Department)
                  .WithMany(d => d.Employees)
                  .HasForeignKey(e => e.DepartmentId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Position)
                  .WithMany(p => p.Employees)
                  .HasForeignKey(e => e.PositionId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<AttendanceRecordEntity>(entity =>
        {
            entity.HasIndex(a => new { a.EmployeeId, a.WorkDate }).IsUnique();
            entity.HasOne(a => a.Employee)
                  .WithMany(e => e.AttendanceRecords)
                  .HasForeignKey(a => a.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<AssetCategoryEntity>(entity =>
        {
            entity.HasIndex(c => c.CategoryCode).IsUnique();
        });
        modelBuilder.Entity<AssetEntity>(entity =>
        {
            entity.HasIndex(a => a.AssetCode).IsUnique();
            entity.HasOne(a => a.Category)
                  .WithMany(c => c.Assets)
                  .HasForeignKey(a => a.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.AssignedEmployee)
                  .WithMany()
                  .HasForeignKey(a => a.AssignedToEmployeeId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
        modelBuilder.Entity<RequestEntity>(entity =>
        {
            entity.HasIndex(r => r.RequestCode).IsUnique();
            entity.HasOne(r => r.Employee)
                  .WithMany()
                  .HasForeignKey(r => r.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(r => r.Reviewer)
                  .WithMany()
                  .HasForeignKey(r => r.ReviewerId)
                  .OnDelete(DeleteBehavior.NoAction); 
            entity.HasOne(r => r.Asset)
                  .WithMany()
                  .HasForeignKey(r => r.AssetId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
        modelBuilder.Entity<ChatMessageEntity>(entity =>
        {
            entity.HasOne(c => c.Sender)
                  .WithMany()
                  .HasForeignKey(c => c.SenderId)
                  .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(c => c.Receiver)
                  .WithMany()
                  .HasForeignKey(c => c.ReceiverId)
                  .OnDelete(DeleteBehavior.NoAction);
        });
        SeedData(modelBuilder);
    }
    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DepartmentEntity>().HasData(
            new DepartmentEntity { DepartmentId = 1, DepartmentCode = "PB-KT", DepartmentName = "Phòng Kỹ Thuật", Description = "Phụ trách phát triển phần mềm và hệ thống IT", Phone = "028-1234-5601", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new DepartmentEntity { DepartmentId = 2, DepartmentCode = "PB-NS", DepartmentName = "Phòng Nhân Sự", Description = "Quản lý tuyển dụng, đào tạo và phúc lợi nhân viên", Phone = "028-1234-5602", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new DepartmentEntity { DepartmentId = 3, DepartmentCode = "PB-MKT", DepartmentName = "Phòng Marketing", Description = "Chiến lược marketing và truyền thông thương hiệu", Phone = "028-1234-5603", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new DepartmentEntity { DepartmentId = 4, DepartmentCode = "PB-KeTo", DepartmentName = "Phòng Kế Toán", Description = "Quản lý tài chính, kế toán và thuế", Phone = "028-1234-5604", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new DepartmentEntity { DepartmentId = 5, DepartmentCode = "PB-KD", DepartmentName = "Phòng Kinh Doanh", Description = "Phát triển kinh doanh và chăm sóc khách hàng", Phone = "028-1234-5605", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new DepartmentEntity { DepartmentId = 6, DepartmentCode = "PB-HC", DepartmentName = "Phòng Hành Chính", Description = "Quản lý hành chính, văn phòng và hậu cần", Phone = "028-1234-5606", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) }
        );
        modelBuilder.Entity<PositionEntity>().HasData(
            new PositionEntity { PositionId = 1, PositionCode = "CV-GD", PositionName = "Giám Đốc", Description = "Lãnh đạo cấp cao, quản lý điều hành toàn công ty", BaseSalary = 50000000, Level = 5, IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new PositionEntity { PositionId = 2, PositionCode = "CV-PGD", PositionName = "Phó Giám Đốc", Description = "Hỗ trợ Giám đốc quản lý các hoạt động công ty", BaseSalary = 40000000, Level = 4, IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new PositionEntity { PositionId = 3, PositionCode = "CV-TP", PositionName = "Trưởng Phòng", Description = "Quản lý và điều hành hoạt động phòng ban", BaseSalary = 30000000, Level = 3, IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new PositionEntity { PositionId = 4, PositionCode = "CV-PP", PositionName = "Phó Phòng", Description = "Hỗ trợ Trưởng phòng quản lý công việc phòng ban", BaseSalary = 22000000, Level = 2, IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new PositionEntity { PositionId = 5, PositionCode = "CV-NV", PositionName = "Nhân Viên", Description = "Thực hiện công việc chuyên môn theo phân công", BaseSalary = 15000000, Level = 1, IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) }
        );
        modelBuilder.Entity<EmployeeEntity>().HasData(
            new EmployeeEntity { EmployeeId = 1, EmployeeCode = "NV-001", FullName = "Trần Văn An", Email = "an.tran@attendpro.vn", Phone = "0901234567", Gender = "Nam", DateOfBirth = new DateOnly(1985, 3, 15), Address = "123 Nguyễn Huệ, Q.1, TP.HCM", DepartmentId = 1, PositionId = 1, Salary = 50000000, HireDate = new DateOnly(2020, 1, 15), IsActive = true, Username = "admin", PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=", Role = "admin", CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new EmployeeEntity { EmployeeId = 2, EmployeeCode = "NV-002", FullName = "Nguyễn Bảo Hân", Email = "han.nguyen@attendpro.vn", Phone = "0912345678", Gender = "Nữ", DateOfBirth = new DateOnly(1998, 7, 22), Address = "456 Lê Lợi, Q.3, TP.HCM", DepartmentId = 1, PositionId = 5, Salary = 15000000, HireDate = new DateOnly(2024, 6, 1), IsActive = true, Username = "hannguyen", PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=", Role = "employee", CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new EmployeeEntity { EmployeeId = 3, EmployeeCode = "NV-003", FullName = "Lê Thị Cẩm Tú", Email = "tu.le@attendpro.vn", Phone = "0923456789", Gender = "Nữ", DateOfBirth = new DateOnly(1995, 11, 8), Address = "789 Trần Hưng Đạo, Q.5, TP.HCM", DepartmentId = 2, PositionId = 3, Salary = 30000000, HireDate = new DateOnly(2021, 3, 1), IsActive = true, Username = "tule", PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=", Role = "manager", CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new EmployeeEntity { EmployeeId = 4, EmployeeCode = "NV-004", FullName = "Phạm Minh Đức", Email = "duc.pham@attendpro.vn", Phone = "0934567890", Gender = "Nam", DateOfBirth = new DateOnly(1992, 5, 30), Address = "321 Võ Văn Tần, Q.3, TP.HCM", DepartmentId = 3, PositionId = 3, Salary = 30000000, HireDate = new DateOnly(2022, 8, 15), IsActive = true, Username = "ducpham", PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=", Role = "manager", CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new EmployeeEntity { EmployeeId = 5, EmployeeCode = "NV-005", FullName = "Hoàng Thị Mai", Email = "mai.hoang@attendpro.vn", Phone = "0945678901", Gender = "Nữ", DateOfBirth = new DateOnly(1997, 9, 12), Address = "654 Hai Bà Trưng, Q.1, TP.HCM", DepartmentId = 4, PositionId = 5, Salary = 15000000, HireDate = new DateOnly(2023, 1, 10), IsActive = true, Username = "maihoang", PasswordHash = "AQAAAAIAAYagAAAAEF3m5z8L9gB1xG9eK7mN2P4qR5sT6uV8wX0yZ2aB4cD6eF8=", Role = "employee", CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) }
        );
        modelBuilder.Entity<SalaryDeductionEntity>().HasData(
            new SalaryDeductionEntity { DeductionId = 1, DeductionName = "Trễ dưới 15 phút", MinLateMinutes = 1, MaxLateMinutes = 15, DeductionAmount = 50000, Description = "Nhắc nhở", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
            new SalaryDeductionEntity { DeductionId = 2, DeductionName = "Trễ 15-30 phút", MinLateMinutes = 16, MaxLateMinutes = 30, DeductionAmount = 100000, Description = "Trừ lương nhẹ", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
            new SalaryDeductionEntity { DeductionId = 3, DeductionName = "Trễ 30-60 phút", MinLateMinutes = 31, MaxLateMinutes = 60, DeductionAmount = 200000, Description = "Trừ lương trung bình", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
            new SalaryDeductionEntity { DeductionId = 4, DeductionName = "Trễ trên 60 phút", MinLateMinutes = 61, MaxLateMinutes = 999, DeductionAmount = 500000, Description = "Trừ lương nặng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) },
            new SalaryDeductionEntity { DeductionId = 5, DeductionName = "Bỏ ca", MinLateMinutes = 9999, MaxLateMinutes = 9999, DeductionAmount = 1000000, Description = "Không chấm công cả ngày", IsActive = true, CreatedAt = new DateTime(2026, 1, 1) }
        );
        modelBuilder.Entity<AssetCategoryEntity>().HasData(
            new AssetCategoryEntity { CategoryId = 1, CategoryCode = "DM-IT", CategoryName = "Thiết bị IT", Description = "Laptop, PC, màn hình, chuột, bàn phím", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetCategoryEntity { CategoryId = 2, CategoryCode = "DM-NT", CategoryName = "Nội thất", Description = "Bàn, ghế, tủ, kệ văn phòng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetCategoryEntity { CategoryId = 3, CategoryCode = "DM-VP", CategoryName = "Văn phòng phẩm", Description = "Giấy, bút, sổ, mực in", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetCategoryEntity { CategoryId = 4, CategoryCode = "DM-DT", CategoryName = "Điện thoại", Description = "Điện thoại bàn, điện thoại di động công ty", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetCategoryEntity { CategoryId = 5, CategoryCode = "DM-PK", CategoryName = "Phụ kiện", Description = "Chuột, bàn phím, tai nghe, sạc, cáp", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) }
        );
        modelBuilder.Entity<AssetEntity>().HasData(
            new AssetEntity { AssetId = 1, AssetCode = "TS-001", AssetName = "Laptop Dell XPS 15", Description = "Laptop cao cấp cho Giám Đốc", CategoryId = 1, AssignedToEmployeeId = 1, SerialNumber = "DL-XPS15-2026-001", PurchasePrice = 35000000, PurchaseDate = new DateOnly(2026, 1, 15), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 2, AssetCode = "TS-002", AssetName = "Màn hình Dell U2723QE 27\" 4K", Description = "Màn hình 27 inch IPS 4K USB-C", CategoryId = 1, AssignedToEmployeeId = 1, SerialNumber = "DL-U2723QE-002", PurchasePrice = 14000000, PurchaseDate = new DateOnly(2026, 1, 15), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 3, AssetCode = "TS-003", AssetName = "Ghế công thái học Ergohuman V2", Description = "Ghế văn phòng cao cấp lưng lưới", CategoryId = 2, AssignedToEmployeeId = 1, SerialNumber = "EH-V2-003", PurchasePrice = 8500000, PurchaseDate = new DateOnly(2026, 1, 5), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 4, AssetCode = "TS-004", AssetName = "Bàn nâng hạ FlexiSpot E7", Description = "Bàn đứng điện tử 140x70cm", CategoryId = 2, AssignedToEmployeeId = 1, SerialNumber = "FS-E7-004", PurchasePrice = 6000000, PurchaseDate = new DateOnly(2026, 1, 5), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 5, AssetCode = "TS-005", AssetName = "Điện thoại bàn Yealink T46U", Description = "IP Phone cho Giám Đốc", CategoryId = 4, AssignedToEmployeeId = 1, SerialNumber = "YL-T46U-005", PurchasePrice = 3200000, PurchaseDate = new DateOnly(2026, 1, 10), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 6, AssetCode = "TS-006", AssetName = "Bộ Logitech MX Keys + MX Master 3S", Description = "Combo chuột phím cao cấp", CategoryId = 5, AssignedToEmployeeId = 1, SerialNumber = "LG-MXC-006", PurchasePrice = 4200000, PurchaseDate = new DateOnly(2026, 1, 15), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 7, AssetCode = "TS-007", AssetName = "Laptop Lenovo ThinkPad T14s", Description = "Laptop lập trình cho dev", CategoryId = 1, AssignedToEmployeeId = 2, SerialNumber = "LN-T14S-2024-007", PurchasePrice = 25000000, PurchaseDate = new DateOnly(2024, 6, 20), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 8, AssetCode = "TS-008", AssetName = "Màn hình LG 27UK850 27\" 4K", Description = "Màn hình phụ cho lập trình", CategoryId = 1, AssignedToEmployeeId = 2, SerialNumber = "LG-27UK850-008", PurchasePrice = 12000000, PurchaseDate = new DateOnly(2024, 6, 20), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 9, AssetCode = "TS-009", AssetName = "Ghế công thái học SIHOO M57", Description = "Ghế văn phòng lưng lưới", CategoryId = 2, AssignedToEmployeeId = 2, SerialNumber = "SH-M57-009", PurchasePrice = 3500000, PurchaseDate = new DateOnly(2024, 6, 20), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 10, AssetCode = "TS-010", AssetName = "Bàn làm việc Hòa Phát 120x60", Description = "Bàn nhân viên tiêu chuẩn", CategoryId = 2, AssignedToEmployeeId = 2, SerialNumber = "HP-BLV-010", PurchasePrice = 2500000, PurchaseDate = new DateOnly(2024, 6, 20), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 11, AssetCode = "TS-011", AssetName = "Bộ chuột + bàn phím Logitech MK270", Description = "Combo không dây", CategoryId = 5, AssignedToEmployeeId = 2, SerialNumber = "LG-MK270-011", PurchasePrice = 650000, PurchaseDate = new DateOnly(2024, 6, 20), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 12, AssetCode = "TS-012", AssetName = "Laptop Dell Latitude 5540", Description = "Laptop cho TP Nhân Sự", CategoryId = 1, AssignedToEmployeeId = 3, SerialNumber = "DL-L5540-012", PurchasePrice = 28000000, PurchaseDate = new DateOnly(2021, 3, 10), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 13, AssetCode = "TS-013", AssetName = "Màn hình Dell P2422H 24\"", Description = "Màn hình IPS FHD", CategoryId = 1, AssignedToEmployeeId = 3, SerialNumber = "DL-P2422H-013", PurchasePrice = 6000000, PurchaseDate = new DateOnly(2021, 3, 10), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 14, AssetCode = "TS-014", AssetName = "Ghế công thái học Ergohuman V2", Description = "Ghế cao cấp cho TP", CategoryId = 2, AssignedToEmployeeId = 3, SerialNumber = "EH-V2-014", PurchasePrice = 8500000, PurchaseDate = new DateOnly(2021, 3, 10), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 15, AssetCode = "TS-015", AssetName = "Bàn nâng hạ FlexiSpot E7", Description = "Bàn đứng điện tử", CategoryId = 2, AssignedToEmployeeId = 3, SerialNumber = "FS-E7-015", PurchasePrice = 6000000, PurchaseDate = new DateOnly(2021, 3, 10), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 16, AssetCode = "TS-016", AssetName = "Điện thoại bàn Yealink T42U", Description = "IP Phone cho TP NS", CategoryId = 4, AssignedToEmployeeId = 3, SerialNumber = "YL-T42U-016", PurchasePrice = 2500000, PurchaseDate = new DateOnly(2021, 3, 15), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 17, AssetCode = "TS-017", AssetName = "Laptop Apple MacBook Pro 16\" M3 Pro", Description = "MacBook cho TP Marketing", CategoryId = 1, AssignedToEmployeeId = 4, SerialNumber = "APL-MBP16-017", PurchasePrice = 55000000, PurchaseDate = new DateOnly(2022, 8, 20), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 18, AssetCode = "TS-018", AssetName = "Màn hình Dell S2722QC 27\" 4K", Description = "Màn hình 4K USB-C cho design", CategoryId = 1, AssignedToEmployeeId = 4, SerialNumber = "DL-S2722-018", PurchasePrice = 10000000, PurchaseDate = new DateOnly(2022, 8, 20), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 19, AssetCode = "TS-019", AssetName = "Ghế công thái học Herman Miller Aeron", Description = "Ghế cao cấp nhất", CategoryId = 2, AssignedToEmployeeId = 4, SerialNumber = "HM-AERON-019", PurchasePrice = 25000000, PurchaseDate = new DateOnly(2022, 8, 20), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 20, AssetCode = "TS-020", AssetName = "Bàn nâng hạ IKEA BEKANT 160x80", Description = "Bàn đứng lớn", CategoryId = 2, AssignedToEmployeeId = 4, SerialNumber = "IK-BEKANT-020", PurchasePrice = 8000000, PurchaseDate = new DateOnly(2022, 8, 20), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 21, AssetCode = "TS-021", AssetName = "Tablet Wacom Intuos Pro M", Description = "Bảng vẽ cho designer", CategoryId = 5, AssignedToEmployeeId = 4, SerialNumber = "WC-IPROM-021", PurchasePrice = 8500000, PurchaseDate = new DateOnly(2022, 9, 1), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 22, AssetCode = "TS-022", AssetName = "Laptop HP ProBook 450 G10", Description = "Laptop văn phòng kế toán", CategoryId = 1, AssignedToEmployeeId = 5, SerialNumber = "HP-PB450-022", PurchasePrice = 18000000, PurchaseDate = new DateOnly(2023, 1, 15), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 23, AssetCode = "TS-023", AssetName = "Màn hình Samsung S24R350 24\"", Description = "Màn hình IPS FHD", CategoryId = 1, AssignedToEmployeeId = 5, SerialNumber = "SS-S24R-023", PurchasePrice = 4500000, PurchaseDate = new DateOnly(2023, 1, 15), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 24, AssetCode = "TS-024", AssetName = "Ghế xoay văn phòng Hòa Phát SG669", Description = "Ghế nhân viên", CategoryId = 2, AssignedToEmployeeId = 5, SerialNumber = "HP-SG669-024", PurchasePrice = 2200000, PurchaseDate = new DateOnly(2023, 1, 15), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 25, AssetCode = "TS-025", AssetName = "Bàn làm việc Hòa Phát 120x60", Description = "Bàn nhân viên", CategoryId = 2, AssignedToEmployeeId = 5, SerialNumber = "HP-BLV-025", PurchasePrice = 2500000, PurchaseDate = new DateOnly(2023, 1, 15), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 26, AssetCode = "TS-026", AssetName = "Máy in HP LaserJet Pro M404dn", Description = "Máy in laser đen trắng — Tầng 1", CategoryId = 1, AssignedToEmployeeId = null, SerialNumber = "HP-LJ-M404-026", PurchasePrice = 5500000, PurchaseDate = new DateOnly(2025, 6, 1), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 27, AssetCode = "TS-027", AssetName = "Máy in màu HP Color LaserJet Pro M255dw", Description = "Máy in laser màu — Tầng 2", CategoryId = 1, AssignedToEmployeeId = null, SerialNumber = "HP-CLJ-M255-027", PurchasePrice = 8500000, PurchaseDate = new DateOnly(2025, 6, 1), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 28, AssetCode = "TS-028", AssetName = "Điện thoại hội nghị Yealink CP920", Description = "Speakerphone — Phòng họp", CategoryId = 4, AssignedToEmployeeId = null, SerialNumber = "YL-CP920-028", PurchasePrice = 6500000, PurchaseDate = new DateOnly(2025, 3, 1), Status = "Đang sử dụng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 29, AssetCode = "TS-029", AssetName = "Laptop Dell Latitude 5440 (dự phòng)", Description = "Laptop dự phòng kho IT", CategoryId = 1, AssignedToEmployeeId = null, SerialNumber = "DL-L5440-029", PurchasePrice = 22000000, PurchaseDate = new DateOnly(2025, 8, 1), Status = "Sẵn sàng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 30, AssetCode = "TS-030", AssetName = "Màn hình Dell E2422H 24\" (dự phòng)", Description = "Màn hình dự phòng", CategoryId = 1, AssignedToEmployeeId = null, SerialNumber = "DL-E2422H-030", PurchasePrice = 4000000, PurchaseDate = new DateOnly(2025, 8, 1), Status = "Sẵn sàng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 31, AssetCode = "TS-031", AssetName = "Ghế xoay Hòa Phát SG550 (dự phòng)", Description = "Ghế dự phòng kho HC", CategoryId = 2, AssignedToEmployeeId = null, SerialNumber = "HP-SG550-031", PurchasePrice = 1500000, PurchaseDate = new DateOnly(2025, 8, 1), Status = "Sẵn sàng", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 32, AssetCode = "TS-032", AssetName = "Laptop Dell XPS 13 (bảo trì)", Description = "Đang sửa chữa tại TTBH Dell", CategoryId = 1, AssignedToEmployeeId = null, SerialNumber = "DL-XPS13-032", PurchasePrice = 28000000, PurchaseDate = new DateOnly(2023, 6, 1), Status = "Bảo trì", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 33, AssetCode = "TS-033", AssetName = "Máy in HP LaserJet Pro (bảo trì)", Description = "Đang thay drum và mực", CategoryId = 1, AssignedToEmployeeId = null, SerialNumber = "HP-LJ-PRO-033", PurchasePrice = 4500000, PurchaseDate = new DateOnly(2023, 1, 15), Status = "Bảo trì", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) },
            new AssetEntity { AssetId = 34, AssetCode = "TS-034", AssetName = "Laptop Lenovo ThinkPad T480 (thanh lý)", Description = "Máy cũ 5 năm — chờ thanh lý", CategoryId = 1, AssignedToEmployeeId = null, SerialNumber = "LN-T480-034", PurchasePrice = 8000000, PurchaseDate = new DateOnly(2019, 6, 1), Status = "Thanh lý", IsActive = true, CreatedAt = new DateTime(2026, 1, 1), UpdatedAt = new DateTime(2026, 1, 1) }
        );
        modelBuilder.Entity<RequestEntity>().HasData(
            new RequestEntity { RequestId = 1, RequestCode = "REQ-2026-0001", EmployeeId = 2, RequestType = "Leave", Title = "Xin nghỉ ốm", Description = "Bị cảm cúm nên xin nghỉ 2 ngày", StartDate = new DateOnly(2026, 8, 10), EndDate = new DateOnly(2026, 8, 11), Status = "Approved", Priority = "Medium", ReviewerId = 1, ReviewNote = "Đồng ý, giữ gìn sức khỏe", ReviewedAt = new DateTime(2026, 8, 9), CreatedAt = new DateTime(2026, 8, 9), UpdatedAt = new DateTime(2026, 8, 9) },
            new RequestEntity { RequestId = 2, RequestCode = "REQ-2026-0002", EmployeeId = 5, RequestType = "Leave", Title = "Nghỉ phép năm", Description = "Về quê thăm gia đình", StartDate = new DateOnly(2026, 8, 20), EndDate = new DateOnly(2026, 8, 22), Status = "Pending", Priority = "Medium", CreatedAt = new DateTime(2026, 8, 10), UpdatedAt = new DateTime(2026, 8, 10) },
            new RequestEntity { RequestId = 3, RequestCode = "REQ-2026-0003", EmployeeId = 2, RequestType = "AssetFix", Title = "Chuột hỏng nút cuộn", Description = "Chuột Logitech MK270 bị hỏng nút cuộn giữa không xài được", AssetId = 11, Status = "Pending", Priority = "Low", CreatedAt = new DateTime(2026, 8, 12), UpdatedAt = new DateTime(2026, 8, 12) },
            new RequestEntity { RequestId = 4, RequestCode = "REQ-2026-0004", EmployeeId = 3, RequestType = "AssetNew", Title = "Xin cấp thêm 1 màn hình phụ", Description = "Cần màn hình phụ để xem báo cáo dễ hơn", Status = "Rejected", Priority = "Medium", ReviewerId = 1, ReviewNote = "Hiện tại kho đang hết màn hình dự phòng", ReviewedAt = new DateTime(2026, 8, 13), CreatedAt = new DateTime(2026, 8, 12), UpdatedAt = new DateTime(2026, 8, 13) }
        );
    }
}
