using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Bảng màu thời trang (Tên màu, Mã Hex hiển thị)
/// </summary>
[Table("Colors")]
public class Color
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã màu không được để trống")]
    [StringLength(30)]
    [Display(Name = "Mã màu")]
    public string Code { get; set; } = "HONG";

    [Required(ErrorMessage = "Tên màu không được để trống")]
    [StringLength(50)]
    [Display(Name = "Tên màu sắc")]
    public string Name { get; set; } = "Hồng pastel";

    [Required(ErrorMessage = "Mã màu Hex không được để trống")]
    [StringLength(20)]
    [Display(Name = "Mã màu Hex")]
    public string HexCode { get; set; } = "#F3A6B2";

    [Display(Name = "Thứ tự sắp xếp")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "Trạng thái kích hoạt")]
    public bool IsActive { get; set; } = true;
}
