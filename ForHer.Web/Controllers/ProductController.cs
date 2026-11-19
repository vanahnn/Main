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

    // Danh sách sản phẩm: /Product?q=...&category=...&filter=...&price=...&size=...&color=...&sort=...
    public async Task<IActionResult> Index(
        string? q,
        string? category,
        string? filter,
        string? price,
        string? size,
        string? color,
        string? sort)
    {
        var categories = await _categories.GetAllAsync(onlyActive: true);

        int? categoryId = null;
        string? matchedCategoryName = null;
        if (!string.IsNullOrWhiteSpace(category))
        {
            var catSlug = SlugHelper.Generate(category);
            var matchedCat = categories.FirstOrDefault(c =>
                c.Name.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase) ||
                c.Slug.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase) ||
                c.Slug.Equals(catSlug, StringComparison.OrdinalIgnoreCase));

            if (matchedCat != null)
            {
                categoryId = matchedCat.Id;
                matchedCategoryName = matchedCat.Name;
            }
        }

        // Xử lý bộ lọc thông minh: Sản phẩm mới, Ưu đãi đặc quyền, hoặc Bộ sưu tập
        bool isNewFilter = string.Equals(filter, "new", StringComparison.OrdinalIgnoreCase) ||
                           (q != null && q.Contains("Mới", StringComparison.OrdinalIgnoreCase));
        bool isSaleFilter = string.Equals(filter, "sale", StringComparison.OrdinalIgnoreCase) ||
                            (q != null && q.Contains("Ưu đãi", StringComparison.OrdinalIgnoreCase));

        var list = await _products.GetCatalogAsync(null, categoryId);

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
            if (q.Contains("Vân Hạ", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(p => p.Category?.Name == "Áo dài" || p.Name.Contains("Áo dài") || p.Name.Contains("Vân Hạ")).ToList();
                ViewBag.BannerTitle = "Bộ Sưu Tập: Vân Hạ 2026";
                ViewBag.BannerDesc = "Nét đẹp truyền thống kết hợp tinh thần Quiet Luxury, chất liệu tơ lụa thượng hạng chuẩn mực.";
            }
            else if (q.Contains("Hương Sắc", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(p => p.Category?.Name == "Đầm" || p.Category?.Name == "Áo sơ mi" || p.Name.Contains("Hương Sắc")).ToList();
                ViewBag.BannerTitle = "Bộ Sưu Tập: Hương Sắc Nàng Thơ";
                ViewBag.BannerDesc = "Bay bổng và thanh tao với tơ voan nhẹ nhàng, lý tưởng cho những ngày dạo phố hay công sở.";
            }
            else if (q.Contains("Dạ Khúc", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(p => p.Category?.Name == "Đầm" || p.Category?.Name == "Chân váy" || p.Name.Contains("Dạ Khúc")).ToList();
                ViewBag.BannerTitle = "Bộ Sưu Tập: Dạ Khúc Ánh Kim";
                ViewBag.BannerDesc = "Đầm nhung tuyết và chân váy satin quý phái, đồng hành cùng nàng trong những buổi dạ tiệc sang trọng.";
            }
            else
            {
                var kw = q.Trim();
                var kwSlug = SlugHelper.Generate(kw);
                list = list.Where(p =>
                    p.Name.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    p.Sku.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty(p.Slug) && !string.IsNullOrEmpty(kwSlug) && p.Slug.Contains(kwSlug, StringComparison.OrdinalIgnoreCase)) ||
                    SlugHelper.Generate(p.Name).Contains(kwSlug, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
        }

        // Lọc theo khoảng giá (KH3.2)
        if (!string.IsNullOrWhiteSpace(price))
        {
            list = price switch
            {
                "under400" => list.Where(p => p.Price < 400000).ToList(),
                "under500" => list.Where(p => p.Price < 500000).ToList(),
                "400to700" => list.Where(p => p.Price >= 400000 && p.Price <= 700000).ToList(),
                "over700" => list.Where(p => p.Price > 700000).ToList(),
                _ => list
            };
        }

        // Lọc theo kích cỡ Size (KH3.2)
        if (!string.IsNullOrWhiteSpace(size))
        {
            var sz = size.Trim();
            list = list.Where(p =>
                p.Variants.Any(v => string.Equals(v.Size, sz, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }

        // Lọc theo màu sắc (KH3.2)
        if (!string.IsNullOrWhiteSpace(color))
        {
            var colSlug = SlugHelper.Generate(color.Trim());
            list = list.Where(p =>
                p.Variants.Count == 0 ||
                p.Variants.Any(v =>
                    v.ColorName.Contains(color.Trim(), StringComparison.OrdinalIgnoreCase) ||
                    SlugHelper.Generate(v.ColorName).Contains(colSlug, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }

        // Sắp xếp (Mới nhất / Giá tăng dần / Giá giảm dần)
        list = sort switch
        {
            "price_asc" => list.OrderBy(p => p.Price).ToList(),
            "price_desc" => list.OrderByDescending(p => p.Price).ToList(),
            _ => list.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id).ToList()
        };

        ViewBag.Keyword = q;
        ViewBag.Category = matchedCategoryName ?? category;
        ViewBag.Filter = filter;
        ViewBag.Price = price ?? "all";
        ViewBag.Size = size ?? "";
        ViewBag.Color = color ?? "";
        ViewBag.Sort = sort ?? "newest";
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
