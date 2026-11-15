
namespace ForHer.Web.Models.ViewModels
{
    public class CartItemVM
    {
        // Mã sản phẩm
        public int ProductId { get; set; }

        // Mã biến thể sản phẩm (Size + Màu)
        public int ProductVariantId { get; set; }

        // Tên sản phẩm
        public string ProductName { get; set; } = string.Empty;

        // Hình ảnh sản phẩm
        public string? ImageUrl { get; set; }

        // Giá bán
        public decimal Price { get; set; }

        // Số lượng mua
        public int Quantity { get; set; }

        // Size sản phẩm
        public string Size { get; set; } = string.Empty;

        // Màu sắc sản phẩm
        public string Color { get; set; } = string.Empty;

        // Thành tiền
        public decimal TotalPrice => Price * Quantity;
    }
}
