using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Khách hàng mua sắm tại hệ thống thời trang For Her (Customers)
/// </summary>
[Table("Customers")]
public class Customer
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Họ tên khách hàng không được để trống")]
    [StringLength(150, ErrorMessage = "Họ tên không vượt quá 150 ký tự")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    [StringLength(20)]
    [RegularExpression(@"^0(3|5|7|8|9)\d{8}$", ErrorMessage = "Số điện thoại không hợp lệ (gồm 10 số, bắt đầu bằng 03, 05, 07, 08, 09)")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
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
