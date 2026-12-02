using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Data.Entities;
using SimpleERP.API.Models;
namespace SimpleERP.API.Repositories;
public class AttendanceRepository : Repository<AttendanceRecordEntity>, IAttendanceRepository
{
    public AttendanceRepository(AppDbContext context) : base(context) { }
    public async Task<IEnumerable<object>> GetByEmployeeAsync(int employeeId)
    {
        return await _context.AttendanceRecords
            .AsNoTracking()
            .Where(a => a.EmployeeId == employeeId)
            .OrderByDescending(a => a.WorkDate)
            .Select(a => new
            {
                id = a.AttendanceId,
                date = a.WorkDate.ToString("dd/MM/yyyy"),
                checkIn = a.CheckInTime.HasValue ? a.CheckInTime.Value.ToString("HH:mm") : "",
                checkOut = a.CheckOutTime.HasValue ? a.CheckOutTime.Value.ToString("HH:mm") : "",
                status = a.Status,
                a.LateMinutes,
                a.EarlyLeaveMinutes,
                a.DeductionAmount,
                Note = a.Note ?? "",
                fullName = a.Employee.FullName,
                departmentName = a.Employee.Department.DepartmentName,
                positionName = a.Employee.Position.PositionName
            })
            .ToListAsync();
    }
    public async Task<IEnumerable<AttendanceRecordEntity>> GetMonthlyRecordsAsync(int employeeId, int month, int year)
    {
        return await _context.AttendanceRecords
            .AsNoTracking()
            .Where(a => a.EmployeeId == employeeId
                && a.WorkDate.Month == month
                && a.WorkDate.Year == year)
            .OrderBy(a => a.WorkDate)
            .ToListAsync();
    }
    public async Task<MonthlyDeductionSummary?> GetMonthlySummaryAsync(int employeeId, int month, int year)
    {
        var employee = await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
        if (employee == null) return null;
        var records = await GetMonthlyRecordsAsync(employeeId, month, year);
        var recordsList = records.ToList();
        return new MonthlyDeductionSummary
        {
            EmployeeCode = employee.EmployeeCode,
            FullName = employee.FullName,
            DepartmentName = employee.Department.DepartmentName,
            PositionName = employee.Position.PositionName,
            BaseSalary = employee.Salary,
            TotalWorkDays = recordsList.Count,
            OnTimeDays = recordsList.Count(r => r.Status == "Đúng giờ"),
            LateDays = recordsList.Count(r => r.Status == "Đi trễ"),
            TotalLateMinutes = recordsList.Sum(r => r.LateMinutes),
            TotalDeduction = recordsList.Sum(r => r.DeductionAmount),
            ActualSalary = employee.Salary - recordsList.Sum(r => r.DeductionAmount)
        };
    }
    public async Task<(IEnumerable<object> Items, int TotalCount)> GetPagedAsync(int employeeId, int page, int pageSize)
    {
        var query = _context.AttendanceRecords
            .AsNoTracking()
            .Where(a => a.EmployeeId == employeeId);
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(a => a.WorkDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => (object)new
            {
                id = a.AttendanceId,
                date = a.WorkDate.ToString("dd/MM/yyyy"),
                checkIn = a.CheckInTime.HasValue ? a.CheckInTime.Value.ToString("HH:mm") : "",
                checkOut = a.CheckOutTime.HasValue ? a.CheckOutTime.Value.ToString("HH:mm") : "",
                status = a.Status,
                a.LateMinutes,
                a.EarlyLeaveMinutes,
                a.DeductionAmount,
                Note = a.Note ?? "",
                fullName = a.Employee.FullName,
                departmentName = a.Employee.Department.DepartmentName,
                positionName = a.Employee.Position.PositionName
            })
            .ToListAsync();
        return (items, totalCount);
    }
}
