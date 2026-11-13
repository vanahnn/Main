using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Hình ảnh sản phẩm (Lookbook / Gallery)
/// </summary>
[Table("ProductImages")]
public class ProductImage
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Display(Name = "Mã sản phẩm")]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product? Product { get; set; }

    [Required(ErrorMessage = "Đường dẫn hình ảnh không được để trống")]
    [StringLength(255)]
    [Display(Name = "Đường dẫn ảnh")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Ảnh đại diện chính")]
    public bool IsPrimary { get; set; } = false;

    [Display(Name = "Thứ tự sắp xếp")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "Ngày tải lên")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
