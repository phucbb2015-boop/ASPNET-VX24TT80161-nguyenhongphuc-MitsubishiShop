using System.ComponentModel.DataAnnotations;

namespace MitsubishiShop.Models;

/// <summary>Dòng xe (Xpander, Xforce, Triton...). Bảng DongXe.</summary>
public class DongXe
{
    public int Id { get; set; }

    [Display(Name = "Tên dòng xe")]
    [Required(ErrorMessage = "Vui lòng nhập tên dòng xe.")]
    [StringLength(100, ErrorMessage = "Tên dòng xe tối đa 100 ký tự.")]
    public string TenDongXe { get; set; } = string.Empty;

    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Hiển thị công khai")]
    public bool HienThi { get; set; } = true;

    public ICollection<PhienBanXe> PhienBanXes { get; set; } = new List<PhienBanXe>();
}
