using System.ComponentModel.DataAnnotations;

namespace MitsubishiShop.Models;

/// <summary>
/// Bản ghi của từng chiếc xe đăng bán (bảng PhienBanXe).
/// Xe đã qua sử dụng nên SoLuong chỉ nhận 0 (đã bán) hoặc 1 (còn xe).
/// </summary>
public class PhienBanXe
{
    public int Id { get; set; }

    [Display(Name = "Dòng xe")]
    public int DongXeId { get; set; }
    public DongXe? DongXe { get; set; }

    [Display(Name = "Tên phiên bản")]
    [Required, StringLength(150)]
    public string TenPhienBan { get; set; } = string.Empty;

    [Display(Name = "Giá niêm yết (VND)")]
    public decimal GiaNiemYet { get; set; }

    [Display(Name = "Động cơ")]
    [StringLength(100)]
    public string? DongCo { get; set; }

    [Display(Name = "Hộp số")]
    [StringLength(100)]
    public string? HopSo { get; set; }

    [Display(Name = "Số chỗ")]
    public int SoCho { get; set; }

    [Display(Name = "Số lượng")]
    public int SoLuong { get; set; }

    [Display(Name = "Hiển thị công khai")]
    public bool HienThi { get; set; } = true;

    [Display(Name = "Năm sản xuất")]
    public int NamSanXuat { get; set; }

    [Display(Name = "ODO (km)")]
    public int OdoKm { get; set; }

    [Display(Name = "Màu sắc")]
    [Required, StringLength(50)]
    public string MauSac { get; set; } = string.Empty;

    [Display(Name = "Tình trạng")]
    [Required, StringLength(150)]
    public string TinhTrang { get; set; } = string.Empty;

    [Display(Name = "Bảo hành")]
    [StringLength(250)]
    public string? BaoHanh { get; set; }

    [Display(Name = "Xuất xứ")]
    [StringLength(100)]
    public string? XuatXu { get; set; }

    public ICollection<HinhAnhXe> HinhAnhs { get; set; } = new List<HinhAnhXe>();
    public ICollection<KhuyenMai> KhuyenMais { get; set; } = new List<KhuyenMai>();

    /// <summary>Tên đầy đủ để hiển thị, ví dụ "Xpander Premium 1.5L AT 2022".</summary>
    public string TenDayDu => $"{TenPhienBan} {NamSanXuat}";

    /// <summary>Đường dẫn ảnh đại diện (ảnh có thứ tự nhỏ nhất).</summary>
    public string AnhDaiDien =>
        HinhAnhs.OrderBy(h => h.ThuTu).Select(h => h.DuongDan).FirstOrDefault() ?? "/images/xe/mac-dinh.svg";

    public bool ConXe => SoLuong > 0;
}
