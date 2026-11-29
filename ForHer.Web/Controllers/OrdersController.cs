using ForHer.Web.Data;
using ForHer.Web.Models;
using ForHer.Web.Models.ViewModels;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Controllers;

public class OrdersController : Controller
{
    private readonly ICartService _cartService;
    private readonly ApplicationDbContext _dbContext;

    public OrdersController(ICartService cartService, ApplicationDbContext dbContext)
    {
        _cartService = cartService;
        _dbContext = dbContext;
    }

    // GET: /Orders/Checkout (Hiển thị trang thanh toán)
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = _cartService.GetCart();
        if (cart.Items.Count == 0)
        {
            TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống. Vui lòng chọn sản phẩm trước khi thanh toán.";
            return RedirectToAction("Index", "Cart");
        }

        var model = new CheckoutVM
        {
            Cart = cart
        };

        if (User.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(User.Identity.Name))
        {
            var uname = User.Identity.Name.Trim();
            var appUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == uname || u.Email == uname);
            var phone = appUser?.PhoneNumber ?? (uname.All(char.IsDigit) ? uname : "");
            var email = appUser?.Email ?? (uname.Contains('@') ? uname : "");
            var customer = await _dbContext.Customers.Include(c => c.Addresses).FirstOrDefaultAsync(c => (phone != "" && c.Phone == phone) || (email != "" && c.Email == email));

            model.FullName = customer?.FullName ?? appUser?.FullName ?? "";
            model.Phone = customer?.Phone ?? appUser?.PhoneNumber ?? (uname.All(char.IsDigit) ? uname : "");
            model.Email = customer?.Email ?? appUser?.Email ?? (uname.Contains('@') ? uname : "");

