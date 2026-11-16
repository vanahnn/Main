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
    public IActionResult Checkout()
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

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // 1. Tự động sinh mã đơn hàng chuẩn format For Her: FH-yyMMdd-XXXX (ví dụ: FH-261114-8901)
        var randomSuffix = new Random().Next(1000, 9999);
        var orderCode = $"FH-{DateTime.Now:yyMMdd}-{randomSuffix}";

        // 2. Tạo đối tượng đơn hàng Entity Model
        //    Xác định showroom lấy hàng: giao tận nơi mặc định Quận 3; nhận tại showroom theo lựa chọn của khách
        var isShowroomPickup = model.DeliveryType == "NhanTaiShowroom";
        var showroomCode = isShowroomPickup && model.SelectedShowroom != null && model.SelectedShowroom.Contains("Quận 6")
            ? "Q6"
            : "Q3";

        var order = new Order
        {
            OrderCode = orderCode,
            CustomerName = model.FullName.Trim(),
            Phone = model.Phone.Trim(),
            Email = model.Email?.Trim(),
            ShippingAddress = model.DeliveryType == "NhanTaiShowroom" 
                ? $"Nhận tại: {model.SelectedShowroom}" 
                : $"{model.Address}, {model.City}",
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
            ShippingFee = cart.ShippingFee,
            TotalAmount = cart.GrandTotal,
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

        // 4. Tìm hoặc tạo hồ sơ Khách hàng theo số điện thoại (khách quen được tái sử dụng)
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
            // Cập nhật lại thông tin mới nhất của khách quen
            customer.FullName = model.FullName.Trim();
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                customer.Email = model.Email.Trim();
            }
        }

        // 5. Lưu địa chỉ nhận hàng vào sổ địa chỉ (chỉ khi giao hàng tận nơi, tránh trùng lặp)
        if (model.DeliveryType == "GiaoHang")
        {
            var street = model.Address.Trim();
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

        // 7. Lưu vào Database (nếu DB đang chạy)
        try
        {
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Orders Notice] Không thể lưu vào CSDL: {ex.Message}");
        }

        // 5. Lưu thông tin tóm tắt vào TempData để trang Confirmation hiển thị
        TempData["SuccessOrderCode"] = orderCode;
        TempData["SuccessFullName"] = order.CustomerName;
        TempData["SuccessPhone"] = order.Phone;
        TempData["SuccessAddress"] = order.ShippingAddress;
        TempData["SuccessTotalAmount"] = order.TotalAmount.ToString("N0") + " ₫";
        TempData["SuccessPaymentMethod"] = order.PaymentMethod;

        // 6. Xóa sạch giỏ hàng sau khi đặt thành công
        _cartService.ClearCart();

        return RedirectToAction(nameof(Confirmation), new { code = orderCode });
    }

    // GET: /Orders/Confirmation (Trang thông báo đặt hàng thành công)
    [HttpGet]
    public IActionResult Confirmation(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return RedirectToAction("Index", "Home");
        }

        ViewBag.OrderCode = code;
        ViewBag.FullName = TempData["SuccessFullName"] as string ?? "Quý khách";
        ViewBag.Phone = TempData["SuccessPhone"] as string ?? "";
        ViewBag.Address = TempData["SuccessAddress"] as string ?? "";
        ViewBag.TotalAmount = TempData["SuccessTotalAmount"] as string ?? "";
        ViewBag.PaymentMethod = TempData["SuccessPaymentMethod"] as string ?? "Thanh toán khi nhận hàng (COD)";

        return View();
    }
}
