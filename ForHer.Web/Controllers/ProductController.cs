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

    // Danh sách sản phẩm: /Product hoặc /Product/Index?q=...&category=...&filter=...
    public async Task<IActionResult> Index(string? q, string? category, string? filter)
    {
        var categories = await _categories.GetAllAsync(onlyActive: true);

        int? categoryId = null;
        if (!string.IsNullOrWhiteSpace(category))
            categoryId = categories.FirstOrDefault(c => c.Name.Equals(category, StringComparison.OrdinalIgnoreCase) || c.Slug.Equals(category, StringComparison.OrdinalIgnoreCase))?.Id;

        // Xử lý bộ lọc thông minh: Sản phẩm mới, Ưu đãi đặc quyền, hoặc Bộ sưu tập
        string? searchTerm = q;
        bool isNewFilter = string.Equals(filter, "new", StringComparison.OrdinalIgnoreCase) || (q != null && q.Contains("Mới", StringComparison.OrdinalIgnoreCase));
        bool isSaleFilter = string.Equals(filter, "sale", StringComparison.OrdinalIgnoreCase) || (q != null && q.Contains("Ưu đãi", StringComparison.OrdinalIgnoreCase));

        if (isNewFilter || isSaleFilter)
        {
            searchTerm = null; // Bỏ lọc từ khóa chữ để lấy danh sách đầy đủ trước khi lọc cờ
        }

        var list = await _products.GetCatalogAsync(searchTerm, categoryId);

        if (isNewFilter)
        {
            list = list.Where(p => p.IsNewArrival).ToList();
            if (list.Count == 0) list = list.Take(6).ToList();
            ViewBag.BannerTitle = "Sản Phẩm Mới (New Arrivals)";
            ViewBag.BannerDesc = "Những tuyệt tác vừa ra mắt trong mùa thời trang 2026, tôn vinh khí chất thanh thuần của nàng.";
        }
        else if (isSaleFilter)
        {
            list = list.Where(p => p.OldPrice.HasValue && p.OldPrice.Value > p.Price).ToList();
            ViewBag.BannerTitle = "Ưu Đãi Đặc Quyền";
            ViewBag.BannerDesc = "Mức giá tri ân đặc quyền dành riêng cho khách hàng ForHer với số lượng giới hạn.";
        }
        else if (!string.IsNullOrWhiteSpace(q))
        {
            if (q.Contains("Vân Hạ"))
            {
                list = list.Where(p => p.Category?.Name == "Áo dài" || p.Name.Contains("Áo dài") || p.Name.Contains("Vân Hạ")).ToList();
                ViewBag.BannerTitle = "Bộ Sưu Tập: Vân Hạ 2026";
                ViewBag.BannerDesc = "Nét đẹp truyền thống kết hợp tinh thần Quiet Luxury, chất liệu tơ lụa thượng hạng chuẩn mực.";
            }
            else if (q.Contains("Hương Sắc"))
            {
                list = list.Where(p => p.Category?.Name == "Đầm" || p.Category?.Name == "Áo sơ mi" || p.Name.Contains("Hương Sắc")).ToList();
                ViewBag.BannerTitle = "Bộ Sưu Tập: Hương Sắc Nàng Thơ";
                ViewBag.BannerDesc = "Bay bổng và thanh tao với tơ voan nhẹ nhàng, lý tưởng cho những ngày dạo phố hay công sở.";
            }
            else if (q.Contains("Dạ Khúc"))
            {
                list = list.Where(p => p.Category?.Name == "Đầm" || p.Category?.Name == "Chân váy" || p.Name.Contains("Dạ Khúc")).ToList();
                ViewBag.BannerTitle = "Bộ Sưu Tập: Dạ Khúc Ánh Kim";
                ViewBag.BannerDesc = "Đầm nhung tuyết và chân váy satin quý phái, đồng hành cùng nàng trong những buổi dạ tiệc sang trọng.";
            }
        }

        ViewBag.Keyword = q;
        ViewBag.Category = category;
        ViewBag.Filter = filter;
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
