using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Địa chỉ nhận hàng của khách hàng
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

    [Required]
    [StringLength(150)]
    [Display(Name = "Họ tên người nhận")]
    public string ReceiverName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    [Display(Name = "Địa chỉ chi tiết")]
    public string StreetAddress { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Quận / Huyện")]
    public string? District { get; set; }

    [StringLength(100)]
    [Display(Name = "Tỉnh / Thành phố")]
    public string City { get; set; } = "TP. Hồ Chí Minh";

    [Display(Name = "Địa chỉ mặc định")]
    public bool IsDefault { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
