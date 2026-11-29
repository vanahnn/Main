using ForHer.Web.Data.Repositories;
using ForHer.Web.Models;

namespace ForHer.Web.Services;

// Nghiệp vụ xử lý đơn hàng: quy trình trạng thái và cập nhật tồn kho
public interface IOrderService
{
    // Danh sách đơn hàng theo bộ lọc
    Task<List<Order>> GetOrdersAsync(string? keyword, string? status, DateTime? fromDate, DateTime? toDate, string? showroom = null, string? paymentMethod = null);

    // Chi tiết đơn hàng (kèm chi tiết, khách hàng, lịch sử)
    Task<Order?> GetOrderDetailAsync(int id);

    // Các trạng thái được phép chuyển tiếp từ trạng thái hiện tại
    IReadOnlyList<string> GetAllowedNextStatuses(string currentStatus);

    // Cập nhật trạng thái đơn hàng (kèm trừ/hoàn tồn kho theo quy tắc)
    Task<(bool Success, string? Error)> UpdateStatusAsync(int orderId, string newStatus, string? note);
}

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;

    public OrderService(IOrderRepository orders, IProductRepository products)
    {
        _orders = orders;
        _products = products;
    }

    public Task<List<Order>> GetOrdersAsync(string? keyword, string? status, DateTime? fromDate, DateTime? toDate, string? showroom = null, string? paymentMethod = null) =>
        _orders.SearchAsync(keyword, status, fromDate, toDate, showroom, paymentMethod);

    public Task<Order?> GetOrderDetailAsync(int id) => _orders.GetWithDetailsAsync(id);

    public IReadOnlyList<string> GetAllowedNextStatuses(string currentStatus) => currentStatus switch
    {
        "Chờ xác nhận" => new[] { "Đang xử lý", "Đã hủy" },
        "Đang xử lý" => new[] { "Đang giao", "Đã hủy" },
        "Đang giao" => new[] { "Hoàn thành", "Đã hủy" },
        _ => Array.Empty<string>()
    };

    public async Task<(bool Success, string? Error)> UpdateStatusAsync(int orderId, string newStatus, string? note)
    {
        var order = await _orders.GetForUpdateAsync(orderId);
        if (order is null)
            return (false, "Không tìm thấy đơn hàng.");

        if (string.Equals(order.Status, newStatus, StringComparison.Ordinal))
            return (false, $"Đơn hàng đang ở trạng thái \"{newStatus}\".");

        if (!GetAllowedNextStatuses(order.Status).Contains(newStatus))
            return (false, $"Không thể chuyển đơn từ \"{order.Status}\" sang \"{newStatus}\".");

        var isCancelling = newStatus == "Đã hủy";
        var showroom = order.ShowroomCode ?? "Q3";
        var totalQty = order.OrderDetails.Sum(d => d.Quantity);
        string autoNote;

        if (!isCancelling && !order.IsStockDeducted)
        {
            // Xác nhận xử lý đơn → trừ tồn kho tại showroom tương ứng
            var error = await AdjustStockAsync(order, showroom, deduct: true);
            if (error is not null)
                return (false, $"Không đủ tồn kho để xác nhận đơn: {error}");

            order.IsStockDeducted = true;
            autoNote = $"Đã xác nhận đơn, trừ {totalQty} sản phẩm khỏi {ShowroomName(showroom)}.";
        }
        else if (isCancelling && order.IsStockDeducted)
        {
            // Hủy đơn đã trừ kho → hoàn trả tồn kho
            await AdjustStockAsync(order, showroom, deduct: false);
            order.IsStockDeducted = false;
            autoNote = $"Đã hủy đơn và hoàn trả {totalQty} sản phẩm về {ShowroomName(showroom)}.";
        }
        else
        {
            autoNote = newStatus switch
            {
                "Đang giao" => "Đơn hàng đã được bàn giao cho đơn vị vận chuyển.",
                "Hoàn thành" => "Đơn hàng đã giao thành công.",
                "Đã hủy" => "Đã hủy đơn hàng.",
                _ => newStatus
            };
        }

        order.Status = newStatus;
        order.StatusHistories.Add(new OrderStatusHistory
        {
            Status = newStatus,
            Note = string.IsNullOrWhiteSpace(note) ? autoNote : note.Trim(),
            CreatedAt = DateTime.Now
        });

        await _orders.SaveChangesAsync();
        return (true, null);
    }

    // Trừ/hoàn tồn kho cho toàn bộ dòng hàng của đơn.
    // - Sản phẩm có biến thể: trừ/hoàn trên biến thể (Size + Màu) rồi đồng bộ tồn kho mức sản phẩm = tổng tồn các biến thể.
    // - Sản phẩm không có biến thể: trừ/hoàn trực tiếp trên tồn kho mức sản phẩm.
    // Trả về chuỗi lỗi nếu không đủ tồn hoặc không xác định được dòng hàng; null nếu thành công.
    private async Task<string?> AdjustStockAsync(Order order, string showroom, bool deduct)
    {
        var useQ6 = showroom == "Q6";

        foreach (var d in order.OrderDetails)
        {
            var product = await _products.GetByIdAsync(d.ProductId, includeDetails: true);
            if (product is null)
                return $"Không tìm thấy sản phẩm \"{d.ProductName}\" trong hệ thống.";

            if (product.Variants.Count > 0)
            {
                var variant = product.Variants.FirstOrDefault(v =>
                        string.Equals(v.Size, d.Size, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(v.ColorName, d.ColorName, StringComparison.OrdinalIgnoreCase))
                    ?? product.Variants.FirstOrDefault(v =>
                        string.Equals(v.Size, d.Size, StringComparison.OrdinalIgnoreCase))
                    ?? product.Variants.FirstOrDefault();

                if (variant is null)
                    return $"Không tìm thấy biến thể (size {d.Size}, màu {d.ColorName}) của \"{d.ProductName}\".";

                if (deduct)
                {
                    var available = useQ6 ? variant.StockQ6 : variant.StockQ3;
                    if (available < d.Quantity)
                        return $"\"{d.ProductName}\" (size {d.Size}, {d.ColorName}) chỉ còn {available} tại {ShowroomName(showroom)}.";
                    if (useQ6) variant.StockQ6 = Math.Max(0, variant.StockQ6 - d.Quantity); else variant.StockQ3 = Math.Max(0, variant.StockQ3 - d.Quantity);
                }
                else
                {
                    if (useQ6) variant.StockQ6 += d.Quantity; else variant.StockQ3 += d.Quantity;
                }

                // Đồng bộ tồn kho mức sản phẩm theo tổng tồn của các biến thể
                product.StockQ3 = Math.Max(0, product.Variants.Sum(v => v.StockQ3));
                product.StockQ6 = Math.Max(0, product.Variants.Sum(v => v.StockQ6));
            }
            else
            {
                if (deduct)
                {
                    var available = useQ6 ? product.StockQ6 : product.StockQ3;
                    if (available < d.Quantity)
                        return $"\"{d.ProductName}\" chỉ còn {available} tại {ShowroomName(showroom)}.";
                    if (useQ6) product.StockQ6 = Math.Max(0, product.StockQ6 - d.Quantity); else product.StockQ3 = Math.Max(0, product.StockQ3 - d.Quantity);
                }
                else
                {
                    if (useQ6) product.StockQ6 += d.Quantity; else product.StockQ3 += d.Quantity;
                }
            }

            product.InStock = product.TotalStock > 0;
        }

        return null;
    }

    private static string ShowroomName(string code) => code == "Q6" ? "Showroom Quận 6" : "Showroom Quận 3";
}
