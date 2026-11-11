using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ForHer.Web.Models;
using ForHer.Web.Models.ViewModels;

namespace ForHer.Web.Controllers;

public class HomeController : Controller
{
    // Trang chủ: / hoặc /Home/Index
    public IActionResult Index()
    {
        var vm = new HomeVM
        {
            Categories = MockData.Categories,
            NewProducts = MockData.Products.Take(4).ToList(),
            BestSellers = MockData.Products.Skip(4).Take(4).ToList()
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
