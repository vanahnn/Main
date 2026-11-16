using System.ComponentModel.DataAnnotations;

namespace ForHer.Web.Models.ViewModels;

/// <summary>
/// Dữ liệu biểu mẫu Đăng ký tài khoản thành viên (Theo đặc tả KH8.1 & BR-24 trong SRS)
/// </summary>
public class RegisterVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên của bạn")]
    [StringLength(150, ErrorMessage = "Họ tên không vượt quá 150 ký tự")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [RegularExpression(@"^0(3|5|7|8|9)\d{8}$", ErrorMessage = "Số điện thoại không hợp lệ (10 số, bắt đầu 03, 05, 07, 08, 09)")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ email")]
    [EmailAddress(ErrorMessage = "Địa chỉ email không đúng định dạng")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Ngày sinh")]
    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [Display(Name = "Showroom quen thuộc")]
    public string? PreferredShowroom { get; set; } = "Showroom Q.3 (182 Võ Văn Tần)";

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không trùng khớp")]
    [Display(Name = "Xác nhận mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Range(typeof(bool), "true", "true", ErrorMessage = "Vui lòng đồng ý với Điều khoản thành viên For Her")]
    [Display(Name = "Đồng ý điều khoản")]
    public bool AcceptTerms { get; set; } = true;

    // Đường dẫn chuyển hướng sau khi hoàn tất
    public string? ReturnUrl { get; set; }
}
