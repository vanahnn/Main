using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Lịch sử xử lý đơn hàng (OrderStatusHistories)
/// Ghi lại từng mốc thay đổi trạng thái của đơn hàng.
/// </summary>
[Table("OrderStatusHistories")]
public class OrderStatusHistory
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [ForeignKey("OrderId")]
    public virtual Order? Order { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Trạng thái")]
    public string Status { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Ghi chú xử lý")]
    public string? Note { get; set; }

    [Display(Name = "Thời gian")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
