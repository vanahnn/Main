using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ForHer.Web.Models;

/// <summary>
/// Tài khoản đăng nhập khu quản trị (ASP.NET Core Identity).
/// </summary>
public class AppUser : IdentityUser
{
    [StringLength(150, ErrorMessage = "Họ tên không vượt quá 150 ký tự")]
    [Display(Name = "Họ và tên")]
    public string? FullName { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
