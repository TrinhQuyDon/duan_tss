using System;
using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
#pragma warning disable CA1814 
namespace SimpleERP.API.Migrations
{
    public partial class UpdateManagerRoles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Requests",
                columns: table => new
                {
                    RequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    RequestType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ReviewerId = table.Column<int>(type: "int", nullable: true),
                    ReviewNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Requests", x => x.RequestId);
                    table.ForeignKey(
                        name: "FK_Requests_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "AssetId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Requests_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Requests_Employees_ReviewerId",
                        column: x => x.ReviewerId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId");
                });
            migrationBuilder.InsertData(
                table: "AssetCategories",
                columns: new[] { "CategoryId", "CategoryCode", "CategoryName", "CreatedAt", "Description", "IsActive", "UpdatedAt" },
                values: new object[] { 5, "DM-PK", "Phụ kiện", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuột, bàn phím, tai nghe, sạc, cáp", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 1,
                columns: new[] { "AssignedToEmployeeId", "Description" },
                values: new object[] { 1, "Laptop cao cấp cho Giám Đốc" });
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 2,
                columns: new[] { "AssetName", "AssignedToEmployeeId", "Description", "PurchaseDate", "PurchasePrice", "SerialNumber", "Status" },
                values: new object[] { "Màn hình Dell U2723QE 27\" 4K", 1, "Màn hình 27 inch IPS 4K USB-C", new DateOnly(2026, 1, 15), 14000000m, "DL-U2723QE-002", "Đang sử dụng" });
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 3,
                columns: new[] { "AssetName", "Description" },
                values: new object[] { "Ghế công thái học Ergohuman V2", "Ghế văn phòng cao cấp lưng lưới" });
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 4,
                columns: new[] { "AssetName", "AssignedToEmployeeId", "Description", "PurchaseDate" },
                values: new object[] { "Bàn nâng hạ FlexiSpot E7", 1, "Bàn đứng điện tử 140x70cm", new DateOnly(2026, 1, 5) });
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 5,
                columns: new[] { "AssetName", "AssignedToEmployeeId", "CategoryId", "Description", "PurchaseDate", "PurchasePrice", "SerialNumber", "Status" },
                values: new object[] { "Điện thoại bàn Yealink T46U", 1, 4, "IP Phone cho Giám Đốc", new DateOnly(2026, 1, 10), 3200000m, "YL-T46U-005", "Đang sử dụng" });
            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "AssetId", "AssetCode", "AssetName", "AssignedToEmployeeId", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsActive", "PurchaseDate", "PurchasePrice", "SerialNumber", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 7, "TS-007", "Laptop Lenovo ThinkPad T14s", 2, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laptop lập trình cho dev", null, true, new DateOnly(2024, 6, 20), 25000000m, "LN-T14S-2024-007", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "TS-008", "Màn hình LG 27UK850 27\" 4K", 2, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Màn hình phụ cho lập trình", null, true, new DateOnly(2024, 6, 20), 12000000m, "LG-27UK850-008", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "TS-009", "Ghế công thái học SIHOO M57", 2, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ghế văn phòng lưng lưới", null, true, new DateOnly(2024, 6, 20), 3500000m, "SH-M57-009", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "TS-010", "Bàn làm việc Hòa Phát 120x60", 2, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bàn nhân viên tiêu chuẩn", null, true, new DateOnly(2024, 6, 20), 2500000m, "HP-BLV-010", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "TS-012", "Laptop Dell Latitude 5540", 3, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laptop cho TP Nhân Sự", null, true, new DateOnly(2021, 3, 10), 28000000m, "DL-L5540-012", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, "TS-013", "Màn hình Dell P2422H 24\"", 3, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Màn hình IPS FHD", null, true, new DateOnly(2021, 3, 10), 6000000m, "DL-P2422H-013", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, "TS-014", "Ghế công thái học Ergohuman V2", 3, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ghế cao cấp cho TP", null, true, new DateOnly(2021, 3, 10), 8500000m, "EH-V2-014", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, "TS-015", "Bàn nâng hạ FlexiSpot E7", 3, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bàn đứng điện tử", null, true, new DateOnly(2021, 3, 10), 6000000m, "FS-E7-015", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, "TS-016", "Điện thoại bàn Yealink T42U", 3, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "IP Phone cho TP NS", null, true, new DateOnly(2021, 3, 15), 2500000m, "YL-T42U-016", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, "TS-017", "Laptop Apple MacBook Pro 16\" M3 Pro", 4, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "MacBook cho TP Marketing", null, true, new DateOnly(2022, 8, 20), 55000000m, "APL-MBP16-017", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, "TS-018", "Màn hình Dell S2722QC 27\" 4K", 4, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Màn hình 4K USB-C cho design", null, true, new DateOnly(2022, 8, 20), 10000000m, "DL-S2722-018", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, "TS-019", "Ghế công thái học Herman Miller Aeron", 4, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ghế cao cấp nhất", null, true, new DateOnly(2022, 8, 20), 25000000m, "HM-AERON-019", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, "TS-020", "Bàn nâng hạ IKEA BEKANT 160x80", 4, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bàn đứng lớn", null, true, new DateOnly(2022, 8, 20), 8000000m, "IK-BEKANT-020", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, "TS-022", "Laptop HP ProBook 450 G10", 5, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laptop văn phòng kế toán", null, true, new DateOnly(2023, 1, 15), 18000000m, "HP-PB450-022", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, "TS-023", "Màn hình Samsung S24R350 24\"", 5, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Màn hình IPS FHD", null, true, new DateOnly(2023, 1, 15), 4500000m, "SS-S24R-023", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, "TS-024", "Ghế xoay văn phòng Hòa Phát SG669", 5, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ghế nhân viên", null, true, new DateOnly(2023, 1, 15), 2200000m, "HP-SG669-024", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 25, "TS-025", "Bàn làm việc Hòa Phát 120x60", 5, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bàn nhân viên", null, true, new DateOnly(2023, 1, 15), 2500000m, "HP-BLV-025", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 26, "TS-026", "Máy in HP LaserJet Pro M404dn", null, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Máy in laser đen trắng — Tầng 1", null, true, new DateOnly(2025, 6, 1), 5500000m, "HP-LJ-M404-026", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 27, "TS-027", "Máy in màu HP Color LaserJet Pro M255dw", null, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Máy in laser màu — Tầng 2", null, true, new DateOnly(2025, 6, 1), 8500000m, "HP-CLJ-M255-027", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 28, "TS-028", "Điện thoại hội nghị Yealink CP920", null, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Speakerphone — Phòng họp", null, true, new DateOnly(2025, 3, 1), 6500000m, "YL-CP920-028", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 29, "TS-029", "Laptop Dell Latitude 5440 (dự phòng)", null, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laptop dự phòng kho IT", null, true, new DateOnly(2025, 8, 1), 22000000m, "DL-L5440-029", "Sẵn sàng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 30, "TS-030", "Màn hình Dell E2422H 24\" (dự phòng)", null, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Màn hình dự phòng", null, true, new DateOnly(2025, 8, 1), 4000000m, "DL-E2422H-030", "Sẵn sàng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 31, "TS-031", "Ghế xoay Hòa Phát SG550 (dự phòng)", null, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ghế dự phòng kho HC", null, true, new DateOnly(2025, 8, 1), 1500000m, "HP-SG550-031", "Sẵn sàng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 32, "TS-032", "Laptop Dell XPS 13 (bảo trì)", null, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đang sửa chữa tại TTBH Dell", null, true, new DateOnly(2023, 6, 1), 28000000m, "DL-XPS13-032", "Bảo trì", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 33, "TS-033", "Máy in HP LaserJet Pro (bảo trì)", null, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đang thay drum và mực", null, true, new DateOnly(2023, 1, 15), 4500000m, "HP-LJ-PRO-033", "Bảo trì", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 34, "TS-034", "Laptop Lenovo ThinkPad T480 (thanh lý)", null, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Máy cũ 5 năm — chờ thanh lý", null, true, new DateOnly(2019, 6, 1), 8000000m, "LN-T480-034", "Thanh lý", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 3,
                column: "Role",
                value: "manager");
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 4,
                column: "Role",
                value: "manager");
            migrationBuilder.InsertData(
                table: "Requests",
                columns: new[] { "RequestId", "AssetId", "CreatedAt", "Description", "EmployeeId", "EndDate", "Priority", "RequestCode", "RequestType", "ReviewNote", "ReviewedAt", "ReviewerId", "StartDate", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bị cảm cúm nên xin nghỉ 2 ngày", 2, new DateOnly(2026, 8, 11), "Medium", "REQ-2026-0001", "Leave", "Đồng ý, giữ gìn sức khỏe", new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateOnly(2026, 8, 10), "Approved", "Xin nghỉ ốm", new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, null, new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Về quê thăm gia đình", 5, new DateOnly(2026, 8, 22), "Medium", "REQ-2026-0002", "Leave", null, null, null, new DateOnly(2026, 8, 20), "Pending", "Nghỉ phép năm", new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, null, new DateTime(2026, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cần màn hình phụ để xem báo cáo dễ hơn", 3, null, "Medium", "REQ-2026-0004", "AssetNew", "Hiện tại kho đang hết màn hình dự phòng", new DateTime(2026, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, "Rejected", "Xin cấp thêm 1 màn hình phụ", new DateTime(2026, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "AssetId", "AssetCode", "AssetName", "AssignedToEmployeeId", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsActive", "PurchaseDate", "PurchasePrice", "SerialNumber", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 6, "TS-006", "Bộ Logitech MX Keys + MX Master 3S", 1, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Combo chuột phím cao cấp", null, true, new DateOnly(2026, 1, 15), 4200000m, "LG-MXC-006", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "TS-011", "Bộ chuột + bàn phím Logitech MK270", 2, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Combo không dây", null, true, new DateOnly(2024, 6, 20), 650000m, "LG-MK270-011", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, "TS-021", "Tablet Wacom Intuos Pro M", 4, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bảng vẽ cho designer", null, true, new DateOnly(2022, 9, 1), 8500000m, "WC-IPROM-021", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
            migrationBuilder.InsertData(
                table: "Requests",
                columns: new[] { "RequestId", "AssetId", "CreatedAt", "Description", "EmployeeId", "EndDate", "Priority", "RequestCode", "RequestType", "ReviewNote", "ReviewedAt", "ReviewerId", "StartDate", "Status", "Title", "UpdatedAt" },
                values: new object[] { 3, 11, new DateTime(2026, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chuột Logitech MK270 bị hỏng nút cuộn giữa không xài được", 2, null, "Low", "REQ-2026-0003", "AssetFix", null, null, null, null, "Pending", "Chuột hỏng nút cuộn", new DateTime(2026, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) });
            migrationBuilder.CreateIndex(
                name: "IX_Requests_AssetId",
                table: "Requests",
                column: "AssetId");
            migrationBuilder.CreateIndex(
                name: "IX_Requests_EmployeeId",
                table: "Requests",
                column: "EmployeeId");
            migrationBuilder.CreateIndex(
                name: "IX_Requests_RequestCode",
                table: "Requests",
                column: "RequestCode",
                unique: true);
            migrationBuilder.CreateIndex(
                name: "IX_Requests_ReviewerId",
                table: "Requests",
                column: "ReviewerId");
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Requests");
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 6);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 7);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 8);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 9);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 10);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 11);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 12);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 13);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 14);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 15);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 16);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 17);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 18);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 19);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 20);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 21);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 22);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 23);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 24);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 25);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 26);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 27);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 28);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 29);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 30);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 31);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 32);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 33);
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 34);
            migrationBuilder.DeleteData(
                table: "AssetCategories",
                keyColumn: "CategoryId",
                keyValue: 5);
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 1,
                columns: new[] { "AssignedToEmployeeId", "Description" },
                values: new object[] { 2, "Laptop cao cấp cho lập trình viên" });
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 2,
                columns: new[] { "AssetName", "AssignedToEmployeeId", "Description", "PurchaseDate", "PurchasePrice", "SerialNumber", "Status" },
                values: new object[] { "Màn hình LG 27 inch 4K", null, "Màn hình phụ cho thiết kế", new DateOnly(2026, 2, 10), 12000000m, "LG-27UK850-002", "Sẵn sàng" });
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 3,
                columns: new[] { "AssetName", "Description" },
                values: new object[] { "Ghế công thái học Ergohuman", "Ghế văn phòng cao cấp" });
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 4,
                columns: new[] { "AssetName", "AssignedToEmployeeId", "Description", "PurchaseDate" },
                values: new object[] { "Bàn nâng hạ FlexiSpot", 3, "Bàn đứng điện tử cho sức khỏe", new DateOnly(2026, 3, 1) });
            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "AssetId",
                keyValue: 5,
                columns: new[] { "AssetName", "AssignedToEmployeeId", "CategoryId", "Description", "PurchaseDate", "PurchasePrice", "SerialNumber", "Status" },
                values: new object[] { "Máy in HP LaserJet Pro", null, 1, "Máy in laser đen trắng cho phòng HC", new DateOnly(2026, 2, 20), 4500000m, "HP-LJ-PRO-005", "Bảo trì" });
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 3,
                column: "Role",
                value: "employee");
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 4,
                column: "Role",
                value: "employee");
        }
    }
}
