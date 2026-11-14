namespace ForHer.Web.Models.Entities;

// Sản phẩm
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Khóa ngoại tới danh mục
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public decimal Price { get; set; }

    // Giá cũ (nếu đang giảm giá)
    public decimal? OldPrice { get; set; }

    // Còn hàng hay tạm hết
    public bool InStock { get; set; } = true;

    public string Material { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // Quan hệ 1-nhiều với màu / kích cỡ / ảnh
    public ICollection<ProductColor> Colors { get; set; } = new List<ProductColor>();
    public ICollection<ProductSize> Sizes { get; set; } = new List<ProductSize>();
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
}
