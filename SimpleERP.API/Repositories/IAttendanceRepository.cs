using SimpleERP.API.Data.Entities;
using SimpleERP.API.Models;
namespace SimpleERP.API.Repositories;
public interface IAttendanceRepository : IRepository<AttendanceRecordEntity>
{
    Task<IEnumerable<object>> GetByEmployeeAsync(int employeeId);
    Task<IEnumerable<AttendanceRecordEntity>> GetMonthlyRecordsAsync(int employeeId, int month, int year);
    Task<MonthlyDeductionSummary?> GetMonthlySummaryAsync(int employeeId, int month, int year);
    Task<(IEnumerable<object> Items, int TotalCount)> GetPagedAsync(int employeeId, int page, int pageSize);
}
