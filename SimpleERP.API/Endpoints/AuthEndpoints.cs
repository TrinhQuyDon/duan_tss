using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SimpleERP.API.Data;
using SimpleERP.API.Models;
namespace SimpleERP.API.Endpoints;
public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");
        group.MapPost("/login", async (LoginRequest request, AppDbContext db, IConfiguration config) =>
        {
            var employee = await db.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Username == request.Username && e.IsActive);
            if (employee == null)
            {
                return Results.Unauthorized();
            }
            if (employee.Role == "User")
            {
                employee.Role = "employee";
                await db.SaveChangesAsync();
            }
            var hasher = new PasswordHasher<Data.Entities.EmployeeEntity>();
            if (string.IsNullOrEmpty(employee.PasswordHash) || employee.PasswordHash == "123456")
            {
                if (request.Password == "123456" || request.Password == employee.PasswordHash)
                {
                    employee.PasswordHash = hasher.HashPassword(employee, request.Password);
                    await db.SaveChangesAsync();
                }
                else
                {
                    return Results.Unauthorized();
                }
            }
            else
            {
                var verificationResult = hasher.VerifyHashedPassword(employee, employee.PasswordHash, request.Password);
                if (verificationResult == PasswordVerificationResult.Failed)
                {
                    return Results.Unauthorized();
                }
            }
            var token = GenerateJwtToken(employee, config);
            var refreshToken = Guid.NewGuid().ToString();
            employee.RefreshToken = refreshToken;
            employee.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); 
            await db.SaveChangesAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Đăng nhập thành công",
                Data = new
                {
                    token,
                    refreshToken,
                    user = new
                    {
                        employeeId = employee.EmployeeId,
                        employeeCode = employee.EmployeeCode,
                        fullName = employee.FullName,
                        email = employee.Email,
                        departmentName = employee.Department.DepartmentName,
                        positionName = employee.Position.PositionName,
                        role = employee.Role,
                        avatar = employee.Avatar
                    }
                }
            });
        })
        .WithName("Login")
        .WithDescription("Đăng nhập và nhận JWT token")
        .AllowAnonymous();
        group.MapGet("/me", async (ClaimsPrincipal user, AppDbContext db) =>
        {
            var employeeIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(employeeIdClaim) || !int.TryParse(employeeIdClaim, out var employeeId))
            {
                return Results.Unauthorized();
            }
            var employee = await db.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
            if (employee == null)
            {
                return Results.NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy thông tin người dùng",
                    Data = null
                });
            }
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy thông tin người dùng thành công",
                Data = new
                {
                    employeeId = employee.EmployeeId,
                    employeeCode = employee.EmployeeCode,
                    fullName = employee.FullName,
                    email = employee.Email,
                    departmentName = employee.Department.DepartmentName,
                    positionName = employee.Position.PositionName,
                    role = employee.Role,
                    avatar = employee.Avatar
                }
            });
        })
        .WithName("GetCurrentUser")
        .WithDescription("Lấy thông tin user đang đăng nhập")
        .RequireAuthorization();
        group.MapPost("/register", async (RegisterRequest request, AppDbContext db) =>
        {
            var exists = await db.Employees.AnyAsync(e => e.Username == request.Username || e.Email == request.Email);
            if (exists)
            {
                return Results.Conflict(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Tên đăng nhập hoặc email đã tồn tại"
                });
            }
            var hasher = new PasswordHasher<Data.Entities.EmployeeEntity>();
            string role = "employee";
            if (request.PositionId == 1 || request.PositionId == 2) role = "admin";
            else if (request.PositionId == 3) role = "manager";
            var employee = new Data.Entities.EmployeeEntity
            {
                FullName = request.FullName,
                Email = request.Email,
                Username = request.Username,
                Role = role,
                IsActive = true,
                EmployeeCode = "EMP-NEW-" + new Random().Next(1000, 9999),
                DepartmentId = request.DepartmentId > 0 ? request.DepartmentId : 1,
                PositionId = request.PositionId > 0 ? request.PositionId : 5,
                Salary = 10000000, 
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            employee.PasswordHash = hasher.HashPassword(employee, request.Password);
            db.Employees.Add(employee);
            await db.SaveChangesAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Đăng ký thành công"
            });
        })
        .WithName("Register")
        .WithDescription("Đăng ký tài khoản mới")
        .AllowAnonymous();
        group.MapPost("/reset-password", async (ResetPasswordRequest request, AppDbContext db) =>
        {
            var employee = await db.Employees.FirstOrDefaultAsync(e => e.Username == request.Username);
            if (employee == null)
            {
                return Results.NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy người dùng"
                });
            }
            var hasher = new PasswordHasher<Data.Entities.EmployeeEntity>();
            employee.PasswordHash = hasher.HashPassword(employee, request.NewPassword);
            employee.UpdatedAt = DateTime.Now;
            await db.SaveChangesAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Đặt lại mật khẩu thành công"
            });
        })
        .WithName("ResetPassword")
        .WithDescription("Đặt lại mật khẩu")
        .AllowAnonymous();
        group.MapPost("/refresh-token", async (RefreshTokenRequest request, AppDbContext db, IConfiguration config) =>
        {
            var employee = await db.Employees
                .FirstOrDefaultAsync(e => e.RefreshToken == request.RefreshToken);
            if (employee == null || employee.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return Results.Unauthorized();
            }
            var newToken = GenerateJwtToken(employee, config);
            var newRefreshToken = Guid.NewGuid().ToString();
            employee.RefreshToken = newRefreshToken;
            employee.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await db.SaveChangesAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Làm mới token thành công",
                Data = new
                {
                    token = newToken,
                    refreshToken = newRefreshToken
                }
            });
        })
        .WithName("RefreshToken")
        .WithDescription("Làm mới Access Token (yêu cầu gửi kèm Refresh Token hợp lệ)")
        .AllowAnonymous();
        group.MapPost("/change-password", async (ChangePasswordRequest request, HttpContext context, AppDbContext db) =>
        {
            var userIdString = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int employeeId))
            {
                return Results.Unauthorized();
            }
            var employee = await db.Employees.FindAsync(employeeId);
            if (employee == null)
            {
                return Results.NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy người dùng"
                });
            }
            var hasher = new PasswordHasher<Data.Entities.EmployeeEntity>();
            if (!string.IsNullOrEmpty(employee.PasswordHash) && employee.PasswordHash != "123456")
            {
                var verificationResult = hasher.VerifyHashedPassword(employee, employee.PasswordHash, request.OldPassword);
                if (verificationResult == PasswordVerificationResult.Failed)
                {
                    return Results.BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Mật khẩu cũ không chính xác"
                    });
                }
            }
            employee.PasswordHash = hasher.HashPassword(employee, request.NewPassword);
            employee.UpdatedAt = DateTime.Now;
            await db.SaveChangesAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Đổi mật khẩu thành công"
            });
        })
        .WithName("ChangePassword")
        .WithDescription("Đổi mật khẩu (yêu cầu đăng nhập)")
        .RequireAuthorization();
    }
    private static string GenerateJwtToken(Data.Entities.EmployeeEntity employee, IConfiguration config)
    {
        var jwtKey = config["Jwt:Key"] ?? "AttendProSecretKey2026ForJWTAuthentication!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, employee.EmployeeId.ToString()),
            new Claim(ClaimTypes.Name, employee.FullName),
            new Claim(ClaimTypes.Email, employee.Email ?? ""),
            new Claim(ClaimTypes.Role, employee.Role),
            new Claim("employeeCode", employee.EmployeeCode),
            new Claim("departmentId", employee.DepartmentId.ToString()),
            new Claim("positionName", employee.Position?.PositionName ?? "")  
        };
        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"] ?? "AttendPro",
            audience: config["Jwt:Audience"] ?? "AttendProApp",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8), 
            signingCredentials: credentials
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
public class RegisterRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int PositionId { get; set; }
}
public class ResetPasswordRequest
{
    public string Username { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
public class RefreshTokenRequest
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
public class ChangePasswordRequest
{
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
