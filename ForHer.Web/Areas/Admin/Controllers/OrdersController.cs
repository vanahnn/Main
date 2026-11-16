using ForHer.Web.Areas.Admin.Models;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForHer.Web.Areas.Admin.Controllers;

// Quản trị Đơn hàng: xem danh sách, chi tiết, xác nhận/hủy và cập nhật trạng thái
[Area("Admin")]
[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    // GET: /Admin/Orders
    public async Task<IActionResult> Index(string? q, string? status, DateTime? fromDate, DateTime? toDate)
    {
        var orders = await _orders.GetOrdersAsync(q, status, fromDate, toDate);

        // Thống kê trên toàn bộ đơn hàng (không phụ thuộc bộ lọc)
        var all = status is null && q is null && fromDate is null && toDate is null
            ? orders
            : await _orders.GetOrdersAsync(null, null, null, null);

        var vm = new OrderListVM
        {
            Keyword = q,
            Status = status,
            FromDate = fromDate,
            ToDate = toDate,
            Orders = orders,
            TotalOrders = all.Count,
            PendingCount = all.Count(o => o.Status == "Chờ xác nhận"),
            ProcessingCount = all.Count(o => o.Status == "Đang xử lý"),
            ShippingCount = all.Count(o => o.Status == "Đang giao"),
            CompletedCount = all.Count(o => o.Status == "Hoàn thành"),
            CancelledCount = all.Count(o => o.Status == "Đã hủy"),
            Revenue = all.Where(o => o.Status != "Đã hủy").Sum(o => o.TotalAmount)
        };

        return View(vm);
    }

    // GET: /Admin/Orders/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orders.GetOrderDetailAsync(id);
        if (order is null)
            return NotFound();

        var vm = new OrderDetailAdminVM
        {
            Order = order,
            History = order.StatusHistories.OrderBy(h => h.CreatedAt).ToList(),
            AllowedNextStatuses = _orders.GetAllowedNextStatuses(order.Status).ToList()
        };

        return View(vm);
    }

    // POST: /Admin/Orders/UpdateStatus/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string newStatus, string? processNote)
    {
        var (success, error) = await _orders.UpdateStatusAsync(id, newStatus, processNote);

        if (success)
            TempData["Success"] = $"Đã chuyển đơn hàng sang trạng thái \"{newStatus}\".";
        else
            TempData["Error"] = error;

        return RedirectToAction(nameof(Details), new { id });
    }
}
