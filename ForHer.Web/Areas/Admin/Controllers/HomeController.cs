using ForHer.Web.Areas.Admin.Models;
using ForHer.Web.Data;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Areas.Admin.Controllers;

// Trang tổng quan khu quản trị & Báo cáo doanh thu
[Area("Admin")]
[Authorize(Roles = "Admin,Staff")]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IProductService _products;
    private readonly ICategoryService _categories;

    public HomeController(ApplicationDbContext db, IProductService products, ICategoryService categories)
    {
        _db = db;
        _products = products;
        _categories = categories;
    }

    // GET: /Admin
    public async Task<IActionResult> Index()
    {
        var vm = new DashboardVM();

        // 1. Thống kê sản phẩm, danh mục, khách hàng
        vm.TotalProducts = await _products.CountAsync();
        vm.TotalCategories = await _categories.CountAsync();
        vm.TotalCustomers = await _db.Customers.CountAsync();
        vm.TotalStaffUsers = await _db.Users.CountAsync();

        // 2. Thống kê đơn hàng & trạng thái
        var orders = await _db.Orders
            .Include(o => o.Customer)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        vm.TotalOrders = orders.Count;
        vm.PendingOrdersCount = orders.Count(o => o.Status == "Chờ xác nhận");
        vm.ProcessingOrdersCount = orders.Count(o => o.Status == "Đang xử lý");
        vm.ShippingOrdersCount = orders.Count(o => o.Status == "Đang giao");
        vm.CompletedOrdersCount = orders.Count(o => o.Status == "Hoàn thành");
        vm.CancelledOrdersCount = orders.Count(o => o.Status == "Đã hủy");

        // 3. Doanh thu: chỉ tính các đơn hàng hợp lệ (không tính đơn hủy)
        var validOrders = orders.Where(o => o.Status != "Đã hủy").ToList();
        vm.TotalRevenue = validOrders.Sum(o => o.TotalAmount);

        var today = DateTime.Today;
        var startOfMonth = new DateTime(today.Year, today.Month, 1);

        vm.TodayRevenue = validOrders
            .Where(o => o.OrderDate.Date == today)
            .Sum(o => o.TotalAmount);

        vm.MonthRevenue = validOrders
            .Where(o => o.OrderDate >= startOfMonth)
            .Sum(o => o.TotalAmount);

        // 4. Biểu đồ doanh thu 7 ngày gần nhất
        for (int i = 6; i >= 0; i--)
        {
            var date = today.AddDays(-i);
            var dayRevenue = validOrders
                .Where(o => o.OrderDate.Date == date)
                .Sum(o => o.TotalAmount);

            vm.ChartDates.Add(date.ToString("dd/MM"));
            vm.ChartRevenues.Add(dayRevenue);
        }

        // 5. Đơn hàng gần nhất
        vm.RecentOrders = orders.Take(5).ToList();

        // 6. Sản phẩm mới nhất
        vm.LatestProducts = (await _products.GetAdminCatalogAsync(null, null)).Take(5).ToList();

        return View(vm);
    }
}
