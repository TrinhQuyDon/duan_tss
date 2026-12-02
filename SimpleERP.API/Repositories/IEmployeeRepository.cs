using SimpleERP.API.Data.Entities;
namespace SimpleERP.API.Repositories;
public interface IEmployeeRepository : IRepository<EmployeeEntity>
{
    Task<IEnumerable<object>> GetAllWithDetailsAsync(string? dateString = null);
    Task<object?> GetWithDetailsAsync(int id);
    Task<IEnumerable<object>> SearchAsync(string keyword);
    Task<IEnumerable<object>> GetByDepartmentAsync(int departmentId);
    Task<(IEnumerable<object> Items, int TotalCount, int TotalPages)> GetPagedAsync(int page, int pageSize, string search, string departmentId);
}
