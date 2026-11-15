
using ForHer.Web.Data;
using ForHer.Web.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================
        // 1. DANH SÁCH DANH MỤC
        // GET: /Categories
        // =====================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Include(c => c.Products)
                .OrderBy(c => c.CategoryId)
                .ToListAsync();

            return View(categories);
        }

        // =====================================
        // 2. THÊM DANH MỤC
        // POST: /Categories/Create
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                TempData["Error"] =
                    "Vui lòng nhập tên danh mục.";

                return RedirectToAction(nameof(Index));
            }

            categoryName = categoryName.Trim();

            bool exists = await _context.Categories
                .AnyAsync(c => c.CategoryName == categoryName);

            if (exists)
            {
                TempData["Error"] =
                    "Tên danh mục đã tồn tại.";

                return RedirectToAction(nameof(Index));
            }

            var category = new Category
            {
                CategoryName = categoryName
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Thêm danh mục thành công!";

            return RedirectToAction(nameof(Index));
        }

        // =====================================
        // 3. CHỈNH SỬA DANH MỤC
        // POST: /Categories/Edit/1
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            string categoryName)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                TempData["Error"] =
                    "Tên danh mục không được để trống.";

                return RedirectToAction(nameof(Index));
            }

            categoryName = categoryName.Trim();

            bool exists = await _context.Categories
                .AnyAsync(c =>
                    c.CategoryName == categoryName &&
                    c.CategoryId != id);

            if (exists)
            {
                TempData["Error"] =
                    "Tên danh mục đã được sử dụng.";

                return RedirectToAction(nameof(Index));
            }

            category.CategoryName = categoryName;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Cập nhật danh mục thành công!";

            return RedirectToAction(nameof(Index));
        }

        // =====================================
        // 4. XÓA DANH MỤC
        // POST: /Categories/Delete/1
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            // Kiểm tra danh mục có sản phẩm hay không
            bool hasProducts = await _context.Products
                .AnyAsync(p => p.CategoryId == id);

            if (hasProducts)
            {
                TempData["Error"] =
                    "Không thể xóa danh mục đang có sản phẩm.";

                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Xóa danh mục thành công!";

            return RedirectToAction(nameof(Index));
        }
    }
}
