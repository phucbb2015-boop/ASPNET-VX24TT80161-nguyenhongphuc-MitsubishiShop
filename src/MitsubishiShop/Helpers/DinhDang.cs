using System.Globalization;
using MitsubishiShop.Models;

namespace MitsubishiShop.Helpers;

/// <summary>Các hàm định dạng hiển thị theo kiểu Việt Nam.</summary>
public static class DinhDang
{
    private static readonly CultureInfo Vi = new("vi-VN");

    public static string Tien(decimal? soTien) =>
        soTien.HasValue ? soTien.Value.ToString("#,##0", Vi) + " ₫" : "Chưa có";

    /// <summary>Hiển thị giá gọn, ví dụ 545.000.000 → "545 triệu", 1.250.000.000 → "1,25 tỷ".</summary>
    public static string TienGon(decimal soTien)
    {
        if (soTien >= 1_000_000_000m)
        {
            return (soTien / 1_000_000_000m).ToString("0.##", Vi) + " tỷ";
        }
        return (soTien / 1_000_000m).ToString("#,##0", Vi) + " triệu";
    }

    public static string Km(int km) => km.ToString("#,##0", Vi) + " km";

    public static string Ngay(DateTime d) => d.ToString("dd/MM/yyyy");

    public static string NgayGio(DateTime d) => d.ToString("dd/MM/yyyy HH:mm");

    public static string MaYeuCau(LoaiYeuCau loai, int id) => loai switch
    {
        LoaiYeuCau.DatXe => $"DX{id:D5}",
        LoaiYeuCau.LaiThu => $"LT{id:D5}",
        LoaiYeuCau.BaoGia => $"BG{id:D5}",
        _ => id.ToString()
    };

    /// <summary>Hiển thị văn bản nhiều dòng an toàn (mã hóa HTML trước khi thêm thẻ xuống dòng).</summary>
    public static Microsoft.AspNetCore.Html.HtmlString NhieuDong(string? vanBan)
    {
        if (string.IsNullOrEmpty(vanBan))
        {
            return new Microsoft.AspNetCore.Html.HtmlString(string.Empty);
        }
        var maHoa = System.Net.WebUtility.HtmlEncode(vanBan).Replace("\r\n", "\n").Replace("\n", "<br />");
        return new Microsoft.AspNetCore.Html.HtmlString(maHoa);
    }
}
