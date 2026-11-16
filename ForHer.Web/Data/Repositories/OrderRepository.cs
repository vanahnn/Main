using ForHer.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Data.Repositories;

// Truy vấn dữ liệu cho Đơn hàng
public interface IOrderRepository
{
    // Tìm kiếm đơn hàng theo bộ lọc (kèm chi tiết & khách hàng để hiển thị)
    Task<List<Order>> SearchAsync(string? keyword, string? status, DateTime? fromDate, DateTime? toDate, string? showroom = null, string? paymentMethod = null);

    // Lấy đơn hàng kèm đầy đủ chi tiết, khách hàng và lịch sử xử lý
    Task<Order?> GetWithDetailsAsync(int id);

    // Lấy đơn hàng kèm chi tiết để cập nhật trạng thái / tồn kho
    Task<Order?> GetForUpdateAsync(int id);

    Task SaveChangesAsync();
}

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _db;
    public OrderRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<Order>> SearchAsync(string? keyword, string? status, DateTime? fromDate, DateTime? toDate, string? showroom = null, string? paymentMethod = null)
    {
        var q = _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            q = q.Where(o => o.OrderCode.Contains(kw)
                          || o.CustomerName.Contains(kw)
                          || o.Phone.Contains(kw));
        }

        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(o => o.Status == status);

        if (!string.IsNullOrWhiteSpace(showroom))
            q = q.Where(o => o.ShowroomCode == showroom);

        if (!string.IsNullOrWhiteSpace(paymentMethod))
            q = q.Where(o => o.PaymentMethod.Contains(paymentMethod));

        if (fromDate.HasValue)
            q = q.Where(o => o.OrderDate >= fromDate.Value.Date);

        if (toDate.HasValue)
            q = q.Where(o => o.OrderDate < toDate.Value.Date.AddDays(1));

        return await q.OrderByDescending(o => o.OrderDate).ToListAsync();
    }

    public Task<Order?> GetWithDetailsAsync(int id) =>
        _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
            .Include(o => o.StatusHistories)
            .FirstOrDefaultAsync(o => o.Id == id);

    public Task<Order?> GetForUpdateAsync(int id) =>
        _db.Orders
            .Include(o => o.OrderDetails)
            .Include(o => o.StatusHistories)
            .FirstOrDefaultAsync(o => o.Id == id);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
