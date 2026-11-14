using ForHer.Web.Models.ViewModels;
using ForHer.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ForHer.Web.ViewComponents;

// Menu danh mục dùng ở header, dữ liệu lấy trực tiếp từ CSDL
public class CategoryMenuViewComponent : ViewComponent
{
    private readonly ICategoryService _categories;
    public CategoryMenuViewComponent(ICategoryService categories) => _categories = categories;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var categories = await _categories.GetAllAsync(onlyActive: true);
        return View(categories.Select(ProductMapper.ToVM).ToList());
    }
}
