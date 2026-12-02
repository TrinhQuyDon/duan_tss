using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Models;
namespace SimpleERP.API.Endpoints;
public static class ReportEndpoints
{
    public static void MapReportEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/reports")
            .WithTags("Reports")
            .RequireAuthorization(new AuthorizeAttribute { Roles = "admin" }); 
        group.MapGet("/department-summary", async (int month, int year, AppDbContext db) =>
        {
            var summary = await db.AttendanceRecords
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Where(a => a.WorkDate.Month == month && a.WorkDate.Year == year)
                .GroupBy(a => new
                {
                    a.Employee.Department.DepartmentId,
                    a.Employee.Department.DepartmentName
                })
                .Select(g => new
                {
                    g.Key.DepartmentId,
                    g.Key.DepartmentName,
                    TotalRecords = g.Count(),
                    OnTimeCount = g.Count(a => a.Status == "Đúng giờ"),
                    LateCount = g.Count(a => a.Status == "Đi trễ"),
                    TotalLateMinutes = g.Sum(a => a.LateMinutes),
                    TotalDeduction = g.Sum(a => a.DeductionAmount),
                    AvgLateMinutes = g.Average(a => (double)a.LateMinutes),
                    EmployeeCount = g.Select(a => a.EmployeeId).Distinct().Count()
                })
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = $"Thống kê chấm công theo phòng ban tháng {month}/{year}",
                Data = summary
            });
        })
        .WithName("GetDepartmentSummary")
        .WithDescription("Thống kê chấm công theo phòng ban (LINQ: GroupBy + Aggregate)");
        group.MapGet("/monthly-salary", async (int month, int year, AppDbContext db) =>
        {
            var salaryReport = await db.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .Where(e => e.IsActive)
                .Select(e => new
                {
                    e.EmployeeId,
                    e.EmployeeCode,
                    e.FullName,
                    DepartmentName = e.Department.DepartmentName,
                    PositionName = e.Position.PositionName,
                    e.Salary,
                    TotalWorkDays = e.AttendanceRecords
                        .Count(a => a.WorkDate.Month == month && a.WorkDate.Year == year),
                    OnTimeDays = e.AttendanceRecords
                        .Count(a => a.WorkDate.Month == month && a.WorkDate.Year == year && a.Status == "Đúng giờ"),
                    LateDays = e.AttendanceRecords
                        .Count(a => a.WorkDate.Month == month && a.WorkDate.Year == year && a.Status == "Đi trễ"),
                    TotalLateMinutes = e.AttendanceRecords
                        .Where(a => a.WorkDate.Month == month && a.WorkDate.Year == year)
                        .Sum(a => a.LateMinutes),
                    TotalDeduction = e.AttendanceRecords
                        .Where(a => a.WorkDate.Month == month && a.WorkDate.Year == year)
                        .Sum(a => a.DeductionAmount),
                    ActualSalary = e.Salary - e.AttendanceRecords
                        .Where(a => a.WorkDate.Month == month && a.WorkDate.Year == year)
                        .Sum(a => a.DeductionAmount)
                })
                .OrderBy(e => e.DepartmentName)
                .ThenBy(e => e.FullName)
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = $"Bảng lương tháng {month}/{year}",
                Data = salaryReport
            });
        })
        .WithName("GetMonthlySalary")
        .WithDescription("Bảng lương tháng tất cả nhân viên (LINQ: Join + Subquery + Aggregate)");
        group.MapGet("/late-ranking", async (int month, int year, int? top, AppDbContext db) =>
        {
            var takeCount = top ?? 10;
            var ranking = await db.AttendanceRecords
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Where(a => a.WorkDate.Month == month
                    && a.WorkDate.Year == year
                    && a.Status == "Đi trễ")
                .GroupBy(a => new
                {
                    a.EmployeeId,
                    a.Employee.EmployeeCode,
                    a.Employee.FullName,
                    DepartmentName = a.Employee.Department.DepartmentName
                })
                .Select(g => new
                {
                    g.Key.EmployeeId,
                    g.Key.EmployeeCode,
                    g.Key.FullName,
                    g.Key.DepartmentName,
                    LateDays = g.Count(),
                    TotalLateMinutes = g.Sum(a => a.LateMinutes),
                    TotalDeduction = g.Sum(a => a.DeductionAmount),
                    AvgLateMinutes = g.Average(a => (double)a.LateMinutes)
                })
                .OrderByDescending(r => r.TotalLateMinutes)
                .Take(takeCount)
                .ToListAsync();
            return Results.Ok(new ApiResponse<object>
            {
                Success = true,
                Message = $"Top {takeCount} nhân viên đi trễ nhiều nhất tháng {month}/{year}",
                Data = ranking
            });
        })
        .WithName("GetLateRanking")
        .WithDescription("Xếp hạng nhân viên đi trễ (LINQ: GroupBy + Aggregate + OrderByDescending + Take)");
    }
}
