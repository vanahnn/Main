namespace ForHer.Web.Models.ViewModels;

// Một màu của sản phẩm (tên + mã màu để vẽ ô tròn màu)
public class ColorVM
{
    public string Name { get; set; } = "";
    public string Hex { get; set; } = "#cccccc";
}

// Dữ liệu 1 sản phẩm hiển thị trên giao diện
public class ProductVM
{
    public int Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }          // giá cũ (nếu đang giảm giá)
    public bool InStock { get; set; } = true;       // còn hàng hay tạm hết
    public int StockQ3 { get; set; } = 12;          // tồn kho Showroom Quận 3
    public int StockQ6 { get; set; } = 8;           // tồn kho Showroom Quận 6
    public int TotalStock => StockQ3 + StockQ6;
    public string Material { get; set; } = "";
    public string Description { get; set; } = "";
    public List<ColorVM> Colors { get; set; } = new();
    public List<string> Sizes { get; set; } = new();
    public List<string> Gallery { get; set; } = new(); // danh sách ảnh

    // Ảnh đại diện = ảnh đầu tiên
    public string ImageUrl => Gallery.Count > 0 ? Gallery[0] : "/images/product-1.png";

    // Hiển thị giá kiểu Việt Nam: 350.000 ₫
    public string PriceText => Format(Price);
    public string? OldPriceText => OldPrice.HasValue ? Format(OldPrice.Value) : null;

    private static string Format(decimal v) =>
        v.ToString("N0", new System.Globalization.CultureInfo("vi-VN")) + " ₫";
}
