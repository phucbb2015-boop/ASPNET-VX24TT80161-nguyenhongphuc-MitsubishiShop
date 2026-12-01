using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using MitsubishiShop.Models;

namespace MitsubishiShop.ViewModels;

public class DashboardViewModel
{
    public int SoDongXe { get; set; }
    public int SoXeDangBan { get; set; }
    public int SoXeDaBan { get; set; }
    public int SoKhachHang { get; set; }
    public int DatXeCho { get; set; }
    public int LaiThuCho { get; set; }
    public int BaoGiaCho { get; set; }

    /// <summary>Số lượng yêu cầu theo trạng thái, dùng cho biểu đồ Chart.js.</summary>
    public List<string> NhanTrangThai { get; set; } = new();
    public List<int> SoDatXeTheoTrangThai { get; set; } = new();
    public List<int> SoLaiThuTheoTrangThai { get; set; } = new();
    public List<int> SoBaoGiaTheoTrangThai { get; set; } = new();

    public List<DatXe> DatXeMoi { get; set; } = new();
    public List<LaiThu> LaiThuSapToi { get; set; } = new();
}

/// <summary>Form thêm / sửa xe (PhienBanXe) trong trang quản trị.</summary>
public class XeFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Dòng xe")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn dòng xe.")]
    public int DongXeId { get; set; }

    [Display(Name = "Tên phiên bản")]
    [Required(ErrorMessage = "Vui lòng nhập tên phiên bản.")]
    [StringLength(150, ErrorMessage = "Tối đa 150 ký tự.")]
    public string TenPhienBan { get; set; } = string.Empty;

    [Display(Name = "Giá niêm yết (VND)")]
    [Range(typeof(decimal), "0", "100000000000", ErrorMessage = "Giá phải từ 0 đến 100 tỷ đồng.")]
    public decimal GiaNiemYet { get; set; }

    [Display(Name = "Năm sản xuất")]
    [Range(1990, 2100, ErrorMessage = "Năm sản xuất không hợp lệ.")]
    public int NamSanXuat { get; set; } = DateTime.Today.Year;

    [Display(Name = "ODO (km)")]
    [Range(0, 2_000_000, ErrorMessage = "Số km không hợp lệ.")]
    public int OdoKm { get; set; }

    [Display(Name = "Màu sắc")]
    [Required(ErrorMessage = "Vui lòng nhập màu xe.")]
    [StringLength(50, ErrorMessage = "Tối đa 50 ký tự.")]
    public string MauSac { get; set; } = string.Empty;

    [Display(Name = "Động cơ")]
    [StringLength(100, ErrorMessage = "Tối đa 100 ký tự.")]
    public string? DongCo { get; set; }

    [Display(Name = "Hộp số")]
    [StringLength(100, ErrorMessage = "Tối đa 100 ký tự.")]
    public string? HopSo { get; set; }

    [Display(Name = "Số chỗ")]
    [Range(1, 50, ErrorMessage = "Số chỗ phải lớn hơn 0.")]
    public int SoCho { get; set; } = 5;

    [Display(Name = "Tình trạng")]
    [Required(ErrorMessage = "Vui lòng nhập tình trạng xe.")]
    [StringLength(150, ErrorMessage = "Tối đa 150 ký tự.")]
    public string TinhTrang { get; set; } = string.Empty;

    [Display(Name = "Bảo hành")]
    [StringLength(250, ErrorMessage = "Tối đa 250 ký tự.")]
    public string? BaoHanh { get; set; }

    [Display(Name = "Xuất xứ")]
    [StringLength(100, ErrorMessage = "Tối đa 100 ký tự.")]
    public string? XuatXu { get; set; }

    [Display(Name = "Còn xe")]
    public bool ConXe { get; set; } = true;

    [Display(Name = "Hiển thị công khai")]
    public bool HienThi { get; set; } = true;

    [Display(Name = "Thêm ảnh (jpg, png, webp, tối đa 2 MB/ảnh)")]
    [ValidateNever]
    public List<IFormFile>? AnhMoi { get; set; }

    [ValidateNever]
    public List<HinhAnhXe> HinhAnhs { get; set; } = new();

    [ValidateNever]
    public List<SelectListItem> DanhSachDongXe { get; set; } = new();
}

public class XuLyDatXeViewModel
{
    public int Id { get; set; }

    [Display(Name = "Trạng thái")]
    public TrangThaiYeuCau TrangThai { get; set; }

    [ValidateNever]
    public DatXe? DatXe { get; set; }
}

public class XuLyLaiThuViewModel
{
    public int Id { get; set; }

    [Display(Name = "Thời gian hẹn")]
    [DataType(DataType.DateTime)]
    public DateTime NgayHen { get; set; }

    [Display(Name = "Trạng thái")]
    public TrangThaiYeuCau TrangThai { get; set; }

    [ValidateNever]
    public LaiThu? LaiThu { get; set; }
}

public class XuLyBaoGiaViewModel
{
    public int Id { get; set; }

    [Display(Name = "Giá tư vấn (VND)")]
    [Range(typeof(decimal), "0", "100000000000", ErrorMessage = "Giá tư vấn không hợp lệ.")]
    public decimal? GiaTuVan { get; set; }

    [Display(Name = "Trạng thái")]
    public TrangThaiYeuCau TrangThai { get; set; }

    [ValidateNever]
    public BaoGia? BaoGia { get; set; }
}

public class NguoiDungViewModel
{
    public string Id { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? SoDienThoai { get; set; }
    public bool LaAdmin { get; set; }
    public bool BiKhoa { get; set; }
    public bool LaToi { get; set; }
}
