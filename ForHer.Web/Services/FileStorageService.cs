namespace ForHer.Web.Services;

// Lưu trữ tệp ảnh upload vào wwwroot/uploads
public interface IFileStorageService
{
    Task<string> SaveImageAsync(IFormFile file, string subFolder);
    void Delete(string? relativeUrl);
}

public class FileStorageService : IFileStorageService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxBytes = 5 * 1024 * 1024; // 5 MB

    private readonly IWebHostEnvironment _env;
    public FileStorageService(IWebHostEnvironment env) => _env = env;

    public async Task<string> SaveImageAsync(IFormFile file, string subFolder)
    {
        if (file is null || file.Length == 0)
            throw new InvalidOperationException("Tệp ảnh rỗng.");

        if (file.Length > MaxBytes)
            throw new InvalidOperationException("Ảnh vượt quá dung lượng cho phép (tối đa 5MB).");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException("Định dạng ảnh không hợp lệ (chỉ nhận .jpg, .jpeg, .png, .gif, .webp).");

        var folder = Path.Combine(_env.WebRootPath, "uploads", subFolder);
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Trả về đường dẫn tương đối dùng được trực tiếp trong thẻ <img src="...">
        return $"/uploads/{subFolder}/{fileName}";
    }

    public void Delete(string? relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl)) return;

        // Chỉ xóa ảnh do hệ thống upload (nằm trong /uploads), tránh xóa ảnh mẫu trong /images
        if (!relativeUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase)) return;

        var relative = relativeUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(_env.WebRootPath, relative);

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
