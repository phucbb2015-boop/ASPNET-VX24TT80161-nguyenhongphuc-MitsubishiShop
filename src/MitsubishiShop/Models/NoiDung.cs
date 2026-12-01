using System.ComponentModel.DataAnnotations;

namespace MitsubishiShop.Models;

/// <summary>Chương trình khuyến mãi (bảng KhuyenMai).</summary>
public class KhuyenMai
{
    public int Id { get; set; }

    [Display(Name = "Áp dụng cho xe")]
    public int? PhienBanXeId { get; set; }
    public PhienBanXe? PhienBanXe { get; set; }

    [Display(Name = "Tiêu đề")]
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề.")]
    [StringLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự.")]
    public string TieuDe { get; set; } = string.Empty;

    [Display(Name = "Bắt đầu")]
    public DateTime BatDau { get; set; } = DateTime.Today;

    [Display(Name = "Kết thúc")]
    public DateTime KetThuc { get; set; } = DateTime.Today.AddDays(30);

    [Display(Name = "Nội dung / điều kiện")]
    [Required(ErrorMessage = "Vui lòng nhập nội dung.")]
    public string NoiDung { get; set; } = string.Empty;

    public bool DangDienRa(DateTime thoiDiem) => BatDau <= thoiDiem && KetThuc >= thoiDiem;
}

/// <summary>Bài tin tức (bảng TinTuc).</summary>
public class TinTuc
{
    public int Id { get; set; }

    [Display(Name = "Tiêu đề")]
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề.")]
    [StringLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự.")]
    public string TieuDe { get; set; } = string.Empty;

    [Display(Name = "Nội dung")]
    [Required(ErrorMessage = "Vui lòng nhập nội dung.")]
    public string NoiDung { get; set; } = string.Empty;

    [Display(Name = "Ngày đăng")]
    public DateTime NgayDang { get; set; } = DateTime.Now;

    [Display(Name = "Hiển thị công khai")]
    public bool HienThi { get; set; } = true;
}

public class ErrorViewModel
{
    public int? MaLoi { get; set; }
}
