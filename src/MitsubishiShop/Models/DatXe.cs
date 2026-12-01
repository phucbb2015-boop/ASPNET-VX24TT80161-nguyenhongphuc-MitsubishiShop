using System.ComponentModel.DataAnnotations;

namespace MitsubishiShop.Models;

/// <summary>Yêu cầu đặt xe (giữ chỗ) của khách hàng. Không phải thanh toán (QT09).</summary>
public class DatXe : IYeuCau
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int PhienBanXeId { get; set; }
    public PhienBanXe? PhienBanXe { get; set; }

    /// <summary>Giá tại thời điểm gửi, lấy từ CSDL phía máy chủ (QT02, QT08).</summary>
    public decimal GiaThamKhao { get; set; }

    public DateTime NgayTao { get; set; }

    public TrangThaiYeuCau TrangThai { get; set; } = TrangThaiYeuCau.ChoXuLy;

    [StringLength(500)]
    public string? GhiChu { get; set; }
}

/// <summary>Lịch hẹn xem / lái thử xe.</summary>
public class LaiThu : IYeuCau
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int PhienBanXeId { get; set; }
    public PhienBanXe? PhienBanXe { get; set; }

    public DateTime NgayHen { get; set; }

    public DateTime NgayTao { get; set; }

    public TrangThaiYeuCau TrangThai { get; set; } = TrangThaiYeuCau.ChoXuLy;
}

/// <summary>Yêu cầu báo giá.</summary>
public class BaoGia : IYeuCau
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int PhienBanXeId { get; set; }
    public PhienBanXe? PhienBanXe { get; set; }

    [StringLength(1000)]
    public string? NoiDung { get; set; }

    /// <summary>Giá do nhân viên tư vấn nhập sau khi xử lý.</summary>
    public decimal? GiaTuVan { get; set; }

    public DateTime NgayTao { get; set; }

    public TrangThaiYeuCau TrangThai { get; set; } = TrangThaiYeuCau.ChoXuLy;
}
