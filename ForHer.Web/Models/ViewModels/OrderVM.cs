namespace ForHer.Web.Models.ViewModels;

// Một dòng sản phẩm trong đơn hàng (Snapshot đơn giá tại thời điểm đặt)
public class OrderItemVM
{
    public int ProductId { get; set; }
    public string Sku { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string ImageUrl { get; set; } = "/images/product-1.png";
    public string Color { get; set; } = "";
    public string Size { get; set; } = "M";
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
    public string UnitPriceText => Format(UnitPrice);
    public string LineTotalText => Format(LineTotal);

    private static string Format(decimal v) =>
        v.ToString("N0", new System.Globalization.CultureInfo("vi-VN")) + " ₫";
}

// Dữ liệu 1 đơn hàng trên hệ thống quản trị OMS
public class OrderVM
{
    public string OrderCode { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string AddressLine { get; set; } = "";
    public string Ward { get; set; } = "";
    public string District { get; set; } = "";
    public string Province { get; set; } = "TP. Hồ Chí Minh";
    public string BranchName { get; set; } = "Showroom Quận 3";
    public string PaymentMethod { get; set; } = "COD"; // COD hoặc MoMo QR
    public string PaymentStatus { get; set; } = "Chưa thu tiền";
    public string Status { get; set; } = "Chờ xác nhận";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string Note { get; set; } = "";
    public List<OrderItemVM> Items { get; set; } = new();

    public string FullAddress => $"{AddressLine}, {Ward}, {District}, {Province}";

    public decimal SubTotal => Items.Sum(i => i.LineTotal);
    // Miễn phí vận chuyển cho đơn từ 500.000 ₫, dưới 500.000 ₫ phí 30.000 ₫
    public decimal ShippingFee => SubTotal >= 500000 ? 0 : 30000;
    public decimal TotalAmount => SubTotal + ShippingFee;

    public string SubTotalText => Format(SubTotal);
    public string ShippingFeeText => ShippingFee == 0 ? "Miễn phí (0 ₫)" : Format(ShippingFee);
    public string TotalAmountText => Format(TotalAmount);
    public string CreatedAtText => CreatedAt.ToString("dd/MM/yyyy HH:mm");

    // Lớp CSS hiển thị màu sắc trạng thái đơn hàng
    public string StatusBadgeClass => Status switch
    {
        "Chờ xác nhận" => "badge-status-pending",
        "Đã xác nhận"  => "badge-status-confirmed",
        "Đang chuẩn bị"=> "badge-status-packing",
        "Đang giao"    => "badge-status-shipping",
        "Hoàn thành"   => "badge-status-completed",
        "Đã hủy"       => "badge-status-cancelled",
        _              => "badge-status-pending"
    };

    private static string Format(decimal v) =>
        v.ToString("N0", new System.Globalization.CultureInfo("vi-VN")) + " ₫";
}

// Dữ liệu tổng hợp cho trang Dashboard Quản trị Admin
public class AdminDashboardVM
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int TotalProducts { get; set; }
    public int LowStockCount { get; set; }
    public List<OrderVM> RecentOrders { get; set; } = new();
    public List<ProductVM> LowStockProducts { get; set; } = new();
    public List<CategoryVM> Categories { get; set; } = new();

    public string TotalRevenueText =>
        TotalRevenue.ToString("N0", new System.Globalization.CultureInfo("vi-VN")) + " ₫";
}
