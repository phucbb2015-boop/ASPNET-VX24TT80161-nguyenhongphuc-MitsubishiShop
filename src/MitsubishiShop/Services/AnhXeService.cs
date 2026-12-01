namespace MitsubishiShop.Services;

public interface IAnhXeService
{
    /// <summary>Lưu ảnh tải lên, trả về đường dẫn web (DuLieu) nếu thành công.</summary>
    Task<KetQua> LuuAnhAsync(IFormFile tep);

    void XoaAnh(string duongDan);
}

/// <summary>
/// Xử lý ảnh xe tải lên an toàn: giới hạn dung lượng, kiểm tra đuôi tệp và chữ ký tệp,
/// đổi tên ngẫu nhiên (biện pháp chống tệp độc hại trong Bảng 1.1).
/// </summary>
public class AnhXeService : IAnhXeService
{
    public const long DungLuongToiDa = 2 * 1024 * 1024; // 2 MB
    private const string ThuMucWeb = "/uploads/xe/";

    private static readonly Dictionary<string, byte[][]> ChuKyTep = new()
    {
        [".jpg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".jpeg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".png"] = new[] { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } },
        [".webp"] = new[] { new byte[] { 0x52, 0x49, 0x46, 0x46 } } // "RIFF" ... "WEBP"
    };

    private readonly IWebHostEnvironment _env;

    public AnhXeService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<KetQua> LuuAnhAsync(IFormFile tep)
    {
        if (tep.Length == 0)
        {
            return KetQua.Loi($"Tệp {tep.FileName} rỗng.");
        }
        if (tep.Length > DungLuongToiDa)
        {
            return KetQua.Loi($"Tệp {tep.FileName} vượt quá 2 MB.");
        }

        var duoi = Path.GetExtension(tep.FileName).ToLowerInvariant();
        if (!ChuKyTep.TryGetValue(duoi, out var chuKys))
        {
            return KetQua.Loi($"Tệp {tep.FileName} không đúng định dạng (chỉ nhận .jpg, .jpeg, .png, .webp).");
        }

        // Đọc vài byte đầu để kiểm tra chữ ký tệp thật sự là ảnh
        var dau = new byte[12];
        int daDoc;
        await using (var luong = tep.OpenReadStream())
        {
            daDoc = await luong.ReadAsync(dau.AsMemory(0, dau.Length));
        }

        var hopLe = chuKys.Any(ck => daDoc >= ck.Length && dau.Take(ck.Length).SequenceEqual(ck));
        if (hopLe && duoi == ".webp")
        {
            hopLe = daDoc >= 12 && dau[8] == 0x57 && dau[9] == 0x45 && dau[10] == 0x42 && dau[11] == 0x50;
        }
        if (!hopLe)
        {
            return KetQua.Loi($"Nội dung tệp {tep.FileName} không phải ảnh hợp lệ.");
        }

        var thuMuc = Path.Combine(_env.WebRootPath, "uploads", "xe");
        Directory.CreateDirectory(thuMuc);

        var tenMoi = $"{Guid.NewGuid():N}{duoi}";
        await using (var dich = new FileStream(Path.Combine(thuMuc, tenMoi), FileMode.CreateNew))
        {
            await tep.CopyToAsync(dich);
        }

        return KetQua.Ok(duLieu: ThuMucWeb + tenMoi);
    }

    public void XoaAnh(string duongDan)
    {
        // Chỉ xóa ảnh do người dùng tải lên, không xóa ảnh mẫu trong /images
        if (!duongDan.StartsWith(ThuMucWeb, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var ten = Path.GetFileName(duongDan);
        var duongDanVatLy = Path.Combine(_env.WebRootPath, "uploads", "xe", ten);
        if (File.Exists(duongDanVatLy))
        {
            File.Delete(duongDanVatLy);
        }
    }
}
