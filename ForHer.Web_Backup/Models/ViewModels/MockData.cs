namespace ForHer.Web.Models.ViewModels;

// Dữ liệu mẫu phục vụ hiển thị giao diện hệ thống For Her
public static class MockData
{
    public static List<CategoryVM> Categories { get; } = new()
    {
        new CategoryVM
        {
            Id = 1, Code = "DM-AODAI", Name = "Áo dài", Slug = "ao-dai",
            ImageUrl = "/images/cat-1.png", ProductCount = 2, IsActive = true,
            Description = "Bộ sưu tập Áo dài lụa tơ tằm và Áo dài cách tân thanh lịch."
        },
        new CategoryVM
        {
            Id = 2, Code = "DM-DAM", Name = "Đầm", Slug = "dam-nu",
            ImageUrl = "/images/cat-2.png", ProductCount = 2, IsActive = true,
            Description = "Đầm xòe công sở, đầm maxi dạo phố và đầm dự tiệc sang trọng."
        },
        new CategoryVM
        {
            Id = 3, Code = "DM-SOMI", Name = "Áo sơ mi", Slug = "ao-so-mi",
            ImageUrl = "/images/cat-3.png", ProductCount = 2, IsActive = true,
            Description = "Áo sơ mi lụa satin, áo kiểu cổ nơ công sở hiện đại."
        },
        new CategoryVM
        {
            Id = 4, Code = "DM-CHANVAY", Name = "Chân váy", Slug = "chan-vay",
            ImageUrl = "/images/cat-4.png", ProductCount = 2, IsActive = true,
            Description = "Chân váy chữ A tôn dáng, chân váy xếp ly dài nữ tính."
        },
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
        new ProductVM { Id = 1, Sku = "FH-AD-001", Name = "Áo dài lụa hoa nhí", Category = "Áo dài", Price = 890000, OldPrice = 990000,
            Material = "Lụa tơ tằm", InStock = true, StockQ3 = 18, StockQ6 = 14, Sizes = SizesStd(), Gallery = Gallery(1, 1),
            Colors = Colors(("Hồng", "#e8a0b4"), ("Trắng", "#f5f5f5")),
            Description = "Áo dài lụa mềm mại, họa tiết hoa nhí nhẹ nhàng, tôn dáng và phù hợp nhiều dịp." },
        new ProductVM { Id = 2, Sku = "FH-DM-002", Name = "Đầm xòe công sở", Category = "Đầm", Price = 650000,
            Material = "Voan cao cấp", InStock = true, StockQ3 = 15, StockQ6 = 10, Sizes = SizesStd(), Gallery = Gallery(2, 2),
            Colors = Colors(("Đen", "#222222"), ("Xanh navy", "#1f3a5f")),
            Description = "Đầm xòe thanh lịch, chất liệu voan nhẹ, phù hợp đi làm và dự tiệc." },
        new ProductVM { Id = 3, Sku = "FH-SM-003", Name = "Sơ mi lụa trắng", Category = "Áo sơ mi", Price = 420000,
            Material = "Lụa satin", InStock = true, StockQ3 = 22, StockQ6 = 19, Sizes = SizesStd(), Gallery = Gallery(3, 3),
            Colors = Colors(("Trắng", "#f5f5f5"), ("Be", "#d9c7a8")),
            Description = "Sơ mi lụa trơn, form rộng vừa phải, dễ phối cùng chân váy hoặc quần tây." },
        new ProductVM { Id = 4, Sku = "FH-CV-004", Name = "Chân váy chữ A", Category = "Chân váy", Price = 380000, OldPrice = 450000,
            Material = "Tuyết mưa", InStock = false, StockQ3 = 0, StockQ6 = 0, Sizes = SizesStd(), Gallery = Gallery(4, 4),
            Colors = Colors(("Đen", "#222222"), ("Nâu", "#7b5a3c")),
            Description = "Chân váy chữ A lưng cao, tôn eo, độ dài qua gối." },
        new ProductVM { Id = 5, Sku = "FH-DM-005", Name = "Đầm maxi hoa", Category = "Đầm", Price = 720000,
            Material = "Chiffon", InStock = true, StockQ3 = 4, StockQ6 = 3, Sizes = SizesStd(), Gallery = Gallery(5, 2),
            Colors = Colors(("Hồng", "#e8a0b4"), ("Xanh mint", "#a8d5c2")),
            Description = "Đầm maxi họa tiết hoa, bay bổng, phù hợp đi biển và dạo phố." },
        new ProductVM { Id = 6, Sku = "FH-SM-006", Name = "Áo kiểu cổ nơ", Category = "Áo sơ mi", Price = 350000,
            Material = "Cotton lụa", InStock = true, StockQ3 = 16, StockQ6 = 12, Sizes = SizesStd(), Gallery = Gallery(6, 3),
            Colors = Colors(("Kem", "#f1e6d0"), ("Hồng", "#e8a0b4")),
            Description = "Áo kiểu cổ nơ nữ tính, tay phồng nhẹ, chất liệu thoáng mát." },
        new ProductVM { Id = 7, Sku = "FH-AD-007", Name = "Áo dài cách tân", Category = "Áo dài", Price = 780000,
            Material = "Gấm", InStock = true, StockQ3 = 3, StockQ6 = 2, Sizes = SizesStd(), Gallery = Gallery(7, 1),
            Colors = Colors(("Đỏ", "#b3202f"), ("Xanh ngọc", "#2f8f83")),
            Description = "Áo dài cách tân hiện đại, dễ mặc, phù hợp đi chơi và chụp ảnh." },
        new ProductVM { Id = 8, Sku = "FH-CV-008", Name = "Chân váy xếp ly", Category = "Chân váy", Price = 410000,
            Material = "Chiffon dập ly", InStock = true, StockQ3 = 14, StockQ6 = 11, Sizes = SizesStd(), Gallery = Gallery(8, 4),
            Colors = Colors(("Kem", "#f1e6d0"), ("Xám", "#9a9a9a")),
            Description = "Chân váy xếp ly dài, bay nhẹ khi di chuyển, dễ phối với áo sơ mi." },
    };

