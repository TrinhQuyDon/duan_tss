using Microsoft.Data.SqlClient;
using SimpleERP.API.Models;
using System.Data;
namespace SimpleERP.API.Data;
public class DbHelper
{
    private readonly string _connectionString;
    public DbHelper(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }
    private SqlConnection CreateConnection() => new SqlConnection(_connectionString);
    public async Task<List<AttendanceRecord>> GetAttendanceByEmployeeAsync(int employeeId)
    {
        var records = new List<AttendanceRecord>();
        using var conn = CreateConnection();
        using var cmd = new SqlCommand("sp_GetAttendanceByEmployee", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            records.Add(new AttendanceRecord
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Date = reader.GetString(reader.GetOrdinal("date")),
                CheckIn = reader.GetString(reader.GetOrdinal("checkIn")),
                CheckOut = reader.GetString(reader.GetOrdinal("checkOut")),
                Status = reader.GetString(reader.GetOrdinal("status")),
                LateMinutes = reader.GetInt32(reader.GetOrdinal("LateMinutes")),
                EarlyLeaveMinutes = reader.GetInt32(reader.GetOrdinal("EarlyLeaveMinutes")),
                DeductionAmount = reader.GetDecimal(reader.GetOrdinal("DeductionAmount")),
                Note = reader.IsDBNull(reader.GetOrdinal("Note")) ? "" : reader.GetString(reader.GetOrdinal("Note"))
            });
        }
        return records;
    }
    public async Task<int> CreateAttendanceAsync(AttendanceCreateRequest request)
    {
        using var conn = CreateConnection();
        var sql = @"
            INSERT INTO AttendanceRecords (EmployeeId, WorkDate, CheckInTime, CheckOutTime, Status, LateMinutes, EarlyLeaveMinutes, DeductionAmount, Note)
            VALUES (@EmployeeId, @WorkDate, @CheckInTime, @CheckOutTime, @Status, @LateMinutes, @EarlyLeaveMinutes, @DeductionAmount, @Note);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@EmployeeId", request.EmployeeId);
        cmd.Parameters.AddWithValue("@WorkDate", request.WorkDate);
        cmd.Parameters.AddWithValue("@CheckInTime", request.CheckInTime);
        cmd.Parameters.AddWithValue("@CheckOutTime", (object?)request.CheckOutTime ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Status", request.Status);
        cmd.Parameters.AddWithValue("@LateMinutes", request.LateMinutes);
        cmd.Parameters.AddWithValue("@EarlyLeaveMinutes", request.EarlyLeaveMinutes);
        cmd.Parameters.AddWithValue("@DeductionAmount", request.DeductionAmount);
        cmd.Parameters.AddWithValue("@Note", (object?)request.Note ?? DBNull.Value);
        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }
    public async Task<MonthlyDeductionSummary?> GetMonthlyDeductionsAsync(int employeeId, int month, int year)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand("sp_GetMonthlyDeductions", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
        cmd.Parameters.AddWithValue("@Month", month);
        cmd.Parameters.AddWithValue("@Year", year);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new MonthlyDeductionSummary
            {
                EmployeeCode = reader.GetString(reader.GetOrdinal("EmployeeCode")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),
                PositionName = reader.GetString(reader.GetOrdinal("PositionName")),
                BaseSalary = reader.GetDecimal(reader.GetOrdinal("BaseSalary")),
                TotalWorkDays = reader.GetInt32(reader.GetOrdinal("TotalWorkDays")),
                OnTimeDays = reader.GetInt32(reader.GetOrdinal("OnTimeDays")),
                LateDays = reader.GetInt32(reader.GetOrdinal("LateDays")),
                TotalLateMinutes = reader.GetInt32(reader.GetOrdinal("TotalLateMinutes")),
                TotalDeduction = reader.GetDecimal(reader.GetOrdinal("TotalDeduction")),
                ActualSalary = reader.GetDecimal(reader.GetOrdinal("ActualSalary"))
            };
        }
        return null;
    }
    public async Task UpdateAttendanceAsync(int attendanceId, AttendanceCreateRequest request)
    {
        using var conn = CreateConnection();
        var sql = @"
            UPDATE AttendanceRecords 
            SET CheckInTime = @CheckInTime, CheckOutTime = @CheckOutTime, 
                Status = @Status, LateMinutes = @LateMinutes, 
                EarlyLeaveMinutes = @EarlyLeaveMinutes, DeductionAmount = @DeductionAmount, 
                Note = @Note, UpdatedAt = GETDATE()
            WHERE AttendanceId = @AttendanceId";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AttendanceId", attendanceId);
        cmd.Parameters.AddWithValue("@CheckInTime", request.CheckInTime);
        cmd.Parameters.AddWithValue("@CheckOutTime", (object?)request.CheckOutTime ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Status", request.Status);
        cmd.Parameters.AddWithValue("@LateMinutes", request.LateMinutes);
        cmd.Parameters.AddWithValue("@EarlyLeaveMinutes", request.EarlyLeaveMinutes);
        cmd.Parameters.AddWithValue("@DeductionAmount", request.DeductionAmount);
        cmd.Parameters.AddWithValue("@Note", (object?)request.Note ?? DBNull.Value);
        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
    public async Task DeleteAttendanceAsync(int attendanceId)
    {
        using var conn = CreateConnection();
        var sql = "DELETE FROM AttendanceRecords WHERE AttendanceId = @AttendanceId";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AttendanceId", attendanceId);
        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        var employees = new List<Employee>();
        using var conn = CreateConnection();
        var sql = @"
            SELECT e.EmployeeId, e.EmployeeCode, e.FullName, e.Email, e.Phone, e.Gender,
                   FORMAT(e.DateOfBirth, 'dd/MM/yyyy') AS DateOfBirth,
                   e.Address, e.DepartmentId, d.DepartmentName, e.PositionId, p.PositionName,
                   e.Salary, FORMAT(e.HireDate, 'dd/MM/yyyy') AS HireDate, e.IsActive, e.Avatar
            FROM Employees e
            INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
            INNER JOIN Positions p ON e.PositionId = p.PositionId
            WHERE e.IsActive = 1
            ORDER BY d.DepartmentName, e.FullName";
        using var cmd = new SqlCommand(sql, conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            employees.Add(MapEmployee(reader));
        }
        return employees;
    }
    public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
    {
        using var conn = CreateConnection();
        var sql = @"
            SELECT e.EmployeeId, e.EmployeeCode, e.FullName, e.Email, e.Phone, e.Gender,
                   FORMAT(e.DateOfBirth, 'dd/MM/yyyy') AS DateOfBirth,
                   e.Address, e.DepartmentId, d.DepartmentName, e.PositionId, p.PositionName,
                   e.Salary, FORMAT(e.HireDate, 'dd/MM/yyyy') AS HireDate, e.IsActive, e.Avatar
            FROM Employees e
            INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
            INNER JOIN Positions p ON e.PositionId = p.PositionId
            WHERE e.EmployeeId = @EmployeeId";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapEmployee(reader);
        }
        return null;
    }
    public async Task<List<Department>> GetAllDepartmentsAsync()
    {
        var departments = new List<Department>();
        using var conn = CreateConnection();
        var sql = @"
            SELECT d.DepartmentId, d.DepartmentCode, d.DepartmentName, d.Description,
                   d.ManagerId, e.FullName AS ManagerName, d.Phone, d.IsActive
            FROM Departments d
            LEFT JOIN Employees e ON d.ManagerId = e.EmployeeId
            WHERE d.IsActive = 1
            ORDER BY d.DepartmentName";
        using var cmd = new SqlCommand(sql, conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            departments.Add(new Department
            {
                DepartmentId = reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                DepartmentCode = reader.GetString(reader.GetOrdinal("DepartmentCode")),
                DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                ManagerId = reader.IsDBNull(reader.GetOrdinal("ManagerId")) ? null : reader.GetInt32(reader.GetOrdinal("ManagerId")),
                ManagerName = reader.IsDBNull(reader.GetOrdinal("ManagerName")) ? null : reader.GetString(reader.GetOrdinal("ManagerName")),
                Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
            });
        }
        return departments;
    }
    private static Employee MapEmployee(SqlDataReader reader)
    {
        return new Employee
        {
            EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
            EmployeeCode = reader.GetString(reader.GetOrdinal("EmployeeCode")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader.GetString(reader.GetOrdinal("Email")),
            Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? "" : reader.GetString(reader.GetOrdinal("Phone")),
            Gender = reader.IsDBNull(reader.GetOrdinal("Gender")) ? "" : reader.GetString(reader.GetOrdinal("Gender")),
            DateOfBirth = reader.IsDBNull(reader.GetOrdinal("DateOfBirth")) ? null : reader.GetString(reader.GetOrdinal("DateOfBirth")),
            Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
            DepartmentId = reader.GetInt32(reader.GetOrdinal("DepartmentId")),
            DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),
            PositionId = reader.GetInt32(reader.GetOrdinal("PositionId")),
            PositionName = reader.GetString(reader.GetOrdinal("PositionName")),
            Salary = reader.GetDecimal(reader.GetOrdinal("Salary")),
            HireDate = reader.IsDBNull(reader.GetOrdinal("HireDate")) ? null : reader.GetString(reader.GetOrdinal("HireDate")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            Avatar = reader.IsDBNull(reader.GetOrdinal("Avatar")) ? null : reader.GetString(reader.GetOrdinal("Avatar"))
        };
    }
}
