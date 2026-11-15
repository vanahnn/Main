using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Khách hàng mua sắm tại hệ thống thời trang For Her
/// </summary>
[Table("Customers")]
public class Customer
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Họ tên khách hàng không được để trống")]
    [StringLength(150)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    [StringLength(20)]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(100)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Display(Name = "Trạng thái hoạt động")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Quan hệ 1 - N: Sổ địa chỉ nhận hàng của khách hàng
    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    // Quan hệ 1 - N: Giỏ hàng của khách hàng
    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    // Quan hệ 1 - N: Lịch sử đơn hàng của khách hàng
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
