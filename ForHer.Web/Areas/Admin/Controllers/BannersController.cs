using ForHer.Web.Areas.Admin.Models;
using ForHer.Web.Data;
using ForHer.Web.Models;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Areas.Admin.Controllers;

// Quản trị Banner quảng cáo / Khuyến mãi trang chủ (Chỉ Quản lý theo SRS Table 7 - QT4.1)
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class BannersController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _storage;

    public BannersController(ApplicationDbContext db, IFileStorageService storage)
    {
        _db = db;
        _storage = storage;
    }

    // GET: /Admin/Banners
    public async Task<IActionResult> Index()
    {
        var banners = await _db.Banners
            .OrderBy(b => b.DisplayOrder)
            .ThenByDescending(b => b.CreatedAt)
            .ToListAsync();
        return View(banners);
    }

    // GET: /Admin/Banners/Create
    public IActionResult Create()
    {
        return View(new BannerFormVM());
    }

    // POST: /Admin/Banners/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BannerFormVM vm)
    {
        if (vm.UploadFile is null && string.IsNullOrWhiteSpace(vm.ImageUrl))
        {
            ModelState.AddModelError("UploadFile", "Vui lòng chọn ảnh tải lên hoặc nhập URL ảnh banner.");
        }

        if (!ModelState.IsValid)
            return View(vm);

        string? finalImageUrl = vm.ImageUrl;
        if (vm.UploadFile != null && vm.UploadFile.Length > 0)
        {
            try
            {
                finalImageUrl = await _storage.SaveImageAsync(vm.UploadFile, "banners");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("UploadFile", ex.Message);
                return View(vm);
            }
        }

        var banner = new Banner
        {
            Title = vm.Title,
            ImageUrl = finalImageUrl,
            LinkUrl = vm.LinkUrl,
            Description = vm.Description,
            DisplayOrder = vm.DisplayOrder,
            IsActive = vm.IsActive,
            CreatedAt = DateTime.Now
        };

        _db.Banners.Add(banner);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã tạo banner '{banner.Title}' thành công!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Banners/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var banner = await _db.Banners.FindAsync(id);
        if (banner is null)
        {
            TempData["Error"] = "Không tìm thấy banner.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new BannerFormVM
        {
            Id = banner.Id,
            Title = banner.Title,
            ImageUrl = banner.ImageUrl,
            LinkUrl = banner.LinkUrl,
            Description = banner.Description,
            DisplayOrder = banner.DisplayOrder,
            IsActive = banner.IsActive
        };

        return View(vm);
    }

    // POST: /Admin/Banners/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BannerFormVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var banner = await _db.Banners.FindAsync(vm.Id);
        if (banner is null)
        {
            TempData["Error"] = "Không tìm thấy banner.";
            return RedirectToAction(nameof(Index));
        }

        if (vm.UploadFile != null && vm.UploadFile.Length > 0)
        {
            try
            {
                var newUrl = await _storage.SaveImageAsync(vm.UploadFile, "banners");
                _storage.Delete(banner.ImageUrl);
                banner.ImageUrl = newUrl;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("UploadFile", ex.Message);
                return View(vm);
            }
        }
        else if (!string.IsNullOrWhiteSpace(vm.ImageUrl))
        {
            banner.ImageUrl = vm.ImageUrl;
        }

        banner.Title = vm.Title;
        banner.LinkUrl = vm.LinkUrl;
        banner.Description = vm.Description;
        banner.DisplayOrder = vm.DisplayOrder;
        banner.IsActive = vm.IsActive;

        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã cập nhật banner '{banner.Title}'!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Banners/ToggleActive/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var banner = await _db.Banners.FindAsync(id);
        if (banner is null)
        {
            TempData["Error"] = "Không tìm thấy banner.";
            return RedirectToAction(nameof(Index));
        }

        banner.IsActive = !banner.IsActive;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã {(banner.IsActive ? "kích hoạt" : "ẩn")} banner '{banner.Title}'.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Banners/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var banner = await _db.Banners.FindAsync(id);
        if (banner is null)
        {
            TempData["Error"] = "Không tìm thấy banner.";
            return RedirectToAction(nameof(Index));
        }

        _storage.Delete(banner.ImageUrl);
        _db.Banners.Remove(banner);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã xóa banner '{banner.Title}'.";
        return RedirectToAction(nameof(Index));
    }
}
