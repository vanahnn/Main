using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace ForHer.Web.Areas.Admin.Models;

// Dữ liệu form Thêm/Sửa danh mục ở khu Admin
public class CategoryFormVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã danh mục không được để trống")]
    [StringLength(50, ErrorMessage = "Mã danh mục không vượt quá 50 ký tự")]
    [Display(Name = "Mã danh mục")]
    [Remote(action: "VerifyCode", controller: "Categories", areaName: "Admin",
            AdditionalFields = nameof(Id), ErrorMessage = "Mã danh mục này đã tồn tại.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên danh mục không được để trống")]
    [StringLength(100, ErrorMessage = "Tên danh mục không vượt quá 100 ký tự")]
    [Display(Name = "Tên danh mục")]
    public string Name { get; set; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Slug (bỏ trống sẽ tự sinh)")]
    public string? Slug { get; set; }

    [StringLength(500)]
    [Display(Name = "Mô tả danh mục")]
    public string? Description { get; set; }

    [StringLength(255)]
    [Display(Name = "Đường dẫn ảnh đại diện")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Đang kích hoạt")]
    public bool IsActive { get; set; } = true;
}
