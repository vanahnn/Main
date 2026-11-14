using ForHer.Web.Data.Repositories;
using ForHer.Web.Models;

namespace ForHer.Web.Services;

// Nghiệp vụ liên quan đến Danh mục
public interface ICategoryService
{
    Task<List<Category>> GetAllAsync(bool onlyActive = false);
    Task<Category?> GetByIdAsync(int id);
    Task<(bool Success, string? Error)> CreateAsync(Category category);
    Task<(bool Success, string? Error)> UpdateAsync(Category category);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
    Task<bool> IsCodeUniqueAsync(string code, int? excludeId = null);
    Task<int> CountAsync();
}

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    public CategoryService(ICategoryRepository repo) => _repo = repo;

    public Task<List<Category>> GetAllAsync(bool onlyActive = false) => _repo.GetAllAsync(onlyActive);

    public Task<Category?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public async Task<bool> IsCodeUniqueAsync(string code, int? excludeId = null) =>
        !await _repo.CodeExistsAsync(code.Trim(), excludeId);

    public Task<int> CountAsync() => _repo.CountAsync();

    public async Task<(bool Success, string? Error)> CreateAsync(Category category)
    {
        category.Code = category.Code.Trim();

        if (await _repo.CodeExistsAsync(category.Code))
            return (false, $"Mã danh mục \"{category.Code}\" đã tồn tại. Vui lòng nhập mã khác.");

        if (string.IsNullOrWhiteSpace(category.Slug))
            category.Slug = SlugHelper.Generate(category.Name);

        category.CreatedAt = DateTime.Now;

        try
        {
            await _repo.AddAsync(category);
            await _repo.SaveChangesAsync();
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, "Không thể lưu danh mục: " + ex.Message);
        }
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(Category category)
    {
        category.Code = category.Code.Trim();

        if (await _repo.CodeExistsAsync(category.Code, category.Id))
            return (false, $"Mã danh mục \"{category.Code}\" đã tồn tại ở danh mục khác.");

        var existing = await _repo.GetByIdAsync(category.Id);
        if (existing is null)
            return (false, "Không tìm thấy danh mục cần cập nhật.");

        existing.Code = category.Code;
        existing.Name = category.Name;
        existing.Slug = string.IsNullOrWhiteSpace(category.Slug) ? SlugHelper.Generate(category.Name) : category.Slug.Trim();
        existing.Description = category.Description;
        existing.ImageUrl = category.ImageUrl;
        existing.DisplayOrder = category.DisplayOrder;
        existing.IsActive = category.IsActive;

        try
        {
            await _repo.UpdateAsync(existing);
            await _repo.SaveChangesAsync();
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, "Không thể cập nhật danh mục: " + ex.Message);
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);
        if (category is null)
            return (false, "Không tìm thấy danh mục cần xóa.");

        if (await _repo.HasProductsAsync(id))
            return (false, "Danh mục vẫn còn sản phẩm, không thể xóa. Hãy chuyển hoặc xóa sản phẩm trước.");

        try
        {
            await _repo.DeleteAsync(category);
            await _repo.SaveChangesAsync();
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, "Không thể xóa danh mục: " + ex.Message);
        }
    }
}
