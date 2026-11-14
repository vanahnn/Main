namespace ForHer.Web.Models.Entities;

// Ảnh của sản phẩm (thư viện ảnh)
public class ProductImage
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public string Url { get; set; } = string.Empty;

    // Thứ tự hiển thị ảnh
    public int SortOrder { get; set; }
}
