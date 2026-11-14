using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ForHer.Web.Models;
using ForHer.Web.Models.ViewModels;
using ForHer.Web.Services;

namespace ForHer.Web.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;

    public HomeController(IProductService products, ICategoryService categories)
    {
        _products = products;
        _categories = categories;
    }

    // Trang chủ: / hoặc /Home/Index
    public async Task<IActionResult> Index()
    {
        var categories = await _categories.GetAllAsync(onlyActive: true);
        var featured = await _products.GetFeaturedAsync(8);

        var vm = new HomeVM
        {
            Categories = categories.Select(ProductMapper.ToVM).ToList(),
            NewProducts = ProductMapper.ToVMList(featured.Take(4)),
            BestSellers = ProductMapper.ToVMList(featured.Skip(4).Take(4))
        };
        return View(vm);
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
