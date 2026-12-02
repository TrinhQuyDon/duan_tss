using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Data.Entities;
using SimpleERP.API.Models;
using SimpleERP.API.Repositories;
namespace SimpleERP.API.Endpoints;
public static class AssetEndpoints
{
    public static void MapAssetEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/assets")
            .WithTags("Assets")
            .RequireAuthorization("AdminOnly"); 
        group.MapGet("/paged", async (int page, int pageSize, string? search, int? categoryId, string? status, int? employeeId, AppDbContext db) =>
        {
            var query = db.Assets
                .AsNoTracking()
                .Include(a => a.Category)
                .Include(a => a.AssignedEmployee)
                .AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(a => a.AssetName.ToLower().Contains(lowerSearch) ||
                                         a.AssetCode.ToLower().Contains(lowerSearch) ||
                                         (a.SerialNumber != null && a.SerialNumber.ToLower().Contains(lowerSearch)));
            }
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(a => a.CategoryId == categoryId.Value);
            }
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(a => a.Status == status);
            }
            if (employeeId.HasValue)
            {
                query = query.Where(a => a.AssignedToEmployeeId == employeeId.Value);
            }
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new
                {
                    a.AssetId,
                    a.AssetCode,
                    a.AssetName,
                    a.Description,
                    a.CategoryId,
                    CategoryName = a.Category != null ? a.Category.CategoryName : null,
                    a.AssignedToEmployeeId,
                    AssignedEmployeeName = a.AssignedEmployee != null ? a.AssignedEmployee.FullName : null,
                    AssignedEmployeeCode = a.AssignedEmployee != null ? a.AssignedEmployee.EmployeeCode : null,
                    a.SerialNumber,
                    a.PurchasePrice,
                    a.PurchaseDate,
                    a.Status,
                    a.ImageUrl,
                    a.IsActive
                })
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách tài sản phân trang thành công",
                Data = new { items, totalCount, page, pageSize, totalPages }
            });
        })
        .WithName("GetPagedAssets")
        .WithDescription("Lấy danh sách tài sản phân trang (có search, filter)");
        group.MapGet("/{id}", async (int id, AppDbContext db) =>
        {
            var asset = await db.Assets
                .AsNoTracking()
                .Include(a => a.Category)
                .Include(a => a.AssignedEmployee)
                .Where(a => a.AssetId == id)
                .Select(a => new
                {
                    a.AssetId,
                    a.AssetCode,
                    a.AssetName,
                    a.Description,
                    a.CategoryId,
                    CategoryName = a.Category != null ? a.Category.CategoryName : null,
                    a.AssignedToEmployeeId,
                    AssignedEmployeeName = a.AssignedEmployee != null ? a.AssignedEmployee.FullName : null,
                    a.SerialNumber,
                    a.PurchasePrice,
                    a.PurchaseDate,
                    a.Status,
                    a.ImageUrl,
                    a.IsActive
                })
                .FirstOrDefaultAsync();
            if (asset == null)
            {
                return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy tài sản" });
            }
            return Results.Ok(new ApiResponse<object> { Success = true, Data = asset });
        })
        .WithName("GetAssetById");
        group.MapPost("/", async (AssetCreateRequest request, IRepository<AssetEntity> repo) =>
        {
            var existing = await repo.FindAsync(a => a.AssetCode == request.AssetCode);
            if (existing.Any())
            {
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Mã tài sản đã tồn tại." });
            }
            var entity = new AssetEntity
            {
                AssetCode = request.AssetCode,
                AssetName = request.AssetName,
                Description = request.Description,
                CategoryId = request.CategoryId,
                AssignedToEmployeeId = request.AssignedToEmployeeId,
                SerialNumber = request.SerialNumber,
                PurchasePrice = request.PurchasePrice,
                PurchaseDate = request.PurchaseDate,
                Status = request.Status ?? "Sẵn sàng",
                IsActive = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            await repo.AddAsync(entity);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Tạo tài sản thành công",
                Data = new { id = entity.AssetId }
            });
        })
        .WithName("CreateAsset")
        .RequireAuthorization("AdminOnly");
        group.MapPut("/{id}", async (int id, AssetUpdateRequest request, IRepository<AssetEntity> repo) =>
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null)
            {
                return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy tài sản" });
            }
            entity.AssetName = request.AssetName;
            entity.Description = request.Description;
            entity.CategoryId = request.CategoryId;
            entity.AssignedToEmployeeId = request.AssignedToEmployeeId;
            entity.SerialNumber = request.SerialNumber;
            entity.PurchasePrice = request.PurchasePrice;
            entity.PurchaseDate = request.PurchaseDate;
            entity.Status = request.Status;
            entity.IsActive = request.IsActive;
            entity.UpdatedAt = DateTime.Now;
            await repo.UpdateAsync(entity);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Cập nhật tài sản thành công",
                Data = new { id }
            });
        })
        .WithName("UpdateAsset")
        .RequireAuthorization("AdminOnly");
        group.MapDelete("/{id}", async (int id, IRepository<AssetEntity> repo) =>
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null)
            {
                return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy tài sản" });
            }
            entity.IsActive = false;
            entity.UpdatedAt = DateTime.Now;
            await repo.UpdateAsync(entity);
            return Results.Ok(new ApiResponse<object> { Success = true, Message = "Đã xóa tài sản" });
        })
        .WithName("DeleteAsset")
        .RequireAuthorization("AdminOnly");
        group.MapPost("/{id}/upload", async (int id, IFormFile file, IRepository<AssetEntity> repo, IWebHostEnvironment env) =>
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null)
            {
                return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy tài sản" });
            }
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
            {
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Chỉ chấp nhận file ảnh (jpg, png, webp)." });
            }
            if (file.Length > 5 * 1024 * 1024) 
            {
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "File ảnh không được vượt quá 5MB." });
            }
            var uploadsDir = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads", "assets");
            Directory.CreateDirectory(uploadsDir);
            var fileName = $"{entity.AssetCode}_{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(uploadsDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            entity.ImageUrl = $"/uploads/assets/{fileName}";
            entity.UpdatedAt = DateTime.Now;
            await repo.UpdateAsync(entity);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Upload ảnh tài sản thành công",
                Data = new { imageUrl = entity.ImageUrl }
            });
        })
        .WithName("UploadAssetImage")
        .WithDescription("Upload ảnh minh họa cho tài sản")
        .DisableAntiforgery();
        group.MapGet("/statistics", async (AppDbContext db) =>
        {
            var stats = new
            {
                totalAssets = await db.Assets.CountAsync(a => a.IsActive),
                inUse = await db.Assets.CountAsync(a => a.IsActive && a.Status == "Đang sử dụng"),
                available = await db.Assets.CountAsync(a => a.IsActive && a.Status == "Sẵn sàng"),
                maintenance = await db.Assets.CountAsync(a => a.IsActive && a.Status == "Bảo trì"),
                disposed = await db.Assets.CountAsync(a => a.IsActive && a.Status == "Thanh lý"),
                totalValue = await db.Assets.Where(a => a.IsActive).SumAsync(a => a.PurchasePrice)
            };
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Thống kê tài sản",
                Data = stats
            });
        })
        .WithName("GetAssetStatistics");
    }
}
public class AssetCreateRequest
{
    public string AssetCode { get; set; } = null!;
    public string AssetName { get; set; } = null!;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public int? AssignedToEmployeeId { get; set; }
    public string? SerialNumber { get; set; }
    public decimal PurchasePrice { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public string? Status { get; set; }
}
public class AssetUpdateRequest
{
    public string AssetName { get; set; } = null!;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public int? AssignedToEmployeeId { get; set; }
    public string? SerialNumber { get; set; }
    public decimal PurchasePrice { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public string Status { get; set; } = "Sẵn sàng";
    public bool IsActive { get; set; } = true;
}
