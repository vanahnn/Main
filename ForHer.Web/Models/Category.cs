using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Danh mục sản phẩm (Áo dài, Đầm, Áo sơ mi, Chân váy, ...)
/// </summary>
[Table("Categories")]
public class Category
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã danh mục không được để trống")]
    [StringLength(50, ErrorMessage = "Mã danh mục không vượt quá 50 ký tự")]
    [Display(Name = "Mã danh mục")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên danh mục không được để trống")]
    [StringLength(100, ErrorMessage = "Tên danh mục không vượt quá 100 ký tự")]
    [Display(Name = "Tên danh mục")]
    public string Name { get; set; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Đường dẫn thân thiện (Slug)")]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Mô tả danh mục")]
    public string? Description { get; set; }

    [StringLength(255)]
    [Display(Name = "Ảnh đại diện danh mục")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "Trạng thái kích hoạt")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Quan hệ 1 - N: Một danh mục có nhiều sản phẩm
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
