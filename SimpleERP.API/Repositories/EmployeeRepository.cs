using Microsoft.EntityFrameworkCore;
using SimpleERP.API.Data;
using SimpleERP.API.Data.Entities;
namespace SimpleERP.API.Repositories;
public class EmployeeRepository : Repository<EmployeeEntity>, IEmployeeRepository
{
    public EmployeeRepository(AppDbContext context) : base(context) { }
    public async Task<IEnumerable<object>> GetAllWithDetailsAsync(string? dateString = null)
    {
        DateOnly? filterDate = null;
        if (!string.IsNullOrEmpty(dateString) && DateOnly.TryParse(dateString, out var parsedDate))
        {
            filterDate = parsedDate;
        }
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .Include(e => e.AttendanceRecords)
            .Where(e => e.IsActive)
            .OrderBy(e => e.Department.DepartmentName)
            .ThenByDescending(e => e.Position.Level)
            .ThenBy(e => e.EmployeeCode)
            .Select(e => new
            {
                e.EmployeeId,
                e.EmployeeCode,
                e.FullName,
                e.Email,
                e.Phone,
                e.Gender,
                DateOfBirth = e.DateOfBirth.HasValue ? e.DateOfBirth.Value.ToString("dd/MM/yyyy") : null,
                e.Address,
                e.DepartmentId,
                DepartmentName = e.Department.DepartmentName,
                e.PositionId,
                PositionName = e.Position.PositionName,
                PositionLevel = e.Position.Level,
                e.Salary,
                HireDate = e.HireDate.ToString("dd/MM/yyyy"),
                e.IsActive,
                e.Avatar,
                TotalLateMinutes = e.AttendanceRecords.Sum(a => a.LateMinutes),
                TotalDeduction = e.AttendanceRecords.Sum(a => a.DeductionAmount),
                DailyAttendance = filterDate.HasValue 
                    ? e.AttendanceRecords.Where(a => a.WorkDate == filterDate.Value)
                                         .Select(a => new { a.AttendanceId, a.CheckInTime, a.CheckOutTime, a.LateMinutes, a.EarlyLeaveMinutes, a.DeductionAmount, a.Status })
                                         .FirstOrDefault() 
                    : null
            })
            .ToListAsync();
    }
    public async Task<object?> GetWithDetailsAsync(int id)
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .Where(e => e.EmployeeId == id)
            .Select(e => new
            {
                e.EmployeeId,
                e.EmployeeCode,
                e.FullName,
                e.Email,
                e.Phone,
                e.Gender,
                DateOfBirth = e.DateOfBirth.HasValue ? e.DateOfBirth.Value.ToString("dd/MM/yyyy") : null,
                e.Address,
                e.DepartmentId,
                DepartmentName = e.Department.DepartmentName,
                e.PositionId,
                PositionName = e.Position.PositionName,
                e.Salary,
                HireDate = e.HireDate.ToString("dd/MM/yyyy"),
                e.IsActive,
                e.Avatar
            })
            .FirstOrDefaultAsync();
    }
    public async Task<IEnumerable<object>> SearchAsync(string keyword)
    {
        var lowerKeyword = keyword.ToLower();
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .Include(e => e.AttendanceRecords)
            .Where(e => e.IsActive &&
                (e.FullName.ToLower().Contains(lowerKeyword) ||
                 e.EmployeeCode.ToLower().Contains(lowerKeyword) ||
                 (e.Email != null && e.Email.ToLower().Contains(lowerKeyword))))
            .OrderBy(e => e.FullName)
            .Select(e => new
            {
                e.EmployeeId,
                e.EmployeeCode,
                e.FullName,
                e.Email,
                DepartmentName = e.Department.DepartmentName,
                PositionName = e.Position.PositionName,
                e.Avatar,
                TotalLateMinutes = e.AttendanceRecords.Sum(a => a.LateMinutes),
                TotalDeduction = e.AttendanceRecords.Sum(a => a.DeductionAmount)
            })
            .ToListAsync();
    }
    public async Task<IEnumerable<object>> GetByDepartmentAsync(int departmentId)
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .Include(e => e.AttendanceRecords)
            .Where(e => e.DepartmentId == departmentId && e.IsActive)
            .OrderBy(e => e.FullName)
            .Select(e => new
            {
                e.EmployeeId,
                e.EmployeeCode,
                e.FullName,
                e.Email,
                DepartmentName = e.Department.DepartmentName,
                PositionName = e.Position.PositionName,
                e.Salary,
                e.Avatar,
                TotalLateMinutes = e.AttendanceRecords.Sum(a => a.LateMinutes),
                TotalDeduction = e.AttendanceRecords.Sum(a => a.DeductionAmount)
            })
            .ToListAsync();
    }
    public async Task<(IEnumerable<object> Items, int TotalCount, int TotalPages)> GetPagedAsync(int page, int pageSize, string search, string departmentId)
    {
        var query = _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .Where(e => e.IsActive);
        if (!string.IsNullOrEmpty(search))
        {
            var lowerSearch = search.ToLower();
            query = query.Where(e => e.FullName.ToLower().Contains(lowerSearch) || 
                                     e.EmployeeCode.ToLower().Contains(lowerSearch) || 
                                     (e.Email != null && e.Email.ToLower().Contains(lowerSearch)));
        }
        if (!string.IsNullOrEmpty(departmentId) && int.TryParse(departmentId, out int deptId))
        {
            query = query.Where(e => e.DepartmentId == deptId);
        }
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var items = await query
            .OrderBy(e => e.Department.DepartmentName)
            .ThenByDescending(e => e.Position.Level)
            .ThenBy(e => e.EmployeeCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new
            {
                e.EmployeeId,
                e.EmployeeCode,
                e.FullName,
                e.Email,
                e.Phone,
                e.Gender,
                e.DepartmentId,
                DepartmentName = e.Department.DepartmentName,
                e.PositionId,
                PositionName = e.Position.PositionName,
                PositionLevel = e.Position.Level,
                e.Salary,
                e.IsActive
            })
            .ToListAsync();
        return (items, totalCount, totalPages);
    }
}
