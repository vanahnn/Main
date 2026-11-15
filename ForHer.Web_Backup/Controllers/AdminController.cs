using Microsoft.AspNetCore.Mvc;
using ForHer.Web.Models.ViewModels;

namespace ForHer.Web.Controllers;

// Controller khu vực Quản trị hệ thống Admin OMS
public class AdminController : Controller
{
    // 1. Trang Dashboard tổng quan: /Admin hoặc /Admin/Index
    public IActionResult Index(string? branch)
    {
        var orders = MockData.Orders.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(branch))
        {
            orders = orders.Where(o => o.BranchName == branch);
        }

        var orderList = orders.ToList();
        var validRevenue = orderList
            .Where(o => o.Status != "Đã hủy")
            .Sum(o => o.TotalAmount);

        var vm = new AdminDashboardVM
        {
            TotalRevenue = validRevenue,
            TotalOrders = orderList.Count,
            PendingOrders = orderList.Count(o => o.Status == "Chờ xác nhận"),
            TotalProducts = MockData.Products.Count,
            LowStockCount = MockData.Products.Count(p => p.TotalStock <= 8),
            RecentOrders = orderList.Take(6).ToList(),
            LowStockProducts = MockData.Products.Where(p => p.TotalStock <= 10).OrderBy(p => p.TotalStock).ToList(),
            Categories = MockData.Categories
        };

        ViewBag.SelectedBranch = branch ?? "";
        ViewBag.ActiveMenu = "Dashboard";
        return View(vm);
    }

    // 2. Trang Quản lý sản phẩm: /Admin/Products
    public IActionResult Products(string? q, string? category, string? status)
    {
        IEnumerable<ProductVM> list = MockData.Products;

        if (!string.IsNullOrWhiteSpace(q))
        {
            list = list.Where(p =>
                p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Sku.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            list = list.Where(p => p.Category == category);
        }

        if (status == "instock")
        {
            list = list.Where(p => p.InStock && p.TotalStock > 0);
        }
        else if (status == "outofstock")
        {
            list = list.Where(p => !p.InStock || p.TotalStock == 0);
        }
        else if (status == "lowstock")
        {
            list = list.Where(p => p.TotalStock > 0 && p.TotalStock <= 8);
        }

        ViewBag.Keyword = q;
        ViewBag.Category = category;
        ViewBag.Status = status;
        ViewBag.ActiveMenu = "Products";
        return View(list.ToList());
    }

    // 3. Biểu mẫu Thêm / Chỉnh sửa sản phẩm: /Admin/ProductForm hoặc /Admin/ProductForm/2
    public IActionResult ProductForm(int? id)
    {
        ProductVM model;
        if (id.HasValue)
        {
            model = MockData.Products.FirstOrDefault(p => p.Id == id.Value) ?? new ProductVM();
            ViewBag.IsEdit = true;
        }
        else
        {
            model = new ProductVM
            {
                Id = MockData.Products.Count + 1,
                Sku = $"FH-NEW-00{MockData.Products.Count + 1}",
                Category = "Áo dài",
                InStock = true,
                StockQ3 = 10,
                StockQ6 = 10,
                Sizes = new List<string> { "S", "M", "L" },
                Gallery = new List<string> { "/images/product-1.png" }
            };
            ViewBag.IsEdit = false;
        }

        ViewBag.Categories = MockData.Categories;
        ViewBag.ActiveMenu = "Products";
        return View(model);
    }

    // 4. Trang Quản lý danh mục: /Admin/Categories
    public IActionResult Categories(int? editId, string? q)
    {
        IEnumerable<CategoryVM> list = MockData.Categories;
        if (!string.IsNullOrWhiteSpace(q))
        {
            list = list.Where(c =>
                c.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                c.Code.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        CategoryVM? editCategory = null;
        if (editId.HasValue)
        {
            editCategory = MockData.Categories.FirstOrDefault(c => c.Id == editId.Value);
        }

        ViewBag.Keyword = q;
        ViewBag.EditCategory = editCategory;
        ViewBag.ActiveMenu = "Categories";
        return View(list.ToList());
    }

    // 5. Trang Quản lý đơn hàng OMS: /Admin/Orders
    public IActionResult Orders(string? q, string? status, string? branch, string? payment)
    {
        IEnumerable<OrderVM> list = MockData.Orders;

        if (!string.IsNullOrWhiteSpace(q))
        {
            list = list.Where(o =>
                o.OrderCode.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.CustomerName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.Phone.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            list = list.Where(o => o.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(branch))
        {
            list = list.Where(o => o.BranchName == branch);
        }

        if (!string.IsNullOrWhiteSpace(payment))
        {
            list = list.Where(o => o.PaymentMethod == payment);
        }

        ViewBag.Keyword = q;
        ViewBag.Status = status;
        ViewBag.Branch = branch;
        ViewBag.Payment = payment;
        ViewBag.ActiveMenu = "Orders";
        return View(list.ToList());
    }

    // 6. Trang Chi tiết & Xử lý đơn hàng OMS: /Admin/OrderDetails?code=FH-261111-001
    public IActionResult OrderDetails(string? code)
    {
        var order = MockData.Orders.FirstOrDefault(o => o.OrderCode == code)
                    ?? MockData.Orders.First();

        ViewBag.ActiveMenu = "Orders";
        return View(order);
    }
}
