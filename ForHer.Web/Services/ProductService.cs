using System.Text;
using System.Text.RegularExpressions;
using ForHer.Web.Data.Repositories;
using ForHer.Web.Models;

namespace ForHer.Web.Services;

// Nghiệp vụ liên quan đến Sản phẩm
public interface IProductService
{
    Task<List<Product>> GetCatalogAsync(string? keyword, int? categoryId);
    Task<List<Product>> GetAdminCatalogAsync(string? keyword, int? categoryId);
    Task<List<Product>> GetFeaturedAsync(int take);
    Task<Product?> GetDetailsAsync(int id);
    Task<List<Product>> GetRelatedAsync(int id, int take);
    Task<(bool Success, string? Error)> CreateAsync(Product product, List<IFormFile>? images);
    Task<(bool Success, string? Error)> UpdateAsync(Product product, List<IFormFile>? newImages, List<int>? removeImageIds);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
    Task<bool> IsSkuUniqueAsync(string sku, int? excludeId = null);
    Task<int> CountAsync();
}

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly IFileStorageService _files;

    public ProductService(IProductRepository repo, IFileStorageService files)
    {
        _repo = repo;
        _files = files;
    }

    public Task<List<Product>> GetCatalogAsync(string? keyword, int? categoryId) =>
        _repo.GetAllAsync(keyword, categoryId);

    public Task<List<Product>> GetAdminCatalogAsync(string? keyword, int? categoryId) =>
        _repo.GetAllForAdminAsync(keyword, categoryId);

    public Task<List<Product>> GetFeaturedAsync(int take) => _repo.GetFeaturedAsync(take);

    public Task<Product?> GetDetailsAsync(int id) => _repo.GetByIdAsync(id, includeDetails: true);

    public async Task<List<Product>> GetRelatedAsync(int id, int take)
    {
        // Lấy sản phẩm gốc để biết danh mục, rồi lấy sản phẩm liên quan cùng danh mục
        var product = await _repo.GetByIdAsync(id, includeDetails: false);
        if (product is null) return new List<Product>();
        return await _repo.GetRelatedAsync(id, product.CategoryId, take);
    }

    public async Task<bool> IsSkuUniqueAsync(string sku, int? excludeId = null) =>
        !await _repo.SkuExistsAsync(sku.Trim(), excludeId);

    public Task<int> CountAsync() => _repo.CountAsync();

    public async Task<(bool Success, string? Error)> CreateAsync(Product product, List<IFormFile>? images)
    {
        product.Sku = product.Sku.Trim();

        if (await _repo.SkuExistsAsync(product.Sku))
            return (false, $"Mã SKU \"{product.Sku}\" đã tồn tại. Vui lòng nhập mã khác.");

        EnsureSlug(product);
        product.CreatedAt = DateTime.Now;
        product.Images.Clear();

        try
        {
            await _repo.AddAsync(product);
            await _repo.SaveChangesAsync(); // lưu để sinh Id

            await AttachImagesAsync(product, images);
            await _repo.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, "Không thể lưu sản phẩm: " + ex.Message);
        }
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(Product product, List<IFormFile>? newImages, List<int>? removeImageIds)
    {
        product.Sku = product.Sku.Trim();

        if (await _repo.SkuExistsAsync(product.Sku, product.Id))
            return (false, $"Mã SKU \"{product.Sku}\" đã tồn tại ở sản phẩm khác. Vui lòng nhập mã khác.");

        var existing = await _repo.GetByIdAsync(product.Id, includeDetails: true);
        if (existing is null)
            return (false, "Không tìm thấy sản phẩm cần cập nhật.");

        // Cập nhật các trường thông tin
        existing.Sku = product.Sku;
        existing.Name = product.Name;
        existing.Slug = string.IsNullOrWhiteSpace(product.Slug) ? SlugHelper.Generate(product.Name) : product.Slug.Trim();
        existing.Price = product.Price;
        existing.OldPrice = product.OldPrice;
        existing.Material = product.Material;
        existing.Description = product.Description;
        existing.InStock = product.InStock;
        existing.StockQ3 = product.StockQ3;
        existing.StockQ6 = product.StockQ6;
        existing.IsFeatured = product.IsFeatured;
        existing.IsNewArrival = product.IsNewArrival;
        existing.IsActive = product.IsActive;
        existing.CategoryId = product.CategoryId;
        existing.UpdatedAt = DateTime.Now;

        // Đồng bộ biến thể: xóa cũ - thêm mới theo dữ liệu form
        existing.Variants.Clear();
        foreach (var v in product.Variants)
        {
            existing.Variants.Add(new ProductVariant
            {
                VariantSku = v.VariantSku,
                Size = v.Size,
                ColorName = v.ColorName,
                ColorHex = v.ColorHex,
                PriceAdjustment = v.PriceAdjustment,
                StockQ3 = v.StockQ3,
                StockQ6 = v.StockQ6,
                IsActive = v.IsActive,
                CreatedAt = DateTime.Now
            });
        }

        // Xóa các ảnh được chọn bỏ
        if (removeImageIds is { Count: > 0 })
        {
            var toRemove = existing.Images.Where(i => removeImageIds.Contains(i.Id)).ToList();
            foreach (var img in toRemove)
            {
                _files.Delete(img.ImageUrl);
                existing.Images.Remove(img);
            }
        }

        try
        {
            await _repo.UpdateAsync(existing);

            await AttachImagesAsync(existing, newImages);
            await _repo.SaveChangesAsync();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, "Không thể cập nhật sản phẩm: " + ex.Message);
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id, includeDetails: true);
        if (product is null)
            return (false, "Không tìm thấy sản phẩm cần xóa.");

        try
        {
            foreach (var img in product.Images)
                _files.Delete(img.ImageUrl);

            await _repo.DeleteAsync(product);
            await _repo.SaveChangesAsync();
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, "Không thể xóa sản phẩm: " + ex.Message);
        }
    }

    private async Task AttachImagesAsync(Product product, List<IFormFile>? images)
    {
        if (images is null || images.Count == 0) return;

        var hasPrimary = product.Images.Any(i => i.IsPrimary);
        var order = product.Images.Count;

        foreach (var file in images)
        {
            if (file is null || file.Length == 0) continue;

            var url = await _files.SaveImageAsync(file, "products");
            product.Images.Add(new ProductImage
            {
                ProductId = product.Id,
                ImageUrl = url,
                IsPrimary = !hasPrimary,
                DisplayOrder = order++,
                CreatedAt = DateTime.Now
            });
            hasPrimary = true;
        }
    }

    private static void EnsureSlug(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Slug))
            product.Slug = SlugHelper.Generate(product.Name);
    }
}

// Sinh slug thân thiện từ tiếng Việt có dấu
public static class SlugHelper
{
    public static string Generate(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            var category = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
            if (category != System.Globalization.UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        var s = sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        s = s.Replace('đ', 'd');
        s = Regex.Replace(s, @"[^a-z0-9\s-]", "");
        s = Regex.Replace(s, @"\s+", "-").Trim('-');
        s = Regex.Replace(s, "-+", "-");
        return s;
    }
}