            var defaultAddr = customer?.Addresses.FirstOrDefault(a => a.IsDefault) ?? customer?.Addresses.FirstOrDefault();
            if (defaultAddr != null)
            {
                model.Address = defaultAddr.StreetAddress;
                model.City = defaultAddr.City;
                model.District = defaultAddr.District ?? "";
            }
        }

        // Nhận diện Showroom ưu tiên từ Cookie
        var showroomCookieGet = Request.Cookies["forher_showroom"];
        if (!string.IsNullOrEmpty(showroomCookieGet))
        {
            var decoded = Uri.UnescapeDataString(showroomCookieGet);
            if (decoded.Contains("Quận 6"))
            {
                model.SelectedShowroom = "Showroom Quận 6 (142 Hậu Giang, Phường 6, Q.6, TP.HCM)";
                model.HeaderShowroom = "Showroom Quận 6";
            }
        }

        return View(model);
    }

    // POST: /Orders/Checkout (Xử lý đặt hàng)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutVM model)
    {
        var cart = _cartService.GetCart();
        if (cart.Items.Count == 0)
        {
            TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống.";
            return RedirectToAction("Index", "Cart");
        }

        model.Cart = cart;

        var isShowroomPickup = model.DeliveryType == "NhanTaiShowroom";

        // Nếu là giao hàng tận nơi thì bắt buộc phải nhập địa chỉ
        if (!isShowroomPickup && string.IsNullOrWhiteSpace(model.Address))
        {
            ModelState.AddModelError(nameof(model.Address), "Vui lòng nhập địa chỉ nhận hàng.");
        }

        // Nếu là nhận tại showroom mà chưa có địa chỉ, tự động gán địa chỉ showroom đã chọn
        if (isShowroomPickup && string.IsNullOrWhiteSpace(model.Address))
        {
            model.Address = model.SelectedShowroom ?? "Showroom Quận 3 (68 Nguyễn Đình Chiểu, P. Đa Kao, Q.3, TP.HCM)";
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // 1. Tự động sinh mã đơn hàng chuẩn format For Her: FH-yyMMdd-XXXX (ví dụ: FH-261114-8901)
        var randomSuffix = new Random().Next(1000, 9999);
        var orderCode = $"FH-{DateTime.Now:yyMMdd}-{randomSuffix}";

        // 2. Tạo đối tượng đơn hàng Entity Model
        // Nhận diện Showroom phụ trách theo thứ tự ưu tiên:
        // - Khách chọn Nhận tại Showroom Quận 6
        // - Khách chọn Showroom Quận 6 từ Header (model.HeaderShowroom hoặc cookie forher_showroom)
        // - Khách nhập địa chỉ giao hàng tại Quận 6
        // - Mặc định: Q3 (Showroom Flagship)
        var showroomCookie = Request.Cookies["forher_showroom"];
        var decodedCookie = !string.IsNullOrEmpty(showroomCookie) ? Uri.UnescapeDataString(showroomCookie) : "";

        var isQ6 = false;
        if (isShowroomPickup && model.SelectedShowroom != null && model.SelectedShowroom.Contains("Quận 6"))
        {
            isQ6 = true;
        }
        else if (!string.IsNullOrEmpty(model.HeaderShowroom) && model.HeaderShowroom.Contains("Quận 6"))
        {
            isQ6 = true;
        }
        else if (!string.IsNullOrEmpty(decodedCookie) && decodedCookie.Contains("Quận 6"))
        {
            isQ6 = true;
        }
        else if (!string.IsNullOrEmpty(model.Address) && (model.Address.Contains("Quận 6", StringComparison.OrdinalIgnoreCase) || model.Address.Contains("Q.6", StringComparison.OrdinalIgnoreCase) || model.Address.Contains("Q6", StringComparison.OrdinalIgnoreCase)))
        {
            isQ6 = true;
        }
        else if (!string.IsNullOrEmpty(model.District) && (model.District.Contains("Quận 6", StringComparison.OrdinalIgnoreCase) || model.District.Contains("Q.6", StringComparison.OrdinalIgnoreCase) || model.District.Contains("Q6", StringComparison.OrdinalIgnoreCase)))
        {
            isQ6 = true;
        }

        var showroomCode = isQ6 ? "Q6" : "Q3";

        var shippingAddress = model.DeliveryType == "NhanTaiShowroom"
            ? (isQ6 ? "Nhận tại: Showroom Quận 6 (142 Hậu Giang, Phường 6, Q.6, TP.HCM)" : $"Nhận tại: {model.SelectedShowroom}")
            : $"{model.Address}, {model.City}";

        var order = new Order
        {
            OrderCode = orderCode,
            CustomerName = model.FullName.Trim(),
            Phone = model.Phone.Trim(),
            Email = model.Email?.Trim(),
            ShippingAddress = shippingAddress,
            DeliveryType = model.DeliveryType == "NhanTaiShowroom" ? "Nhận tại showroom" : "Giao hàng tận nơi",
            ShowroomCode = showroomCode,
            PaymentMethod = model.PaymentMethod switch
            {
                "MoMo" => "Ví điện tử MoMo",
                "ChuyenKhoan" => "Chuyển khoản ngân hàng (QR Code)",
                _ => "Thanh toán khi nhận hàng (COD)"
            },
            Notes = model.Notes,
            SubTotal = cart.SubTotal,
            ShippingFee = isShowroomPickup ? 0 : cart.ShippingFee,
            TotalAmount = isShowroomPickup ? cart.SubTotal : cart.GrandTotal,
            Status = "Chờ xác nhận",
            OrderDate = DateTime.Now
        };

        // 3. Chuyển các món trong giỏ sang OrderDetails
        foreach (var item in cart.Items)
        {
            order.OrderDetails.Add(new OrderDetail
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                ImageUrl = item.ImageUrl,
                Size = item.Size,
                ColorName = item.ColorName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                LineTotal = item.LineTotal
            });
        }

        // 3.5. Ghi mốc lịch sử đầu tiên: khách vừa đặt hàng
        order.StatusHistories.Add(new OrderStatusHistory
        {
            Status = "Chờ xác nhận",
            Note = "Khách hàng đặt hàng trực tuyến.",
            CreatedAt = DateTime.Now
        });

        // 4. Tìm hoặc tạo hồ sơ Khách hàng theo số điện thoại
        var phone = model.Phone.Trim();
        var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Phone == phone);
        if (customer == null)
        {
            customer = new Customer
            {
                FullName = model.FullName.Trim(),
                Phone = phone,
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            _dbContext.Customers.Add(customer);
        }
        else
        {
            customer.FullName = model.FullName.Trim();
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                customer.Email = model.Email.Trim();
            }
        }

        // 5. Lưu địa chỉ nhận hàng vào sổ địa chỉ
        if (model.DeliveryType == "GiaoHang")
        {
            var street = (model.Address ?? string.Empty).Trim();
            var city = model.City.Trim();
            var district = string.IsNullOrWhiteSpace(model.District) ? null : model.District.Trim();

            var addressExists = customer.Id != 0 && await _dbContext.Addresses.AnyAsync(a =>
                a.CustomerId == customer.Id && a.StreetAddress == street && a.City == city);

            if (!addressExists)
            {
                var hasAnyAddress = customer.Id != 0 && await _dbContext.Addresses.AnyAsync(a => a.CustomerId == customer.Id);
                customer.Addresses.Add(new Address
                {
                    ReceiverName = model.FullName.Trim(),
                    Phone = phone,
                    StreetAddress = street,
                    District = district,
                    City = city,
                    IsDefault = !hasAnyAddress,
                    CreatedAt = DateTime.Now
                });
            }
        }

        // 6. Gắn đơn hàng với khách hàng vừa tìm/tạo
        order.Customer = customer;

        // 7. Lưu vào Database
        try
        {
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Orders Notice] Không thể lưu vào CSDL: {ex.Message}");
        }

        // Lưu thông tin tóm tắt vào TempData dự phòng
        TempData["SuccessOrderCode"] = orderCode;
        TempData["SuccessFullName"] = order.CustomerName;
        TempData["SuccessPhone"] = order.Phone;
        TempData["SuccessAddress"] = order.ShippingAddress;
        TempData["SuccessTotalAmount"] = order.TotalAmount.ToString("N0") + " ₫";
        TempData["SuccessPaymentMethod"] = order.PaymentMethod;

        // Xóa sạch giỏ hàng sau khi đặt thành công
        _cartService.ClearCart();

        return RedirectToAction(nameof(Confirmation), new { code = orderCode });
    }

    // GET: /Orders/Confirmation (Trang thông báo đặt hàng thành công - đọc trực tiếp từ CSDL để F5 không bị mất)
    [HttpGet]
    public async Task<IActionResult> Confirmation(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return RedirectToAction("Index", "Home");
        }

        var dbOrder = await _dbContext.Orders
            .Include(o => o.OrderDetails)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrderCode == code);

        ViewBag.OrderCode = code;
        if (dbOrder != null)
        {
            ViewBag.FullName = dbOrder.CustomerName;
            ViewBag.Phone = dbOrder.Phone;
            ViewBag.Address = dbOrder.ShippingAddress;
            ViewBag.TotalAmount = dbOrder.TotalAmount.ToString("N0") + " ₫";
            ViewBag.PaymentMethod = dbOrder.PaymentMethod;
            ViewBag.Status = dbOrder.Status;
            ViewBag.OrderDate = dbOrder.OrderDate;
        }
        else
        {
            ViewBag.FullName = TempData["SuccessFullName"] as string ?? "Quý khách";
            ViewBag.Phone = TempData["SuccessPhone"] as string ?? "";
            ViewBag.Address = TempData["SuccessAddress"] as string ?? "";
            ViewBag.TotalAmount = TempData["SuccessTotalAmount"] as string ?? "";
            ViewBag.PaymentMethod = TempData["SuccessPaymentMethod"] as string ?? "Thanh toán khi nhận hàng (COD)";
            ViewBag.Status = "Chờ xác nhận";
            ViewBag.OrderDate = DateTime.Now;
        }

        return View();
    }

    // GET: /Orders/Track (Tra cứu trạng thái đơn hàng & lịch sử đơn hàng của khách - UC05: KH7.1, KH7.2)
    [HttpGet]
    public async Task<IActionResult> Track(string? code, string? phone)
    {
        ViewBag.SearchCode = code;
        ViewBag.SearchPhone = phone;

        var query = _dbContext.Orders
            .Include(o => o.OrderDetails)
            .Include(o => o.StatusHistories)
            .AsNoTracking();

        var results = new List<Order>();

        if (!string.IsNullOrWhiteSpace(code) || !string.IsNullOrWhiteSpace(phone))
        {
            var q = query;
            if (!string.IsNullOrWhiteSpace(code))
            {
                var c = code.Trim().TrimStart('#');
                q = q.Where(o => o.OrderCode.Contains(c));
            }
            if (!string.IsNullOrWhiteSpace(phone))
            {
                var p = phone.Trim();
                q = q.Where(o => o.Phone.Contains(p));
            }
            results = await q.OrderByDescending(o => o.OrderDate).ToListAsync();
        }
        else if (User.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(User.Identity.Name))
        {
            var uname = User.Identity.Name.Trim();
            // Lấy thông tin AppUser từ Identity
            var appUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == uname || u.Email == uname);
            var userPhone = appUser?.PhoneNumber ?? uname;
            var userEmail = appUser?.Email ?? uname;

            // Lấy thông tin Customer tương ứng theo Phone hoặc Email
            var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Phone == userPhone || c.Email == userEmail || c.Phone == uname || c.Email == uname);
            var custPhone = customer?.Phone ?? userPhone;
            var custEmail = customer?.Email ?? userEmail;
            var custId = customer?.Id;

            results = await query
                .Where(o => (custId.HasValue && o.CustomerId == custId.Value) || 
                            o.Phone == custPhone || 
                            o.Email == custEmail || 
                            o.Phone == userPhone || 
                            o.Email == userEmail || 
                            o.Phone == uname || 
                            o.Email == uname)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        return View(results);
    }
}
