using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using MitsubishiShop.Models;

namespace MitsubishiShop.ViewModels;

public class TrangChuViewModel
{
    public List<DongXe> DongXes { get; set; } = new();
    public List<PhienBanXe> XeMoi { get; set; } = new();
    public List<KhuyenMai> KhuyenMais { get; set; } = new();
    public List<TinTuc> TinTucs { get; set; } = new();
}

/// <summary>Danh sách xe kèm bộ lọc và phân trang.</summary>
public class DanhSachXeViewModel
{
    public string? TuKhoa { get; set; }
    public int? DongXeId { get; set; }
    public int? GiaTu { get; set; }       // triệu đồng
    public int? GiaDen { get; set; }      // triệu đồng
    public int? NamTu { get; set; }
    public int? OdoToiDa { get; set; }
    public string SapXep { get; set; } = "gia-tang";
    public int Trang { get; set; } = 1;
    public int TongTrang { get; set; }
    public int TongSo { get; set; }
    public List<PhienBanXe> DanhSach { get; set; } = new();
    public List<DongXe> DongXes { get; set; } = new();

    /// <summary>Tạo bộ tham số URL cho liên kết phân trang, giữ nguyên bộ lọc.</summary>
    public Dictionary<string, string?> ThamSo(int trang) => new()
    {
        ["tuKhoa"] = TuKhoa,
        ["dongXeId"] = DongXeId?.ToString(),
        ["giaTu"] = GiaTu?.ToString(),
        ["giaDen"] = GiaDen?.ToString(),
        ["namTu"] = NamTu?.ToString(),
        ["odoToiDa"] = OdoToiDa?.ToString(),
        ["sapXep"] = SapXep,
        ["trang"] = trang.ToString()
    };
}

public class ChiTietXeViewModel
{
    public PhienBanXe Xe { get; set; } = null!;
    public List<KhuyenMai> KhuyenMais { get; set; } = new();
    public List<PhienBanXe> XeTuongTu { get; set; } = new();
}

public class DatXeViewModel
{
    public int XeId { get; set; }

    [Display(Name = "Ghi chú / nhu cầu của bạn")]
    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    public string? GhiChu { get; set; }

    /// <summary>Kiểm tra trong Controller (bắt buộc phải tick trước khi gửi).</summary>
    [Display(Name = "Tôi hiểu yêu cầu đặt xe chưa phải hợp đồng mua bán hay thanh toán")]
    public bool DongYDieuKien { get; set; }

    [ValidateNever]
    public PhienBanXe? Xe { get; set; }
}

public class LaiThuViewModel
{
    [Display(Name = "Chọn xe")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn xe.")]
    public int XeId { get; set; }

    [Display(Name = "Thời gian mong muốn")]
    [Required(ErrorMessage = "Vui lòng chọn thời gian hẹn.")]
    [DataType(DataType.DateTime)]
    public DateTime NgayHen { get; set; } = DateTime.Today.AddDays(1).AddHours(9);

    [ValidateNever]
    public List<SelectListItem> DanhSachXe { get; set; } = new();
}

public class BaoGiaViewModel
{
    public int XeId { get; set; }

    [Display(Name = "Nội dung cần tư vấn")]
    [StringLength(1000, ErrorMessage = "Nội dung tối đa 1000 ký tự.")]
    public string? NoiDung { get; set; }

    [ValidateNever]
    public PhienBanXe? Xe { get; set; }
}

public class LichSuYeuCauViewModel
{
    public List<DatXe> DatXes { get; set; } = new();
    public List<LaiThu> LaiThus { get; set; } = new();
    public List<BaoGia> BaoGias { get; set; } = new();
}

/// <summary>Dữ liệu cho nút Hủy yêu cầu (partial _NutHuy).</summary>
public record NutHuyViewModel(LoaiYeuCau Loai, int Id, TrangThaiYeuCau TrangThai);
