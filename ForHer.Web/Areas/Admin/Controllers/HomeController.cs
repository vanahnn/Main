using ForHer.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForHer.Web.Areas.Admin.Controllers;

// Trang tổng quan khu quản trị
[Area("Admin")]
[Authorize]
public class HomeController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;

    public HomeController(IProductService products, ICategoryService categories)
    {
        _products = products;
        _categories = categories;
    }

    // GET: /Admin
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await _products.CountAsync();
        ViewBag.CategoryCount = await _categories.CountAsync();
        ViewBag.LatestProducts = (await _products.GetAdminCatalogAsync(null, null)).Take(5).ToList();
        return View();
    }
}
