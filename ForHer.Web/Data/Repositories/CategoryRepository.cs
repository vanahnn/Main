using ForHer.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Data.Repositories;

// Truy vấn dữ liệu cho Danh mục
public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(bool onlyActive = false);
    Task<Category?> GetByIdAsync(int id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
    Task<bool> HasProductsAsync(int categoryId);
    Task<int> CountAsync();
    Task<int> SaveChangesAsync();
}

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _db;
    public CategoryRepository(ApplicationDbContext db) => _db = db;

    public async Task<List<Category>> GetAllAsync(bool onlyActive = false)
    {
        var q = _db.Categories.AsQueryable();
        if (onlyActive)
            q = q.Where(c => c.IsActive);
        return await q.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync();
    }

    public Task<Category?> GetByIdAsync(int id) =>
        _db.Categories.FirstOrDefaultAsync(c => c.Id == id);

    public async Task AddAsync(Category category) => await _db.Categories.AddAsync(category);

    public Task UpdateAsync(Category category)
    {
        _db.Categories.Update(category);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Category category)
    {
        _db.Categories.Remove(category);
        return Task.CompletedTask;
    }

    public Task<bool> CodeExistsAsync(string code, int? excludeId = null) =>
        _db.Categories.AnyAsync(c => c.Code == code && (!excludeId.HasValue || c.Id != excludeId.Value));

    public Task<bool> HasProductsAsync(int categoryId) =>
        _db.Products.AnyAsync(p => p.CategoryId == categoryId);

    public Task<int> CountAsync() => _db.Categories.CountAsync();

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
