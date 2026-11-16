using ForHer.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ForHer.Web.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    // GET: /Cart (Xem trang giỏ hàng)
    [HttpGet]
    public IActionResult Index()
    {
        var cart = _cartService.GetCart();
        return View(cart);
    }

    // POST: /Cart/Add (Thêm sản phẩm vào giỏ hàng)
    [HttpPost]
    public async Task<IActionResult> Add(int productId, string? size, string? color, int quantity = 1, string? returnUrl = null)
    {
        await _cartService.AddItemAsync(productId, size ?? "M", color ?? "Hồng pastel", quantity);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || 
            Request.Headers.Accept.ToString().Contains("application/json"))
        {
            return Json(new { success = true, count = _cartService.GetCartCount(), message = "Thêm vào giỏ hàng thành công!" });
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/Update (Cập nhật số lượng)
    [HttpPost]
    public IActionResult Update(int productId, string size, string color, int quantity)
    {
        _cartService.UpdateQuantity(productId, size, color, quantity);
        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/Remove (Xóa 1 món hàng)
    [HttpPost]
    public IActionResult Remove(int productId, string size, string color)
    {
        _cartService.RemoveItem(productId, size, color);
        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/Clear (Xóa sạch giỏ hàng)
    [HttpPost]
    public IActionResult Clear()
    {
        _cartService.ClearCart();
        return RedirectToAction(nameof(Index));
    }

    // GET: /Cart/Count (Lấy số lượng hiển thị badge trên header bằng AJAX)
    [HttpGet]
    public IActionResult Count()
    {
        int count = _cartService.GetCartCount();
        return Json(new { count });
    }
}
