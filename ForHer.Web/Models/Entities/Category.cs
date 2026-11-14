namespace ForHer.Web.Models.Entities;

// Danh mục sản phẩm (Áo dài, Đầm, Áo sơ mi, Chân váy)
public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    // Quan hệ 1-nhiều: 1 danh mục có nhiều sản phẩm
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
