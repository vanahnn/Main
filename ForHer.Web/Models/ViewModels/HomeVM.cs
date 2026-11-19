namespace ForHer.Web.Models.ViewModels;

// Dữ liệu cho trang chủ
public class HomeVM
{
    public List<Banner> Banners { get; set; } = new();
    public List<CategoryVM> Categories { get; set; } = new();
    public List<ProductVM> NewProducts { get; set; } = new();
    public List<ProductVM> BestSellers { get; set; } = new();
}

// Dữ liệu cho trang chi tiết sản phẩm
public class ProductDetailsVM
{
    public ProductVM Product { get; set; } = new();
    public List<ProductVM> Related { get; set; } = new();   // sản phẩm liên quan
}
