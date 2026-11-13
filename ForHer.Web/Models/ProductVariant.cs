using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Biến thể sản phẩm (Phân loại theo Kích cỡ Size và Màu sắc Color)
/// </summary>
[Table("ProductVariants")]
public class ProductVariant
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Display(Name = "Mã sản phẩm")]
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product? Product { get; set; }

    [Required(ErrorMessage = "Mã SKU biến thể không được để trống")]
    [StringLength(80)]
    [Display(Name = "Mã SKU biến thể")]
    public string VariantSku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kích cỡ không được để trống")]
    [StringLength(20)]
    [Display(Name = "Kích cỡ (Size)")]
    public string Size { get; set; } = "M"; // S, M, L, XL, Freesize

    [Required(ErrorMessage = "Màu sắc không được để trống")]
    [StringLength(50)]
    [Display(Name = "Tên màu sắc")]
    public string ColorName { get; set; } = "Hồng pastel";

    [StringLength(20)]
    [Display(Name = "Mã màu Hex")]
    public string ColorHex { get; set; } = "#F3A6B2";

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Giá chênh lệch (nếu có)")]
    public decimal PriceAdjustment { get; set; } = 0;

    [Display(Name = "Tồn kho Showroom Quận 3")]
    public int StockQ3 { get; set; } = 0;

    [Display(Name = "Tồn kho Showroom Quận 6")]
    public int StockQ6 { get; set; } = 0;

    [NotMapped]
    [Display(Name = "Tổng tồn kho biến thể")]
    public int TotalStock => StockQ3 + StockQ6;

    [Display(Name = "Trạng thái kinh doanh")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
