using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Models;
using MitsubishiShop.Services;
using MitsubishiShop.ViewModels;

namespace MitsubishiShop.Areas.Admin.Controllers;

/// <summary>Xử lý yêu cầu đặt xe (UC06).</summary>
[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public class DatXeController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IYeuCauService _yeuCau;

    public DatXeController(ApplicationDbContext db, IYeuCauService yeuCau)
    {
        _db = db;
        _yeuCau = yeuCau;
    }

    public async Task<IActionResult> Index(TrangThaiYeuCau? trangThai, string? tuKhoa)
    {
        IQueryable<DatXe> q = _db.DatXe.AsNoTracking().Include(x => x.User).Include(x => x.PhienBanXe);
        if (trangThai.HasValue)
        {
            q = q.Where(x => x.TrangThai == trangThai.Value);
        }
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            q = q.Where(x => x.User!.HoTen.Contains(k) || x.User.Email!.Contains(k) || x.User.PhoneNumber!.Contains(k));
        }

        ViewBag.TrangThai = trangThai;
        ViewBag.TuKhoa = tuKhoa;
        return View(await q.OrderByDescending(x => x.NgayTao).Take(200).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> XuLy(int id)
    {
        var datXe = await LayAsync(id);
        if (datXe == null)
        {
            return NotFound();
        }
        return View(new XuLyDatXeViewModel { Id = id, TrangThai = datXe.TrangThai, DatXe = datXe });
    }

    [HttpPost]
    public async Task<IActionResult> XuLy(XuLyDatXeViewModel vm)
    {
        var ketQua = await _yeuCau.CapNhatDatXeAsync(vm.Id, vm.TrangThai);
        if (ketQua.ThanhCong)
        {
            TempData["ThongBao"] = ketQua.ThongBao;
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(string.Empty, ketQua.ThongBao ?? "Không cập nhật được.");
        vm.DatXe = await LayAsync(vm.Id);
        if (vm.DatXe == null)
        {
            return NotFound();
        }
        vm.TrangThai = vm.DatXe.TrangThai;
        return View(vm);
    }

    private Task<DatXe?> LayAsync(int id) =>
        _db.DatXe.AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.PhienBanXe).ThenInclude(p => p!.DongXe)
            .FirstOrDefaultAsync(x => x.Id == id);
}

/// <summary>Quản lý lịch lái thử: lọc theo thời gian, trạng thái; cập nhật lịch hẹn.</summary>
[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public class LaiThuController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IYeuCauService _yeuCau;

    public LaiThuController(ApplicationDbContext db, IYeuCauService yeuCau)
    {
        _db = db;
        _yeuCau = yeuCau;
    }

    public async Task<IActionResult> Index(TrangThaiYeuCau? trangThai, DateTime? tuNgay, DateTime? denNgay)
    {
        IQueryable<LaiThu> q = _db.LaiThu.AsNoTracking().Include(x => x.User).Include(x => x.PhienBanXe);
        if (trangThai.HasValue)
        {
            q = q.Where(x => x.TrangThai == trangThai.Value);
        }
        if (tuNgay.HasValue)
        {
            var tu = tuNgay.Value.Date;
            q = q.Where(x => x.NgayHen >= tu);
        }
        if (denNgay.HasValue)
        {
            var den = denNgay.Value.Date.AddDays(1);
            q = q.Where(x => x.NgayHen < den);
        }

        ViewBag.TrangThai = trangThai;
        ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
        ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
        return View(await q.OrderBy(x => x.NgayHen).Take(200).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> XuLy(int id)
    {
        var laiThu = await LayAsync(id);
        if (laiThu == null)
        {
            return NotFound();
        }
        return View(new XuLyLaiThuViewModel { Id = id, NgayHen = laiThu.NgayHen, TrangThai = laiThu.TrangThai, LaiThu = laiThu });
    }

    [HttpPost]
    public async Task<IActionResult> XuLy(XuLyLaiThuViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var ketQua = await _yeuCau.CapNhatLaiThuAsync(vm.Id, vm.NgayHen, vm.TrangThai);
            if (ketQua.ThanhCong)
            {
                TempData["ThongBao"] = ketQua.ThongBao;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, ketQua.ThongBao ?? "Không cập nhật được.");
        }

        vm.LaiThu = await LayAsync(vm.Id);
        if (vm.LaiThu == null)
        {
            return NotFound();
        }
        return View(vm);
    }

    private Task<LaiThu?> LayAsync(int id) =>
        _db.LaiThu.AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.PhienBanXe).ThenInclude(p => p!.DongXe)
            .FirstOrDefaultAsync(x => x.Id == id);
}

/// <summary>Quản lý yêu cầu báo giá: nhập giá tư vấn và cập nhật trạng thái.</summary>
[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public class BaoGiaController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IYeuCauService _yeuCau;

    public BaoGiaController(ApplicationDbContext db, IYeuCauService yeuCau)
    {
        _db = db;
        _yeuCau = yeuCau;
    }

    public async Task<IActionResult> Index(TrangThaiYeuCau? trangThai)
    {
        IQueryable<BaoGia> q = _db.BaoGia.AsNoTracking().Include(x => x.User).Include(x => x.PhienBanXe);
        if (trangThai.HasValue)
        {
            q = q.Where(x => x.TrangThai == trangThai.Value);
        }

        ViewBag.TrangThai = trangThai;
        return View(await q.OrderByDescending(x => x.NgayTao).Take(200).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> XuLy(int id)
    {
        var baoGia = await LayAsync(id);
        if (baoGia == null)
        {
            return NotFound();
        }
        return View(new XuLyBaoGiaViewModel
        {
            Id = id,
            GiaTuVan = baoGia.GiaTuVan ?? baoGia.PhienBanXe?.GiaNiemYet,
            TrangThai = baoGia.TrangThai,
            BaoGia = baoGia
        });
    }

    [HttpPost]
    public async Task<IActionResult> XuLy(XuLyBaoGiaViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var ketQua = await _yeuCau.CapNhatBaoGiaAsync(vm.Id, vm.GiaTuVan, vm.TrangThai);
            if (ketQua.ThanhCong)
            {
                TempData["ThongBao"] = ketQua.ThongBao;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, ketQua.ThongBao ?? "Không cập nhật được.");
        }

        vm.BaoGia = await LayAsync(vm.Id);
        if (vm.BaoGia == null)
        {
            return NotFound();
        }
        return View(vm);
    }

    private Task<BaoGia?> LayAsync(int id) =>
        _db.BaoGia.AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.PhienBanXe).ThenInclude(p => p!.DongXe)
            .FirstOrDefaultAsync(x => x.Id == id);
}
