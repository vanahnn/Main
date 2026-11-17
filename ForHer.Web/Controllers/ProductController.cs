using Microsoft.AspNetCore.Mvc;
using ForHer.Web.Models.ViewModels;
using ForHer.Web.Services;

namespace ForHer.Web.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;

    public ProductController(IProductService products, ICategoryService categories)
    {
        _products = products;
        _categories = categories;
    }

    // Danh sách sản phẩm: /Product hoặc /Product/Index?q=...&category=...
    public async Task<IActionResult> Index(string? q, string? category)
    {
        var categories = await _categories.GetAllAsync(onlyActive: true);

        int? categoryId = null;
        if (!string.IsNullOrWhiteSpace(category))
            categoryId = categories.FirstOrDefault(c => c.Name == category)?.Id;

        var list = await _products.GetCatalogAsync(q, categoryId);

        ViewBag.Keyword = q;
        ViewBag.Category = category;
        ViewBag.Categories = categories.Select(ProductMapper.ToVM).ToList();

        return View(ProductMapper.ToVMList(list));
    }

    // Chi tiết sản phẩm: /Product/Details/3
    public async Task<IActionResult> Details(int id)
    {
        var product = await _products.GetDetailsAsync(id);
        if (product == null)
            return NotFound();

        var related = await _products.GetRelatedAsync(id, 4);

        var vm = new ProductDetailsVM
        {
            Product = ProductMapper.ToVM(product),
            Related = ProductMapper.ToVMList(related)
        };
        return View(vm);
    }

    // Danh sách sản phẩm yêu thích (Wishlist): /Product/Wishlist
    public async Task<IActionResult> Wishlist()
    {
        var categories = await _categories.GetAllAsync(onlyActive: true);
        ViewBag.Categories = categories.Select(ProductMapper.ToVM).ToList();
        return View();
    }
}
