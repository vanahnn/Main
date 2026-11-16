using System.ComponentModel.DataAnnotations;

namespace ForHer.Web.Models.ViewModels;

/// <summary>
/// Dữ liệu biểu mẫu đăng nhập khu quản trị
/// </summary>
public class LoginVM
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
    [Display(Name = "Tên đăng nhập")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ghi nhớ đăng nhập")]
    public bool RememberMe { get; set; }

    // Đường dẫn quay lại sau khi đăng nhập thành công
    public string? ReturnUrl { get; set; }
}
