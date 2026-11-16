using ForHer.Web.Areas.Admin.Models;
using ForHer.Web.Data;
using ForHer.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Areas.Admin.Controllers;

/// <summary>
/// Quản lý đơn hàng trong khu vực Admin (OMS)
/// </summary>
[Area("Admin")]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _dbContext;

    public OrdersController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // =========================================================
    // 1. DANH SÁCH ĐƠN HÀNG & BỘ LỌC (MÃ / NGÀY / TRẠNG THÁI)
    // GET: /Admin/Orders
    // =========================================================
    [HttpGet]
    public async Task<IActionResult> Index(
        string? keyword,
        string? status,
        string? deliveryType,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var allOrdersQuery = _dbContext.Orders
            .Include(o => o.OrderDetails)
            .Include(o => o.Customer)
            .AsNoTracking();

        // Thống kê tổng quan trên toàn bộ đơn hàng
        var allOrders = await allOrdersQuery.ToListAsync();

        var filterVm = new OrderListFilterVM
        {
            Keyword = keyword,
            Status = status,
            DeliveryType = deliveryType,
            FromDate = fromDate,
            ToDate = toDate,
            TotalOrders = allOrders.Count,
            PendingCount = allOrders.Count(o => o.Status == "Chờ xác nhận"),
            ProcessingCount = allOrders.Count(o => o.Status == "Đã xác nhận" || o.Status == "Đang xử lý"),
            ShippingCount = allOrders.Count(o => o.Status == "Đang giao"),
            CompletedCount = allOrders.Count(o => o.Status == "Hoàn thành"),
            CancelledCount = allOrders.Count(o => o.Status == "Đã hủy"),
            TotalRevenue = allOrders.Where(o => o.Status != "Đã hủy").Sum(o => o.TotalAmount)
        };

        // Áp dụng bộ lọc theo Mã đơn / Khách hàng / SĐT
        IEnumerable<Order> filtered = allOrders;

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            filtered = filtered.Where(o =>
                o.OrderCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                o.CustomerName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                o.Phone.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrEmpty(o.Email) && o.Email.Contains(kw, StringComparison.OrdinalIgnoreCase)));
        }

        // Lọc theo trạng thái đơn hàng
        if (!string.IsNullOrWhiteSpace(status))
        {
            filtered = filtered.Where(o =>
                string.Equals(o.Status, status.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // Lọc theo hình thức nhận hàng
        if (!string.IsNullOrWhiteSpace(deliveryType))
        {
            filtered = filtered.Where(o =>
                o.DeliveryType.Contains(deliveryType.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // Lọc theo khoảng ngày đặt hàng (Từ ngày - Đến ngày)
        if (fromDate.HasValue)
        {
            var start = fromDate.Value.Date;
            filtered = filtered.Where(o => o.OrderDate >= start);
        }

        if (toDate.HasValue)
        {
            var end = toDate.Value.Date.AddDays(1).AddTicks(-1);
            filtered = filtered.Where(o => o.OrderDate <= end);
        }

        filterVm.Orders = filtered
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id)
            .ToList();

        return View(filterVm);
    }

    // =========================================================
    // 2. CHI TIẾT ĐƠN HÀNG & KHU VỰC LỊCH SỬ XỬ LÝ
    // GET: /Admin/Orders/Details/5
    // =========================================================
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _dbContext.Orders
            .Include(o => o.Customer)
                .ThenInclude(c => c!.Addresses)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            TempData["Error"] = "Không tìm thấy đơn hàng yêu cầu.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new OrderDetailAdminVM
        {
            Order = order,
            StatusHistories = BuildOrderStatusHistories(order),
            AllowedNextStatuses = GetAllowedNextStatuses(order.Status)
        };

        return View(vm);
    }

    // =========================================================
    // 3. CẬP NHẬT TRẠNG THÁI / XÁC NHẬN / HỦY ĐƠN HÀNG
    // POST: /Admin/Orders/UpdateStatus
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string newStatus, string? processNote)
    {
        var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order == null)
        {
            TempData["Error"] = "Không tìm thấy đơn hàng cần cập nhật.";
            return RedirectToAction(nameof(Index));
        }

        var allowed = GetAllowedNextStatuses(order.Status);
        if (!allowed.Contains(newStatus))
        {
            TempData["Error"] = $"Không thể chuyển trạng thái từ \"{order.Status}\" sang \"{newStatus}\".";
            return RedirectToAction(nameof(Details), new { id });
        }

        var oldStatus = order.Status;
        order.Status = newStatus;

        // Lưu vết lịch sử xử lý vào ghi chú vận hành để hiển thị trực quan trên Timeline
        var timestamp = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        var noteSuffix = string.IsNullOrWhiteSpace(processNote) ? "" : $" ({processNote.Trim()})";
        var logEntry = $"[LOG|{timestamp}|{oldStatus} -> {newStatus}|Quản trị viên Admin{noteSuffix}]";

        order.Notes = string.IsNullOrWhiteSpace(order.Notes)
            ? logEntry
            : $"{order.Notes}\n{logEntry}";

        await _dbContext.SaveChangesAsync();

        TempData["Success"] = $"Đã cập nhật đơn hàng #{order.OrderCode} sang trạng thái \"{newStatus}\".";
        return RedirectToAction(nameof(Details), new { id });
    }

    // =========================================================
    // HÀM HỖ TRỢ QUY TRÌNH TRẠNG THÁI & LỊCH SỬ XỬ LÝ (OMS)
    // =========================================================
    private static List<string> GetAllowedNextStatuses(string currentStatus)
    {
        return currentStatus switch
        {
            "Chờ xác nhận" => new List<string> { "Đã xác nhận", "Đang xử lý", "Đã hủy" },
            "Đã xác nhận" => new List<string> { "Đang xử lý", "Đang giao", "Đã hủy" },
            "Đang xử lý" => new List<string> { "Đang giao", "Hoàn thành", "Đã hủy" },
            "Đang giao" => new List<string> { "Hoàn thành", "Đã hủy" },
            _ => new List<string>()
        };
    }

    private static List<OrderStatusHistoryItemVM> BuildOrderStatusHistories(Order order)
    {
        var list = new List<OrderStatusHistoryItemVM>();

        // 1. Mốc khởi tạo đơn hàng từ khách hàng
        list.Add(new OrderStatusHistoryItemVM
        {
            Status = "Chờ xác nhận",
            Title = "Khách hàng đặt đơn hàng mới",
            Description = $"Đơn hàng #{order.OrderCode} được tạo với hình thức \"{order.DeliveryType}\" - Thanh toán: {order.PaymentMethod}.",
            PerformedBy = $"Khách hàng ({order.CustomerName})",
            Timestamp = order.OrderDate,
            BadgeClass = "bg-warning text-dark",
            IconClass = "bi-cart-check",
            IsCurrent = order.Status == "Chờ xác nhận"
        });

        // 2. Đọc các dòng lịch sử xử lý thực tế nếu đã có thao tác cập nhật
        var hasCustomLogs = false;
        if (!string.IsNullOrWhiteSpace(order.Notes))
        {
            var lines = order.Notes.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("[LOG|") && trimmed.EndsWith("]"))
                {
                    hasCustomLogs = true;
                    var content = trimmed[5..^1];
                    var parts = content.Split('|');
                    if (parts.Length >= 3)
                    {
                        DateTime.TryParseExact(parts[0], "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out var logTime);
                        var transition = parts[1];
                        var actorAndNote = parts[2];
                        var targetStatus = transition.Contains("->")
                            ? transition.Split("->").Last().Trim()
                            : order.Status;

                        list.Add(new OrderStatusHistoryItemVM
                        {
                            Status = targetStatus,
                            Title = $"Chuyển trạng thái: {transition}",
                            Description = $"Cập nhật trạng thái xử lý đơn hàng #{order.OrderCode}.",
                            PerformedBy = actorAndNote,
                            Timestamp = logTime == default ? order.OrderDate.AddMinutes(15) : logTime,
                            BadgeClass = GetStatusBadgeClass(targetStatus),
                            IconClass = GetStatusIconClass(targetStatus),
                            IsCurrent = false
                        });
                    }
                }
            }
        }

        // 3. Nếu đơn hàng ở trạng thái tiến triển mà chưa có log chi tiết, tự động dựng các mốc chuẩn theo quy trình OMS
        if (!hasCustomLogs && order.Status != "Chờ xác nhận")
        {
            if (order.Status == "Đã hủy")
            {
                list.Add(new OrderStatusHistoryItemVM
                {
                    Status = "Đã hủy",
                    Title = "Đơn hàng đã bị hủy",
                    Description = "Đơn hàng đã được hủy và hoàn trả số lượng tồn kho về chi nhánh.",
                    PerformedBy = "Quản trị viên Admin",
                    Timestamp = order.OrderDate.AddMinutes(30),
                    BadgeClass = "bg-danger",
                    IconClass = "bi-x-circle",
                    IsCurrent = true
                });
            }
            else
            {
                list.Add(new OrderStatusHistoryItemVM
                {
                    Status = "Đã xác nhận",
                    Title = "Xác nhận đơn hàng & kiểm tra tồn kho",
                    Description = "Đã kiểm tra thông tin người nhận và xác nhận tồn kho chi nhánh hợp lệ.",
                    PerformedBy = "Nhân viên OMS",
                    Timestamp = order.OrderDate.AddMinutes(20),
                    BadgeClass = "bg-info text-dark",
                    IconClass = "bi-check2-circle",
                    IsCurrent = order.Status == "Đã xác nhận"
                });

                if (order.Status == "Đang xử lý" || order.Status == "Đang giao" || order.Status == "Hoàn thành")
                {
                    list.Add(new OrderStatusHistoryItemVM
                    {
                        Status = "Đang xử lý",
                        Title = "Đóng gói sản phẩm tại chi nhánh",
                        Description = "Nhân viên kho đã lấy hàng, kiểm tra chất lượng và đóng gói sản phẩm.",
                        PerformedBy = "Kho vận For Her",
                        Timestamp = order.OrderDate.AddHours(2),
                        BadgeClass = "bg-primary",
                        IconClass = "bi-box-seam",
                        IsCurrent = order.Status == "Đang xử lý"
                    });
                }

                if (order.Status == "Đang giao" || order.Status == "Hoàn thành")
                {
                    list.Add(new OrderStatusHistoryItemVM
                    {
                        Status = "Đang giao",
                        Title = "Bàn giao cho đơn vị vận chuyển",
                        Description = $"Đơn hàng đang trên đường giao đến địa chỉ: {order.ShippingAddress}.",
                        PerformedBy = "Đơn vị vận chuyển",
                        Timestamp = order.OrderDate.AddHours(5),
                        BadgeClass = "bg-primary",
                        IconClass = "bi-truck",
                        IsCurrent = order.Status == "Đang giao"
                    });
                }

                if (order.Status == "Hoàn thành")
                {
                    list.Add(new OrderStatusHistoryItemVM
                    {
                        Status = "Hoàn thành",
                        Title = "Giao hàng & thanh toán thành công",
                        Description = "Khách hàng đã nhận sản phẩm và hoàn tất thanh toán đơn hàng.",
                        PerformedBy = "Hệ thống OMS",
                        Timestamp = order.OrderDate.AddDays(1),
                        BadgeClass = "bg-success",
                        IconClass = "bi-patch-check-fill",
                        IsCurrent = true
                    });
                }
            }
        }

        if (list.Count > 0)
        {
            foreach (var item in list) item.IsCurrent = false;
            list[^1].IsCurrent = true;
        }

        return list.OrderByDescending(x => x.Timestamp).ToList();
    }

    private static string GetStatusBadgeClass(string status) => status switch
    {
        "Chờ xác nhận" => "bg-warning text-dark",
        "Đã xác nhận" => "bg-info text-dark",
        "Đang xử lý" => "bg-primary",
        "Đang giao" => "bg-primary",
        "Hoàn thành" => "bg-success",
        "Đã hủy" => "bg-danger",
        _ => "bg-secondary"
    };

    private static string GetStatusIconClass(string status) => status switch
    {
        "Chờ xác nhận" => "bi-hourglass-split",
        "Đã xác nhận" => "bi-check2-circle",
        "Đang xử lý" => "bi-box-seam",
        "Đang giao" => "bi-truck",
        "Hoàn thành" => "bi-patch-check-fill",
        "Đã hủy" => "bi-x-circle",
        _ => "bi-clock-history"
    };
}
