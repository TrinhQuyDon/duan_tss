using Microsoft.AspNetCore.Authorization;
using SimpleERP.API.Data.Entities;
using SimpleERP.API.Models;
using SimpleERP.API.Repositories;
namespace SimpleERP.API.Endpoints;
public static class AttendanceEndpoints
{
    public static void MapAttendanceEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/attendance")
            .WithTags("Attendance")
            .RequireAuthorization();
        group.MapGet("/", async (int employeeId, IAttendanceRepository repo) =>
        {
            var records = await repo.GetByEmployeeAsync(employeeId);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách chấm công thành công",
                Data = records
            });
        })
        .WithName("GetAttendance")
        .WithDescription("Lấy danh sách chấm công theo nhân viên");
        group.MapGet("/paged", async (int employeeId, int? page, int? pageSize, IAttendanceRepository repo) =>
        {
            var currentPage = page ?? 1;
            var currentPageSize = pageSize ?? 10;
            var (items, totalCount) = await repo.GetPagedAsync(employeeId, currentPage, currentPageSize);
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Lấy danh sách chấm công (phân trang) thành công",
                Data = new
                {
                    items,
                    totalCount,
                    page = currentPage,
                    pageSize = currentPageSize,
                    totalPages = (int)Math.Ceiling((double)totalCount / currentPageSize)
                }
            });
        })
        .WithName("GetAttendancePaged")
        .WithDescription("Lấy danh sách chấm công có phân trang (LINQ: Skip/Take)");
        group.MapPost("/", async (AttendanceCreateRequest request, IAttendanceRepository repo, SimpleERP.API.Data.AppDbContext dbContext) =>
        {
            try
            {
                var entity = new AttendanceRecordEntity
                {
                    EmployeeId = request.EmployeeId,
                    WorkDate = DateOnly.Parse(request.WorkDate),
                    CheckInTime = string.IsNullOrEmpty(request.CheckInTime) ? null : TimeOnly.Parse(request.CheckInTime),
                    CheckOutTime = string.IsNullOrEmpty(request.CheckOutTime) ? null : TimeOnly.Parse(request.CheckOutTime),
                    Status = request.Status,
                    LateMinutes = request.LateMinutes,
                    EarlyLeaveMinutes = request.EarlyLeaveMinutes,
                    DeductionAmount = request.DeductionAmount,
                    Note = request.Note
                };
                CalculatePenalty(entity, dbContext);
                var created = await repo.AddAsync(entity);
                return Results.Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Đã thêm bản ghi chấm công",
                    Data = new { id = created.AttendanceId }
                });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Lỗi: {ex.InnerException?.Message ?? ex.Message}",
                    Data = null
                });
            }
        })
        .WithName("CreateAttendance")
        .WithDescription("Thêm bản ghi chấm công mới")
        .RequireAuthorization(new AuthorizeAttribute { Roles = "admin,employee" });
        group.MapGet("/deductions", async (int employeeId, int month, int year, IAttendanceRepository repo) =>
        {
            var summary = await repo.GetMonthlySummaryAsync(employeeId, month, year);
            if (summary == null)
            {
                return Results.NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy nhân viên",
                    Data = null
                });
            }
            return Results.Ok(new ApiResponse<MonthlyDeductionSummary>
            {
                Success = true,
                Message = "Lấy tổng trừ lương thành công",
                Data = summary
            });
        })
        .WithName("GetMonthlyDeductions")
        .WithDescription("Lấy tổng trừ lương theo tháng của nhân viên");
        group.MapPut("/{id}", async (int id, AttendanceCreateRequest request, IAttendanceRepository repo, SimpleERP.API.Data.AppDbContext dbContext) =>
        {
            try
            {
                var entity = await repo.GetByIdAsync(id);
                if (entity == null)
                {
                    return Results.NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Không tìm thấy bản ghi chấm công",
                        Data = null
                    });
                }
                entity.CheckInTime = string.IsNullOrEmpty(request.CheckInTime) ? null : TimeOnly.Parse(request.CheckInTime);
                entity.CheckOutTime = string.IsNullOrEmpty(request.CheckOutTime) ? null : TimeOnly.Parse(request.CheckOutTime);
                entity.Status = request.Status;
                entity.LateMinutes = request.LateMinutes;
                entity.EarlyLeaveMinutes = request.EarlyLeaveMinutes;
                entity.DeductionAmount = request.DeductionAmount;
                entity.Note = request.Note;
                entity.UpdatedAt = DateTime.Now;
                CalculatePenalty(entity, dbContext);
                await repo.UpdateAsync(entity);
                return Results.Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Đã cập nhật bản ghi chấm công",
                    Data = new { id }
                });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Lỗi: {ex.InnerException?.Message ?? ex.Message}",
                    Data = null
                });
            }
        })
        .WithName("UpdateAttendance")
        .WithDescription("Cập nhật bản ghi chấm công")
        .RequireAuthorization(new AuthorizeAttribute { Roles = "admin,employee" });
        group.MapDelete("/{id}", async (int id, IAttendanceRepository repo) =>
        {
            try
            {
                var deleted = await repo.DeleteAsync(id);
                if (!deleted)
                {
                    return Results.NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Không tìm thấy bản ghi chấm công",
                        Data = null
                    });
                }
                return Results.Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Đã xóa bản ghi chấm công",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Lỗi: {ex.Message}",
                    Data = null
                });
            }
        })
        .WithName("DeleteAttendance")
        .WithDescription("Xóa bản ghi chấm công")
        .RequireAuthorization(new AuthorizeAttribute { Roles = "admin" });
    }
    private static void CalculatePenalty(AttendanceRecordEntity entity, SimpleERP.API.Data.AppDbContext dbContext)
    {
        int lateCheckIn = 0;
        int earlyLeave = 0;
        var workStart = new TimeOnly(8, 0);
        var workEnd = new TimeOnly(17, 30);
        if (!entity.CheckInTime.HasValue && !entity.CheckOutTime.HasValue)
        {
            entity.LateMinutes = 0;
            entity.EarlyLeaveMinutes = 0;
            entity.Status = "Vắng mặt"; 
            var absentDeduction = dbContext.SalaryDeductions
                .Where(d => d.IsActive && d.MinLateMinutes == 9999)
                .FirstOrDefault();
            entity.DeductionAmount = absentDeduction != null ? absentDeduction.DeductionAmount : 1000000;
            return;
        }
        if (entity.CheckInTime.HasValue && entity.CheckInTime.Value > workStart)
            lateCheckIn = (int)(entity.CheckInTime.Value - workStart).TotalMinutes;
        if (entity.CheckOutTime.HasValue && entity.CheckOutTime.Value < workEnd)
            earlyLeave = (int)(workEnd - entity.CheckOutTime.Value).TotalMinutes;
        entity.LateMinutes = lateCheckIn;
        entity.EarlyLeaveMinutes = earlyLeave;
        int totalMinutes = lateCheckIn + earlyLeave;
        if (entity.CheckInTime.HasValue && entity.CheckOutTime.HasValue)
        {
            if (totalMinutes > 0)
            {
                if (lateCheckIn > 0 && earlyLeave > 0)
                    entity.Status = "Cảnh báo"; 
                else if (lateCheckIn > 0)
                    entity.Status = "Đi trễ";
                else 
                    entity.Status = "Về sớm";
                var deduction = dbContext.SalaryDeductions
                    .Where(d => d.IsActive && d.MinLateMinutes != 9999 && totalMinutes >= d.MinLateMinutes && totalMinutes <= d.MaxLateMinutes)
                    .FirstOrDefault();
                entity.DeductionAmount = deduction != null ? deduction.DeductionAmount : (totalMinutes > 60 ? 500000 : 0);
            }
            else
            {
                entity.Status = "Đúng giờ";
                entity.DeductionAmount = 0;
            }
        }
        else if (entity.CheckInTime.HasValue && !entity.CheckOutTime.HasValue) 
        {
             entity.Status = "Đang làm việc";
             entity.DeductionAmount = 0;
        }
    }
}
