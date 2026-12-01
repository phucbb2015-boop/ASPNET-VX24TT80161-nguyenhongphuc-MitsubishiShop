using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Models;

namespace MitsubishiShop.Areas.Admin.Controllers;

/// <summary>Quản lý chương trình khuyến mãi.</summary>
[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public class KhuyenMaiController : Controller
{
    private readonly ApplicationDbContext _db;

    public KhuyenMaiController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var ds = await _db.KhuyenMai.AsNoTracking()
            .Include(k => k.PhienBanXe)
            .OrderByDescending(k => k.BatDau)
            .ToListAsync();
        return View(ds);
    }

    private async Task NapDanhSachXeAsync(int? dangChon)
    {
        var ds = await _db.PhienBanXe.AsNoTracking()
            .Include(x => x.DongXe)
            .OrderBy(x => x.DongXe!.TenDongXe).ThenBy(x => x.TenPhienBan)
            .ToListAsync();
        ViewBag.DanhSachXe = ds.Select(x => new SelectListItem(
            $"{x.DongXe?.TenDongXe} - {x.TenDayDu} - {x.MauSac} (#{x.Id})", x.Id.ToString(), x.Id == dangChon)).ToList();
    }

    private void KiemTraThoiGian(KhuyenMai km)
    {
        // Ô nhập chỉ có ngày: tính đến hết ngày kết thúc (23:59:59)
        km.BatDau = km.BatDau.Date;
        km.KetThuc = km.KetThuc.Date.AddDays(1).AddSeconds(-1);
        if (km.KetThuc < km.BatDau)
        {
            ModelState.AddModelError(nameof(KhuyenMai.KetThuc), "Thời gian kết thúc phải sau thời gian bắt đầu.");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Tao()
    {
        await NapDanhSachXeAsync(null);
        return View("Form", new KhuyenMai());
    }

    [HttpPost]
    public async Task<IActionResult> Tao([Bind("PhienBanXeId,TieuDe,BatDau,KetThuc,NoiDung")] KhuyenMai km)
    {
        KiemTraThoiGian(km);
        if (!ModelState.IsValid)
        {
            await NapDanhSachXeAsync(km.PhienBanXeId);
            return View("Form", km);
        }

        _db.KhuyenMai.Add(km);
        await _db.SaveChangesAsync();
        TempData["ThongBao"] = "Đã thêm chương trình khuyến mãi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sua(int id)
    {
        var km = await _db.KhuyenMai.FindAsync(id);
        if (km == null)
        {
            return NotFound();
        }
        await NapDanhSachXeAsync(km.PhienBanXeId);
        return View("Form", km);
    }

    [HttpPost]
    public async Task<IActionResult> Sua(int id, [Bind("Id,PhienBanXeId,TieuDe,BatDau,KetThuc,NoiDung")] KhuyenMai duLieu)
    {
        var km = await _db.KhuyenMai.FindAsync(id);
        if (km == null)
        {
            return NotFound();
        }

        duLieu.Id = id;
        KiemTraThoiGian(duLieu);
        if (!ModelState.IsValid)
        {
            await NapDanhSachXeAsync(duLieu.PhienBanXeId);
            return View("Form", duLieu);
        }

        km.PhienBanXeId = duLieu.PhienBanXeId;
        km.TieuDe = duLieu.TieuDe;
        km.BatDau = duLieu.BatDau;
        km.KetThuc = duLieu.KetThuc;
        km.NoiDung = duLieu.NoiDung;
        await _db.SaveChangesAsync();
        TempData["ThongBao"] = "Đã cập nhật chương trình khuyến mãi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Xoa(int id)
    {
        var km = await _db.KhuyenMai.FindAsync(id);
        if (km != null)
        {
            _db.KhuyenMai.Remove(km);
            await _db.SaveChangesAsync();
            TempData["ThongBao"] = "Đã xóa chương trình khuyến mãi.";
        }
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>Quản lý tin tức.</summary>
[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public class TinTucController : Controller
{
    private readonly ApplicationDbContext _db;

    public TinTucController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var ds = await _db.TinTuc.AsNoTracking().OrderByDescending(t => t.NgayDang).ToListAsync();
        return View(ds);
    }

    [HttpGet]
    public IActionResult Tao() => View("Form", new TinTuc());

    [HttpPost]
    public async Task<IActionResult> Tao([Bind("TieuDe,NoiDung,NgayDang,HienThi")] TinTuc tin)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", tin);
        }

        _db.TinTuc.Add(tin);
        await _db.SaveChangesAsync();
        TempData["ThongBao"] = "Đã đăng bài viết.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sua(int id)
    {
        var tin = await _db.TinTuc.FindAsync(id);
        return tin == null ? NotFound() : View("Form", tin);
    }

    [HttpPost]
    public async Task<IActionResult> Sua(int id, [Bind("Id,TieuDe,NoiDung,NgayDang,HienThi")] TinTuc duLieu)
    {
        var tin = await _db.TinTuc.FindAsync(id);
        if (tin == null)
        {
            return NotFound();
        }

        duLieu.Id = id;
        if (!ModelState.IsValid)
        {
            return View("Form", duLieu);
        }

        tin.TieuDe = duLieu.TieuDe;
        tin.NoiDung = duLieu.NoiDung;
        tin.NgayDang = duLieu.NgayDang;
        tin.HienThi = duLieu.HienThi;
        await _db.SaveChangesAsync();
        TempData["ThongBao"] = "Đã cập nhật bài viết.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Xoa(int id)
    {
        var tin = await _db.TinTuc.FindAsync(id);
        if (tin != null)
        {
            _db.TinTuc.Remove(tin);
            await _db.SaveChangesAsync();
            TempData["ThongBao"] = "Đã xóa bài viết.";
        }
        return RedirectToAction(nameof(Index));
    }
}
