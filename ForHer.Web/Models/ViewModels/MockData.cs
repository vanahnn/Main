namespace ForHer.Web.Models.ViewModels;

// DỮ LIỆU MẪU phục vụ dựng giao diện Storefront Tuần 4.
// Sau này khi ghép Entity Framework Core & SQL Server, chỉ cần thay thế bằng Service/Repository đọc từ CSDL.
public static class MockData
{
    public static List<CategoryVM> Categories { get; } = new()
    {
        new CategoryVM { Name = "Áo dài",   ImageUrl = "/images/cat-1.png" },
        new CategoryVM { Name = "Đầm",      ImageUrl = "/images/cat-2.png" },
        new CategoryVM { Name = "Áo sơ mi", ImageUrl = "/images/cat-3.png" },
        new CategoryVM { Name = "Chân váy", ImageUrl = "/images/cat-4.png" },
    };

    private static List<string> Gallery(int id, int catImg) => new()
    {
        $"/images/product-{id}.png",
        $"/images/cat-{catImg}.png"
    };

    private static List<ColorVM> Colors(params (string name, string hex)[] items) =>
        items.Select(i => new ColorVM { Name = i.name, Hex = i.hex }).ToList();

    private static List<string> SizesStd() => new() { "S", "M", "L", "XL" };

    public static List<ProductVM> Products { get; } = new()
    {
        new ProductVM { Id = 1, Name = "Áo dài lụa hoa nhí", Category = "Áo dài", Price = 890000, OldPrice = 990000,
            Material = "Lụa tơ tằm", InStock = true, Sizes = SizesStd(), Gallery = Gallery(1, 1),
            Colors = Colors(("Hồng", "#e8a0b4"), ("Trắng", "#f5f5f5")),
            Description = "Áo dài lụa mềm mại, họa tiết hoa nhí nhẹ nhàng, tôn dáng và phù hợp nhiều dịp." },
        new ProductVM { Id = 2, Name = "Đầm xòe công sở", Category = "Đầm", Price = 650000,
            Material = "Voan cao cấp", InStock = true, Sizes = SizesStd(), Gallery = Gallery(2, 2),
            Colors = Colors(("Đen", "#222222"), ("Xanh navy", "#1f3a5f")),
            Description = "Đầm xòe thanh lịch, chất liệu voan nhẹ, phù hợp đi làm và dự tiệc." },
        new ProductVM { Id = 3, Name = "Sơ mi lụa trắng", Category = "Áo sơ mi", Price = 420000,
            Material = "Lụa satin", InStock = true, Sizes = SizesStd(), Gallery = Gallery(3, 3),
            Colors = Colors(("Trắng", "#f5f5f5"), ("Be", "#d9c7a8")),
            Description = "Sơ mi lụa trơn, form rộng vừa phải, dễ phối cùng chân váy hoặc quần tây." },
        new ProductVM { Id = 4, Name = "Chân váy chữ A", Category = "Chân váy", Price = 380000, OldPrice = 450000,
            Material = "Tuyết mưa", InStock = false, Sizes = SizesStd(), Gallery = Gallery(4, 4),
            Colors = Colors(("Đen", "#222222"), ("Nâu", "#7b5a3c")),
            Description = "Chân váy chữ A lưng cao, tôn eo, độ dài qua gối." },
        new ProductVM { Id = 5, Name = "Đầm maxi hoa", Category = "Đầm", Price = 720000,
            Material = "Chiffon", InStock = true, Sizes = SizesStd(), Gallery = Gallery(5, 2),
            Colors = Colors(("Hồng", "#e8a0b4"), ("Xanh mint", "#a8d5c2")),
            Description = "Đầm maxi họa tiết hoa, bay bổng, phù hợp đi biển và dạo phố." },
        new ProductVM { Id = 6, Name = "Áo kiểu cổ nơ", Category = "Áo sơ mi", Price = 350000,
            Material = "Cotton lụa", InStock = true, Sizes = SizesStd(), Gallery = Gallery(6, 3),
            Colors = Colors(("Kem", "#f1e6d0"), ("Hồng", "#e8a0b4")),
            Description = "Áo kiểu cổ nơ nữ tính, tay phồng nhẹ, chất liệu thoáng mát." },
        new ProductVM { Id = 7, Name = "Áo dài cách tân", Category = "Áo dài", Price = 780000,
            Material = "Gấm", InStock = true, Sizes = SizesStd(), Gallery = Gallery(7, 1),
            Colors = Colors(("Đỏ", "#b3202f"), ("Xanh ngọc", "#2f8f83")),
            Description = "Áo dài cách tân hiện đại, dễ mặc, phù hợp đi chơi và chụp ảnh." },
        new ProductVM { Id = 8, Name = "Chân váy xếp ly", Category = "Chân váy", Price = 410000,
            Material = "Chiffon dập ly", InStock = true, Sizes = SizesStd(), Gallery = Gallery(8, 4),
            Colors = Colors(("Kem", "#f1e6d0"), ("Xám", "#9a9a9a")),
            Description = "Chân váy xếp ly dài, bay nhẹ khi di chuyển, dễ phối với áo sơ mi." },
    };
}
