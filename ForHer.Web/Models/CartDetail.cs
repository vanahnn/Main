using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Chi tiết giỏ hàng (CartDetails)
/// </summary>
[Table("CartDetails")]
public class CartDetail
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int CartId { get; set; }

    [ForeignKey("CartId")]
    public virtual Cart? Cart { get; set; }

    [Required]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product? Product { get; set; }

    [StringLength(20)]
    [Display(Name = "Kích cỡ")]
    public string Size { get; set; } = "M";

    [StringLength(50)]
    [Display(Name = "Màu sắc")]
    public string ColorName { get; set; } = "Hồng pastel";

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Đơn giá")]
    public decimal UnitPrice { get; set; }

    [Range(1, 100, ErrorMessage = "Số lượng phải từ 1 đến 100")]
    [Display(Name = "Số lượng")]
    public int Quantity { get; set; } = 1;

    [Display(Name = "Ngày thêm")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
