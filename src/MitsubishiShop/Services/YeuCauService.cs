using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Helpers;
using MitsubishiShop.Models;

namespace MitsubishiShop.Services;

public interface IYeuCauService
{
    Task<KetQua> TaoDatXeAsync(string userId, int xeId, string? ghiChu);
    Task<KetQua> TaoLaiThuAsync(string userId, int xeId, DateTime ngayHen);
    Task<KetQua> TaoBaoGiaAsync(string userId, int xeId, string? noiDung);
    Task<KetQua> HuyAsync(string userId, LoaiYeuCau loai, int id);
    Task<KetQua> CapNhatDatXeAsync(int id, TrangThaiYeuCau trangThaiMoi);
    Task<KetQua> CapNhatLaiThuAsync(int id, DateTime ngayHen, TrangThaiYeuCau trangThaiMoi);
    Task<KetQua> CapNhatBaoGiaAsync(int id, decimal? giaTuVan, TrangThaiYeuCau trangThaiMoi);
}

/// <summary>
/// Quy tắc nghiệp vụ cho các yêu cầu đặt xe, lái thử, báo giá (QT01 - QT09 trong báo cáo).
/// </summary>
public class YeuCauService : IYeuCauService
{
    public const int SoNgayHenToiDa = 60;

    private readonly ApplicationDbContext _db;

    public YeuCauService(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>QT01: chỉ lấy xe đang công khai (cả xe và dòng xe đều hiển thị).</summary>
    private Task<PhienBanXe?> TimXeCongKhaiAsync(int xeId) =>
        _db.PhienBanXe.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == xeId && x.HienThi && x.DongXe!.HienThi);

    public async Task<KetQua> TaoDatXeAsync(string userId, int xeId, string? ghiChu)
    {
        var xe = await TimXeCongKhaiAsync(xeId);
        if (xe == null)
        {
            return KetQua.Loi("Xe không tồn tại hoặc không còn được công khai.");
        }
        if (!xe.ConXe)
        {
            return KetQua.Loi("Xe này đã được bán, vui lòng chọn xe khác.");
        }

        var daCoYeuCau = await _db.DatXe.AnyAsync(d => d.UserId == userId && d.PhienBanXeId == xeId &&
            (d.TrangThai == TrangThaiYeuCau.ChoXuLy || d.TrangThai == TrangThaiYeuCau.DaXacNhan));
        if (daCoYeuCau)
        {
            return KetQua.Loi("Bạn đã có một yêu cầu đặt xe này đang được xử lý.");
        }

        var datXe = new DatXe
        {
            UserId = userId,
            PhienBanXeId = xe.Id,
            GiaThamKhao = xe.GiaNiemYet,          // QT02, QT08: giá lấy từ CSDL, không nhận từ trình duyệt
            NgayTao = DateTime.Now,
            TrangThai = TrangThaiYeuCau.ChoXuLy,  // QT03
            GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()
        };
        _db.DatXe.Add(datXe);
        await _db.SaveChangesAsync();

        return KetQua.Ok($"Đã gửi yêu cầu đặt xe. Mã yêu cầu: {DinhDang.MaYeuCau(LoaiYeuCau.DatXe, datXe.Id)}.", datXe.Id);
    }

    public async Task<KetQua> TaoLaiThuAsync(string userId, int xeId, DateTime ngayHen)
    {
        var xe = await TimXeCongKhaiAsync(xeId);
        if (xe == null)
        {
            return KetQua.Loi("Xe không tồn tại hoặc không còn được công khai.");
        }

        // QT05: lịch lái thử phải ở tương lai
        if (ngayHen <= DateTime.Now)
        {
            return KetQua.Loi("Thời gian hẹn phải ở tương lai.");
        }
        if (ngayHen > DateTime.Now.AddDays(SoNgayHenToiDa))
        {
            return KetQua.Loi($"Chỉ nhận lịch hẹn trong vòng {SoNgayHenToiDa} ngày tới.");
        }
        if (ngayHen.Hour < 8 || ngayHen.Hour >= 18)
        {
            return KetQua.Loi("Vui lòng chọn giờ hẹn trong khoảng 8:00 - 18:00.");
        }

        var laiThu = new LaiThu
        {
            UserId = userId,
            PhienBanXeId = xe.Id,
            NgayHen = ngayHen,
            NgayTao = DateTime.Now,
            TrangThai = TrangThaiYeuCau.ChoXuLy
        };
        _db.LaiThu.Add(laiThu);
        await _db.SaveChangesAsync();

        return KetQua.Ok($"Đã gửi lịch hẹn lái thử. Mã yêu cầu: {DinhDang.MaYeuCau(LoaiYeuCau.LaiThu, laiThu.Id)}. " +
                         "Lịch chỉ có hiệu lực sau khi showroom xác nhận.", laiThu.Id);
    }

    public async Task<KetQua> TaoBaoGiaAsync(string userId, int xeId, string? noiDung)
    {
        var xe = await TimXeCongKhaiAsync(xeId);
        if (xe == null)
        {
            return KetQua.Loi("Xe không hợp lệ, không thể tạo yêu cầu báo giá.");
        }

        var baoGia = new BaoGia
        {
            UserId = userId,
            PhienBanXeId = xe.Id,
            NoiDung = string.IsNullOrWhiteSpace(noiDung) ? null : noiDung.Trim(),
            NgayTao = DateTime.Now,
            TrangThai = TrangThaiYeuCau.ChoXuLy
        };
        _db.BaoGia.Add(baoGia);
        await _db.SaveChangesAsync();

        return KetQua.Ok($"Đã gửi yêu cầu báo giá. Mã yêu cầu: {DinhDang.MaYeuCau(LoaiYeuCau.BaoGia, baoGia.Id)}.", baoGia.Id);
    }

