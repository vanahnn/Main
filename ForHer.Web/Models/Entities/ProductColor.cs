namespace ForHer.Web.Models.Entities;

// Màu của sản phẩm (tên + mã màu hex)
public class ProductColor
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Hex { get; set; } = "#cccccc";
}
