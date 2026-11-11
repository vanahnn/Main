using Microsoft.AspNetCore.Mvc;
using ForHer.Web.Models.ViewModels;

namespace ForHer.Web.Controllers;

public class ProductController : Controller
{
    // Danh sách sản phẩm: /Product hoặc /Product/Index?q=...&category=...
    public IActionResult Index(string? q, string? category)
    {
        IEnumerable<ProductVM> list = MockData.Products;

        if (!string.IsNullOrWhiteSpace(q))
            list = list.Where(p => p.Name.Contains(q, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(category))
            list = list.Where(p => p.Category == category);

        ViewBag.Keyword = q;
        ViewBag.Category = category;
        return View(list.ToList());
    }

    // Chi tiết sản phẩm: /Product/Details/3
    public IActionResult Details(int id)
    {
        var product = MockData.Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound();

        // Sản phẩm liên quan: cùng danh mục trước, thiếu thì lấy thêm sản phẩm khác cho đủ 4
        var related = MockData.Products.Where(p => p.Id != id && p.Category == product.Category).ToList();
        related.AddRange(MockData.Products.Where(p => p.Id != id && p.Category != product.Category));

        var vm = new ProductDetailsVM
        {
            Product = product,
            Related = related.Take(4).ToList()
        };
        return View(vm);
    }
}