    // Danh sách đơn hàng mẫu trên hệ thống quản trị OMS
    public static List<OrderVM> Orders { get; } = new()
    {
        new OrderVM
        {
            OrderCode = "FH-261111-001",
            CustomerName = "Nguyễn Ngọc Bảo Trâm",
            Phone = "0908 234 567",
            Email = "baotram.nguyen@gmail.com",
            AddressLine = "284 Nguyễn Đình Chiểu",
            Ward = "Phường Võ Thị Sáu",
            District = "Quận 3",
            Province = "TP. Hồ Chí Minh",
            BranchName = "Showroom Quận 3",
            PaymentMethod = "MoMo QR",
            PaymentStatus = "Đã thanh toán",
            Status = "Chờ xác nhận",
            CreatedAt = new DateTime(2026, 11, 11, 14, 30, 0),
            Note = "Giao giờ hành chính, gọi trước 15 phút.",
            Items = new List<OrderItemVM>
            {
                new() { ProductId = 1, Sku = "FH-AD-001-H-M", ProductName = "Áo dài lụa hoa nhí", ImageUrl = "/images/product-1.png", Color = "Hồng", Size = "M", Quantity = 1, UnitPrice = 890000 },
                new() { ProductId = 3, Sku = "FH-SM-003-T-S", ProductName = "Sơ mi lụa trắng", ImageUrl = "/images/product-3.png", Color = "Trắng", Size = "S", Quantity = 1, UnitPrice = 420000 }
            }
        },
        new OrderVM
        {
            OrderCode = "FH-261111-002",
            CustomerName = "Lê Thị Minh Khuê",
            Phone = "0919 876 543",
            Email = "minhkhue.le@gmail.com",
            AddressLine = "112 Hậu Giang",
            Ward = "Phường 6",
            District = "Quận 6",
            Province = "TP. Hồ Chí Minh",
            BranchName = "Showroom Quận 6",
            PaymentMethod = "COD",
            PaymentStatus = "Chưa thu tiền",
            Status = "Chờ xác nhận",
            CreatedAt = new DateTime(2026, 11, 11, 13, 15, 0),
            Note = "Khách đặt lần đầu, nhờ shop kiểm tra kỹ đường may.",
            Items = new List<OrderItemVM>
            {
                new() { ProductId = 2, Sku = "FH-DM-002-D-M", ProductName = "Đầm xòe công sở", ImageUrl = "/images/product-2.png", Color = "Đen", Size = "M", Quantity = 1, UnitPrice = 650000 }
            }
        },
        new OrderVM
        {
            OrderCode = "FH-261110-003",
            CustomerName = "Trần Hoàng Yến",
            Phone = "0933 456 789",
            Email = "hoangyen.tran@gmail.com",
            AddressLine = "45 Lê Văn Sỹ",
            Ward = "Phường 13",
            District = "Quận 3",
            Province = "TP. Hồ Chí Minh",
            BranchName = "Showroom Quận 3",
            PaymentMethod = "COD",
            PaymentStatus = "Chưa thu tiền",
            Status = "Đã xác nhận",
            CreatedAt = new DateTime(2026, 11, 10, 17, 45, 0),
            Note = "Đơn đủ điều kiện Freeship.",
            Items = new List<OrderItemVM>
            {
                new() { ProductId = 7, Sku = "FH-AD-007-D-L", ProductName = "Áo dài cách tân", ImageUrl = "/images/product-7.png", Color = "Đỏ", Size = "L", Quantity = 1, UnitPrice = 780000 }
            }
        },
        new OrderVM
        {
            OrderCode = "FH-261110-004",
            CustomerName = "Phạm Quỳnh Anh",
            Phone = "0977 112 233",
            Email = "quynhanh.pham@gmail.com",
            AddressLine = "89 Kinh Dương Vương",
            Ward = "Phường 12",
            District = "Quận 6",
            Province = "TP. Hồ Chí Minh",
            BranchName = "Showroom Quận 6",
            PaymentMethod = "MoMo QR",
            PaymentStatus = "Đã thanh toán",
            Status = "Đang chuẩn bị",
            CreatedAt = new DateTime(2026, 11, 10, 10, 20, 0),
            Note = "Đóng gói hộp quà tặng kèm thiệp.",
            Items = new List<OrderItemVM>
            {
                new() { ProductId = 5, Sku = "FH-DM-005-H-S", ProductName = "Đầm maxi hoa", ImageUrl = "/images/product-5.png", Color = "Hồng", Size = "S", Quantity = 1, UnitPrice = 720000 },
                new() { ProductId = 8, Sku = "FH-CV-008-K-M", ProductName = "Chân váy xếp ly", ImageUrl = "/images/product-8.png", Color = "Kem", Size = "M", Quantity = 1, UnitPrice = 410000 }
            }
        },
        new OrderVM
        {
            OrderCode = "FH-261109-005",
            CustomerName = "Võ Thanh Thảo",
            Phone = "0988 998 877",
            Email = "thanhthao.vo@gmail.com",
            AddressLine = "190 Pasteur",
            Ward = "Phường Võ Thị Sáu",
            District = "Quận 3",
            Province = "TP. Hồ Chí Minh",
            BranchName = "Showroom Quận 3",
            PaymentMethod = "COD",
            PaymentStatus = "Chưa thu tiền",
            Status = "Đang giao",
            CreatedAt = new DateTime(2026, 11, 9, 15, 10, 0),
            Note = "Đơn dưới 500k tính phí ship tiêu chuẩn 30.000 ₫.",
            Items = new List<OrderItemVM>
            {
                new() { ProductId = 6, Sku = "FH-SM-006-K-M", ProductName = "Áo kiểu cổ nơ", ImageUrl = "/images/product-6.png", Color = "Kem", Size = "M", Quantity = 1, UnitPrice = 350000 }
            }
        },
        new OrderVM
        {
            OrderCode = "FH-261108-006",
            CustomerName = "Đặng Ngọc Lan",
            Phone = "0903 556 677",
            Email = "ngoclan.dang@gmail.com",
            AddressLine = "52 Nguyễn Trãi",
            Ward = "Phường 3",
            District = "Quận 5",
            Province = "TP. Hồ Chí Minh",
            BranchName = "Showroom Quận 3",
            PaymentMethod = "MoMo QR",
            PaymentStatus = "Đã thanh toán",
            Status = "Hoàn thành",
            CreatedAt = new DateTime(2026, 11, 8, 09, 05, 0),
            Note = "Khách đã nhận hàng và hài lòng.",
            Items = new List<OrderItemVM>
            {
                new() { ProductId = 1, Sku = "FH-AD-001-T-M", ProductName = "Áo dài lụa hoa nhí", ImageUrl = "/images/product-1.png", Color = "Trắng", Size = "M", Quantity = 1, UnitPrice = 890000 },
                new() { ProductId = 2, Sku = "FH-DM-002-X-L", ProductName = "Đầm xòe công sở", ImageUrl = "/images/product-2.png", Color = "Xanh navy", Size = "L", Quantity = 1, UnitPrice = 650000 }
            }
        },
        new OrderVM
        {
            OrderCode = "FH-261107-007",
            CustomerName = "Bùi Khánh Linh",
            Phone = "0944 223 344",
            Email = "khanhlinh.bui@gmail.com",
            AddressLine = "302 Bình Tiên",
            Ward = "Phường 4",
            District = "Quận 6",
            Province = "TP. Hồ Chí Minh",
            BranchName = "Showroom Quận 6",
            PaymentMethod = "COD",
            PaymentStatus = "Đã hủy",
            Status = "Đã hủy",
            CreatedAt = new DateTime(2026, 11, 7, 16, 40, 0),
            Note = "Khách đổi ý muốn đặt lại mẫu Áo dài cách tân.",
            Items = new List<OrderItemVM>
            {
                new() { ProductId = 4, Sku = "FH-CV-004-D-S", ProductName = "Chân váy chữ A", ImageUrl = "/images/product-4.png", Color = "Đen", Size = "S", Quantity = 1, UnitPrice = 380000 }
            }
        }
    };
}
