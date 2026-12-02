using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SimpleERP.API.Data.Entities;
[Table("Positions")]
public class PositionEntity
{
    [Key]
    public int PositionId { get; set; }
    [Required, MaxLength(20)]
    public string PositionCode { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string PositionName { get; set; } = string.Empty;
    [MaxLength(255)]
    public string? Description { get; set; }
    [Column(TypeName = "decimal(18,0)")]
    public decimal BaseSalary { get; set; }
    public int Level { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public ICollection<EmployeeEntity> Employees { get; set; } = new List<EmployeeEntity>();
}
