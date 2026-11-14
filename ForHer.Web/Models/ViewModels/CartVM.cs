namespace ForHer.Web.Models.ViewModels;

/// <summary>
/// Món hàng trong giỏ hàng
/// </summary>
public class CartItemVM
{
    public int ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = "/images/product-1.png";
    public string Size { get; set; } = "M";
    public string ColorName { get; set; } = "Hồng pastel";
    public string ColorHex { get; set; } = "#F3A6B2";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;

    // Thành tiền cho từng món
    public decimal LineTotal => UnitPrice * Quantity;
}

/// <summary>
/// Thông tin toàn bộ Giỏ hàng
/// </summary>
public class CartVM
{
    public List<CartItemVM> Items { get; set; } = new();

    // Tổng số lượng sản phẩm trong giỏ
    public int TotalQuantity => Items.Sum(i => i.Quantity);

    // Tiền hàng tạm tính
    public decimal SubTotal => Items.Sum(i => i.LineTotal);

    // Phí ship: Miễn phí nếu đơn >= 500.000đ theo chính sách For Her, ngược lại là 30.000đ
    public decimal ShippingFee => SubTotal >= 500000 || SubTotal == 0 ? 0 : 30000;

    // Tổng tiền khách phải trả
    public decimal GrandTotal => SubTotal + ShippingFee;

    // Kiểm tra đủ điều kiện Freeship chưa
    public bool IsFreeShipping => SubTotal >= 500000;

    // Số tiền cần mua thêm để được Freeship
    public decimal AmountNeededForFreeShipping => IsFreeShipping ? 0 : (500000 - SubTotal);
}
