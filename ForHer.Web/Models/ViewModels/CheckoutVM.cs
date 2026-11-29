using System.ComponentModel.DataAnnotations;

namespace ForHer.Web.Models.ViewModels;

/// <summary>
/// Dữ liệu biểu mẫu đặt hàng (Checkout)
/// </summary>
public class CheckoutVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên của bạn")]
    [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [RegularExpression(@"^0[35789][0-9]{8}$", ErrorMessage = "Số điện thoại không hợp lệ (gồm 10 số, bắt đầu bằng 03, 05, 07, 08, 09)")]
    [Display(Name = "Số điện thoại nhận hàng")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ")]
    [Display(Name = "Địa chỉ Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn hình thức nhận hàng")]
    [Display(Name = "Hình thức nhận hàng")]
    public string DeliveryType { get; set; } = "GiaoHang"; // "GiaoHang" hoặc "NhanTaiShowroom"

    [Display(Name = "Showroom nhận hàng (nếu chọn nhận tại showroom)")]
    public string? SelectedShowroom { get; set; } = "Showroom Quận 3 (68 Nguyễn Đình Chiểu, P. Đa Kao)";

    [Display(Name = "Chi nhánh Showroom ưu tiên")]
    public string? HeaderShowroom { get; set; }

    [StringLength(300, ErrorMessage = "Địa chỉ không vượt quá 300 ký tự")]
    [Display(Name = "Địa chỉ giao hàng")]
    public string? Address { get; set; }

    [Display(Name = "Tỉnh / Thành phố")]
    public string City { get; set; } = "TP. Hồ Chí Minh";

    [Display(Name = "Quận / Huyện")]
    public string? District { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
    [Display(Name = "Phương thức thanh toán")]
    public string PaymentMethod { get; set; } = "COD"; // COD, MoMo, ChuyenKhoan

    [StringLength(500)]
    [Display(Name = "Ghi chú cho đơn hàng")]
    public string? Notes { get; set; }

    // Giỏ hàng hiện tại phục vụ hiển thị tóm tắt đơn hàng
    public CartVM Cart { get; set; } = new();
}

/// <summary>
/// Dữ liệu hiển thị trang Đặt hàng thành công
/// </summary>
public class OrderSuccessVM
{
    public string OrderCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string DeliveryType { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
    public List<CartItemVM> Items { get; set; } = new();
}
