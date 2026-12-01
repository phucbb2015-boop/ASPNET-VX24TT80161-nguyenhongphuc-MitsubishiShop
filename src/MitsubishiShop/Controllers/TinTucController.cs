using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;

namespace MitsubishiShop.Controllers;

public class TinTucController : Controller
{
    private readonly ApplicationDbContext _db;

    public TinTucController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var ds = await _db.TinTuc.AsNoTracking()
            .Where(t => t.HienThi)
            .OrderByDescending(t => t.NgayDang)
            .ToListAsync();
        return View(ds);
    }

    public async Task<IActionResult> ChiTiet(int id)
    {
        var tin = await _db.TinTuc.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id && t.HienThi);
        if (tin == null)
        {
            return NotFound();
        }
        return View(tin);
    }
}

public class KhuyenMaiController : Controller
{
    private readonly ApplicationDbContext _db;

    public KhuyenMaiController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var homNay = DateTime.Today;
        var ds = await _db.KhuyenMai.AsNoTracking()
            .Include(k => k.PhienBanXe)
            .Where(k => k.KetThuc >= homNay)
            .OrderBy(k => k.BatDau)
            .ToListAsync();
        return View(ds);
    }
}
