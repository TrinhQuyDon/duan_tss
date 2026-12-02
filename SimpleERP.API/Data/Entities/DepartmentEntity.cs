using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SimpleERP.API.Data.Entities;
[Table("Departments")]
public class DepartmentEntity
{
    [Key]
    public int DepartmentId { get; set; }
    [Required, MaxLength(20)]
    public string DepartmentCode { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string DepartmentName { get; set; } = string.Empty;
    [MaxLength(255)]
    public string? Description { get; set; }
    public int? ManagerId { get; set; }
    [MaxLength(20)]
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    [ForeignKey("ManagerId")]
    public EmployeeEntity? Manager { get; set; }
    public ICollection<EmployeeEntity> Employees { get; set; } = new List<EmployeeEntity>();
}
