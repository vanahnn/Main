using ForHer.Web.Areas.Admin.Models;
using ForHer.Web.Models;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForHer.Web.Areas.Admin.Controllers;

// Quản trị Danh mục: xem danh sách, thêm, sửa, xóa (Chỉ Quản lý theo SRS Table 7 - QT1.1)
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categories;
    private readonly IProductService _products;

    public CategoriesController(ICategoryService categories, IProductService products)
    {
        _categories = categories;
        _products = products;
    }

    // GET: /Admin/Categories
    public async Task<IActionResult> Index()
    {
        var categories = await _categories.GetAllAsync();
        var products = await _products.GetAdminCatalogAsync(null, null);

        // Đếm số sản phẩm mỗi danh mục để cảnh báo trước khi xóa
        ViewBag.ProductCounts = products
            .GroupBy(p => p.CategoryId)
            .ToDictionary(g => g.Key, g => g.Count());

        return View(categories);
    }

    // Remote validation: kiểm tra mã danh mục trùng
    [HttpGet]
    public async Task<IActionResult> VerifyCode(string? code, int id = 0)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Json(true);

        var unique = await _categories.IsCodeUniqueAsync(code, id == 0 ? null : id);
        return Json(unique ? true : $"Mã danh mục \"{code}\" đã tồn tại.");
    }

    // GET: /Admin/Categories/Create
    [HttpGet]
    public IActionResult Create() => View(new CategoryFormVM());

    // POST: /Admin/Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormVM vm)
    {
        if (!await _categories.IsCodeUniqueAsync(vm.Code))
            ModelState.AddModelError(nameof(vm.Code), $"Mã danh mục \"{vm.Code}\" đã tồn tại.");

        if (!ModelState.IsValid)
            return View(vm);

        var (success, error) = await _categories.CreateAsync(ToEntity(vm));
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(vm);
        }

        TempData["Success"] = $"Đã thêm danh mục \"{vm.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Categories/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category is null) return NotFound();
        return View(ToFormVM(category));
    }

    // POST: /Admin/Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormVM vm)
    {
        if (!await _categories.IsCodeUniqueAsync(vm.Code, vm.Id))
            ModelState.AddModelError(nameof(vm.Code), $"Mã danh mục \"{vm.Code}\" đã tồn tại ở danh mục khác.");

        if (!ModelState.IsValid)
            return View(vm);

        var (success, error) = await _categories.UpdateAsync(ToEntity(vm));
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(vm);
        }

        TempData["Success"] = $"Đã cập nhật danh mục \"{vm.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Categories/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category is null) return NotFound();

        var products = await _products.GetAdminCatalogAsync(null, id);
        ViewBag.ProductCount = products.Count;
        return View(category);
    }

    // POST: /Admin/Categories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var (success, error) = await _categories.DeleteAsync(id);
        if (success)
            TempData["Success"] = "Đã xóa danh mục.";
        else
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    // ===== Helper =====

    private static Category ToEntity(CategoryFormVM vm) => new()
    {
        Id = vm.Id,
        Code = vm.Code,
        Name = vm.Name,
        Slug = vm.Slug ?? string.Empty,
        Description = vm.Description,
        ImageUrl = vm.ImageUrl,
        DisplayOrder = vm.DisplayOrder,
        IsActive = vm.IsActive
    };

    private static CategoryFormVM ToFormVM(Category c) => new()
    {
        Id = c.Id,
        Code = c.Code,
        Name = c.Name,
        Slug = c.Slug,
        Description = c.Description,
        ImageUrl = c.ImageUrl,
        DisplayOrder = c.DisplayOrder,
        IsActive = c.IsActive
    };
}
