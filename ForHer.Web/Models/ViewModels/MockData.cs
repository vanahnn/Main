namespace ForHer.Web.Models.ViewModels;

// DỮ LIỆU MẪU phục vụ dựng giao diện Storefront Tuần 4.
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
        new ProductVM { Id = 1, Name = "Áo dài lụa tơ tằm thêu hoa sen", Category = "Áo dài", Price = 890000, OldPrice = 1150000,
            Material = "Lụa tơ tằm thượng hạng", InStock = true, Sizes = SizesStd(), Gallery = Gallery(1, 1),
            Colors = Colors(("Hồng phấn", "#f8c8dc"), ("Trắng ngọc", "#fdfbf7"), ("Xanh mint", "#c1e1c1")),
            Description = "Áo dài lụa tơ tằm cao cấp dệt hoa chìm tinh tế, phom dáng đương đại tôn dáng thanh thoát của nàng thơ Việt." },
            
        new ProductVM { Id = 2, Name = "Đầm dạ tiệc nhung cổ vuông quý phái", Category = "Đầm", Price = 750000, OldPrice = 940000,
            Material = "Nhung tuyết cao cấp", InStock = true, Sizes = SizesStd(), Gallery = Gallery(2, 2),
            Colors = Colors(("Đỏ rượu vang", "#6a1b29"), ("Đen huyền bí", "#1e1e1e")),
            Description = "Đầm nhung tuyết dáng midi cổ vuông thanh lịch, tôn bờ vai ngọc và đường cong duyên dáng trong các buổi dạ tiệc." },
            
        new ProductVM { Id = 3, Name = "Áo sơ mi lụa voan kính tay bồng", Category = "Áo sơ mi", Price = 520000,
            Material = "Lụa Voan tơ cao cấp", InStock = true, Sizes = SizesStd(), Gallery = Gallery(3, 3),
            Colors = Colors(("Trắng ngọc", "#ffffff"), ("Beige ấm", "#e8ded2")),
            Description = "Sơ mi lụa voan tơ mềm mại thoáng mát, tay bồng nhẹ nhàng mang đến khí chất quý cô công sở hiện đại." },
            
        new ProductVM { Id = 4, Name = "Chân váy chữ A lụa nhung dáng dài", Category = "Chân váy", Price = 420000, OldPrice = 560000,
            Material = "Lụa nhung dệt mịn", InStock = true, Sizes = SizesStd(), Gallery = Gallery(4, 4),
            Colors = Colors(("Kem sữa", "#f5eee6"), ("Đen nhung", "#222222")),
            Description = "Chân váy chữ A cạp cao lưng tôn eo, chất liệu lụa nhung mềm rủ bay bổng tự nhiên khi sải bước." },
            
        new ProductVM { Id = 5, Name = "Áo dài gấm champagne dáng suông", Category = "Áo dài", Price = 920000, OldPrice = 1200000,
            Material = "Gấm tơ dệt kim hoa chìm", InStock = true, Sizes = SizesStd(), Gallery = Gallery(5, 1),
            Colors = Colors(("Trắng ngà", "#fdf6ec"), ("Hồng sen", "#fad2d8")),
            Description = "Áo dài gấm cao cấp dáng suông phóng khoáng thời thượng, hoa văn dệt chìm sang trọng cho ngày lễ hội." },
            
        new ProductVM { Id = 6, Name = "Đầm midi lụa tơ tằm cổ yếm rủ", Category = "Đầm", Price = 680000, OldPrice = 750000,
            Material = "Lụa tơ tằm satin", InStock = true, Sizes = SizesStd(), Gallery = Gallery(6, 2),
            Colors = Colors(("Nâu mocha", "#4a3b32"), ("Vàng champagne", "#e6c280")),
            Description = "Đầm lụa midi tôn đường nét uyển chuyển, bề mặt lụa óng ả sang trọng chuẩn phong cách Quiet Luxury." },
            
        new ProductVM { Id = 7, Name = "Áo dài cách tân đính cúc ngọc trai", Category = "Áo dài", Price = 820000,
            Material = "Voan tơ gấm dệt", InStock = true, Sizes = SizesStd(), Gallery = Gallery(7, 1),
            Colors = Colors(("Đỏ For Her", "#A6211A"), ("Trắng kem", "#fdfbf7")),
            Description = "Thiết kế áo dài cách tân trẻ trung, đính ngọc trai thủ công tỉ mỉ tôn trọn khí chất thanh thuần của người mặc." },
            
        new ProductVM { Id = 8, Name = "Chân váy xếp ly lụa tơ dập ly tinh tế", Category = "Chân váy", Price = 480000, OldPrice = 565000,
            Material = "Chiffon tơ dập ly", InStock = true, Sizes = SizesStd(), Gallery = Gallery(8, 4),
            Colors = Colors(("Kem ngà", "#FAF8F5"), ("Xám tro", "#9a9a9a")),
            Description = "Chân váy dập ly nhỏ đều tăm tắp, phom dáng xòe bay bổng, dễ dàng kết hợp cùng áo sơ mi lụa hoặc áo len mỏng." },
            
        new ProductVM { Id = 9, Name = "Chân váy lụa satin xẻ tà quyến rũ", Category = "Chân váy", Price = 450000, OldPrice = 520000,
            Material = "Lụa Satin cao cấp", InStock = true, Sizes = SizesStd(), Gallery = Gallery(4, 4),
            Colors = Colors(("Beige ấm", "#d8c4b6"), ("Đen", "#222222")),
            Description = "Chân váy lụa satin bóng mờ cao cấp, phom dáng ôm xòe nhẹ xẻ tà tinh tế tôn vóc dáng thon dài." },
            
        new ProductVM { Id = 10, Name = "Chân váy bút chì dạ tweed công sở", Category = "Chân váy", Price = 490000,
            Material = "Dạ Tweed dệt kim cao cấp", InStock = true, Sizes = SizesStd(), Gallery = Gallery(8, 4),
            Colors = Colors(("Trắng kem", "#fdfbf7"), ("Đen phối ánh kim", "#222222")),
            Description = "Chân váy bút chì vải dạ tweed cao cấp, đường may tinh tế thanh lịch nơi công sở và sự kiện quan trọng." },

        new ProductVM { Id = 11, Name = "Áo sơ mi lụa tơ Ý cổ nơ quý phái", Category = "Áo sơ mi", Price = 580000, OldPrice = 690000,
            Material = "Lụa tơ Ý dệt mịn", InStock = true, Sizes = SizesStd(), Gallery = Gallery(3, 3),
            Colors = Colors(("Hồng pastel", "#f8c8dc"), ("Trắng sữa", "#fdfbf7")),
            Description = "Áo sơ mi lụa tơ Ý cao cấp thắt nơ cổ trang nhã, phom dáng chuẩn mực cho quý cô công sở và hội họp thanh lịch." },
    };
}
