using System.ComponentModel.DataAnnotations;
using ForHer.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ForHer.Web.Areas.Admin.Models;

// Dữ liệu form Thêm/Sửa sản phẩm ở khu Admin
public class ProductFormVM
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã SKU không được để trống")]
    [StringLength(50, ErrorMessage = "Mã SKU không vượt quá 50 ký tự")]
    [Display(Name = "Mã SKU")]
    [Remote(action: "VerifySku", controller: "Products", areaName: "Admin",
            AdditionalFields = nameof(Id), ErrorMessage = "Mã SKU này đã tồn tại.")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    [StringLength(200, ErrorMessage = "Tên sản phẩm không vượt quá 200 ký tự")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Slug (bỏ trống sẽ tự sinh)")]
    public string? Slug { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn danh mục")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Giá bán không được để trống")]
    [Range(0, 1000000000, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0")]
    [Display(Name = "Giá bán (VNĐ)")]
    public decimal Price { get; set; }

    [Range(0, 1000000000, ErrorMessage = "Giá gốc phải lớn hơn hoặc bằng 0")]
    [Display(Name = "Giá gốc (VNĐ)")]
    public decimal? OldPrice { get; set; }

    [StringLength(100)]
    [Display(Name = "Chất liệu vải")]
    public string Material { get; set; } = string.Empty;

    [StringLength(4000)]
    [Display(Name = "Mô tả chi tiết")]
    public string? Description { get; set; }

    [Display(Name = "Còn hàng")]
    public bool InStock { get; set; } = true;

    [Display(Name = "Tồn kho Quận 3")]
    public int StockQ3 { get; set; }

    [Display(Name = "Tồn kho Quận 6")]
    public int StockQ6 { get; set; }

    [Display(Name = "Sản phẩm nổi bật")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Hàng mới về")]
    public bool IsNewArrival { get; set; } = true;

    [Display(Name = "Đang kinh doanh")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> Categories { get; set; } = new();

    // Ảnh mới tải lên
    public List<IFormFile>? ImageFiles { get; set; }

    // Ảnh đang có (khi Sửa)
    public List<ProductImage> ExistingImages { get; set; } = new();

    // Id ảnh muốn xóa
    public List<int> RemoveImageIds { get; set; } = new();

    public List<VariantRowVM> Variants { get; set; } = new();
}

// Một dòng biến thể (Size + Màu) trong form sản phẩm
public class VariantRowVM
{
    public int Id { get; set; }

    [Display(Name = "SKU biến thể")]
    public string VariantSku { get; set; } = string.Empty;

    [Display(Name = "Size")]
    public string Size { get; set; } = "M";

    [Display(Name = "Màu")]
    public string ColorName { get; set; } = "Hồng pastel";

    [Display(Name = "Mã màu")]
    public string ColorHex { get; set; } = "#F3A6B2";

    [Display(Name = "Giá chênh lệch")]
    public decimal PriceAdjustment { get; set; }

    [Display(Name = "Tồn Q3")]
    public int StockQ3 { get; set; }

    [Display(Name = "Tồn Q6")]
    public int StockQ6 { get; set; }

    [Display(Name = "Kích hoạt")]
    public bool IsActive { get; set; } = true;
}
