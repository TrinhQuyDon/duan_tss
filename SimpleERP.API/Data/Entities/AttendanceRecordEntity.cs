using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SimpleERP.API.Data.Entities;
[Table("AttendanceRecords")]
public class AttendanceRecordEntity
{
    [Key]
    public int AttendanceId { get; set; }
    public int EmployeeId { get; set; }
    public DateOnly WorkDate { get; set; }
    public TimeOnly? CheckInTime { get; set; }
    public TimeOnly? CheckOutTime { get; set; }
    [MaxLength(30)]
    public string Status { get; set; } = string.Empty;
    public int LateMinutes { get; set; }
    public int EarlyLeaveMinutes { get; set; }
    [Column(TypeName = "decimal(18,0)")]
    public decimal DeductionAmount { get; set; }
    [MaxLength(255)]
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    [ForeignKey("EmployeeId")]
    public EmployeeEntity Employee { get; set; } = null!;
}
