using System.Text.Json;
using ForHer.Web.Models.ViewModels;

namespace ForHer.Web.Services;

public class CartService : ICartService
{
    private const string CartSessionKey = "ForHer_ShoppingCart_Session";
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IProductService _productService;

    public CartService(IHttpContextAccessor httpContextAccessor, IProductService productService)
    {
        _httpContextAccessor = httpContextAccessor;
        _productService = productService;
    }

    private ISession Session => _httpContextAccessor.HttpContext?.Session 
        ?? throw new InvalidOperationException("Session is not available.");

    public CartVM GetCart()
    {
        var json = Session.GetString(CartSessionKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new CartVM();
        }

        try
        {
            return JsonSerializer.Deserialize<CartVM>(json) ?? new CartVM();
        }
        catch
        {
            return new CartVM();
        }
    }

    private void SaveCart(CartVM cart)
    {
        var json = JsonSerializer.Serialize(cart);
        Session.SetString(CartSessionKey, json);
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
            // Lấy thông tin sản phẩm từ Service hoặc MockData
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
    }

    public int GetCartCount()
    {
        return GetCart().TotalQuantity;
    }
}
