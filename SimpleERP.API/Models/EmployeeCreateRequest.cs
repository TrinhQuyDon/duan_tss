using System.ComponentModel.DataAnnotations;
namespace SimpleERP.API.Models;
public class EmployeeCreateRequest
{
    [Required(ErrorMessage = "Mã nhân viên không được để trống")]
    [MaxLength(20, ErrorMessage = "Mã nhân viên không vượt quá 20 ký tự")]
    public string EmployeeCode { get; set; } = string.Empty;
    [Required(ErrorMessage = "Họ và tên không được để trống")]
    [MaxLength(100, ErrorMessage = "Họ và tên không vượt quá 100 ký tự")]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    [Phone(ErrorMessage = "Số điện thoại không đúng định dạng")]
    public string Phone { get; set; } = string.Empty;
    [Required(ErrorMessage = "Giới tính không được để trống")]
    public string Gender { get; set; } = string.Empty;
    public string? DateOfBirth { get; set; }
    public string? Address { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn phòng ban hợp lệ")]
    public int DepartmentId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn chức vụ hợp lệ")]
    public int PositionId { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "Lương cơ bản phải lớn hơn hoặc bằng 0")]
    public decimal Salary { get; set; }
    public string? HireDate { get; set; }
    public bool IsActive { get; set; } = true;
}
