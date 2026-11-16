using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Đơn hàng (Orders)
/// </summary>
[Table("Orders")]
public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Mã đơn hàng")]
    public string OrderCode { get; set; } = string.Empty;

    [Display(Name = "Mã khách hàng")]
    public int? CustomerId { get; set; }

    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
    [StringLength(150)]
    [Display(Name = "Họ tên người nhận")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [StringLength(20)]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [Display(Name = "Số điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(100)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
    [StringLength(300)]
    [Display(Name = "Địa chỉ nhận hàng")]
    public string ShippingAddress { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Hình thức nhận hàng")]
    public string DeliveryType { get; set; } = "Giao hàng tận nơi"; // hoặc "Nhận tại Showroom"

    [StringLength(50)]
    [Display(Name = "Phương thức thanh toán")]
    public string PaymentMethod { get; set; } = "COD"; // COD, MoMo, ChuyenKhoan

    [StringLength(10)]
    [Display(Name = "Showroom lấy hàng (Q3/Q6)")]
    public string? ShowroomCode { get; set; } // "Q3" hoặc "Q6" - dùng để xác định kho khi trừ/hoàn tồn

    [Display(Name = "Đã trừ tồn kho")]
    public bool IsStockDeducted { get; set; } = false;

    [StringLength(500)]
    [Display(Name = "Ghi chú đơn hàng")]
    public string? Notes { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Tạm tính")]
    public decimal SubTotal { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Phí vận chuyển")]
    public decimal ShippingFee { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Tổng thanh toán")]
    public decimal TotalAmount { get; set; } = 0;

    [StringLength(50)]
    [Display(Name = "Trạng thái đơn hàng")]
    public string Status { get; set; } = "Chờ xác nhận"; // Chờ xác nhận, Đang xử lý, Đang giao, Hoàn thành, Đã hủy

    [Display(Name = "Ngày đặt hàng")]
    public DateTime OrderDate { get; set; } = DateTime.Now;

    // Quan hệ 1 - N: Một đơn hàng có nhiều chi tiết món hàng
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    // Quan hệ 1 - N: Lịch sử xử lý (thay đổi trạng thái) của đơn hàng
    public virtual ICollection<OrderStatusHistory> StatusHistories { get; set; } = new List<OrderStatusHistory>();
}
