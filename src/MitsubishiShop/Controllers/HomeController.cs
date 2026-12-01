using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Models;
using MitsubishiShop.ViewModels;

namespace MitsubishiShop.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var bayGio = DateTime.Now;
        var vm = new TrangChuViewModel
        {
            DongXes = await _db.DongXe.AsNoTracking()
                .Where(d => d.HienThi)
                .OrderBy(d => d.TenDongXe)
                .ToListAsync(),
            XeMoi = await _db.PhienBanXe.AsNoTracking()
                .Include(x => x.DongXe)
                .Include(x => x.HinhAnhs)
                .Where(x => x.HienThi && x.DongXe!.HienThi && x.SoLuong > 0)
                .OrderByDescending(x => x.Id)
                .Take(6)
                .ToListAsync(),
            KhuyenMais = await _db.KhuyenMai.AsNoTracking()
                .Where(k => k.BatDau <= bayGio && k.KetThuc >= bayGio)
                .OrderBy(k => k.KetThuc)
                .Take(3)
                .ToListAsync(),
            TinTucs = await _db.TinTuc.AsNoTracking()
                .Where(t => t.HienThi)
                .OrderByDescending(t => t.NgayDang)
                .Take(3)
                .ToListAsync()
        };
        return View(vm);
    }

    public IActionResult DichVu() => View();

    public IActionResult LienHe() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Loi(int? code)
    {
        return View(new ErrorViewModel { MaLoi = code });
    }
}
