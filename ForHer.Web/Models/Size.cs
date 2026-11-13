using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForHer.Web.Models;

/// <summary>
/// Thực thể Kích cỡ thời trang (S, M, L, XL, Freesize)
/// </summary>
[Table("Sizes")]
public class Size
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã kích cỡ không được để trống")]
    [StringLength(20)]
    [Display(Name = "Mã kích cỡ")]
    public string Code { get; set; } = "M";

    [Required(ErrorMessage = "Tên kích cỡ không được để trống")]
    [StringLength(50)]
    [Display(Name = "Tên kích cỡ")]
    public string Name { get; set; } = "Size M (Vừa vặn)";

    [Display(Name = "Thứ tự sắp xếp")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "Trạng thái kích hoạt")]
    public bool IsActive { get; set; } = true;
}
