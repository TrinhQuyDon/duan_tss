using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SimpleERP.API.Data.Entities;
[Table("Employees")]
public class EmployeeEntity
{
    [Key]
    public int EmployeeId { get; set; }
    [Required, MaxLength(20)]
    public string EmployeeCode { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
    [MaxLength(150)]
    public string? Email { get; set; }
    [MaxLength(20)]
    public string? Phone { get; set; }
    [MaxLength(10)]
    public string? Gender { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    [MaxLength(255)]
    public string? Address { get; set; }
    public int DepartmentId { get; set; }
    public int PositionId { get; set; }
    [Column(TypeName = "decimal(18,0)")]
    public decimal Salary { get; set; }
    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; } = true;
    [MaxLength(255)]
    public string? Avatar { get; set; }
    [MaxLength(50)]
    public string? Username { get; set; }
    [MaxLength(255)]
    public string? PasswordHash { get; set; }
    [MaxLength(20)]
    public string Role { get; set; } = "employee";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    [MaxLength(255)]
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    [ForeignKey("DepartmentId")]
    public DepartmentEntity Department { get; set; } = null!;
    [ForeignKey("PositionId")]
    public PositionEntity Position { get; set; } = null!;
    public ICollection<AttendanceRecordEntity> AttendanceRecords { get; set; } = new List<AttendanceRecordEntity>();
}
