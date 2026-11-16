using ForHer.Web.Models;

namespace ForHer.Web.Areas.Admin.Models;

// Dữ liệu trang danh sách đơn hàng (kèm bộ lọc và thống kê)
public class OrderListVM
{
    public string? Keyword { get; set; }
    public string? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public List<Order> Orders { get; set; } = new();

    // Thống kê nhanh
    public int TotalOrders { get; set; }
    public int PendingCount { get; set; }      // Chờ xác nhận
    public int ProcessingCount { get; set; }   // Đang xử lý
    public int ShippingCount { get; set; }     // Đang giao
    public int CompletedCount { get; set; }    // Hoàn thành
    public int CancelledCount { get; set; }    // Đã hủy
    public decimal Revenue { get; set; }       // Doanh thu (không tính đơn hủy)

    public List<string> AllStatuses { get; set; } = new()
    {
        "Chờ xác nhận", "Đang xử lý", "Đang giao", "Hoàn thành", "Đã hủy"
    };
}

// Dữ liệu trang chi tiết đơn hàng
public class OrderDetailAdminVM
{
    public Order Order { get; set; } = new();
    public List<OrderStatusHistory> History { get; set; } = new();
    public List<string> AllowedNextStatuses { get; set; } = new();
}
