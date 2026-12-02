using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Data.Entities;
using SimpleERP.API.Models;
using SimpleERP.API.Repositories;
namespace SimpleERP.API.Endpoints;
public static class AssetCategoryEndpoints
{
    public static void MapAssetCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/asset-categories")
            .WithTags("AssetCategories")
            .RequireAuthorization("AdminOnly"); 
        group.MapGet("/", async (AppDbContext db) =>
        {
            var categories = await db.AssetCategories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryName)
                .Select(c => new
                {
                    c.CategoryId,
                    c.CategoryCode,
                    c.CategoryName,
                    c.Description,
                    c.IsActive,
                    AssetCount = c.Assets.Count(a => a.IsActive)
                })
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách danh mục tài sản thành công",
                Data = categories
            });
        })
        .WithName("GetAllAssetCategories")
        .WithDescription("Lấy danh sách tất cả danh mục tài sản");
        group.MapGet("/paged", async (int page, int pageSize, string? search, AppDbContext db) =>
        {
            var query = db.AssetCategories.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(c => c.CategoryName.ToLower().Contains(lowerSearch) ||
                                         c.CategoryCode.ToLower().Contains(lowerSearch));
            }
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var items = await query
                .OrderBy(c => c.CategoryName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new
                {
                    c.CategoryId,
                    c.CategoryCode,
                    c.CategoryName,
                    c.Description,
                    c.IsActive,
                    AssetCount = c.Assets.Count(a => a.IsActive)
                })
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách danh mục phân trang thành công",
                Data = new { items, totalCount, page, pageSize, totalPages }
            });
        })
        .WithName("GetPagedAssetCategories")
        .WithDescription("Lấy danh mục tài sản phân trang");
        group.MapPost("/", async (AssetCategoryCreateRequest request, IRepository<AssetCategoryEntity> repo) =>
        {
            var existing = await repo.FindAsync(c => c.CategoryCode == request.CategoryCode);
            if (existing.Any())
            {
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Mã danh mục đã tồn tại." });
            }
            var entity = new AssetCategoryEntity
            {
                CategoryCode = request.CategoryCode,
                CategoryName = request.CategoryName,
                Description = request.Description,
                IsActive = request.IsActive,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            await repo.AddAsync(entity);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Tạo danh mục tài sản thành công",
                Data = new { id = entity.CategoryId }
            });
        })
        .WithName("CreateAssetCategory")
        .WithDescription("Thêm mới danh mục tài sản")
        .RequireAuthorization("AdminOnly");
        group.MapPut("/{id}", async (int id, AssetCategoryUpdateRequest request, IRepository<AssetCategoryEntity> repo) =>
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null)
            {
                return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy danh mục" });
            }
            entity.CategoryName = request.CategoryName;
            entity.Description = request.Description;
            entity.IsActive = request.IsActive;
            entity.UpdatedAt = DateTime.Now;
            await repo.UpdateAsync(entity);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Cập nhật danh mục thành công",
                Data = new { id }
            });
        })
        .WithName("UpdateAssetCategory")
        .WithDescription("Cập nhật danh mục tài sản")
        .RequireAuthorization("AdminOnly");
        group.MapDelete("/{id}", async (int id, IRepository<AssetCategoryEntity> repo, AppDbContext db) =>
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null)
            {
                return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy danh mục" });
            }
            var hasAssets = await db.Assets.AnyAsync(a => a.CategoryId == id && a.IsActive);
            if (hasAssets)
            {
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.Now;
                await repo.UpdateAsync(entity);
                return Results.Ok(new ApiResponse<object> { Success = true, Message = "Đã vô hiệu hóa danh mục (vẫn còn tài sản liên kết)" });
            }
            await repo.DeleteAsync(id);
            return Results.Ok(new ApiResponse<object> { Success = true, Message = "Đã xóa danh mục tài sản" });
        })
        .WithName("DeleteAssetCategory")
        .WithDescription("Xóa danh mục tài sản")
        .RequireAuthorization("AdminOnly");
    }
}
public class AssetCategoryCreateRequest
{
    public string CategoryCode { get; set; } = null!;
    public string CategoryName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
public class AssetCategoryUpdateRequest
{
    public string CategoryName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
