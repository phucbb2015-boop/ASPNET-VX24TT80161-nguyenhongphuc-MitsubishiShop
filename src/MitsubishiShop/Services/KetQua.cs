namespace MitsubishiShop.Services;

/// <summary>Kết quả trả về từ tầng Service cho Controller.</summary>
public record KetQua(bool ThanhCong, string? ThongBao = null, int Id = 0, string? DuLieu = null)
{
    public static KetQua Ok(string? thongBao = null, int id = 0, string? duLieu = null) =>
        new(true, thongBao, id, duLieu);

    public static KetQua Loi(string thongBao) => new(false, thongBao);
}
