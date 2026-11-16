using ForHer.Web.Models;

namespace ForHer.Web.Areas.Admin.Models;

// Dữ liệu trang danh sách đơn hàng (kèm bộ lọc và thống kê)
public class OrderListVM
{
    public string? Keyword { get; set; }
    public string? Status { get; set; }
    public string? Showroom { get; set; }
    public string? PaymentMethod { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalPages => (int)Math.Ceiling((double)Orders.Count / PageSize);
    public List<Order> PagedOrders => Orders.Skip((Page - 1) * PageSize).Take(PageSize).ToList();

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

// Mốc lịch sử xử lý đơn hàng hiển thị trong khu vực Timeline
public class OrderStatusHistoryItemVM
{
    public string Status { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = "Hệ thống";
    public DateTime Timestamp { get; set; }
    public string BadgeClass { get; set; } = "bg-secondary";
    public string IconClass { get; set; } = "bi-clock-history";
    public bool IsCurrent { get; set; }
}

// Dữ liệu trang chi tiết đơn hàng
public class OrderDetailAdminVM
{
    public Order Order { get; set; } = new();
    public List<OrderStatusHistory> History { get; set; } = new();
    public List<OrderStatusHistoryItemVM> StatusHistories { get; set; } = new();
    public List<string> AllowedNextStatuses { get; set; } = new();
}
