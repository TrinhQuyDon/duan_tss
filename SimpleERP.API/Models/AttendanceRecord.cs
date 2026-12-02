namespace SimpleERP.API.Models;
public class AttendanceRecord
{
    public int Id { get; set; }
    public string Date { get; set; } = string.Empty;
    public string CheckIn { get; set; } = string.Empty;
    public string CheckOut { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int LateMinutes { get; set; }
    public int EarlyLeaveMinutes { get; set; }
    public decimal DeductionAmount { get; set; }
    public string Note { get; set; } = string.Empty;
}
public class AttendanceCreateRequest
{
    public int EmployeeId { get; set; }
    public string WorkDate { get; set; } = string.Empty;
    public string CheckInTime { get; set; } = string.Empty;
    public string? CheckOutTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public int LateMinutes { get; set; }
    public int EarlyLeaveMinutes { get; set; }
    public decimal DeductionAmount { get; set; }
    public string? Note { get; set; }
}
public class MonthlyDeductionSummary
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string PositionName { get; set; } = string.Empty;
    public decimal BaseSalary { get; set; }
    public int TotalWorkDays { get; set; }
    public int OnTimeDays { get; set; }
    public int LateDays { get; set; }
    public int TotalLateMinutes { get; set; }
    public decimal TotalDeduction { get; set; }
    public decimal ActualSalary { get; set; }
}
