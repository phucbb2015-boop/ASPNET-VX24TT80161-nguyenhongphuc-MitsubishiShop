using System.ComponentModel.DataAnnotations;

namespace MitsubishiShop.Models;

/// <summary>Ảnh của một chiếc xe (bảng HinhAnhXe).</summary>
public class HinhAnhXe
{
    public int Id { get; set; }

    public int PhienBanXeId { get; set; }
    public PhienBanXe? PhienBanXe { get; set; }

    [Required, StringLength(500)]
    public string DuongDan { get; set; } = string.Empty;

    public int ThuTu { get; set; }
}
