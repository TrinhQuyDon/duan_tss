using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Data.Entities;
using SimpleERP.API.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
namespace SimpleERP.API.Endpoints;
public static class RequestEndpoints
{
    public static void MapRequestEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/requests")
            .WithTags("Requests")
            .RequireAuthorization(); 
        group.MapGet("/my", async (int page, int pageSize, string? search, string? type, string? status, HttpContext context, AppDbContext db, ILogger<AppDbContext> logger) =>
        {
            var userIdStr = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Results.Unauthorized();
            }
            logger.LogInformation("User {UserId} is accessing their requests. Page: {Page}, PageSize: {PageSize}", userId, page, pageSize);
            var query = db.Requests
                .Include(r => r.Reviewer)
                .Include(r => r.Asset)
                .Where(r => r.EmployeeId == userId)
                .AsNoTracking();
            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(r => r.RequestType == type);
            }
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(r => r.Status == status);
            }
            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(r => r.RequestCode.ToLower().Contains(lowerSearch) || 
                                         r.Title.ToLower().Contains(lowerSearch));
            }
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new
                {
                    r.RequestId,
                    r.RequestCode,
                    r.RequestType,
                    r.Title,
                    r.Description,
                    r.Status,
                    r.Priority,
                    r.CreatedAt,
                    r.StartDate,
                    r.EndDate,
                    r.AssetId,
                    AssetCode = r.Asset != null ? r.Asset.AssetCode : null,
                    AssetName = r.Asset != null ? r.Asset.AssetName : null,
                    ReviewerName = r.Reviewer != null ? r.Reviewer.FullName : null,
                    ReviewNote = r.ReviewNote
                })
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new
                {
                    Items = items,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    CurrentPage = page,
                    PageSize = pageSize
                }
            });
        })
        .WithName("GetMyRequests");
        group.MapGet("/all", async (int page, int pageSize, string? search, string? type, string? status, HttpContext context, AppDbContext db) =>
        {
            var userIdStr = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = context.User.FindFirst(ClaimTypes.Role)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return Results.Unauthorized();

            var query = db.Requests
                .Include(r => r.Employee)
                .Include(r => r.Reviewer)
                .Include(r => r.Asset)
                .AsNoTracking()
                .Where(r => r.EmployeeId != userId); // Không thấy đơn của chính mình

            if (userRole == "manager")
            {
                // Trưởng phòng chỉ thấy đơn của nhân viên
                query = query.Where(r => r.Employee.Role == "employee");
            }
            // Admin thì thấy được tất cả (trừ chính mình)

            if (!string.IsNullOrEmpty(type)) query = query.Where(r => r.RequestType == type);
            if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status == status);
            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(r => r.RequestCode.ToLower().Contains(lowerSearch) || 
                                         r.Title.ToLower().Contains(lowerSearch) ||
                                         r.Employee.FullName.ToLower().Contains(lowerSearch));
            }
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new
                {
                    r.RequestId,
                    r.RequestCode,
                    r.RequestType,
                    r.Title,
                    r.Status,
                    r.Priority,
                    r.Description,
                    r.CreatedAt,
                    r.StartDate,
                    r.EndDate,
                    EmployeeName = r.Employee.FullName,
                    EmployeeCode = r.Employee.EmployeeCode,
                    AssetCode = r.Asset != null ? r.Asset.AssetCode : null,
                    ReviewerName = r.Reviewer != null ? r.Reviewer.FullName : null
                })
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new
                {
                    Items = items,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    CurrentPage = page,
                    PageSize = pageSize
                }
            });
        })
        .WithName("GetAllRequests")
        .RequireAuthorization("ManagerOrAdmin");
        group.MapPost("/", async (RequestCreateDto request, HttpContext context, AppDbContext db, ILogger<AppDbContext> logger) =>
        {
            var userIdStr = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = context.User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId)) return Results.Unauthorized();
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description))
            {
                logger.LogWarning("Validation failed for creating request by User {UserId}", userId);
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Vui lòng điền đầy đủ Tiêu đề và Lý do." });
            }
            if (request.RequestType == "Leave" && (string.IsNullOrEmpty(request.StartDate) || string.IsNullOrEmpty(request.EndDate)))
            {
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Xin nghỉ phép phải chọn ngày bắt đầu và kết thúc." });
            }
            var today = DateTime.Now;
            var prefix = $"REQ-{today.Year}-";
            var maxNumber = await db.Requests
                .Where(r => r.RequestCode.StartsWith(prefix))
                .Select(r => r.RequestCode.Substring(prefix.Length))
                .ToListAsync();
            int maxId = 0;
            foreach(var numStr in maxNumber)
            {
                if (int.TryParse(numStr, out int num)) maxId = Math.Max(maxId, num);
            }
            var generatedCode = $"{prefix}{(maxId + 1):D4}";
            bool isAdmin = userRole == "admin";
            var entity = new RequestEntity
            {
                RequestCode = generatedCode,
                EmployeeId = userId,
                RequestType = request.RequestType,
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                Status = isAdmin ? "Approved" : "Pending",
                CreatedAt = today,
                UpdatedAt = today,
                AssetId = request.AssetId > 0 ? request.AssetId : null
            };

            // Nếu là Admin tự tạo đơn thì tự động duyệt luôn
            if (isAdmin)
            {
                entity.ReviewerId = userId;
                entity.ReviewedAt = today;
                entity.ReviewNote = "Hệ thống tự động duyệt (Đặc quyền Giám đốc)";
            }

            if (request.RequestType == "Leave" && !string.IsNullOrEmpty(request.StartDate) && !string.IsNullOrEmpty(request.EndDate))
            {
                entity.StartDate = DateOnly.Parse(request.StartDate);
                entity.EndDate = DateOnly.Parse(request.EndDate);
            }
            db.Requests.Add(entity);
            await db.SaveChangesAsync();
            logger.LogInformation("Request {RequestCode} created successfully by User {UserId}", generatedCode, userId);
            return Results.Ok(new ApiResponse<object> { Success = true, Message = "Tạo yêu cầu thành công", Data = entity.RequestId });
        })
        .WithName("CreateRequest");
        group.MapGet("/{id}", async (int id, HttpContext context, AppDbContext db) =>
        {
            var request = await db.Requests
                .Include(r => r.Employee)
                .Include(r => r.Reviewer)
                .Include(r => r.Asset)
                .FirstOrDefaultAsync(r => r.RequestId == id);
            if (request == null) return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy yêu cầu" });
            return Results.Ok(new ApiResponse<object> { Success = true, Data = new {
                request.RequestId,
                request.RequestCode,
                request.RequestType,
                request.Title,
                request.Description,
                request.Status,
                request.Priority,
                request.StartDate,
                request.EndDate,
                request.CreatedAt,
                request.ReviewNote,
                request.ReviewedAt,
                EmployeeName = request.Employee.FullName,
                EmployeeCode = request.Employee.EmployeeCode,
                ReviewerName = request.Reviewer?.FullName,
                AssetCode = request.Asset?.AssetCode,
                AssetName = request.Asset?.AssetName
            }});
        })
        .WithName("GetRequestById");
        group.MapPut("/{id}/status", async (int id, RequestUpdateStatusDto dto, HttpContext context, AppDbContext db, ILogger<AppDbContext> logger) =>
        {
            var reviewerIdStr = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var reviewerRole = context.User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(reviewerIdStr) || !int.TryParse(reviewerIdStr, out int reviewerId))
            {
                logger.LogWarning("Unauthorized attempt to update status for Request {RequestId}", id);
                return Results.Forbid();
            }
            var request = await db.Requests.FindAsync(id);
            if (request == null) return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy yêu cầu" });

            // Ngăn chặn tự duyệt đơn (trừ khi là Admin)
            if (request.EmployeeId == reviewerId && reviewerRole != "admin")
            {
                return Results.BadRequest(new ApiResponse<object> { 
                    Success = false, 
                    Message = "Bạn không thể tự duyệt yêu cầu của chính mình." 
                });
            }

            request.Status = dto.Status;
            request.ReviewNote = dto.ReviewNote;
            request.ReviewerId = reviewerId;
            request.ReviewedAt = DateTime.Now;
            request.UpdatedAt = DateTime.Now;
            await db.SaveChangesAsync();
            logger.LogInformation("Request {RequestId} was updated to status {Status} by Reviewer {ReviewerId}", id, dto.Status, reviewerId);
            return Results.Ok(new ApiResponse<object> { Success = true, Message = "Cập nhật trạng thái thành công" });
        })
        .WithName("UpdateRequestStatus")
        .RequireAuthorization("ManagerOrAdmin");
        group.MapDelete("/{id}", async (int id, HttpContext context, AppDbContext db, ILogger<AppDbContext> logger) =>
        {
            var userIdStr = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId)) return Results.Unauthorized();
            var request = await db.Requests.FindAsync(id);
            if (request == null) return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy yêu cầu" });
            if (request.EmployeeId != userId) return Results.Forbid();
            if (request.Status != "Pending") return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Chỉ có thể xóa yêu cầu đang chờ duyệt." });
            db.Requests.Remove(request);
            await db.SaveChangesAsync();
            logger.LogInformation("Request {RequestId} was deleted by User {UserId}", id, userId);
            return Results.Ok(new ApiResponse<object> { Success = true, Message = "Xóa yêu cầu thành công" });
        })
        .WithName("DeleteRequest");
        group.MapPut("/{id}", async (int id, RequestCreateDto dto, HttpContext context, AppDbContext db, ILogger<AppDbContext> logger) =>
        {
            var userIdStr = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId)) return Results.Unauthorized();
            var request = await db.Requests.FindAsync(id);
            if (request == null) return Results.NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy yêu cầu" });
            if (request.EmployeeId != userId) return Results.Forbid();
            if (request.Status != "Pending") return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Chỉ có thể sửa yêu cầu đang chờ duyệt." });
            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Description))
            {
                return Results.BadRequest(new ApiResponse<object> { Success = false, Message = "Vui lòng điền đầy đủ Tiêu đề và Lý do." });
            }
            request.Title = dto.Title;
            request.Description = dto.Description;
            request.RequestType = dto.RequestType;
            request.Priority = dto.Priority;
            request.UpdatedAt = DateTime.Now;
            if (dto.RequestType == "Leave" && !string.IsNullOrEmpty(dto.StartDate) && !string.IsNullOrEmpty(dto.EndDate))
            {
                request.StartDate = DateOnly.Parse(dto.StartDate);
                request.EndDate = DateOnly.Parse(dto.EndDate);
                request.AssetId = null;
            }
            else if (dto.RequestType == "AssetFix")
            {
                request.AssetId = dto.AssetId > 0 ? dto.AssetId : null;
                request.StartDate = null;
                request.EndDate = null;
            }
            else
            {
                request.StartDate = null;
                request.EndDate = null;
                request.AssetId = null;
            }
            await db.SaveChangesAsync();
            logger.LogInformation("Request {RequestId} was updated by User {UserId}", id, userId);
            return Results.Ok(new ApiResponse<object> { Success = true, Message = "Cập nhật yêu cầu thành công" });
        })
        .WithName("UpdateRequest");
    }
}
