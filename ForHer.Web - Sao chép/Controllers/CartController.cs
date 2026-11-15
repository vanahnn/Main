
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using ForHer.Web.Data;
using ForHer.Web.Models.ViewModels;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CartValidationService _cartValidationService;

        private const string CartSessionKey = "FORHER_CART_V2";

        // ==========================================
        // CONSTRUCTOR
        // ==========================================
        public CartController(
            ApplicationDbContext context,
            CartValidationService cartValidationService)
        {
            _context = context;
            _cartValidationService = cartValidationService;
        }

        // ==========================================
        // 1. HIỂN THỊ GIỎ HÀNG
        // GET: /Cart
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cart = GetCart();

            // Cập nhật thông tin sản phẩm từ database
            foreach (var item in cart)
            {
                var product = await _context.Products
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p =>
                        p.ProductId == item.ProductId);

                if (product != null)
                {
                    item.ProductName = product.ProductName;
                    item.Price = product.Price;
                    item.ImageUrl = product.ImageUrl;
                }
            }

            SaveCart(cart);

            var vm = new CartVM
            {
                Items = cart
            };

            return View(vm);
        }

        // ==========================================
        // 2. THÊM SẢN PHẨM VÀO GIỎ
        // POST: /Cart/Add
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            int productId,
            int quantity = 1,
            int productVariantId = 0)
        {
            if (quantity <= 0)
            {
                TempData["Error"] =
                    "Số lượng phải lớn hơn 0.";

                return RedirectToAction("Index", "Products");
            }

            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.ProductId == productId);

            if (product == null)
            {
                TempData["Error"] =
                    "Không tìm thấy sản phẩm.";

                return RedirectToAction("Index", "Products");
            }

            var variant = await _context.ProductVariants
                .AsNoTracking()
                .FirstOrDefaultAsync(v =>
                    v.ProductVariantId == productVariantId &&
                    v.ProductId == productId);

            if (variant == null)
            {
                TempData["Error"] =
                    "Vui lòng chọn size và màu hợp lệ.";

                return RedirectToAction(
                    "Details",
                    "Products",
                    new { id = productId });
            }

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(x =>
                x.ProductVariantId == productVariantId);

            int currentQuantity = existingItem?.Quantity ?? 0;

            if ((long)currentQuantity + quantity >
                variant.StockQuantity)
            {
                TempData["Error"] =
                    $"Size {variant.Size}, màu {variant.Color} " +
                    $"chỉ còn {variant.StockQuantity} sản phẩm.";

                return RedirectToAction(
                    "Details",
                    "Products",
                    new { id = productId });
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.Price = product.Price;
                existingItem.ProductName = product.ProductName;
                existingItem.ImageUrl = product.ImageUrl;
                existingItem.Size = variant.Size;
                existingItem.Color = variant.Color;
            }
            else
            {
                cart.Add(new CartItemVM
                {
                    ProductId = product.ProductId,
                    ProductVariantId = variant.ProductVariantId,
                    ProductName = product.ProductName,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = quantity,
                    Size = variant.Size,
                    Color = variant.Color
                });
            }

            SaveCart(cart);

            TempData["Success"] =
                "Đã thêm sản phẩm vào giỏ hàng.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 3. CẬP NHẬT SỐ LƯỢNG
        // POST: /Cart/Update
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(
            int productVariantId,
            int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.ProductVariantId == productVariantId);

            if (item == null)
            {
                TempData["Error"] =
                    "Không tìm thấy sản phẩm trong giỏ hàng.";

                return RedirectToAction(nameof(Index));
            }

            if (quantity <= 0)
            {
                TempData["Error"] =
                    "Số lượng phải lớn hơn 0.";

                return RedirectToAction(nameof(Index));
            }

            var variant = await _context.ProductVariants
                .AsNoTracking()
                .FirstOrDefaultAsync(v =>
                    v.ProductVariantId == productVariantId &&
                    v.ProductId == item.ProductId);

            if (variant == null)
            {
                TempData["Error"] =
                    "Biến thể sản phẩm không còn tồn tại.";

                return RedirectToAction(nameof(Index));
            }

            if (quantity > variant.StockQuantity)
            {
                TempData["Error"] =
                    $"Sản phẩm chỉ còn " +
                    $"{variant.StockQuantity} trong kho.";

                return RedirectToAction(nameof(Index));
            }

            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.ProductId == item.ProductId);

            if (product == null)
            {
                TempData["Error"] =
                    "Sản phẩm không còn tồn tại.";

                return RedirectToAction(nameof(Index));
            }

            item.Quantity = quantity;
            item.Price = product.Price;
            item.ProductName = product.ProductName;
            item.ImageUrl = product.ImageUrl;
            item.Size = variant.Size;
            item.Color = variant.Color;

            SaveCart(cart);

            TempData["Success"] =
                "Đã cập nhật số lượng sản phẩm.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 4. XÓA MỘT BIẾN THỂ
        // POST: /Cart/Remove
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productVariantId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.ProductVariantId == productVariantId);

            if (item == null)
            {
                TempData["Error"] =
                    "Không tìm thấy sản phẩm cần xóa.";

                return RedirectToAction(nameof(Index));
            }

            cart.Remove(item);

            SaveCart(cart);

            TempData["Success"] =
                "Đã xóa sản phẩm khỏi giỏ hàng.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 5. XÓA TOÀN BỘ GIỎ HÀNG
        // POST: /Cart/Clear
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartSessionKey);

            TempData["Success"] =
                "Đã xóa toàn bộ giỏ hàng.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 6. KIỂM TRA TRƯỚC KHI ĐẶT HÀNG
        // POST: /Cart/ValidateCheckout
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ValidateCheckout()
        {
            // Lấy giỏ hàng từ Session
            var cart = GetCart();

            // Gọi CartValidationService
            var result = await _cartValidationService
                .ValidateAsync(cart);

            // Giỏ hàng không hợp lệ
            if (!result.IsValid)
            {
                TempData["Error"] = result.Message;

                return RedirectToAction(nameof(Index));
            }

            // Lưu lại giá và thông tin mới nhất
            SaveCart(result.Items);

            TempData["Success"] =
                "Giỏ hàng hợp lệ. Sẵn sàng đặt hàng.";

            // Chưa tạo đơn hàng hoặc trừ tồn kho
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 7. LẤY GIỎ HÀNG TỪ SESSION
        // ==========================================
        private List<CartItemVM> GetCart()
        {
            var json = HttpContext.Session
                .GetString(CartSessionKey);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<CartItemVM>();
            }

            try
            {
                return JsonSerializer
                    .Deserialize<List<CartItemVM>>(json)
                    ?? new List<CartItemVM>();
            }
            catch (JsonException)
            {
                // Dữ liệu Session không hợp lệ
                HttpContext.Session.Remove(CartSessionKey);

                return new List<CartItemVM>();
            }
        }

        // ==========================================
        // 8. LƯU GIỎ HÀNG VÀO SESSION
        // ==========================================
        private void SaveCart(List<CartItemVM> cart)
        {
            var json = JsonSerializer.Serialize(cart);

            HttpContext.Session.SetString(
                CartSessionKey,
                json);
        }
    }
}
