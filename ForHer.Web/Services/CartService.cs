using System.Text.Json;
using ForHer.Web.Data;
using ForHer.Web.Models;
using ForHer.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Services;

public class CartService : ICartService
{
    private const string CartSessionKey = "ForHer_ShoppingCart_Session";
    private const string CartDbTokenKey = "ForHer_CartDbToken";
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IProductService _productService;
    private readonly ApplicationDbContext _dbContext;

    public CartService(
        IHttpContextAccessor httpContextAccessor,
        IProductService productService,
        ApplicationDbContext dbContext)
    {
        _httpContextAccessor = httpContextAccessor;
        _productService = productService;
        _dbContext = dbContext;
    }

    private ISession Session => _httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("Session is not available.");

    private string GetOrCreateCartToken()
    {
        var token = Session.GetString(CartDbTokenKey);
        if (string.IsNullOrWhiteSpace(token))
        {
            token = Session.Id;
            if (string.IsNullOrWhiteSpace(token))
                token = Guid.NewGuid().ToString("N");
            Session.SetString(CartDbTokenKey, token);
        }
        return token;
    }

    public CartVM GetCart()
    {
        var json = Session.GetString(CartSessionKey);
        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                var sessionCart = JsonSerializer.Deserialize<CartVM>(json);
                if (sessionCart != null && sessionCart.Items.Count > 0)
                    return sessionCart;
            }
            catch
            {
                // Bỏ qua lỗi đọc JSON để tải lại từ CSDL
            }
        }

        // Khôi phục từ bảng Carts & CartDetails trong CSDL nếu có
        try
        {
            var token = GetOrCreateCartToken();
            var dbCart = _dbContext.Carts
                .Include(c => c.CartDetails)
                    .ThenInclude(d => d.Product)
                        .ThenInclude(p => p!.Images)
                .AsNoTracking()
                .FirstOrDefault(c => c.SessionKey == token);

            if (dbCart != null && dbCart.CartDetails.Count > 0)
            {
                var vm = new CartVM();
                foreach (var detail in dbCart.CartDetails)
                {
                    var prod = detail.Product;
                    var imgUrl = prod?.Images.OrderByDescending(i => i.IsPrimary).FirstOrDefault()?.ImageUrl
                                 ?? $"/images/product-{detail.ProductId}.png";
                    vm.Items.Add(new CartItemVM
                    {
                        ProductId = detail.ProductId,
                        Sku = prod?.Sku ?? $"SP-{detail.ProductId:D4}",
                        ProductName = prod?.Name ?? "Sản phẩm For Her",
                        ImageUrl = imgUrl,
                        Size = detail.Size,
                        ColorName = detail.ColorName,
                        ColorHex = "#A6211A",
                        UnitPrice = detail.UnitPrice,
                        Quantity = detail.Quantity
                    });
                }
                SaveSessionOnly(vm);
                return vm;
            }
        }
        catch
        {
            // An toàn nếu DB chưa sẵn sàng
        }

        return new CartVM();
    }

    private void SaveSessionOnly(CartVM cart)
    {
        var json = JsonSerializer.Serialize(cart);
        Session.SetString(CartSessionKey, json);
    }

    private void SaveCart(CartVM cart)
    {
        SaveSessionOnly(cart);
        SyncCartToDatabase(cart);
    }

    private void SyncCartToDatabase(CartVM cartVm)
    {
        try
        {
            var token = GetOrCreateCartToken();
            var dbCart = _dbContext.Carts
                .Include(c => c.CartDetails)
                .FirstOrDefault(c => c.SessionKey == token);

            if (cartVm.Items.Count == 0)
            {
                if (dbCart != null)
                {
                    _dbContext.CartDetails.RemoveRange(dbCart.CartDetails);
                    dbCart.UpdatedAt = DateTime.Now;
                    _dbContext.SaveChanges();
                }
                return;
            }

            if (dbCart == null)
            {
                dbCart = new Cart
                {
                    SessionKey = token,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _dbContext.Carts.Add(dbCart);
                _dbContext.SaveChanges();
            }
            else
            {
                _dbContext.CartDetails.RemoveRange(dbCart.CartDetails);
                dbCart.UpdatedAt = DateTime.Now;
            }

            foreach (var item in cartVm.Items)
            {
                var productExists = _dbContext.Products.Any(p => p.Id == item.ProductId);
                if (!productExists) continue;

                _dbContext.CartDetails.Add(new CartDetail
                {
                    CartId = dbCart.Id,
                    ProductId = item.ProductId,
                    Size = item.Size,
                    ColorName = item.ColorName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    CreatedAt = DateTime.Now
                });
            }

            _dbContext.SaveChanges();
        }
        catch
        {
            // Giữ giỏ hàng hoạt động ổn định qua Session ngay cả khi kết nối CSDL gián đoạn
        }
    }

    public async Task AddItemAsync(int productId, string size, string colorName, int quantity = 1)
    {
        if (quantity <= 0) quantity = 1;
        var cart = GetCart();

        size = string.IsNullOrWhiteSpace(size) ? "M" : size.Trim();
        colorName = string.IsNullOrWhiteSpace(colorName) ? "" : colorName.Trim();

        string productName = "Sản phẩm thời trang For Her";
        string sku = $"SP-{productId:D4}";
        decimal price = 950000;
        string imageUrl = $"/images/product-{productId}.png";
        string colorHex = "#F3A6B2";

        try
        {
            var product = await _productService.GetDetailsAsync(productId);
            if (product != null)
            {
                productName = product.Name;
                sku = product.Sku;
                price = product.Price;

                if (product.Images != null && product.Images.Count > 0)
                {
                    var primary = product.Images.FirstOrDefault(img => img.IsPrimary) ?? product.Images.First();
                    imageUrl = primary.ImageUrl;
                }

                // Tự động chuẩn hóa Size & Màu sắc khớp chính xác với biến thể có sẵn trong CSDL
                // (Tránh lỗi không tìm thấy biến thể "Hồng pastel" khi Admin xác nhận đơn trừ tồn kho)
                if (product.Variants != null && product.Variants.Count > 0)
                {
                    var exactVariant = product.Variants.FirstOrDefault(v =>
                        v.Size.Equals(size, StringComparison.OrdinalIgnoreCase) &&
                        v.ColorName.Equals(colorName, StringComparison.OrdinalIgnoreCase));

                    if (exactVariant == null)
                    {
                        exactVariant = product.Variants.FirstOrDefault(v =>
                            v.Size.Equals(size, StringComparison.OrdinalIgnoreCase))
                            ?? product.Variants.First();
                    }

                    size = exactVariant.Size;
                    colorName = exactVariant.ColorName;
                    if (!string.IsNullOrWhiteSpace(exactVariant.ColorHex))
                    {
                        colorHex = exactVariant.ColorHex;
                    }
                }
            }
        }
        catch
        {
            // Fallback sang thông tin mặc định nếu có ngoại lệ
        }

        if (string.IsNullOrWhiteSpace(colorName))
        {
            colorName = "Hồng pastel";
        }

        // Kiểm tra xem sản phẩm cùng Size & Màu (sau khi đã chuẩn hóa) đã có trong giỏ chưa
        var existingItem = cart.Items.FirstOrDefault(i =>
            i.ProductId == productId &&
            i.Size.Equals(size, StringComparison.OrdinalIgnoreCase) &&
            i.ColorName.Equals(colorName, StringComparison.OrdinalIgnoreCase));

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            cart.Items.Add(new CartItemVM
            {
                ProductId = productId,
                Sku = sku,
                ProductName = productName,
                ImageUrl = imageUrl,
                Size = size,
                ColorName = colorName,
                ColorHex = colorHex,
                UnitPrice = price,
                Quantity = quantity
            });
        }

        SaveCart(cart);
    }

    public void UpdateQuantity(int productId, string size, string colorName, int quantity)
    {
        var cart = GetCart();
        var item = cart.Items.FirstOrDefault(i =>
            i.ProductId == productId &&
            i.Size.Equals(size, StringComparison.OrdinalIgnoreCase) &&
            i.ColorName.Equals(colorName, StringComparison.OrdinalIgnoreCase));

        if (item != null)
        {
            if (quantity <= 0)
            {
                cart.Items.Remove(item);
            }
            else
            {
                // Kiểm tra giới hạn tồn kho từ database (theo biến thể hoặc sản phẩm)
                try
                {
                    var variant = _dbContext.ProductVariants
                        .FirstOrDefault(v => v.ProductId == productId &&
                            v.Size.ToLower() == size.ToLower() &&
                            v.ColorName.ToLower() == colorName.ToLower());

                    int availableStock = 999;
                    if (variant != null)
                    {
                        availableStock = variant.StockQ3 > 0 ? variant.StockQ3 : (variant.TotalStock > 0 ? variant.TotalStock : 0);
                    }
                    else
                    {
                        var prod = _dbContext.Products.FirstOrDefault(p => p.Id == productId);
                        if (prod != null)
                        {
                            availableStock = prod.StockQ3 > 0 ? prod.StockQ3 : (prod.TotalStock > 0 ? prod.TotalStock : 0);
                        }
                    }

                    if (availableStock > 0 && quantity > availableStock)
                    {
                        quantity = availableStock;
                    }
                }
                catch
                {
                    // An toàn nếu DB chưa sẵn sàng
                }

                item.Quantity = quantity;
            }
            SaveCart(cart);
        }
    }

    public void RemoveItem(int productId, string size, string colorName)
    {
        var cart = GetCart();
        var item = cart.Items.FirstOrDefault(i =>
            i.ProductId == productId &&
            i.Size.Equals(size, StringComparison.OrdinalIgnoreCase) &&
            i.ColorName.Equals(colorName, StringComparison.OrdinalIgnoreCase));

        if (item != null)
        {
            cart.Items.Remove(item);
            SaveCart(cart);
        }
    }

    public void ClearCart()
    {
        Session.Remove(CartSessionKey);
        SyncCartToDatabase(new CartVM());
    }

    public int GetCartCount()
    {
        return GetCart().TotalQuantity;
    }
}
