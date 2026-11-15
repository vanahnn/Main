namespace ForHer.Web.Models.ViewModels;

// Một danh mục sản phẩm (Áo dài, Đầm, ...)
public class CategoryVM
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string Description { get; set; } = "";
    public int ProductCount { get; set; }
    public bool IsActive { get; set; } = true;
}
