using ForHer.Web.Models;

namespace ForHer.Web.Models.ViewModels;

// Chuyển đổi giữa entity (DB) và ViewModel (giao diện)
public static class ProductMapper
{
    public static ProductVM ToVM(Product p)
    {
        var variants = p.Variants?.Where(v => v.IsActive).ToList() ?? new List<ProductVariant>();

        var colors = variants
            .GroupBy(v => new { v.ColorName, v.ColorHex })
            .Select(g => new ColorVM { Name = g.Key.ColorName, Hex = g.Key.ColorHex })
            .ToList();

        var sizes = variants.Select(v => v.Size).Distinct().ToList();

        var gallery = (p.Images ?? new List<ProductImage>())
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.DisplayOrder)
            .Select(i => i.ImageUrl)
            .ToList();

        return new ProductVM
        {
            Id = p.Id,
            Name = p.Name,
            Category = p.Category?.Name ?? string.Empty,
            Price = p.Price,
            OldPrice = p.OldPrice,
            InStock = p.InStock,
            Material = p.Material,
            Description = p.Description ?? string.Empty,
            Colors = colors,
            Sizes = sizes,
            Gallery = gallery
        };
    }

    public static CategoryVM ToVM(Category c) => new()
    {
        Name = c.Name,
        ImageUrl = c.ImageUrl ?? string.Empty
    };

    public static List<ProductVM> ToVMList(IEnumerable<Product> products) =>
        products.Select(ToVM).ToList();
}
