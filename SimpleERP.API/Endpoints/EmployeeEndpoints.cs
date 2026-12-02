using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleERP.API.Data;
using SimpleERP.API.Data.Entities;
using SimpleERP.API.Middlewares;
using SimpleERP.API.Models;
using SimpleERP.API.Repositories;
using Microsoft.EntityFrameworkCore;
namespace SimpleERP.API.Endpoints;
public static class EmployeeEndpoints
{
    public static void MapEmployeeEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/employees")
            .WithTags("Employees")
            .RequireAuthorization(); 
        group.MapGet("/", async (string? date, IEmployeeRepository repo) =>
        {
            var employees = await repo.GetAllWithDetailsAsync(date);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách nhân viên thành công",
                Data = employees
            });
        })
        .WithName("GetAllEmployees")
        .WithDescription("Lấy danh sách tất cả nhân viên");
        group.MapGet("/paged", async (int page, int pageSize, string? search, string? departmentId, IEmployeeRepository repo) =>
        {
            var result = await repo.GetPagedAsync(page, pageSize, search ?? "", departmentId ?? "");
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách nhân viên phân trang thành công",
                Data = new
                {
                    items = result.Items,
                    totalCount = result.TotalCount,
                    page = page,
                    pageSize = pageSize,
                    totalPages = result.TotalPages
                }
            });
        })
        .WithName("GetPagedEmployees")
        .WithDescription("Lấy danh sách nhân viên phân trang (có search và filter)");
        group.MapGet("/search", async (string keyword, IEmployeeRepository repo) =>
        {
            var results = await repo.SearchAsync(keyword);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = $"Kết quả tìm kiếm cho '{keyword}'",
                Data = results
            });
        })
        .WithName("SearchEmployees")
        .WithDescription("Tìm kiếm nhân viên theo tên, mã, email (LINQ: Contains)");
        group.MapGet("/by-department/{departmentId}", async (int departmentId, IEmployeeRepository repo) =>
        {
            var employees = await repo.GetByDepartmentAsync(departmentId);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách nhân viên theo phòng ban thành công",
                Data = employees
            });
        })
        .WithName("GetEmployeesByDepartment")
        .WithDescription("Lấy danh sách nhân viên theo phòng ban");
        group.MapGet("/{id}", async (int id, IEmployeeRepository repo) =>
        {
            var employee = await repo.GetWithDetailsAsync(id);
            if (employee == null)
            {
                return Results.NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy nhân viên",
                    Data = null
                });
            }
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy thông tin nhân viên thành công",
                Data = employee
            });
        })
        .WithName("GetEmployeeById")
        .WithDescription("Lấy thông tin chi tiết 1 nhân viên");
        group.MapPost("/", async (EmployeeCreateRequest request, IEmployeeRepository repo) =>
        {
            var existingEmail = await repo.FindAsync(e => e.Email == request.Email && e.Email != null);
            if (existingEmail.Any())
            {
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Email đã tồn tại." });
            }
            string prefix = request.DepartmentId switch {
                1 => "KT", 
                2 => "NS", 
                3 => "MK", 
                4 => "KTO", 
                5 => "KD", 
                6 => "HC", 
                _ => "EMP"
            };
            var allEmployeesWithPrefix = await repo.FindAsync(e => e.EmployeeCode.StartsWith(prefix + "-"));
            var maxNumber = allEmployeesWithPrefix
                .Select(e => {
                    var parts = e.EmployeeCode.Split('-');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int num)) return num;
                    return 0;
                })
                .DefaultIfEmpty(0)
                .Max();
            var generatedCode = $"{prefix}-{(maxNumber + 1):D3}";
            var entity = new EmployeeEntity
            {
                EmployeeCode = generatedCode,
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                Gender = request.Gender,
                DateOfBirth = string.IsNullOrEmpty(request.DateOfBirth) ? null : DateOnly.Parse(request.DateOfBirth),
                Address = request.Address,
                DepartmentId = request.DepartmentId,
                PositionId = request.PositionId,
                Salary = request.Salary,
                HireDate = string.IsNullOrEmpty(request.HireDate) ? DateOnly.FromDateTime(DateTime.Now) : DateOnly.Parse(request.HireDate),
                IsActive = request.IsActive,
                Username = generatedCode.ToLower(), // FIX: Sử dụng mã vừa được hệ thống tạo thay vì mã gửi từ Frontend
                Role = "employee",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Data.Entities.EmployeeEntity>();
            entity.PasswordHash = hasher.HashPassword(entity, "123456");
            await repo.AddAsync(entity);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Tạo nhân viên thành công",
                Data = new { 
                    id = entity.EmployeeId,
                    username = entity.Username,
                    defaultPassword = "123456"
                }
            });
        })
        .WithName("CreateEmployee")
        .WithDescription("Thêm mới nhân viên (có validation)")
        .AddEndpointFilter<ValidationFilter<EmployeeCreateRequest>>()
        .RequireAuthorization("AdminOnly"); 
        group.MapPut("/{id}", async (int id, EmployeeUpdateRequest request, IEmployeeRepository repo) =>
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null)
            {
                return Results.NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy nhân viên",
                    Data = null
                });
            }
            entity.FullName = request.FullName;
            entity.Email = request.Email;
            entity.Phone = request.Phone;
            entity.Gender = request.Gender;
            entity.DateOfBirth = string.IsNullOrEmpty(request.DateOfBirth) ? null : DateOnly.Parse(request.DateOfBirth);
            entity.Address = request.Address;
            entity.DepartmentId = request.DepartmentId;
            entity.PositionId = request.PositionId;
            entity.Salary = request.Salary;
            entity.HireDate = string.IsNullOrEmpty(request.HireDate) ? entity.HireDate : DateOnly.Parse(request.HireDate);
            entity.IsActive = request.IsActive;
            entity.UpdatedAt = DateTime.Now;
            await repo.UpdateAsync(entity);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Cập nhật nhân viên thành công",
                Data = new { id }
            });
        })
        .WithName("UpdateEmployee")
        .WithDescription("Cập nhật nhân viên (có validation)")
        .AddEndpointFilter<ValidationFilter<EmployeeUpdateRequest>>()
        .RequireAuthorization("AdminOnly"); 
        group.MapDelete("/{id}", async (int id, IEmployeeRepository repo) =>
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhân viên có ID {id} để xóa.");
            }
            
            // Soft delete: Chỉ cập nhật trạng thái IsActive = false thay vì xóa cứng khỏi DB
            var empToUpdate = (EmployeeEntity)entity;
            empToUpdate.IsActive = false;
            await repo.UpdateAsync(empToUpdate);

            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Đã vô hiệu hóa nhân viên",
                Data = null
            });
        })
        .WithName("DeleteEmployee")
        .WithDescription("Xóa mềm nhân viên (Soft Delete)")
        .RequireAuthorization("AdminOnly"); 
        group.MapGet("/migrate-codes", async (IEmployeeRepository repo, AppDbContext dbContext) =>
        {
            var employees = await dbContext.Employees.ToListAsync();
            string GetPrefix(int deptId) => deptId switch {
                1 => "KT", 
                2 => "NS", 
                3 => "MK", 
                4 => "KTO", 
                5 => "KD", 
                6 => "HC", 
                _ => "EMP"
            };
            var deptCounters = new Dictionary<int, int>();
            foreach (var emp in employees)
            {
                if (!deptCounters.ContainsKey(emp.DepartmentId))
                    deptCounters[emp.DepartmentId] = 0;
                deptCounters[emp.DepartmentId]++;
                var prefix = GetPrefix(emp.DepartmentId);
                emp.EmployeeCode = $"{prefix}-{deptCounters[emp.DepartmentId]:D3}";
                emp.Username = emp.EmployeeCode.ToLower();
            }
            await dbContext.SaveChangesAsync();
            return Results.Ok(new { success = true, message = "Migrated all employee codes." });
        });
    }
}
