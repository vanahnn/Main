using ForHer.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Data.Repositories;

// Truy vấn dữ liệu cho Sản phẩm
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(string? keyword, int? categoryId);
    Task<List<Product>> GetAllForAdminAsync(string? keyword, int? categoryId);
    Task<List<Product>> GetFeaturedAsync(int take);
    Task<List<Product>> GetRelatedAsync(int productId, int categoryId, int take);
    Task<Product?> GetByIdAsync(int id, bool includeDetails);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
    Task<bool> SkuExistsAsync(string sku, int? excludeId = null);
    Task<int> CountAsync();
    Task<int> SaveChangesAsync();
}

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _db;
    public ProductRepository(ApplicationDbContext db) => _db = db;

    private IQueryable<Product> Query() =>
        _db.Products.Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.Variants);

    public async Task<List<Product>> GetAllAsync(string? keyword, int? categoryId)
    {
        var q = Query().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(p => p.Name.Contains(keyword) || p.Sku.Contains(keyword));

        if (categoryId.HasValue)
            q = q.Where(p => p.CategoryId == categoryId.Value);

        return await q.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    // Dành cho khu Admin: lấy cả sản phẩm đang ẩn (IsActive = false)
    public async Task<List<Product>> GetAllForAdminAsync(string? keyword, int? categoryId)
    {
        var q = Query();

        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(p => p.Name.Contains(keyword) || p.Sku.Contains(keyword));

        if (categoryId.HasValue)
            q = q.Where(p => p.CategoryId == categoryId.Value);

        return await q.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    public async Task<List<Product>> GetFeaturedAsync(int take) =>
        await Query().Where(p => p.IsActive && (p.IsFeatured || p.IsNewArrival))
                     .OrderByDescending(p => p.IsFeatured)
                     .ThenByDescending(p => p.CreatedAt)
                     .Take(take).ToListAsync();

    public async Task<List<Product>> GetRelatedAsync(int productId, int categoryId, int take) =>
        await Query().Where(p => p.IsActive && p.Id != productId && p.CategoryId == categoryId)
                     .Take(take).ToListAsync();

    public async Task<Product?> GetByIdAsync(int id, bool includeDetails)
    {
        if (!includeDetails)
            return await _db.Products.FirstOrDefaultAsync(p => p.Id == id);

        return await _db.Products.Include(p => p.Category)
                                 .Include(p => p.Images)
                                 .Include(p => p.Variants)
                                 .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Product product) => await _db.Products.AddAsync(product);

    public Task UpdateAsync(Product product)
    {
        _db.Products.Update(product);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Product product)
    {
        _db.Products.Remove(product);
        return Task.CompletedTask;
    }

    public Task<bool> SkuExistsAsync(string sku, int? excludeId = null) =>
        _db.Products.AnyAsync(p => p.Sku == sku && (!excludeId.HasValue || p.Id != excludeId.Value));

    public Task<int> CountAsync() => _db.Products.CountAsync();

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
