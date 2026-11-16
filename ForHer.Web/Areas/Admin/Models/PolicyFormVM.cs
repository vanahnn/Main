using System.ComponentModel.DataAnnotations;

namespace ForHer.Web.Areas.Admin.Models;

public class PolicyFormVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tiêu đề chính sách không được để trống")]
    [StringLength(200, ErrorMessage = "Tiêu đề không vượt quá 200 ký tự")]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Đường dẫn (Slug) không được để trống")]
    [StringLength(250, ErrorMessage = "Slug không vượt quá 250 ký tự")]
    [Display(Name = "Đường dẫn thân thiện (Slug)")]
    public string Slug { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Loại chính sách")]
    public string? PolicyType { get; set; }

    [Required(ErrorMessage = "Nội dung chính sách không được để trống")]
    [Display(Name = "Nội dung chi tiết")]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "Trạng thái hiển thị")]
    public bool IsActive { get; set; } = true;
}
