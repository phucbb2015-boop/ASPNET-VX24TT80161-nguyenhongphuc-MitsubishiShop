using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Models;
using MitsubishiShop.ViewModels;

namespace MitsubishiShop.Areas.Admin.Controllers;

/// <summary>Bảng điều khiển: tổng hợp số liệu, không tính doanh thu từ yêu cầu chưa thanh toán (QT09).</summary>
[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var cacTrangThai = Enum.GetValues<TrangThaiYeuCau>();

        var datXeTheoTT = await _db.DatXe.GroupBy(x => x.TrangThai)
            .Select(g => new { TrangThai = g.Key, So = g.Count() }).ToListAsync();
        var laiThuTheoTT = await _db.LaiThu.GroupBy(x => x.TrangThai)
            .Select(g => new { TrangThai = g.Key, So = g.Count() }).ToListAsync();
        var baoGiaTheoTT = await _db.BaoGia.GroupBy(x => x.TrangThai)
            .Select(g => new { TrangThai = g.Key, So = g.Count() }).ToListAsync();

        var bayGio = DateTime.Now;
        var vm = new DashboardViewModel
        {
            SoDongXe = await _db.DongXe.CountAsync(),
            SoXeDangBan = await _db.PhienBanXe.CountAsync(x => x.HienThi && x.SoLuong > 0),
            SoXeDaBan = await _db.PhienBanXe.CountAsync(x => x.SoLuong == 0),
            SoKhachHang = (await _userManager.GetUsersInRoleAsync(VaiTro.Customer)).Count,
            DatXeCho = datXeTheoTT.Where(x => x.TrangThai == TrangThaiYeuCau.ChoXuLy).Sum(x => x.So),
            LaiThuCho = laiThuTheoTT.Where(x => x.TrangThai == TrangThaiYeuCau.ChoXuLy).Sum(x => x.So),
            BaoGiaCho = baoGiaTheoTT.Where(x => x.TrangThai == TrangThaiYeuCau.ChoXuLy).Sum(x => x.So),
            NhanTrangThai = cacTrangThai.Select(t => t.TenHienThi()).ToList(),
            SoDatXeTheoTrangThai = cacTrangThai.Select(t => datXeTheoTT.Where(x => x.TrangThai == t).Sum(x => x.So)).ToList(),
            SoLaiThuTheoTrangThai = cacTrangThai.Select(t => laiThuTheoTT.Where(x => x.TrangThai == t).Sum(x => x.So)).ToList(),
            SoBaoGiaTheoTrangThai = cacTrangThai.Select(t => baoGiaTheoTT.Where(x => x.TrangThai == t).Sum(x => x.So)).ToList(),
            DatXeMoi = await _db.DatXe.AsNoTracking()
                .Include(x => x.User).Include(x => x.PhienBanXe)
                .OrderByDescending(x => x.NgayTao).Take(5).ToListAsync(),
            LaiThuSapToi = await _db.LaiThu.AsNoTracking()
                .Include(x => x.User).Include(x => x.PhienBanXe)
                .Where(x => x.NgayHen >= bayGio && (x.TrangThai == TrangThaiYeuCau.ChoXuLy || x.TrangThai == TrangThaiYeuCau.DaXacNhan))
                .OrderBy(x => x.NgayHen).Take(5).ToListAsync()
        };
        return View(vm);
    }
}
