using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SimpleERP.API.Data.Entities;
[Table("SalaryDeductions")]
public class SalaryDeductionEntity
{
    [Key]
    public int DeductionId { get; set; }
    [Required, MaxLength(100)]
    public string DeductionName { get; set; } = string.Empty;
    public int MinLateMinutes { get; set; }
    public int MaxLateMinutes { get; set; }
    [Column(TypeName = "decimal(18,0)")]
    public decimal DeductionAmount { get; set; }
    [MaxLength(255)]
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
