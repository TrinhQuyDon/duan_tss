using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SimpleERP.API.Data.Entities;
[Table("Assets")]
public class AssetEntity
{
    [Key]
    public int AssetId { get; set; }
    [Required, MaxLength(20)]
    public string AssetCode { get; set; } = string.Empty;
    [Required, MaxLength(150)]
    public string AssetName { get; set; } = string.Empty;
    [MaxLength(500)]
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public int? AssignedToEmployeeId { get; set; }
    [MaxLength(100)]
    public string? SerialNumber { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal PurchasePrice { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    [Required, MaxLength(30)]
    public string Status { get; set; } = "Sẵn sàng";
    [MaxLength(500)]
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    [ForeignKey("CategoryId")]
    public AssetCategoryEntity? Category { get; set; }
    [ForeignKey("AssignedToEmployeeId")]
    public EmployeeEntity? AssignedEmployee { get; set; }
}
