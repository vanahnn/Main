using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ForHer.Web.Models;

/// <summary>
/// Vai trò người dùng khu quản trị (Admin, Staff, ...).
/// </summary>
public class AppRole : IdentityRole
{
    [StringLength(255, ErrorMessage = "Mô tả vai trò không vượt quá 255 ký tự")]
    [Display(Name = "Mô tả vai trò")]
    public string? Description { get; set; }

    public AppRole() { }

    public AppRole(string roleName) : base(roleName) { }
}
