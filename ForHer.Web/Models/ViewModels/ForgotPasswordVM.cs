using System.ComponentModel.DataAnnotations;

namespace ForHer.Web.Models.ViewModels;

/// <summary>
/// Dữ liệu biểu mẫu Quên mật khẩu & Đặt lại mật khẩu qua mã OTP SMS
/// </summary>
public class ForgotPasswordVM
{
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại hoặc tên đăng nhập")]
    [Display(Name = "Số điện thoại / Tài khoản")]
    public string PhoneOrUsername { get; set; } = string.Empty;

    [Display(Name = "Mã xác thực OTP")]
    public string? OtpCode { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu mới phải từ 6 ký tự trở lên")]
    [Display(Name = "Mật khẩu mới")]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Xác nhận mật khẩu mới không trùng khớp")]
    [Display(Name = "Xác nhận mật khẩu mới")]
    public string? ConfirmNewPassword { get; set; }

    // Bước hiện tại: 1 = Nhập SĐT gửi mã OTP; 2 = Nhập mã OTP và đổi mật khẩu; 3 = Hoàn tất
    public int Step { get; set; } = 1;

    // Tin nhắn SMS OTP mô phỏng để người dùng demo
    public string? SimulatedSms { get; set; }
}
