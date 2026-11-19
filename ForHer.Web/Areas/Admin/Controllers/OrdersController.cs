using ForHer.Web.Areas.Admin.Models;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForHer.Web.Areas.Admin.Controllers;

// Quản trị Đơn hàng: xem danh sách, chi tiết, xác nhận/hủy và cập nhật trạng thái
[Area("Admin")]
[Authorize(Roles = "Admin,Staff")]
public class OrdersController : Controller
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    // GET: /Admin/Orders
    public async Task<IActionResult> Index(
        string? q, 
        string? status, 
        string? showroom, 
        string? paymentMethod, 
        DateTime? fromDate, 
        DateTime? toDate, 
        int page = 1)
    {
        var orders = await _orders.GetOrdersAsync(q, status, fromDate, toDate, showroom, paymentMethod);

        // Thống kê trên toàn bộ đơn hàng (không phụ thuộc bộ lọc)
        var all = status is null && q is null && fromDate is null && toDate is null && showroom is null && paymentMethod is null
            ? orders
            : await _orders.GetOrdersAsync(null, null, null, null, null, null);

        if (page < 1) page = 1;

        var vm = new OrderListVM
        {
            Keyword = q,
            Status = status,
            Showroom = showroom,
            PaymentMethod = paymentMethod,
            FromDate = fromDate,
            ToDate = toDate,
            Page = page,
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

        var histories = order.StatusHistories.OrderBy(h => h.CreatedAt).ToList();
        var historyVms = histories.Select((h, idx) => new OrderStatusHistoryItemVM
        {
            Status = h.Status,
            Title = $"Mốc xử lý: {h.Status}",
            Description = !string.IsNullOrWhiteSpace(h.Note) ? h.Note : "Ghi nhận trạng thái hệ thống",
            PerformedBy = "Quản trị viên",
            Timestamp = h.CreatedAt,
            IsCurrent = (idx == histories.Count - 1),
            BadgeClass = h.Status switch
            {
                "Chờ xác nhận" => "bg-warning text-dark",
                "Đang xử lý" => "bg-primary",
                "Đang giao" => "bg-info text-dark",
                "Hoàn thành" => "bg-success",
                "Đã hủy" => "bg-danger",
                _ => "bg-secondary"
            },
            IconClass = h.Status switch
            {
                "Chờ xác nhận" => "bi-clock-history",
                "Đang xử lý" => "bi-box-seam",
                "Đang giao" => "bi-truck",
                "Hoàn thành" => "bi-check2-circle",
                "Đã hủy" => "bi-x-circle",
                _ => "bi-info-circle"
            }
        }).ToList();

        var vm = new OrderDetailAdminVM
        {
            Order = order,
            History = histories,
            StatusHistories = historyVms,
            AllowedNextStatuses = _orders.GetAllowedNextStatuses(order.Status).ToList()
        };

        return View(vm);
    }

    // POST: /Admin/Orders/UpdateStatus/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string newStatus, string? processNote)
    {
        // Theo SRS Table 7 & BR-17: Chỉ Quản lý (Manager/Admin) mới có quyền Hủy đơn hàng và kích hoạt hoàn kho
        if (newStatus == "Đã hủy" && !User.IsInRole("Admin"))
        {
            TempData["Error"] = "Thao tác bị từ chối: Theo quy định SRS (QT3.5 & BR-17), chỉ Quản lý (Manager) mới có quyền Hủy đơn hàng và hoàn tồn kho.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var (success, error) = await _orders.UpdateStatusAsync(id, newStatus, processNote);

        if (success)
            TempData["Success"] = $"Đã chuyển đơn hàng sang trạng thái \"{newStatus}\".";
        else
            TempData["Error"] = error;

        return RedirectToAction(nameof(Details), new { id });
    }

    // POST: /Admin/Orders/QuickConfirm/5 (Xác nhận nhanh từ bảng danh sách)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickConfirm(int id)
    {
        var (success, error) = await _orders.UpdateStatusAsync(id, "Đang xử lý", "Xác nhận đơn nhanh từ danh sách.");

        if (success)
            TempData["Success"] = "Đã xác nhận đơn hàng thành công (đã trừ tồn kho showroom tương ứng).";
        else
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Orders/QuickCancel/5 (Hủy nhanh từ bảng danh sách - Độc quyền Quản lý)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickCancel(int id, string? reason)
    {
        // Theo SRS Table 7 & BR-17: Nhân viên xử lý đơn không có quyền Hủy đơn hàng
        if (!User.IsInRole("Admin"))
        {
            TempData["Error"] = "Thao tác bị từ chối: Chỉ Quản lý (Manager) mới có quyền Hủy đơn hàng theo quy định BR-17.";
            return RedirectToAction(nameof(Index));
        }

        var note = string.IsNullOrWhiteSpace(reason) ? "Hủy đơn nhanh từ danh sách." : $"Hủy đơn: {reason.Trim()}";
        var (success, error) = await _orders.UpdateStatusAsync(id, "Đã hủy", note);

        if (success)
            TempData["Success"] = "Đã hủy đơn hàng thành công (nếu đã trừ kho thì đã hoàn trả lại tồn kho).";
        else
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Orders/Print/5 (Trang in hóa đơn / phiếu giao hàng)
    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var order = await _orders.GetOrderDetailAsync(id);
        if (order is null)
            return NotFound();

        return View(order);
    }
}
