using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Sản phẩm thời trang For Her
/// </summary>
[Table("Products")]
public class Product
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã SKU sản phẩm không được để trống")]
    [StringLength(50, ErrorMessage = "Mã SKU không vượt quá 50 ký tự")]
    [Display(Name = "Mã SKU")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    [StringLength(200, ErrorMessage = "Tên sản phẩm không vượt quá 200 ký tự")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Đường dẫn thân thiện (Slug)")]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Giá bán không được để trống")]
    [Range(0, 1000000000, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Giá bán (VNĐ)")]
    public decimal Price { get; set; }

    [Range(0, 1000000000, ErrorMessage = "Giá gốc phải lớn hơn hoặc bằng 0")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Giá gốc / Giá cũ (VNĐ)")]
    public decimal? OldPrice { get; set; }

    [StringLength(100)]
    [Display(Name = "Chất liệu vải")]
    public string Material { get; set; } = "Lụa tơ tằm cao cấp";

    [StringLength(4000)]
    [Display(Name = "Mô tả chi tiết sản phẩm")]
    public string? Description { get; set; }

    [Display(Name = "Tình trạng còn hàng")]
    public bool InStock { get; set; } = true;

    [Display(Name = "Tồn kho Showroom Quận 3")]
    public int StockQ3 { get; set; } = 0;

    [Display(Name = "Tồn kho Showroom Quận 6")]
    public int StockQ6 { get; set; } = 0;

    [NotMapped]
    [Display(Name = "Tổng tồn kho hệ thống")]
    public int TotalStock => StockQ3 + StockQ6;

    [Display(Name = "Sản phẩm nổi bật")]
    public bool IsFeatured { get; set; } = false;

    [Display(Name = "Sản phẩm mới về (New Arrivals)")]
    public bool IsNewArrival { get; set; } = true;

    [Display(Name = "Trạng thái kinh doanh")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Display(Name = "Ngày cập nhật")]
    public DateTime? UpdatedAt { get; set; }

    // Khóa ngoại liên kết Danh mục (Category)
    [Required(ErrorMessage = "Vui lòng chọn danh mục cho sản phẩm")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }

    // Quan hệ 1 - N: Một sản phẩm có nhiều hình ảnh
    public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

    // Quan hệ 1 - N: Một sản phẩm có nhiều biến thể (Size + Màu sắc)
    public virtual ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
}
