using ForHer.Web.Models;

namespace ForHer.Web.Areas.Admin.Models;

public class DashboardVM
{
    // Thống kê tài chính & đơn hàng
    public decimal TotalRevenue { get; set; }
    public decimal TodayRevenue { get; set; }
    public decimal MonthRevenue { get; set; }
    public int TotalOrders { get; set; }
    
    // Đếm theo trạng thái đơn
    public int PendingOrdersCount { get; set; }
    public int ProcessingOrdersCount { get; set; }
    public int ShippingOrdersCount { get; set; }
    public int CompletedOrdersCount { get; set; }
    public int CancelledOrdersCount { get; set; }

    // Thống kê danh mục & sản phẩm & khách hàng
    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalStaffUsers { get; set; }

    // Dữ liệu biểu đồ doanh thu 7 ngày gần nhất
    public List<string> ChartDates { get; set; } = new();
    public List<decimal> ChartRevenues { get; set; } = new();

    // Biểu đồ tổng quan lấy từ đơn hàng thực tế
    public List<string> MonthChartLabels { get; set; } = new();
    public List<decimal> MonthChartRevenues { get; set; } = new();
    public List<string> BestSellerNames { get; set; } = new();
    public List<int> BestSellerQuantities { get; set; } = new();
    public List<string> ShowroomNames { get; set; } = new();
    public List<decimal> ShowroomRevenues { get; set; } = new();

    // Danh sách đơn hàng mới nhất cần chú ý
    public List<Order> RecentOrders { get; set; } = new();

    // Top sản phẩm mới nhất
    public List<Product> LatestProducts { get; set; } = new();
}
