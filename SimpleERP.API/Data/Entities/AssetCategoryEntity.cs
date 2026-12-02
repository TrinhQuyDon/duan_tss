using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SimpleERP.API.Data.Entities;
[Table("AssetCategories")]
public class AssetCategoryEntity
{
    [Key]
    public int CategoryId { get; set; }
    [Required, MaxLength(20)]
    public string CategoryCode { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;
    [MaxLength(255)]
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public ICollection<AssetEntity> Assets { get; set; } = new List<AssetEntity>();
}
