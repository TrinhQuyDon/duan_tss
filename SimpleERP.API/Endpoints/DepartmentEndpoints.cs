using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Data.Entities;
using SimpleERP.API.Models;
using SimpleERP.API.Repositories;
namespace SimpleERP.API.Endpoints;
public static class DepartmentEndpoints
{
    public static void MapDepartmentEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/departments")
            .WithTags("Departments")
            .RequireAuthorization("AdminOnly"); 
        group.MapGet("/", async (AppDbContext db) =>
        {
            var departments = await db.Departments
                .Where(d => d.IsActive)
                .OrderBy(d => d.DepartmentName)
                .Select(d => new
                {
                    d.DepartmentId,
                    d.DepartmentCode,
                    d.DepartmentName,
                    d.Description,
                    d.ManagerId,
                    ManagerName = d.Manager != null ? d.Manager.FullName : null,
                    d.Phone,
                    d.IsActive
                })
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách phòng ban thành công",
                Data = departments
            });
        })
        .WithName("GetAllDepartments")
        .WithDescription("Lấy danh sách tất cả phòng ban")
        .AllowAnonymous();
        group.MapGet("/{id}", async (int id, IRepository<DepartmentEntity> repo) =>
        {
            var department = await repo.GetByIdAsync(id);
            if (department == null)
            {
                return Results.NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Không tìm thấy phòng ban có ID {id}",
                    Data = null
                });
            }
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy thông tin phòng ban thành công",
                Data = department
            });
        })
        .WithName("GetDepartmentById")
        .WithDescription("Lấy thông tin phòng ban theo ID");
        group.MapGet("/active", async (IRepository<DepartmentEntity> repo) =>
        {
            var activeDepartments = await repo.FindAsync(d => d.IsActive);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách phòng ban đang hoạt động",
                Data = activeDepartments
            });
        })
        .WithName("GetActiveDepartments")
        .WithDescription("Lấy danh sách phòng ban đang hoạt động");
        group.MapGet("/count", async (IRepository<DepartmentEntity> repo) =>
        {
            var totalCount = await repo.CountAsync();
            var activeCount = await repo.CountAsync(d => d.IsActive);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Thống kê phòng ban",
                Data = new
                {
                    total = totalCount,
                    active = activeCount,
                    inactive = totalCount - activeCount
                }
            });
        })
        .WithName("GetDepartmentCount")
        .WithDescription("Thống kê số lượng phòng ban");
        group.MapGet("/paged", async (int page, int pageSize, string? search, AppDbContext db) =>
        {
            var query = db.Departments.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(d => d.DepartmentName.ToLower().Contains(lowerSearch) || 
                                         d.DepartmentCode.ToLower().Contains(lowerSearch));
            }
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var items = await query
                .OrderBy(d => d.DepartmentName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new
                {
                    d.DepartmentId,
                    d.DepartmentCode,
                    d.DepartmentName,
                    d.Description,
                    d.ManagerId,
                    ManagerName = d.Manager != null ? d.Manager.FullName : null,
                    d.Phone,
                    d.IsActive
                })
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách phòng ban phân trang thành công",
                Data = new
                {
                    items = items,
                    totalCount = totalCount,
                    page = page,
                    pageSize = pageSize,
                    totalPages = totalPages
                }
            });
        })
        .WithName("GetPagedDepartments")
        .WithDescription("Lấy danh sách phòng ban phân trang (có search)");
        group.MapPost("/", async (DepartmentCreateRequest request, IRepository<DepartmentEntity> repo) =>
        {
            var existingCode = await repo.FindAsync(d => d.DepartmentCode == request.DepartmentCode);
            if (existingCode.Any())
            {
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Mã phòng ban đã tồn tại." });
            }
            var entity = new DepartmentEntity
            {
                DepartmentCode = request.DepartmentCode,
                DepartmentName = request.DepartmentName,
                Description = request.Description,
                Phone = request.Phone,
                ManagerId = request.ManagerId,
                IsActive = request.IsActive,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            await repo.AddAsync(entity);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Tạo phòng ban thành công",
                Data = new { id = entity.DepartmentId }
            });
        })
        .WithName("CreateDepartment")
        .WithDescription("Thêm mới phòng ban")
        .RequireAuthorization("AdminOnly");
        group.MapPut("/{id}", async (int id, DepartmentUpdateRequest request, IRepository<DepartmentEntity> repo, AppDbContext db) =>
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null)
            {
                return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy phòng ban" });
            }

            int? oldManagerId = entity.ManagerId;
            int? newManagerId = request.ManagerId;

            entity.DepartmentName = request.DepartmentName;
            entity.Description = request.Description;
            entity.Phone = request.Phone;
            entity.ManagerId = request.ManagerId;
            entity.IsActive = request.IsActive;
            entity.UpdatedAt = DateTime.Now;
            await repo.UpdateAsync(entity);

            // Đồng bộ quyền hạn (Role) và Chức vụ (Position) cho nhân viên khi đổi Trưởng phòng
            if (oldManagerId != newManagerId)
            {
                // 1. Giáng chức người cũ (nếu có và đang là manager)
                if (oldManagerId.HasValue)
                {
                    var oldManager = await db.Employees.FindAsync(oldManagerId.Value);
                    if (oldManager != null && oldManager.Role == "manager")
                    {
                        oldManager.Role = "employee";
                        oldManager.PositionId = 5; // ID 5 = Nhân Viên
                    }
                }
                
                // 2. Thăng chức người mới
                if (newManagerId.HasValue)
                {
                    var newManager = await db.Employees.FindAsync(newManagerId.Value);
                    if (newManager != null)
                    {
                        newManager.Role = "manager";
                        newManager.PositionId = 3; // ID 3 = Trưởng Phòng
                    }
                }
                await db.SaveChangesAsync();
            }

            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Cập nhật phòng ban thành công",
                Data = new { id }
            });
        })
        .WithName("UpdateDepartment")
        .WithDescription("Cập nhật phòng ban")
        .RequireAuthorization("AdminOnly");
        group.MapDelete("/{id}", async (int id, IRepository<DepartmentEntity> repo) =>
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null)
            {
                return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy phòng ban" });
            }
            try
            {
                await repo.DeleteAsync(id);
            }
            catch (Exception)
            {
                entity.IsActive = false;
                await repo.UpdateAsync(entity);
            }
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Đã xóa phòng ban"
            });
        })
        .WithName("DeleteDepartment")
        .WithDescription("Xóa phòng ban")
        .RequireAuthorization("AdminOnly");
    }
}
public class DepartmentCreateRequest
{
    public string DepartmentCode { get; set; } = null!;
    public string DepartmentName { get; set; } = null!;
    public string? Description { get; set; }
    public string? Phone { get; set; }
    public int? ManagerId { get; set; }
    public bool IsActive { get; set; } = true;
}
public class DepartmentUpdateRequest
{
    public string DepartmentName { get; set; } = null!;
    public string? Description { get; set; }
    public string? Phone { get; set; }
    public int? ManagerId { get; set; }
    public bool IsActive { get; set; } = true;
}
