using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ForHer.Web.Data;
using ForHer.Web.Models;
using ForHer.Web.Models.ViewModels;
using ForHer.Web.Services;

namespace ForHer.Web.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;
    private readonly ApplicationDbContext _db;

    public HomeController(IProductService products, ICategoryService categories, ApplicationDbContext db)
    {
        _products = products;
        _categories = categories;
        _db = db;
    }

    // Trang chủ: / hoặc /Home/Index
    public async Task<IActionResult> Index()
    {
        var categories = await _categories.GetAllAsync(onlyActive: true);
        var featured = await _products.GetFeaturedAsync(8);
        var banners = await _db.Banners
            .Where(b => b.IsActive)
            .OrderBy(b => b.DisplayOrder)
            .ThenByDescending(b => b.CreatedAt)
            .AsNoTracking()
            .ToListAsync();

        var vm = new HomeVM
        {
            Banners = banners,
            Categories = categories.Select(ProductMapper.ToVM).ToList(),
            NewProducts = ProductMapper.ToVMList(featured.Take(4)),
            BestSellers = ProductMapper.ToVMList(featured.Skip(4).Take(4))
        };
        return View(vm);
    }

    // Trang chính sách khách hàng: /Home/Policy?slug=chinh-sach-doi-tra
    public async Task<IActionResult> Policy(string? slug)
    {
        slug = string.IsNullOrWhiteSpace(slug) ? "chinh-sach-doi-tra" : slug.Trim();
        var policies = await _db.Policies.Where(p => p.IsActive).OrderBy(p => p.DisplayOrder).ToListAsync();
        var current = policies.FirstOrDefault(p => p.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase)) ?? policies.FirstOrDefault();

        ViewBag.AllPolicies = policies;
        ViewBag.CurrentSlug = slug;
        return View(current);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
