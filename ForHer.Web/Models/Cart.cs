using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Giỏ hàng (Carts)
/// </summary>
[Table("Carts")]
public class Cart
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Mã phiên giỏ hàng")]
    public string SessionKey { get; set; } = string.Empty;

    [Display(Name = "Mã khách hàng")]
    public int? CustomerId { get; set; }

    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Display(Name = "Cập nhật lần cuối")]
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Quan hệ 1 - N: Một giỏ hàng có nhiều dòng chi tiết sản phẩm
    public virtual ICollection<CartDetail> CartDetails { get; set; } = new List<CartDetail>();
}
