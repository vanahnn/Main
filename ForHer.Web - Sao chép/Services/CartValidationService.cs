
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForHer.Web.Data;
using ForHer.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Services
{
    public class CartValidationService
    {
        private readonly ApplicationDbContext _context;

        public CartValidationService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Kiểm tra giỏ hàng trước khi đặt hàng
        public async Task<CartValidationResult> ValidateAsync(
            List<CartItemVM> cart)
        {
            // 1. Kiểm tra giỏ hàng trống
            if (cart == null || !cart.Any())
            {
                return Invalid("Giỏ hàng đang trống.");
            }

            // 2. Kiểm tra số lượng hợp lệ
            if (cart.Any(x => x.Quantity <= 0))
            {
                return Invalid("Số lượng sản phẩm không hợp lệ.");
            }

            // 3. Kiểm tra biến thể trùng
            if (cart.GroupBy(x => x.ProductVariantId)
                    .Any(g => g.Count() > 1))
            {
                return Invalid("Giỏ hàng có biến thể bị trùng.");
            }

            var validatedItems = new List<CartItemVM>();

            // 4. Kiểm tra từng sản phẩm
            foreach (var item in cart)
            {
                var variant = await _context.ProductVariants
                    .AsNoTracking()
                    .FirstOrDefaultAsync(v =>
                        v.ProductVariantId == item.ProductVariantId &&
                        v.ProductId == item.ProductId);

                if (variant == null)
                {
                    return Invalid(
                        "Biến thể sản phẩm không còn tồn tại.");
                }

                // 5. Kiểm tra tồn kho theo size/màu
                if (item.Quantity > variant.StockQuantity)
                {
                    return Invalid(
                        $"Size {variant.Size}, màu {variant.Color} " +
                        $"chỉ còn {variant.StockQuantity} sản phẩm.");
                }

                // 6. Kiểm tra sản phẩm có tồn tại
                var product = await _context.Products
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p =>
                        p.ProductId == item.ProductId);

                if (product == null)
                {
                    return Invalid("Sản phẩm không còn tồn tại.");
                }

                // 7. Cập nhật thông tin từ database
                validatedItems.Add(new CartItemVM
                {
                    ProductId = product.ProductId,
                    ProductVariantId = variant.ProductVariantId,
                    ProductName = product.ProductName,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = item.Quantity,
                    Size = variant.Size,
                    Color = variant.Color
                });
            }

            // 8. Trả về giỏ hàng hợp lệ
            return new CartValidationResult
            {
                IsValid = true,
                Message = "Giỏ hàng hợp lệ.",
                Items = validatedItems,
                TotalAmount = validatedItems.Sum(x => x.TotalPrice)
            };
        }

        private static CartValidationResult Invalid(string message)
        {
            return new CartValidationResult
            {
                IsValid = false,
                Message = message
            };
        }
    }
}
