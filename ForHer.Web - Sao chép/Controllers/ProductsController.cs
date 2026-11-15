
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ForHer.Web.Data;
using ForHer.Web.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // 1. DANH SÁCH SẢN PHẨM
        [HttpGet]
        public async Task<IActionResult> Index(
            string? search, int? categoryId)
        {
            var products = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                products = products.Where(p =>
                    p.ProductName.Contains(search) ||
                    p.ProductId.ToString() == search);
            }

            if (categoryId.HasValue)
            {
                products = products.Where(p =>
                    p.CategoryId == categoryId.Value);
            }

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;

            await LoadCategories();

            return View(await products
                .OrderByDescending(p => p.ProductId)
                .ToListAsync());
        }

        // 2. CHI TIẾT SẢN PHẨM
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // 3. FORM THÊM SẢN PHẨM
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategories();
            return View();
        }

        // 4. LƯU SẢN PHẨM MỚI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            string productName,
            string? description,
            decimal price,
            int stockQuantity,
            int categoryId,
            IFormFile? imageFile)
        {
            await ValidateProduct(
                productName, price,
                stockQuantity, categoryId);

            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View();
            }

            string? imageUrl;

            try
            {
                imageUrl = await SaveProductImageAsync(imageFile);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("imageFile", ex.Message);
                await LoadCategories();
                return View();
            }

            var product = new Product
            {
                ProductName = productName.Trim(),
                Description = description,
                Price = price,
                StockQuantity = stockQuantity,
                CategoryId = categoryId,
                ImageUrl = imageUrl,
                CreatedAt = DateTime.Now
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm sản phẩm thành công!";

            return RedirectToAction(nameof(Index));
        }

        // 5. FORM CHỈNH SỬA SẢN PHẨM
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            await LoadCategories();
            return View(product);
        }

        // 6. CẬP NHẬT SẢN PHẨM
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            string productName,
            string? description,
            decimal price,
            int stockQuantity,
            int categoryId,
            IFormFile? imageFile)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            await ValidateProduct(
                productName, price,
                stockQuantity, categoryId);

            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(product);
            }

            string? newImageUrl;

            try
            {
                newImageUrl = await SaveProductImageAsync(imageFile);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("imageFile", ex.Message);
                await LoadCategories();
                return View(product);
            }

            product.ProductName = productName.Trim();
            product.Description = description;
            product.Price = price;
            product.StockQuantity = stockQuantity;
            product.CategoryId = categoryId;

            // Chỉ đổi ảnh khi chọn file mới
            if (newImageUrl != null)
            {
                product.ImageUrl = newImageUrl;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật sản phẩm thành công!";

            return RedirectToAction(nameof(Index));
        }

        // 7. XÓA SẢN PHẨM
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            bool hasOrders = await _context.OrderDetails
                .AnyAsync(od => od.ProductId == id);

            if (hasOrders)
            {
                TempData["Error"] =
                    "Không thể xóa sản phẩm đã phát sinh đơn hàng.";

                return RedirectToAction(nameof(Index));
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa sản phẩm thành công!";

            return RedirectToAction(nameof(Index));
        }

        // 8. KIỂM TRA DỮ LIỆU
        private async Task ValidateProduct(
            string productName,
            decimal price,
            int stockQuantity,
            int categoryId)
        {
            if (string.IsNullOrWhiteSpace(productName))
            {
                ModelState.AddModelError(
                    "productName",
                    "Vui lòng nhập tên sản phẩm.");
            }

            if (price <= 0)
            {
                ModelState.AddModelError(
                    "price",
                    "Giá bán phải lớn hơn 0.");
            }

            if (stockQuantity < 0)
            {
                ModelState.AddModelError(
                    "stockQuantity",
                    "Số lượng tồn kho không được âm.");
            }

            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == categoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    "categoryId",
                    "Vui lòng chọn danh mục hợp lệ.");
            }
        }

        // 9. LẤY DANH SÁCH DANH MỤC
        private async Task LoadCategories()
        {
            ViewBag.Categories = await _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        // 10. UPLOAD HÌNH ẢNH
        private async Task<string?> SaveProductImageAsync(
            IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            const long maxSize = 5 * 1024 * 1024;

            if (imageFile.Length > maxSize)
            {
                throw new InvalidOperationException(
                    "Ảnh không được vượt quá 5 MB.");
            }

            string extension = Path.GetExtension(
                imageFile.FileName).ToLowerInvariant();

            string[] allowed =
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            if (!allowed.Contains(extension))
            {
                throw new InvalidOperationException(
                    "Chỉ chấp nhận JPG, JPEG, PNG hoặc WEBP.");
            }

            // Kiểm tra chữ ký file ảnh
            byte[] header = new byte[12];

            using (var stream = imageFile.OpenReadStream())
            {
                int count = await stream.ReadAsync(
                    header.AsMemory(0, header.Length));

                if (count < 12)
                {
                    throw new InvalidOperationException(
                        "File ảnh không hợp lệ.");
                }
            }

            bool isJpeg =
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF;

            bool isPng =
                header[0] == 0x89 &&
                header[1] == 0x50 &&
                header[2] == 0x4E &&
                header[3] == 0x47;

            bool isWebp =
                System.Text.Encoding.ASCII
                    .GetString(header, 0, 4) == "RIFF" &&
                System.Text.Encoding.ASCII
                    .GetString(header, 8, 4) == "WEBP";

            bool validFormat = extension switch
            {
                ".jpg" or ".jpeg" => isJpeg,
                ".png" => isPng,
                ".webp" => isWebp,
                _ => false
            };

            if (!validFormat)
            {
                throw new InvalidOperationException(
                    "Nội dung file không đúng định dạng ảnh.");
            }

            string webRoot = _environment.WebRootPath
                ?? Path.Combine(
                    _environment.ContentRootPath, "wwwroot");

            string folder = Path.Combine(
                webRoot, "images", "products");

            Directory.CreateDirectory(folder);

            string fileName =
                Guid.NewGuid().ToString("N") + extension;

            string filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(
                filePath, FileMode.CreateNew))
            {
                await imageFile.CopyToAsync(stream);
            }

            return "/images/products/" + fileName;
        }
    }
}