    private async Task<IYeuCau?> TimYeuCauAsync(LoaiYeuCau loai, int id) => loai switch
    {
        LoaiYeuCau.DatXe => (IYeuCau?)await _db.DatXe.FindAsync(id),
        LoaiYeuCau.LaiThu => (IYeuCau?)await _db.LaiThu.FindAsync(id),
        LoaiYeuCau.BaoGia => (IYeuCau?)await _db.BaoGia.FindAsync(id),
        _ => null
    };

    /// <summary>QT04: khách chỉ hủy yêu cầu của chính mình và khi còn Chờ xử lý.</summary>
    public async Task<KetQua> HuyAsync(string userId, LoaiYeuCau loai, int id)
    {
        var yeuCau = await TimYeuCauAsync(loai, id);

        // Kiểm tra quyền sở hữu (chống IDOR): không tiết lộ yêu cầu của người khác
        if (yeuCau == null || yeuCau.UserId != userId)
        {
            return KetQua.Loi("Không tìm thấy yêu cầu.");
        }
        if (yeuCau.TrangThai != TrangThaiYeuCau.ChoXuLy)
        {
            return KetQua.Loi("Chỉ có thể hủy yêu cầu đang ở trạng thái Chờ xử lý.");
        }

        yeuCau.TrangThai = TrangThaiYeuCau.DaHuy;
        await _db.SaveChangesAsync();
        return KetQua.Ok($"Đã hủy yêu cầu {DinhDang.MaYeuCau(loai, id)}.");
    }

    private static KetQua? KiemTraChuyenTrangThai(TrangThaiYeuCau hienTai, TrangThaiYeuCau moi)
    {
        if (hienTai == moi || hienTai.CoTheChuyenSang(moi))
        {
            return null;
        }
        return KetQua.Loi($"Không thể chuyển trạng thái từ \"{hienTai.TenHienThi()}\" sang \"{moi.TenHienThi()}\".");
    }

    /// <summary>QT07: chỉ Admin cập nhật trạng thái; hoàn tất đặt xe thì xe chuyển sang Đã bán.</summary>
    public async Task<KetQua> CapNhatDatXeAsync(int id, TrangThaiYeuCau trangThaiMoi)
    {
        var datXe = await _db.DatXe.Include(d => d.PhienBanXe).FirstOrDefaultAsync(d => d.Id == id);
        if (datXe == null)
        {
            return KetQua.Loi("Không tìm thấy yêu cầu.");
        }

        var loi = KiemTraChuyenTrangThai(datXe.TrangThai, trangThaiMoi);
        if (loi != null)
        {
            return loi;
        }

        if (trangThaiMoi == TrangThaiYeuCau.HoanTat && datXe.TrangThai != TrangThaiYeuCau.HoanTat)
        {
            if (datXe.PhienBanXe == null || !datXe.PhienBanXe.ConXe)
            {
                return KetQua.Loi("Xe này đã được bán cho yêu cầu khác.");
            }
            datXe.PhienBanXe.SoLuong = 0; // cập nhật tồn kho: xe đã bán
        }

        datXe.TrangThai = trangThaiMoi;
        await _db.SaveChangesAsync();
        return KetQua.Ok("Đã cập nhật yêu cầu đặt xe.");
    }

    public async Task<KetQua> CapNhatLaiThuAsync(int id, DateTime ngayHen, TrangThaiYeuCau trangThaiMoi)
    {
        var laiThu = await _db.LaiThu.FindAsync(id);
        if (laiThu == null)
        {
            return KetQua.Loi("Không tìm thấy lịch hẹn.");
        }

        var loi = KiemTraChuyenTrangThai(laiThu.TrangThai, trangThaiMoi);
        if (loi != null)
        {
            return loi;
        }
        if (ngayHen != laiThu.NgayHen && ngayHen <= DateTime.Now)
        {
            return KetQua.Loi("Thời gian hẹn mới phải ở tương lai.");
        }

        laiThu.NgayHen = ngayHen;
        laiThu.TrangThai = trangThaiMoi;
        await _db.SaveChangesAsync();
        return KetQua.Ok("Đã cập nhật lịch lái thử.");
    }

    public async Task<KetQua> CapNhatBaoGiaAsync(int id, decimal? giaTuVan, TrangThaiYeuCau trangThaiMoi)
    {
        var baoGia = await _db.BaoGia.FindAsync(id);
        if (baoGia == null)
        {
            return KetQua.Loi("Không tìm thấy yêu cầu báo giá.");
        }

        var loi = KiemTraChuyenTrangThai(baoGia.TrangThai, trangThaiMoi);
        if (loi != null)
        {
            return loi;
        }
        if (giaTuVan.HasValue && giaTuVan.Value < 0)
        {
            return KetQua.Loi("Giá tư vấn không được âm.");
        }
        if (trangThaiMoi == TrangThaiYeuCau.HoanTat && giaTuVan == null)
        {
            return KetQua.Loi("Vui lòng nhập giá tư vấn trước khi hoàn tất báo giá.");
        }

        baoGia.GiaTuVan = giaTuVan;
        baoGia.TrangThai = trangThaiMoi;
        await _db.SaveChangesAsync();
        return KetQua.Ok("Đã cập nhật yêu cầu báo giá.");
    }
}
