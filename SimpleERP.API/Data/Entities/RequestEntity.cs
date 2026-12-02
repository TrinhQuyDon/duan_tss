using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SimpleERP.API.Data.Entities;
[Table("Requests")]
public class RequestEntity
{
    [Key]
    public int RequestId { get; set; }
    [Required, MaxLength(20)]
    public string RequestCode { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    [Required, MaxLength(30)]
    public string RequestType { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? Description { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? AssetId { get; set; }
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending";
    [MaxLength(20)]
    public string Priority { get; set; } = "Medium";
    public int? ReviewerId { get; set; }
    [MaxLength(500)]
    public string? ReviewNote { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    [ForeignKey("EmployeeId")]
    public EmployeeEntity Employee { get; set; } = null!;
    [ForeignKey("ReviewerId")]
    public EmployeeEntity? Reviewer { get; set; }
    [ForeignKey("AssetId")]
    public AssetEntity? Asset { get; set; }
}
