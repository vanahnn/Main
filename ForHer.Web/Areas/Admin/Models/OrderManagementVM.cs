using ForHer.Web.Models;

namespace ForHer.Web.Areas.Admin.Models;

/// <summary>
/// ViewModel bộ lọc và danh sách đơn hàng dành cho trang Quản lý đơn hàng (Admin OMS)
/// </summary>
public class OrderListFilterVM
{
    // Bộ lọc tìm kiếm
    public string? Keyword { get; set; }
    public string? Status { get; set; }
    public string? DeliveryType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    // Thống kê nhanh theo trạng thái
    public int TotalOrders { get; set; }
    public int PendingCount { get; set; }
    public int ProcessingCount { get; set; }
    public int ShippingCount { get; set; }
    public int CompletedCount { get; set; }
    public int CancelledCount { get; set; }
    public decimal TotalRevenue { get; set; }

    // Danh sách đơn hàng sau khi lọc
    public List<Order> Orders { get; set; } = new();

    // Danh sách các trạng thái chuẩn trong hệ thống OMS
    public static readonly List<string> AllStatuses = new()
    {
        "Chờ xác nhận",
        "Đã xác nhận",
        "Đang xử lý",
        "Đang giao",
        "Hoàn thành",
        "Đã hủy"
    };
}

/// <summary>
/// Mốc lịch sử xử lý đơn hàng hiển thị trong khu vực Lịch sử xử lý
/// </summary>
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

/// <summary>
/// ViewModel trang Chi tiết đơn hàng trong khu vực Admin
/// </summary>
public class OrderDetailAdminVM
{
    public Order Order { get; set; } = new();
    public List<OrderStatusHistoryItemVM> StatusHistories { get; set; } = new();
    public List<string> AllowedNextStatuses { get; set; } = new();
}
