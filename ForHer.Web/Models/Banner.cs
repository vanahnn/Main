using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Banner quảng cáo hiển thị trên trang chủ (slider/banner khuyến mãi).
/// </summary>
[Table("Banners")]
public class Banner
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Tiêu đề banner không được để trống")]
    [StringLength(200, ErrorMessage = "Tiêu đề không vượt quá 200 ký tự")]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    [StringLength(255)]
    [Display(Name = "Ảnh banner")]
    public string? ImageUrl { get; set; }

    [StringLength(300)]
    [Display(Name = "Liên kết khi bấm")]
    public string? LinkUrl { get; set; }

    [StringLength(300)]
    [Display(Name = "Mô tả ngắn")]
    public string? Description { get; set; }

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "Trạng thái kích hoạt")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
