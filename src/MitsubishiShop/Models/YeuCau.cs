using System.ComponentModel.DataAnnotations;

namespace MitsubishiShop.Models;

/// <summary>Trạng thái chung của các yêu cầu đặt xe, lái thử, báo giá.</summary>
public enum TrangThaiYeuCau
{
    [Display(Name = "Chờ xử lý")] ChoXuLy = 0,
    [Display(Name = "Đã xác nhận")] DaXacNhan = 1,
    [Display(Name = "Từ chối")] TuChoi = 2,
    [Display(Name = "Đã hủy")] DaHuy = 3,
    [Display(Name = "Hoàn tất")] HoanTat = 4
}

public enum LoaiYeuCau
{
    DatXe = 1,
    LaiThu = 2,
    BaoGia = 3
}

/// <summary>Các thuộc tính chung của một yêu cầu, dùng để xử lý hủy / cập nhật trạng thái.</summary>
public interface IYeuCau
{
    int Id { get; }
    string UserId { get; }
    int PhienBanXeId { get; }
    TrangThaiYeuCau TrangThai { get; set; }
}

public static class TrangThaiYeuCauExtensions
{
    public static string TenHienThi(this TrangThaiYeuCau t) => t switch
    {
        TrangThaiYeuCau.ChoXuLy => "Chờ xử lý",
        TrangThaiYeuCau.DaXacNhan => "Đã xác nhận",
        TrangThaiYeuCau.TuChoi => "Từ chối",
        TrangThaiYeuCau.DaHuy => "Đã hủy",
        TrangThaiYeuCau.HoanTat => "Hoàn tất",
        _ => t.ToString()
    };

    public static string MauBadge(this TrangThaiYeuCau t) => t switch
    {
        TrangThaiYeuCau.ChoXuLy => "bg-warning text-dark",
        TrangThaiYeuCau.DaXacNhan => "bg-primary",
        TrangThaiYeuCau.TuChoi => "bg-danger",
        TrangThaiYeuCau.DaHuy => "bg-secondary",
        TrangThaiYeuCau.HoanTat => "bg-success",
        _ => "bg-light text-dark"
    };

    /// <summary>Các bước chuyển trạng thái hợp lệ mà Admin được phép thực hiện.</summary>
    public static bool CoTheChuyenSang(this TrangThaiYeuCau tu, TrangThaiYeuCau den) => (tu, den) switch
    {
        (TrangThaiYeuCau.ChoXuLy, TrangThaiYeuCau.DaXacNhan) => true,
        (TrangThaiYeuCau.ChoXuLy, TrangThaiYeuCau.TuChoi) => true,
        (TrangThaiYeuCau.DaXacNhan, TrangThaiYeuCau.HoanTat) => true,
        (TrangThaiYeuCau.DaXacNhan, TrangThaiYeuCau.TuChoi) => true,
        _ => false
    };
}
