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
}
