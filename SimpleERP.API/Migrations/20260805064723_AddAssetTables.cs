using System;
using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
#pragma warning disable CA1814 
namespace SimpleERP.API.Migrations
{
    public partial class AddAssetTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetCategories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetCategories", x => x.CategoryId);
                });
            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    AssetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AssetName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    AssignedToEmployeeId = table.Column<int>(type: "int", nullable: true),
                    SerialNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PurchaseDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.AssetId);
                    table.ForeignKey(
                        name: "FK_Assets_AssetCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assets_Employees_AssignedToEmployeeId",
                        column: x => x.AssignedToEmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.SetNull);
                });
            migrationBuilder.InsertData(
                table: "AssetCategories",
                columns: new[] { "CategoryId", "CategoryCode", "CategoryName", "CreatedAt", "Description", "IsActive", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "DM-IT", "Thiết bị IT", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laptop, PC, màn hình, chuột, bàn phím", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "DM-NT", "Nội thất", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bàn, ghế, tủ, kệ văn phòng", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "DM-VP", "Văn phòng phẩm", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Giấy, bút, sổ, mực in", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "DM-DT", "Điện thoại", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Điện thoại bàn, điện thoại di động công ty", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "AssetId", "AssetCode", "AssetName", "AssignedToEmployeeId", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsActive", "PurchaseDate", "PurchasePrice", "SerialNumber", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "TS-001", "Laptop Dell XPS 15", 2, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laptop cao cấp cho lập trình viên", null, true, new DateOnly(2026, 1, 15), 35000000m, "DL-XPS15-2026-001", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "TS-002", "Màn hình LG 27 inch 4K", null, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Màn hình phụ cho thiết kế", null, true, new DateOnly(2026, 2, 10), 12000000m, "LG-27UK850-002", "Sẵn sàng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "TS-003", "Ghế công thái học Ergohuman", 1, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ghế văn phòng cao cấp", null, true, new DateOnly(2026, 1, 5), 8500000m, "EH-V2-003", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "TS-004", "Bàn nâng hạ FlexiSpot", 3, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bàn đứng điện tử cho sức khỏe", null, true, new DateOnly(2026, 3, 1), 6000000m, "FS-E7-004", "Đang sử dụng", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "TS-005", "Máy in HP LaserJet Pro", null, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Máy in laser đen trắng cho phòng HC", null, true, new DateOnly(2026, 2, 20), 4500000m, "HP-LJ-PRO-005", "Bảo trì", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
            migrationBuilder.CreateIndex(
                name: "IX_AssetCategories_CategoryCode",
                table: "AssetCategories",
                column: "CategoryCode",
                unique: true);
            migrationBuilder.CreateIndex(
                name: "IX_Assets_AssetCode",
                table: "Assets",
                column: "AssetCode",
                unique: true);
            migrationBuilder.CreateIndex(
                name: "IX_Assets_AssignedToEmployeeId",
                table: "Assets",
                column: "AssignedToEmployeeId");
            migrationBuilder.CreateIndex(
                name: "IX_Assets_CategoryId",
                table: "Assets",
                column: "CategoryId");
            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Employees_ManagerId",
                table: "Departments",
                column: "ManagerId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.SetNull);
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Employees_ManagerId",
                table: "Departments");
            migrationBuilder.DropTable(
                name: "Assets");
            migrationBuilder.DropTable(
                name: "AssetCategories");
            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Employees_ManagerId",
                table: "Departments",
                column: "ManagerId",
                principalTable: "Employees",
                principalColumn: "EmployeeId");
        }
    }
}
