using ForHer.Web.Data;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Areas.Admin.Controllers;

// Trang tổng quan khu quản trị
[Area("Admin")]
public class HomeController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;
    private readonly ApplicationDbContext _dbContext;

    public HomeController(IProductService products, ICategoryService categories, ApplicationDbContext dbContext)
    {
        _products = products;
        _categories = categories;
        _dbContext = dbContext;
    }

    // GET: /Admin
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await _products.CountAsync();
        ViewBag.CategoryCount = await _categories.CountAsync();
        ViewBag.OrderCount = await _dbContext.Orders.CountAsync();
        ViewBag.PendingOrderCount = await _dbContext.Orders.CountAsync(o => o.Status == "Chờ xác nhận");
        ViewBag.LatestProducts = (await _products.GetAdminCatalogAsync(null, null)).Take(5).ToList();
        return View();
    }
}
