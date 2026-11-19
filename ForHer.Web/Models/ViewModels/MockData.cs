namespace ForHer.Web.Models.ViewModels;

// DỮ LIỆU SẢN PHẨM THỰC TẾ FOR HER (ĐỒNG BỘ VỚI FORHERSHOP.VN)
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
        new ProductVM { Id = 1, Name = "Áo dài Mộc Tâm cổ 2 lớp", Category = "Áo dài", Price = 890000, OldPrice = 1150000,
            Material = "Lụa tơ tằm phối cổ 2 lớp cao cấp", InStock = true, Sizes = SizesStd(), Gallery = Gallery(1, 1),
            Colors = Colors(("Xanh rêu", "#4A5D4E"), ("Hồng phấn", "#F4C2C2")),
            Description = "Thiết kế áo dài Mộc Tâm độc quyền For Her với chi tiết cổ 2 lớp trang nhã, tà áo thướt tha dệt vân chìm tinh tế tôn vóc dáng thanh xuân của nàng thơ Việt." },

        new ProductVM { Id = 2, Name = "Đầm xòe hoa cổ ve tay ngắn", Category = "Đầm", Price = 750000, OldPrice = 950000,
            Material = "Voan tơ dệt hoa mùa hạ thoáng mát", InStock = true, Sizes = SizesStd(), Gallery = Gallery(2, 2),
            Colors = Colors(("Hoa lam trắng", "#7FA4C0"), ("Hoa trà", "#E5A9A9")),
            Description = "Đầm xòe nữ tính với thiết kế cổ ve thanh lịch, thắt nơ eo nhẹ nhàng, chất liệu voan tơ bay bổng phù hợp dạo phố, du lịch và đi làm công sở." },

        new ProductVM { Id = 3, Name = "Áo sơ mi sọc kẻ cổ sen tròn", Category = "Áo sơ mi", Price = 480000, OldPrice = 580000,
            Material = "Cotton thô lụa kẻ sọc thoáng mát", InStock = true, Sizes = SizesStd(), Gallery = Gallery(3, 3),
            Colors = Colors(("Sọc xanh pastel", "#88A7BA"), ("Sọc be kem", "#D1C2A5")),
            Description = "Áo sơ mi tay con thiết kế cổ sen tròn duyên dáng, họa tiết kẻ sọc trang nhã mang lại vẻ ngoài trẻ trung, thanh thuần cho nàng công sở." },

        new ProductVM { Id = 4, Name = "Chân váy xếp ly dáng dài kèm thắt lưng", Category = "Chân váy", Price = 520000, OldPrice = 620000,
            Material = "Kaki tuyết hàn dập ly cao cấp", InStock = true, Sizes = SizesStd(), Gallery = Gallery(4, 4),
            Colors = Colors(("Kem beige", "#E8DDD3"), ("Đen tuyền", "#1E1E1E")),
            Description = "Chân váy midi xếp ly nhuyễn tinh tế, đi kèm dây nịt da mảnh ForHer sang trọng, cạp cao tôn dáng hoàn hảo khi phối cùng áo sơ mi hoặc áo kiểu." },

        new ProductVM { Id = 5, Name = "Áo dài lụa Ngọc An chấm bi", Category = "Áo dài", Price = 850000, OldPrice = 1050000,
            Material = "Lụa tơ gấm dệt bi nổi sang trọng", InStock = true, Sizes = SizesStd(), Gallery = Gallery(5, 1),
            Colors = Colors(("Vàng kem", "#E9D8A6"), ("Xanh mint", "#C2E0C6")),
            Description = "BST Áo dài Ngọc An với họa tiết chấm bi kinh điển trên nền lụa óng ả, cúc bọc thủ công tỉ mỉ tôn nét đẹp đài các, dịu dàng." },

        new ProductVM { Id = 6, Name = "Đầm thêu hoa nổi cổ tim tay ngắn", Category = "Đầm", Price = 790000, OldPrice = 980000,
            Material = "Linen tơ thêu hoa thủ công", InStock = true, Sizes = SizesStd(), Gallery = Gallery(6, 2),
            Colors = Colors(("Xanh cốm", "#B5C99A"), ("Hồng đào", "#EBB1A5")),
            Description = "Đầm xòe cổ tim ngọt ngào, điểm xuyết hoa thêu tay thủ công tinh xảo nơi chân váy và ngực áo, phom dáng chuẩn che khuyết điểm hoàn hảo." },

        new ProductVM { Id = 7, Name = "Áo dài Thanh An bi dáng suông", Category = "Áo dài", Price = 820000, OldPrice = 990000,
            Material = "Lụa cát dệt chấm bi mờ cao cấp", InStock = true, Sizes = SizesStd(), Gallery = Gallery(7, 1),
            Colors = Colors(("Hồng phấn", "#F4C2C2"), ("Trắng ngà", "#FDF8F0")),
            Description = "Áo dài dáng suông hiện đại phong cách Quiet Luxury, chất lụa mềm mại rủ nhẹ, mang lại cảm giác thoải mái tối đa cho ngày lễ hội hoặc dạo phố." },

        new ProductVM { Id = 8, Name = "Chân váy 2 ly suông kèm thắt lưng", Category = "Chân váy", Price = 490000, OldPrice = 590000,
            Material = "Tuyết mưa cao cấp chống nhăn", InStock = true, Sizes = SizesStd(), Gallery = Gallery(8, 4),
            Colors = Colors(("Nâu tây", "#8C6D58"), ("Trắng kem", "#F7F4EF")),
            Description = "Chân váy suông xếp 2 ly tinh tế nơi cạp trước, kèm nịt thời trang đồng điệu, phom dáng công sở chuẩn mực dễ kết hợp với mọi kiểu áo." },

        new ProductVM { Id = 9, Name = "Áo sơ mi công sở cổ bẻ tay con", Category = "Áo sơ mi", Price = 450000, OldPrice = 520000,
            Material = "Lụa cát mềm mịn chống nhăn", InStock = true, Sizes = SizesStd(), Gallery = Gallery(9, 3),
            Colors = Colors(("Trắng ngọc", "#FFFFFF"), ("Xanh pastel", "#A8D5E5")),
            Description = "Áo sơ mi công sở cổ bẻ thanh lịch, thiết kế tay con trẻ trung, dễ dàng phối cùng chân váy bút chì hoặc quần âu." },

        new ProductVM { Id = 10, Name = "Chân váy tầng xòe thêu hoa nhí", Category = "Chân váy", Price = 550000, OldPrice = 680000,
            Material = "Chiffon tơ dệt hoa nhí cao cấp", InStock = true, Sizes = SizesStd(), Gallery = Gallery(10, 4),
            Colors = Colors(("Trắng tinh khôi", "#FFFFFF"), ("Kem nhạt", "#FAF5EC")),
            Description = "Chân váy dáng xòe tầng nữ tính, chi tiết thêu hoa nhí tỉ mỉ, thích hợp cho những buổi dạo phố nhẹ nhàng hay tiệc trà chiều." },

        new ProductVM { Id = 11, Name = "Áo dài Hạ Vy xanh cốm phối viền hồng", Category = "Áo dài", Price = 860000, OldPrice = 1020000,
            Material = "Lụa tơ tằm phối viền thủ công", InStock = true, Sizes = SizesStd(), Gallery = Gallery(11, 1),
            Colors = Colors(("Xanh mint phối hồng", "#C2E0C6"), ("Hồng phấn", "#F4C2C2")),
            Description = "Thiết kế Áo dài Hạ Vy chính hãng For Her (AD05218) gam màu xanh cốm pastel phối quần lụa hồng dịu dàng, nút tàu kết tay tinh xảo." },

        new ProductVM { Id = 12, Name = "Áo sơ mi cổ bèo tay phồng xanh lam", Category = "Áo sơ mi", Price = 510000, OldPrice = 610000,
            Material = "Voan tơ dệt vân ngang mềm mát", InStock = true, Sizes = SizesStd(), Gallery = Gallery(12, 3),
            Colors = Colors(("Xanh lam pastel", "#A8C6EA"), ("Trắng kem", "#FAF8F5")),
            Description = "Áo kiểu công sở chính hãng For Her (AO02232) thiết kế cổ V phối bèo nhún mềm mại, tay dài bo chun thanh lịch." },
    };
}
