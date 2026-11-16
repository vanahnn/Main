using ForHer.Web.Models;
using ForHer.Web.Models.ViewModels;
using ForHer.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Data;

// Nạp dữ liệu mẫu ban đầu vào CSDL (chỉ chạy khi bảng còn trống)
public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await SeedCategoriesAndLookupsAsync(db);
        await SeedProductsAsync(db);
        await SeedSampleOrdersAsync(db);
    }

    private static async Task SeedCategoriesAndLookupsAsync(ApplicationDbContext db)
    {
        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Code = "AD", Name = "Áo dài", Slug = "ao-dai", ImageUrl = "/images/cat-1.png", DisplayOrder = 1 },
                new Category { Code = "DAM", Name = "Đầm", Slug = "dam", ImageUrl = "/images/cat-2.png", DisplayOrder = 2 },
                new Category { Code = "SM", Name = "Áo sơ mi", Slug = "ao-so-mi", ImageUrl = "/images/cat-3.png", DisplayOrder = 3 },
                new Category { Code = "CV", Name = "Chân váy", Slug = "chan-vay", ImageUrl = "/images/cat-4.png", DisplayOrder = 4 }
            );
        }

        if (!await db.Sizes.AnyAsync())
        {
            db.Sizes.AddRange(
                new Size { Code = "S", Name = "Size S", DisplayOrder = 1 },
                new Size { Code = "M", Name = "Size M", DisplayOrder = 2 },
                new Size { Code = "L", Name = "Size L", DisplayOrder = 3 },
                new Size { Code = "XL", Name = "Size XL", DisplayOrder = 4 }
            );
        }

        if (!await db.Colors.AnyAsync())
        {
            var palette = MockData.Products
                .SelectMany(p => p.Colors)
                .GroupBy(c => c.Name)
                .Select(g => g.First());

            var order = 1;
            foreach (var c in palette)
            {
                db.Colors.Add(new Color
                {
                    Code = c.Name.ToUpperInvariant().Replace(" ", ""),
                    Name = c.Name,
                    HexCode = c.Hex,
                    DisplayOrder = order++
                });
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedProductsAsync(ApplicationDbContext db)
    {
        if (await db.Products.AnyAsync())
            return;

        var categories = await db.Categories.ToListAsync();
        var index = 1;

        foreach (var vm in MockData.Products)
        {
            var category = categories.FirstOrDefault(c => c.Name == vm.Category) ?? categories.First();
            var sku = $"SP{index:0000}";

            var product = new Product
            {
                Sku = sku,
                Name = vm.Name,
                Slug = SlugHelper.Generate(vm.Name),
                Price = vm.Price,
                OldPrice = vm.OldPrice,
                Material = vm.Material,
                Description = vm.Description,
                InStock = vm.InStock,
                StockQ3 = vm.InStock ? 10 : 0,
                StockQ6 = vm.InStock ? 5 : 0,
                IsNewArrival = index <= 4,
                IsFeatured = index > 4,
                IsActive = true,
                CategoryId = category.Id,
                CreatedAt = DateTime.Now
            };

            // Biến thể = tổ hợp Màu sắc × Kích cỡ
            var colorIndex = 0;
            foreach (var color in vm.Colors)
            {
                foreach (var size in vm.Sizes)
                {
                    product.Variants.Add(new ProductVariant
                    {
                        VariantSku = $"{sku}-{size}-{colorIndex + 1}",
                        Size = size,
                        ColorName = color.Name,
                        ColorHex = color.Hex,
                        StockQ3 = 5,
                        StockQ6 = 3,
                        IsActive = true
                    });
                }
                colorIndex++;
            }

            // Ảnh gallery
            var imgOrder = 0;
            foreach (var url in vm.Gallery)
            {
                product.Images.Add(new ProductImage
                {
                    ImageUrl = url,
                    IsPrimary = imgOrder == 0,
                    DisplayOrder = imgOrder
                });
                imgOrder++;
            }

            db.Products.Add(product);
            index++;
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedSampleOrdersAsync(ApplicationDbContext db)
    {
        if (await db.Orders.AnyAsync())
            return;

        var products = await db.Products.Include(p => p.Images).Take(4).ToListAsync();
        if (products.Count < 2)
            return;

        var customer1 = new Customer
        {
            FullName = "Nguyễn Ngọc Minh Thư",
            Phone = "0908123456",
            Email = "minhthu.nguyen@gmail.com",
            IsActive = true,
            CreatedAt = DateTime.Now.AddDays(-3)
        };
        var customer2 = new Customer
        {
            FullName = "Trần Lê Bảo Ngọc",
            Phone = "0919654321",
            Email = "baongoc.tran@gmail.com",
            IsActive = true,
            CreatedAt = DateTime.Now.AddDays(-2)
        };
        var customer3 = new Customer
        {
            FullName = "Lê Hoàng Khánh Vy",
            Phone = "0933888999",
            Email = "khanhvy.le@gmail.com",
            IsActive = true,
            CreatedAt = DateTime.Now.AddHours(-4)
        };

        db.Customers.AddRange(customer1, customer2, customer3);
        await db.SaveChangesAsync();

        var p1 = products[0];
        var p2 = products[1];
        var p3 = products.Count > 2 ? products[2] : products[0];

        var order1 = new Order
        {
            OrderCode = "FH-20261114-1024",
            CustomerId = customer1.Id,
            CustomerName = customer1.FullName,
            Phone = customer1.Phone,
            Email = customer1.Email,
            ShippingAddress = "128 Nguyễn Đình Chiểu, Phường Võ Thị Sáu, Quận 3, TP.HCM",
            DeliveryType = "Giao hàng tận nơi",
            PaymentMethod = "COD",
            Notes = "Giao giờ hành chính giúp mình nhé.",
            SubTotal = p1.Price + p2.Price,
            ShippingFee = 0,
            TotalAmount = p1.Price + p2.Price,
            Status = "Hoàn thành",
            OrderDate = DateTime.Now.AddDays(-2),
            OrderDetails = new List<OrderDetail>
            {
                new OrderDetail
                {
                    ProductId = p1.Id,
                    ProductName = p1.Name,
                    ImageUrl = p1.Images.FirstOrDefault()?.ImageUrl ?? "/images/product-1.png",
                    Size = "M",
                    ColorName = "Hồng phấn",
                    UnitPrice = p1.Price,
                    Quantity = 1,
                    LineTotal = p1.Price
                },
                new OrderDetail
                {
                    ProductId = p2.Id,
                    ProductName = p2.Name,
                    ImageUrl = p2.Images.FirstOrDefault()?.ImageUrl ?? "/images/product-2.png",
                    Size = "S",
                    ColorName = "Trắng kem",
                    UnitPrice = p2.Price,
                    Quantity = 1,
                    LineTotal = p2.Price
                }
            }
        };

        var order2 = new Order
        {
            OrderCode = "FH-20261115-2048",
            CustomerId = customer2.Id,
            CustomerName = customer2.FullName,
            Phone = customer2.Phone,
            Email = customer2.Email,
            ShippingAddress = "45 Hậu Giang, Phường 2, Quận 6, TP.HCM",
            DeliveryType = "Giao hàng tận nơi",
            PaymentMethod = "Chuyển khoản",
            Notes = "Gọi trước khi giao 15 phút.",
            SubTotal = p3.Price * 2,
            ShippingFee = 0,
            TotalAmount = p3.Price * 2,
            Status = "Đang giao",
            OrderDate = DateTime.Now.AddDays(-1),
            OrderDetails = new List<OrderDetail>
            {
                new OrderDetail
                {
                    ProductId = p3.Id,
                    ProductName = p3.Name,
                    ImageUrl = p3.Images.FirstOrDefault()?.ImageUrl ?? "/images/product-3.png",
                    Size = "L",
                    ColorName = "Đỏ rượu",
                    UnitPrice = p3.Price,
                    Quantity = 2,
                    LineTotal = p3.Price * 2
                }
            }
        };

        var order3 = new Order
        {
            OrderCode = "FH-20261116-3096",
            CustomerId = customer3.Id,
            CustomerName = customer3.FullName,
            Phone = customer3.Phone,
            Email = customer3.Email,
            ShippingAddress = "Nhận trực tiếp tại Showroom Quận 3 (215 Võ Văn Tần, Q.3, TP.HCM)",
            DeliveryType = "Nhận tại Showroom",
            PaymentMethod = "MoMo",
            Notes = "Mình ghé lấy vào buổi chiều.",
            SubTotal = p1.Price,
            ShippingFee = 0,
            TotalAmount = p1.Price,
            Status = "Chờ xác nhận",
            OrderDate = DateTime.Now.AddHours(-2),
            OrderDetails = new List<OrderDetail>
            {
                new OrderDetail
                {
                    ProductId = p1.Id,
                    ProductName = p1.Name,
                    ImageUrl = p1.Images.FirstOrDefault()?.ImageUrl ?? "/images/product-1.png",
                    Size = "M",
                    ColorName = "Trắng ngọc",
                    UnitPrice = p1.Price,
                    Quantity = 1,
                    LineTotal = p1.Price
                }
            }
        };

        db.Orders.AddRange(order1, order2, order3);
        await db.SaveChangesAsync();
    }
}
