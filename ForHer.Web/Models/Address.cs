using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Địa chỉ nhận hàng của khách hàng (Addresses)
/// </summary>
[Table("Addresses")]
public class Address
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int CustomerId { get; set; }

    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
    [StringLength(150, ErrorMessage = "Họ tên người nhận không vượt quá 150 ký tự")]
    [Display(Name = "Họ tên người nhận")]
    public string ReceiverName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại người nhận")]
    [StringLength(20)]
    [RegularExpression(@"^0(3|5|7|8|9)\d{8}$", ErrorMessage = "Số điện thoại không hợp lệ (gồm 10 số, bắt đầu bằng 03, 05, 07, 08, 09)")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ chi tiết")]
    [StringLength(300, ErrorMessage = "Địa chỉ không vượt quá 300 ký tự")]
    [Display(Name = "Địa chỉ chi tiết")]
    public string StreetAddress { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Quận / Huyện")]
    public string? District { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập Tỉnh / Thành phố")]
    [StringLength(100)]
    [Display(Name = "Tỉnh / Thành phố")]
    public string City { get; set; } = "TP. Hồ Chí Minh";

    [Display(Name = "Địa chỉ mặc định")]
    public bool IsDefault { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
