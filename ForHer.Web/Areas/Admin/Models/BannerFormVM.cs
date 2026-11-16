using System.ComponentModel.DataAnnotations;

namespace ForHer.Web.Areas.Admin.Models;

public class BannerFormVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tiêu đề banner không được để trống")]
    [StringLength(200, ErrorMessage = "Tiêu đề không vượt quá 200 ký tự")]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Đường dẫn ảnh")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Tải ảnh từ máy")]
    public IFormFile? UploadFile { get; set; }

    [StringLength(300)]
    [Display(Name = "Liên kết khi bấm")]
    public string? LinkUrl { get; set; }

    [StringLength(300)]
    [Display(Name = "Mô tả ngắn")]
    public string? Description { get; set; }

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "Trạng thái hiển thị")]
    public bool IsActive { get; set; } = true;
}
