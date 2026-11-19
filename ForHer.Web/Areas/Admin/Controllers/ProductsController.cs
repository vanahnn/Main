using ForHer.Web.Areas.Admin.Models;
using ForHer.Web.Models;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ForHer.Web.Areas.Admin.Controllers;

// Quản trị Sản phẩm: xem danh sách, thêm, sửa, xóa + upload ảnh
[Area("Admin")]
[Authorize(Roles = "Admin,Staff")]
public class ProductsController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;

    public ProductsController(IProductService products, ICategoryService categories)
    {
        _products = products;
        _categories = categories;
    }

    // GET: /Admin/Products
    public async Task<IActionResult> Index(string? q, int? categoryId)
    {
        var products = await _products.GetAdminCatalogAsync(q, categoryId);
        var categories = await _categories.GetAllAsync();

        ViewBag.Keyword = q;
        ViewBag.CategoryId = categoryId;
        ViewBag.Categories = categories
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToList();

        return View(products);
    }

    // Remote validation: kiểm tra mã SKU trùng ngay trên form
    [HttpGet]
    public async Task<IActionResult> VerifySku(string? sku, int id = 0)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return Json(true);

        var unique = await _products.IsSkuUniqueAsync(sku, id == 0 ? null : id);
        return Json(unique ? true : $"Mã SKU \"{sku}\" đã tồn tại.");
    }

    // GET: /Admin/Products/Create (Chỉ Quản lý theo SRS Table 7 - QT1.2)
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        var vm = new ProductFormVM();
        await FillCategoriesAsync(vm);
        vm.Variants.Add(new VariantRowVM());
        return View(vm);
    }

    // POST: /Admin/Products/Create
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormVM vm)
    {
        if (!await _products.IsSkuUniqueAsync(vm.Sku))
            ModelState.AddModelError(nameof(vm.Sku), $"Mã SKU \"{vm.Sku}\" đã tồn tại.");

        if (!ModelState.IsValid)
        {
            await FillCategoriesAsync(vm);
            return View(vm);
        }

        var (success, error) = await _products.CreateAsync(ToEntity(vm), vm.ImageFiles);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            await FillCategoriesAsync(vm);
            return View(vm);
        }

        TempData["Success"] = $"Đã thêm sản phẩm \"{vm.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Products/Edit/5 (Chỉ Quản lý theo SRS Table 7 - QT1.3)
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _products.GetDetailsAsync(id);
        if (product is null) return NotFound();

        var vm = ToFormVM(product);
        await FillCategoriesAsync(vm);
        return View(vm);
    }

    // POST: /Admin/Products/Edit/5
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormVM vm)
    {
        if (!await _products.IsSkuUniqueAsync(vm.Sku, vm.Id))
            ModelState.AddModelError(nameof(vm.Sku), $"Mã SKU \"{vm.Sku}\" đã tồn tại ở sản phẩm khác.");

        if (!ModelState.IsValid)
        {
            await LoadExistingImagesAsync(vm);
            await FillCategoriesAsync(vm);
            return View(vm);
        }

        var (success, error) = await _products.UpdateAsync(ToEntity(vm), vm.ImageFiles, vm.RemoveImageIds);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            await LoadExistingImagesAsync(vm);
            await FillCategoriesAsync(vm);
            return View(vm);
        }

        TempData["Success"] = $"Đã cập nhật sản phẩm \"{vm.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Products/Delete/5 (Chỉ Quản lý theo SRS Table 7 - QT1.5)
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _products.GetDetailsAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    // POST: /Admin/Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var (success, error) = await _products.DeleteAsync(id);
        if (success)
            TempData["Success"] = "Đã xóa sản phẩm khỏi hệ thống.";
        else
            TempData["Error"] = error;

        return RedirectToAction(nameof(Index));
    }

    // ===== Helper =====

    private async Task FillCategoriesAsync(ProductFormVM vm)
    {
        var categories = await _categories.GetAllAsync();
        vm.Categories = categories
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToList();
    }

    private async Task LoadExistingImagesAsync(ProductFormVM vm)
    {
        var product = await _products.GetDetailsAsync(vm.Id);
        vm.ExistingImages = product?.Images
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.DisplayOrder)
            .ToList() ?? new List<ProductImage>();
    }

    // VM (form) -> Entity (DB)
    private static Product ToEntity(ProductFormVM vm)
    {
        var product = new Product
        {
            Id = vm.Id,
            Sku = vm.Sku,
            Name = vm.Name,
            Slug = vm.Slug ?? string.Empty,
            CategoryId = vm.CategoryId,
            Price = vm.Price,
            OldPrice = vm.OldPrice,
            Material = vm.Material,
            Description = vm.Description,
            InStock = vm.InStock,
            StockQ3 = vm.StockQ3,
            StockQ6 = vm.StockQ6,
            IsFeatured = vm.IsFeatured,
            IsNewArrival = vm.IsNewArrival,
            IsActive = vm.IsActive
        };

        var index = 0;
        foreach (var v in vm.Variants)
        {
            if (string.IsNullOrWhiteSpace(v.VariantSku) && string.IsNullOrWhiteSpace(v.ColorName))
                continue; // bỏ dòng trống

            product.Variants.Add(new ProductVariant
            {
                Id = v.Id,
                VariantSku = string.IsNullOrWhiteSpace(v.VariantSku)
                    ? $"{vm.Sku}-{v.Size}-{index + 1}"
                    : v.VariantSku.Trim(),
                Size = v.Size,
                ColorName = v.ColorName,
                ColorHex = v.ColorHex,
                PriceAdjustment = v.PriceAdjustment,
                StockQ3 = v.StockQ3,
                StockQ6 = v.StockQ6,
                IsActive = v.IsActive
            });
            index++;
        }

        return product;
    }

    // Entity (DB) -> VM (form)
    private static ProductFormVM ToFormVM(Product p) => new()
    {
        Id = p.Id,
        Sku = p.Sku,
        Name = p.Name,
        Slug = p.Slug,
        CategoryId = p.CategoryId,
        Price = p.Price,
        OldPrice = p.OldPrice,
        Material = p.Material,
        Description = p.Description,
        InStock = p.InStock,
        StockQ3 = p.StockQ3,
        StockQ6 = p.StockQ6,
        IsFeatured = p.IsFeatured,
        IsNewArrival = p.IsNewArrival,
        IsActive = p.IsActive,
        ExistingImages = p.Images
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.DisplayOrder)
            .ToList(),
        Variants = p.Variants.Select(v => new VariantRowVM
        {
            Id = v.Id,
            VariantSku = v.VariantSku,
            Size = v.Size,
            ColorName = v.ColorName,
            ColorHex = v.ColorHex,
            PriceAdjustment = v.PriceAdjustment,
            StockQ3 = v.StockQ3,
            StockQ6 = v.StockQ6,
            IsActive = v.IsActive
        }).ToList()
    };
}
