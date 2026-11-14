using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Chi tiết đơn hàng (OrderDetails)
/// </summary>
[Table("OrderDetails")]
public class OrderDetail
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [ForeignKey("OrderId")]
    public virtual Order? Order { get; set; }

    [Required]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product? Product { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Tên sản phẩm")]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(255)]
    [Display(Name = "Ảnh sản phẩm")]
    public string? ImageUrl { get; set; }

    [StringLength(20)]
    [Display(Name = "Kích cỡ")]
    public string Size { get; set; } = "M";

    [StringLength(50)]
    [Display(Name = "Màu sắc")]
    public string ColorName { get; set; } = "Hồng pastel";

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Đơn giá")]
    public decimal UnitPrice { get; set; } = 0;

    [Range(1, 1000)]
    [Display(Name = "Số lượng")]
    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Thành tiền")]
    public decimal LineTotal { get; set; } = 0;
}
