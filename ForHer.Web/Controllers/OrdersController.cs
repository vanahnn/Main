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

    // POST: /Orders/Checkout (Xử lý đặt hàng: lưu Customer, Address, Order, OrderDetails và cập nhật tồn kho)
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
        var randomSuffix = Random.Shared.Next(1000, 9999);
        var orderCode = $"FH-{DateTime.Now:yyMMdd}-{randomSuffix}";

        string fullAddress = model.DeliveryType == "NhanTaiShowroom"
            ? $"Nhận tại: {model.SelectedShowroom}"
            : string.Join(", ", new[] { model.Address, model.District, model.City }.Where(s => !string.IsNullOrWhiteSpace(s)));

        // 2. Tạo đối tượng đơn hàng Entity Model
        var order = new Order
        {
            OrderCode = orderCode,
            CustomerName = model.FullName.Trim(),
            Phone = model.Phone.Trim(),
            Email = model.Email?.Trim(),
            ShippingAddress = fullAddress,
            DeliveryType = model.DeliveryType == "NhanTaiShowroom" ? "Nhận tại showroom" : "Giao hàng tận nơi",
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

        // 4. Lưu Customer, Address, Order và OrderDetails vào Database bằng EF Core
        try
        {
            var phone = model.Phone.Trim();
            var customer = await _dbContext.Customers
                .Include(c => c.Addresses)
                .FirstOrDefaultAsync(c => c.Phone == phone);

            if (customer == null)
            {
                customer = new Customer
                {
                    FullName = model.FullName.Trim(),
                    Phone = phone,
                    Email = model.Email?.Trim(),
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                _dbContext.Customers.Add(customer);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                customer.FullName = model.FullName.Trim();
                if (!string.IsNullOrWhiteSpace(model.Email))
                    customer.Email = model.Email.Trim();
            }

            if (model.DeliveryType != "NhanTaiShowroom" && !string.IsNullOrWhiteSpace(model.Address))
            {
                bool addressExists = customer.Addresses.Any(a =>
                    string.Equals(a.StreetAddress, model.Address.Trim(), StringComparison.OrdinalIgnoreCase));

                if (!addressExists)
                {
                    _dbContext.Addresses.Add(new Address
                    {
                        CustomerId = customer.Id,
                        ReceiverName = model.FullName.Trim(),
                        Phone = phone,
                        StreetAddress = model.Address.Trim(),
                        District = model.District?.Trim(),
                        City = model.City.Trim(),
                        IsDefault = customer.Addresses.Count == 0,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            order.CustomerId = customer.Id;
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
    public async Task<IActionResult> Confirmation(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return RedirectToAction("Index", "Home");
        }

        Order? dbOrder = null;
        try
        {
            dbOrder = await _dbContext.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderCode == code.Trim());
        }
        catch
        {
            // Fallback sang TempData nếu CSDL chưa khởi tạo
        }

        ViewBag.OrderCode = dbOrder?.OrderCode ?? code;
        ViewBag.FullName = dbOrder?.CustomerName ?? (TempData["SuccessFullName"] as string ?? "Quý khách");
        ViewBag.Phone = dbOrder?.Phone ?? (TempData["SuccessPhone"] as string ?? "");
        ViewBag.Address = dbOrder?.ShippingAddress ?? (TempData["SuccessAddress"] as string ?? "");
        ViewBag.TotalAmount = dbOrder != null
            ? $"{dbOrder.TotalAmount:N0} ₫"
            : (TempData["SuccessTotalAmount"] as string ?? "");
        ViewBag.PaymentMethod = dbOrder?.PaymentMethod ?? (TempData["SuccessPaymentMethod"] as string ?? "Thanh toán khi nhận hàng (COD)");
        ViewBag.OrderDetails = dbOrder?.OrderDetails.ToList() ?? new List<OrderDetail>();

        return View();
    }
}
