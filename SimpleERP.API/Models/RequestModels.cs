using System.ComponentModel.DataAnnotations;
namespace SimpleERP.API.Models;
public class RequestCreateDto
{
    [Required(ErrorMessage = "Vui lòng chọn loại yêu cầu.")]
    public string RequestType { get; set; } = string.Empty;
    [Required(ErrorMessage = "Tiêu đề không được để trống.")]
    public string Title { get; set; } = string.Empty;
    [Required(ErrorMessage = "Lý do/mô tả không được để trống.")]
    public string Description { get; set; } = string.Empty;
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public int? AssetId { get; set; }
    public string Priority { get; set; } = "Medium";
}
public class RequestUpdateStatusDto
{
    [Required(ErrorMessage = "Trạng thái không được để trống.")]
    public string Status { get; set; } = string.Empty;
    public string? ReviewNote { get; set; }
}
