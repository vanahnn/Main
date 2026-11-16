using ForHer.Web.Models;
using ForHer.Web.Models.ViewModels;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Data;

// Nạp dữ liệu mẫu ban đầu vào CSDL (chỉ chạy khi bảng còn trống)
public static class DbSeeder
{
    // Tài khoản quản trị mặc định (dùng cho lần đăng nhập đầu tiên)
    public const string AdminRole = "Admin";
    public const string StaffRole = "Staff";
    public const string AdminEmail = "admin@forher.vn";
    public const string AdminPassword = "Admin@123";

    public static async Task SeedAsync(
        ApplicationDbContext db,
        RoleManager<AppRole> roleManager,
        UserManager<AppUser> userManager)
    {
        await SeedCategoriesAndLookupsAsync(db);
        await SeedProductsAsync(db);
        await SeedRolesAndAdminAsync(roleManager, userManager);
        await SeedBannersAsync(db);
        await SeedPoliciesAsync(db);
    }

    // Vai trò + tài khoản quản trị mẫu
    private static async Task SeedRolesAndAdminAsync(
        RoleManager<AppRole> roleManager,
        UserManager<AppUser> userManager)
    {
        var roles = new[]
        {
            new AppRole(AdminRole) { Description = "Quản trị viên toàn quyền hệ thống" },
            new AppRole(StaffRole) { Description = "Nhân viên xử lý đơn hàng và sản phẩm" }
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role.Name!))
                await roleManager.CreateAsync(role);
        }

        if (await userManager.FindByNameAsync("admin") is null)
        {
            var admin = new AppUser
            {
                UserName = "admin",
                Email = AdminEmail,
                EmailConfirmed = true,
                FullName = "Quản trị viên",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var result = await userManager.CreateAsync(admin, AdminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, AdminRole);
        }
    }

    // Banner trang chủ mẫu
    private static async Task SeedBannersAsync(ApplicationDbContext db)
    {
        if (await db.Banners.AnyAsync())
            return;

        db.Banners.AddRange(
            new Banner
            {
                Title = "Bộ sưu tập Áo dài 2026",
                ImageUrl = "/images/banner-1.png",
                LinkUrl = "/Product?category=ao-dai",
                Description = "Thanh lịch, tinh tế cho mọi dịp lễ",
                DisplayOrder = 1,
                IsActive = true
            },
            new Banner
            {
                Title = "Đầm dự tiệc sang trọng",
                ImageUrl = "/images/banner-2.png",
                LinkUrl = "/Product?category=dam",
                Description = "Tôn lên vẻ đẹp quyến rũ của phái đẹp",
                DisplayOrder = 2,
                IsActive = true
            },
            new Banner
            {
                Title = "Ưu đãi mùa mới - Giảm đến 30%",
                ImageUrl = "/images/banner-3.png",
                LinkUrl = "/Product",
                Description = "Săn ngay các mẫu hot với giá ưu đãi",
                DisplayOrder = 3,
                IsActive = true
            });

        await db.SaveChangesAsync();
    }

    // Chính sách cửa hàng mẫu
    private static async Task SeedPoliciesAsync(ApplicationDbContext db)
    {
        if (await db.Policies.AnyAsync())
            return;

        db.Policies.AddRange(
            new Policy
            {
                Title = "Chính sách đổi trả",
                Slug = "chinh-sach-doi-tra",
                PolicyType = "DoiTra",
                Content = "Quý khách có thể đổi hoặc trả sản phẩm trong vòng 7 ngày kể từ ngày nhận hàng " +
                          "với điều kiện sản phẩm còn nguyên tem mác, chưa qua sử dụng và giữ nguyên hộp đóng gói.",
                DisplayOrder = 1,
                IsActive = true
            },
            new Policy
            {
                Title = "Chính sách vận chuyển",
                Slug = "chinh-sach-van-chuyen",
                PolicyType = "VanChuyen",
                Content = "Miễn phí vận chuyển cho đơn hàng từ 500.000đ trong nội thành. " +
                          "Thời gian giao hàng dự kiến từ 1 - 3 ngày làm việc tuỳ khu vực.",
                DisplayOrder = 2,
                IsActive = true
            },
            new Policy
            {
                Title = "Chính sách bảo mật thông tin",
                Slug = "chinh-sach-bao-mat",
                PolicyType = "BaoMat",
                Content = "ForHer cam kết bảo mật tuyệt đối thông tin khách hàng. " +
                          "Mọi dữ liệu cá nhân chỉ được sử dụng cho mục đích xử lý đơn hàng và chăm sóc khách hàng.",
                DisplayOrder = 3,
                IsActive = true
            },
            new Policy
            {
                Title = "Hướng dẫn thanh toán",
                Slug = "huong-dan-thanh-toan",
                PolicyType = "ThanhToan",
                Content = "Hỗ trợ thanh toán khi nhận hàng (COD) và chuyển khoản ngân hàng. " +
                          "Vui lòng ghi rõ mã đơn hàng trong nội dung chuyển khoản để được xử lý nhanh nhất.",
                DisplayOrder = 4,
                IsActive = true
            });

        await db.SaveChangesAsync();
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
