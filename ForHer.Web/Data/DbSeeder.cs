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
        await SeedOrdersAsync(db);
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

        if (await userManager.FindByNameAsync("staff") is null)
        {
            var staff = new AppUser
            {
                UserName = "staff",
                Email = "staff@forher.vn",
                EmailConfirmed = true,
                FullName = "Nhân viên Bán hàng",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var result = await userManager.CreateAsync(staff, "Staff@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(staff, StaffRole);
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

        var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "data", "policies.json");
        if (File.Exists(jsonPath))
        {
            try
            {
                var json = await File.ReadAllTextAsync(jsonPath);
                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var list = System.Text.Json.JsonSerializer.Deserialize<List<Policy>>(json, options);
                if (list != null && list.Count > 0)
                {
                    db.Policies.AddRange(list);
                    await db.SaveChangesAsync();
                    return;
                }
            }
            catch
            {
                // Fallback xuống các chính sách mặc định bên dưới nếu đọc file có sự cố
            }
        }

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

    // Đơn hàng mẫu ban đầu phục vụ kiểm thử và demo quản trị OMS
    private static async Task SeedOrdersAsync(ApplicationDbContext db)
    {
        if (await db.Orders.AnyAsync()) return;

        var products = await db.Products.Include(p => p.Images).Take(5).ToListAsync();
        if (products.Count == 0) return;

        var customer1 = await db.Customers.FirstOrDefaultAsync(c => c.Phone == "0901234567");
        if (customer1 == null)
        {
            customer1 = new Customer
            {
                FullName = "Nguyễn Thị Mai Anh",
                Phone = "0901234567",
                Email = "maianh.nguyen@gmail.com",
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-10)
            };
            db.Customers.Add(customer1);
            await db.SaveChangesAsync();

            db.Addresses.Add(new Address
            {
                CustomerId = customer1.Id,
                ReceiverName = "Nguyễn Thị Mai Anh",
                Phone = "0901234567",
                StreetAddress = "123 Lê Văn Sỹ, Phường 13",
                District = "Quận 3",
                City = "TP. Hồ Chí Minh",
                IsDefault = true,
                CreatedAt = DateTime.Now.AddDays(-10)
            });
            await db.SaveChangesAsync();
        }

        var customer2 = await db.Customers.FirstOrDefaultAsync(c => c.Phone == "0987654321");
        if (customer2 == null)
        {
            customer2 = new Customer
            {
                FullName = "Trần Lê Thảo Vy",
                Phone = "0987654321",
                Email = "thaovy.tran@gmail.com",
                IsActive = true,
                CreatedAt = DateTime.Now.AddDays(-5)
            };
            db.Customers.Add(customer2);
            await db.SaveChangesAsync();

            db.Addresses.Add(new Address
            {
                CustomerId = customer2.Id,
                ReceiverName = "Trần Lê Thảo Vy",
                Phone = "0987654321",
                StreetAddress = "456 Nguyễn Trãi, Phường 7",
                District = "Quận 5",
                City = "TP. Hồ Chí Minh",
                IsDefault = true,
                CreatedAt = DateTime.Now.AddDays(-5)
            });
            await db.SaveChangesAsync();
        }

        var p1 = products[0];
        var p2 = products.Count > 1 ? products[1] : products[0];
        var p3 = products.Count > 2 ? products[2] : products[0];

        var orders = new List<Order>
        {
            new Order
            {
                OrderCode = "FH-261114-1024",
                CustomerId = customer1.Id,
                CustomerName = customer1.FullName,
                Phone = customer1.Phone,
                Email = customer1.Email,
                ShippingAddress = "123 Lê Văn Sỹ, Phường 13, Quận 3, TP. Hồ Chí Minh",
                DeliveryType = "Giao hàng tận nơi",
                PaymentMethod = "Thanh toán khi nhận hàng (COD)",
                ShowroomCode = "Q3",
                IsStockDeducted = false,
                Status = "Chờ xác nhận",
                Notes = "Giao giờ hành chính giúp em ạ",
                SubTotal = p1.Price,
                ShippingFee = 0,
                TotalAmount = p1.Price,
                OrderDate = DateTime.Now.AddHours(-2),
                OrderDetails = new List<OrderDetail>
                {
                    new()
                    {
                        ProductId = p1.Id,
                        ProductName = p1.Name,
                        ImageUrl = p1.Images.FirstOrDefault()?.ImageUrl ?? "/images/product-1.png",
                        Size = "M",
                        ColorName = "Hồng pastel",
                        UnitPrice = p1.Price,
                        Quantity = 1,
                        LineTotal = p1.Price
                    }
                },
                StatusHistories = new List<OrderStatusHistory>
                {
                    new()
                    {
                        Status = "Chờ xác nhận",
                        Note = "Khách hàng đặt hàng trực tuyến trên website.",
                        CreatedAt = DateTime.Now.AddHours(-2)
                    }
                }
            },
            new Order
            {
                OrderCode = "FH-261115-2048",
                CustomerId = customer2.Id,
                CustomerName = customer2.FullName,
                Phone = customer2.Phone,
                Email = customer2.Email,
                ShippingAddress = "456 Nguyễn Trãi, Phường 7, Quận 5, TP. Hồ Chí Minh",
                DeliveryType = "Giao hàng tận nơi",
                PaymentMethod = "Chuyển khoản ngân hàng (QR Code)",
                ShowroomCode = "Q3",
                IsStockDeducted = true,
                Status = "Đang xử lý",
                Notes = "Đã chuyển khoản qua Vietcombank",
                SubTotal = p2.Price * 2,
                ShippingFee = 0,
                TotalAmount = p2.Price * 2,
                OrderDate = DateTime.Now.AddDays(-1),
                OrderDetails = new List<OrderDetail>
                {
                    new()
                    {
                        ProductId = p2.Id,
                        ProductName = p2.Name,
                        ImageUrl = p2.Images.FirstOrDefault()?.ImageUrl ?? "/images/product-2.png",
                        Size = "S",
                        ColorName = "Trắng ngọc trai",
                        UnitPrice = p2.Price,
                        Quantity = 2,
                        LineTotal = p2.Price * 2
                    }
                },
                StatusHistories = new List<OrderStatusHistory>
                {
                    new()
                    {
                        Status = "Chờ xác nhận",
                        Note = "Khách hàng đặt hàng trực tuyến.",
                        CreatedAt = DateTime.Now.AddDays(-1)
                    },
                    new()
                    {
                        Status = "Đang xử lý",
                        Note = "Đã xác nhận thanh toán chuyển khoản, trừ kho Showroom Q3.",
                        CreatedAt = DateTime.Now.AddHours(-18)
                    }
                }
            },
            new Order
            {
                OrderCode = "FH-261115-3091",
                CustomerId = customer1.Id,
                CustomerName = customer1.FullName,
                Phone = customer1.Phone,
                Email = customer1.Email,
                ShippingAddress = "Showroom Quận 6: 456 Hậu Giang, Phường 12, Quận 6",
                DeliveryType = "Nhận tại showroom",
                PaymentMethod = "Thanh toán khi nhận hàng (COD)",
                ShowroomCode = "Q6",
                IsStockDeducted = true,
                Status = "Đang giao",
                Notes = "Khách ghé lấy chiều nay",
                SubTotal = p3.Price,
                ShippingFee = 0,
                TotalAmount = p3.Price,
                OrderDate = DateTime.Now.AddDays(-2),
                OrderDetails = new List<OrderDetail>
                {
                    new()
                    {
                        ProductId = p3.Id,
                        ProductName = p3.Name,
                        ImageUrl = p3.Images.FirstOrDefault()?.ImageUrl ?? "/images/product-3.png",
                        Size = "L",
                        ColorName = "Xanh mint",
                        UnitPrice = p3.Price,
                        Quantity = 1,
                        LineTotal = p3.Price
                    }
                },
                StatusHistories = new List<OrderStatusHistory>
                {
                    new() { Status = "Chờ xác nhận", Note = "Khách đặt nhận tại showroom.", CreatedAt = DateTime.Now.AddDays(-2) },
                    new() { Status = "Đang xử lý", Note = "Đã soạn hàng tại kho Q6.", CreatedAt = DateTime.Now.AddDays(-2).AddHours(2) },
                    new() { Status = "Đang giao", Note = "Hàng sẵn sàng tại quầy đón khách.", CreatedAt = DateTime.Now.AddDays(-1) }
                }
            },
            new Order
            {
                OrderCode = "FH-261112-4015",
                CustomerId = customer2.Id,
                CustomerName = customer2.FullName,
                Phone = customer2.Phone,
                Email = customer2.Email,
                ShippingAddress = "456 Nguyễn Trãi, Phường 7, Quận 5, TP. Hồ Chí Minh",
                DeliveryType = "Giao hàng tận nơi",
                PaymentMethod = "Ví điện tử MoMo",
                ShowroomCode = "Q3",
                IsStockDeducted = true,
                Status = "Hoàn thành",
                Notes = "",
                SubTotal = p1.Price,
                ShippingFee = 0,
                TotalAmount = p1.Price,
                OrderDate = DateTime.Now.AddDays(-4),
                OrderDetails = new List<OrderDetail>
                {
                    new()
                    {
                        ProductId = p1.Id,
                        ProductName = p1.Name,
                        ImageUrl = p1.Images.FirstOrDefault()?.ImageUrl ?? "/images/product-1.png",
                        Size = "M",
                        ColorName = "Hồng pastel",
                        UnitPrice = p1.Price,
                        Quantity = 1,
                        LineTotal = p1.Price
                    }
                },
                StatusHistories = new List<OrderStatusHistory>
                {
                    new() { Status = "Chờ xác nhận", Note = "Khách đặt hàng qua MoMo.", CreatedAt = DateTime.Now.AddDays(-4) },
                    new() { Status = "Đang xử lý", Note = "Xác nhận và đóng gói.", CreatedAt = DateTime.Now.AddDays(-4).AddHours(1) },
                    new() { Status = "Đang giao", Note = "Bàn giao bưu tá GHTK.", CreatedAt = DateTime.Now.AddDays(-3) },
                    new() { Status = "Hoàn thành", Note = "Khách đã nhận hàng và hài lòng.", CreatedAt = DateTime.Now.AddDays(-2) }
                }
            },
            new Order
            {
                OrderCode = "FH-261111-5088",
                CustomerId = customer1.Id,
                CustomerName = customer1.FullName,
                Phone = customer1.Phone,
                Email = customer1.Email,
                ShippingAddress = "123 Lê Văn Sỹ, Phường 13, Quận 3, TP. Hồ Chí Minh",
                DeliveryType = "Giao hàng tận nơi",
                PaymentMethod = "Thanh toán khi nhận hàng (COD)",
                ShowroomCode = "Q3",
                IsStockDeducted = false,
                Status = "Đã hủy",
                Notes = "Khách đổi ý đi công tác",
                SubTotal = p2.Price,
                ShippingFee = 30000,
                TotalAmount = p2.Price + 30000,
                OrderDate = DateTime.Now.AddDays(-5),
                OrderDetails = new List<OrderDetail>
                {
                    new()
                    {
                        ProductId = p2.Id,
                        ProductName = p2.Name,
                        ImageUrl = p2.Images.FirstOrDefault()?.ImageUrl ?? "/images/product-2.png",
                        Size = "S",
                        ColorName = "Trắng ngọc trai",
                        UnitPrice = p2.Price,
                        Quantity = 1,
                        LineTotal = p2.Price
                    }
                },
                StatusHistories = new List<OrderStatusHistory>
                {
                    new() { Status = "Chờ xác nhận", Note = "Khách đặt hàng.", CreatedAt = DateTime.Now.AddDays(-5) },
                    new() { Status = "Đã hủy", Note = "Khách gọi hotline báo hủy đơn vì đi công tác.", CreatedAt = DateTime.Now.AddDays(-5).AddHours(3) }
                }
            }
        };

        db.Orders.AddRange(orders);
        await db.SaveChangesAsync();
    }
}
