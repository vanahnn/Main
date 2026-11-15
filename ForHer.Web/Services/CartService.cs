using System.Text.Json;
using ForHer.Web.Data;
using ForHer.Web.Models;
using ForHer.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Services;

public class CartService : ICartService
{
    private const string CartSessionKey = "ForHer_ShoppingCart_Session";
    private const string CartTokenKey = "ForHer_ShoppingCart_Token";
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
        var token = Session.GetString(CartTokenKey);
        if (!string.IsNullOrWhiteSpace(token))
            return token;

        token = Guid.NewGuid().ToString("N");
        Session.SetString(CartTokenKey, token);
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
                // Tiếp tục kiểm tra trong CSDL nếu chuỗi JSON lỗi
            }
        }

        // Đồng bộ ngược từ bảng Carts & CartDetails trong CSDL nếu có
        try
        {
            var token = Session.GetString(CartTokenKey);
            if (!string.IsNullOrWhiteSpace(token))
            {
                var dbCart = _dbContext.Carts
                    .Include(c => c.CartDetails)
                        .ThenInclude(d => d.Product!)
                            .ThenInclude(p => p.Images)
                    .FirstOrDefault(c => c.SessionKey == token);

                if (dbCart != null && dbCart.CartDetails.Count > 0)
                {
                    var vm = new CartVM();
                    foreach (var d in dbCart.CartDetails)
                    {
                        var img = d.Product?.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl
                                  ?? d.Product?.Images.FirstOrDefault()?.ImageUrl
                                  ?? $"/images/product-{d.ProductId}.png";

                        vm.Items.Add(new CartItemVM
                        {
                            ProductId = d.ProductId,
                            Sku = d.Product?.Sku ?? $"SP-{d.ProductId:D2}",
                            ProductName = d.Product?.Name ?? "Sản phẩm thời trang For Her",
                            ImageUrl = img,
                            Size = d.Size,
                            ColorName = d.ColorName,
                            UnitPrice = d.UnitPrice,
                            Quantity = d.Quantity
                        });
                    }

                    SaveCartToSession(vm);
                    return vm;
                }
            }
        }
        catch
        {
            // Bỏ qua nếu CSDL chưa khởi tạo
        }

        return new CartVM();
    }

    private void SaveCartToSession(CartVM cart)
    {
        var json = JsonSerializer.Serialize(cart);
        Session.SetString(CartSessionKey, json);
    }

    // Đồng bộ trực tiếp giỏ hàng xuống bảng Carts và CartDetails trong SQL Server
    private void SyncCartToDatabase(CartVM cart)
    {
        try
        {
            var token = GetOrCreateCartToken();
            var dbCart = _dbContext.Carts
                .Include(c => c.CartDetails)
                .FirstOrDefault(c => c.SessionKey == token);

            if (cart.Items.Count == 0)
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

            _dbContext.CartDetails.RemoveRange(dbCart.CartDetails);

            foreach (var item in cart.Items)
            {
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

            dbCart.UpdatedAt = DateTime.Now;
            _dbContext.SaveChanges();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Cart DB Sync Notice] {ex.Message}");
        }
    }

    public async Task AddItemAsync(int productId, string size, string colorName, int quantity = 1)
    {
        if (quantity <= 0) quantity = 1;
        var cart = GetCart();

        // Chuẩn hóa size và màu
        size = string.IsNullOrWhiteSpace(size) ? "M" : size.Trim();
        colorName = string.IsNullOrWhiteSpace(colorName) ? "Hồng pastel" : colorName.Trim();

        // Tìm xem sản phẩm có cùng size và màu đã có trong giỏ chưa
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
            string productName = "Sản phẩm thời trang For Her";
            string sku = $"SP-{productId}";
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

                    if (product.Variants != null)
                    {
                        var variant = product.Variants.FirstOrDefault(v => v.ColorName.Equals(colorName, StringComparison.OrdinalIgnoreCase));
                        if (variant != null && !string.IsNullOrWhiteSpace(variant.ColorHex))
                        {
                            colorHex = variant.ColorHex;
                        }
                    }
                }
                else
                {
                    var mock = MockData.Products.FirstOrDefault(p => p.Id == productId);
                    if (mock != null)
                    {
                        productName = mock.Name;
                        sku = $"SP-{productId:D2}";
                        price = mock.Price;
                        imageUrl = mock.ImageUrl;
                        var col = mock.Colors.FirstOrDefault(c => c.Name.Equals(colorName, StringComparison.OrdinalIgnoreCase));
                        if (col != null) colorHex = col.Hex;
                    }
                }
            }
            catch
            {
                var mock = MockData.Products.FirstOrDefault(p => p.Id == productId);
                if (mock != null)
                {
                    productName = mock.Name;
                    sku = $"SP-{productId:D2}";
                    price = mock.Price;
                    imageUrl = mock.ImageUrl;
                }
            }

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

        SaveCartToSession(cart);
        SyncCartToDatabase(cart);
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
                item.Quantity = quantity;
            }
            SaveCartToSession(cart);
            SyncCartToDatabase(cart);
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
            SaveCartToSession(cart);
            SyncCartToDatabase(cart);
        }
    }

    public void ClearCart()
    {
        var emptyCart = new CartVM();
        SyncCartToDatabase(emptyCart);
        Session.Remove(CartSessionKey);
    }

    public int GetCartCount()
    {
        return GetCart().TotalQuantity;
    }
}
