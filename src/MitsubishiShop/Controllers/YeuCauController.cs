using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Helpers;
using MitsubishiShop.Models;
using MitsubishiShop.Services;
using MitsubishiShop.ViewModels;

namespace MitsubishiShop.Controllers;

/// <summary>Yêu cầu của khách hàng: đặt xe (UC02), lái thử (UC03), báo giá (UC04), lịch sử và hủy.</summary>
[Authorize(Roles = VaiTro.Customer)]
public class YeuCauController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IYeuCauService _yeuCau;

    public YeuCauController(ApplicationDbContext db, IYeuCauService yeuCau)
    {
        _db = db;
        _yeuCau = yeuCau;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private Task<PhienBanXe?> LayXeCongKhaiAsync(int id) =>
        _db.PhienBanXe.AsNoTracking()
            .Include(x => x.DongXe)
            .Include(x => x.HinhAnhs)
            .FirstOrDefaultAsync(x => x.Id == id && x.HienThi && x.DongXe!.HienThi);

    // ---------- Đặt xe ----------

    [HttpGet]
    public async Task<IActionResult> DatXe(int xeId)
    {
        var xe = await LayXeCongKhaiAsync(xeId);
        if (xe == null)
        {
            return NotFound();
        }
        return View(new DatXeViewModel { XeId = xeId, Xe = xe });
    }

    [HttpPost]
    public async Task<IActionResult> DatXe(DatXeViewModel vm)
    {
        if (!vm.DongYDieuKien)
        {
            ModelState.AddModelError(nameof(vm.DongYDieuKien), "Vui lòng xác nhận điều kiện trước khi gửi.");
        }

        if (ModelState.IsValid)
        {
            var ketQua = await _yeuCau.TaoDatXeAsync(UserId, vm.XeId, vm.GhiChu);
            if (ketQua.ThanhCong)
            {
                TempData["ThongBao"] = ketQua.ThongBao;
                return RedirectToAction(nameof(LichSu));
            }
            ModelState.AddModelError(string.Empty, ketQua.ThongBao ?? "Không gửi được yêu cầu.");
        }

        vm.Xe = await LayXeCongKhaiAsync(vm.XeId);
        if (vm.Xe == null)
        {
            return NotFound();
        }
        return View(vm);
    }

    // ---------- Lái thử ----------

    private async Task<List<SelectListItem>> DanhSachXeAsync(int xeDangChon)
    {
        var ds = await _db.PhienBanXe.AsNoTracking()
            .Include(x => x.DongXe)
            .Where(x => x.HienThi && x.DongXe!.HienThi && x.SoLuong > 0)
            .OrderBy(x => x.DongXe!.TenDongXe).ThenBy(x => x.TenPhienBan)
            .ToListAsync();
        return ds.Select(x => new SelectListItem(
            $"{x.TenDayDu} - {x.MauSac} - {DinhDang.TienGon(x.GiaNiemYet)}",
            x.Id.ToString(),
            x.Id == xeDangChon)).ToList();
    }

    [HttpGet]
    public async Task<IActionResult> LaiThu(int? xeId)
    {
        var vm = new LaiThuViewModel { XeId = xeId ?? 0 };
        vm.DanhSachXe = await DanhSachXeAsync(vm.XeId);
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> LaiThu(LaiThuViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var ketQua = await _yeuCau.TaoLaiThuAsync(UserId, vm.XeId, vm.NgayHen);
            if (ketQua.ThanhCong)
            {
                TempData["ThongBao"] = ketQua.ThongBao;
                return RedirectToAction(nameof(LichSu));
            }
            ModelState.AddModelError(string.Empty, ketQua.ThongBao ?? "Không gửi được lịch hẹn.");
        }

        vm.DanhSachXe = await DanhSachXeAsync(vm.XeId);
        return View(vm);
    }

    // ---------- Báo giá ----------

    [HttpGet]
    public async Task<IActionResult> BaoGia(int xeId)
    {
        var xe = await LayXeCongKhaiAsync(xeId);
        if (xe == null)
        {
            return NotFound();
        }
        return View(new BaoGiaViewModel { XeId = xeId, Xe = xe });
    }

    [HttpPost]
    public async Task<IActionResult> BaoGia(BaoGiaViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var ketQua = await _yeuCau.TaoBaoGiaAsync(UserId, vm.XeId, vm.NoiDung);
            if (ketQua.ThanhCong)
            {
                TempData["ThongBao"] = ketQua.ThongBao;
                return RedirectToAction(nameof(LichSu));
            }
            ModelState.AddModelError(string.Empty, ketQua.ThongBao ?? "Không gửi được yêu cầu.");
        }

        vm.Xe = await LayXeCongKhaiAsync(vm.XeId);
        if (vm.Xe == null)
        {
            return NotFound();
        }
        return View(vm);
    }

    // ---------- Lịch sử, chi tiết, hủy ----------

    public async Task<IActionResult> LichSu()
    {
        var uid = UserId;
        var vm = new LichSuYeuCauViewModel
        {
            DatXes = await _db.DatXe.AsNoTracking().Include(d => d.PhienBanXe)
                .Where(d => d.UserId == uid).OrderByDescending(d => d.NgayTao).ToListAsync(),
            LaiThus = await _db.LaiThu.AsNoTracking().Include(d => d.PhienBanXe)
                .Where(d => d.UserId == uid).OrderByDescending(d => d.NgayTao).ToListAsync(),
            BaoGias = await _db.BaoGia.AsNoTracking().Include(d => d.PhienBanXe)
                .Where(d => d.UserId == uid).OrderByDescending(d => d.NgayTao).ToListAsync()
        };
        return View(vm);
    }

    /// <summary>TC12: đổi Id trên URL để xem yêu cầu của người khác sẽ bị từ chối (404).</summary>
    public async Task<IActionResult> ChiTietDatXe(int id)
    {
        var uid = UserId;
        var datXe = await _db.DatXe.AsNoTracking()
            .Include(d => d.PhienBanXe).ThenInclude(x => x!.DongXe)
            .FirstOrDefaultAsync(d => d.Id == id && d.UserId == uid);
        if (datXe == null)
        {
            return NotFound();
        }
        return View(datXe);
    }

    [HttpPost]
    public async Task<IActionResult> Huy(LoaiYeuCau loai, int id)
    {
        var ketQua = await _yeuCau.HuyAsync(UserId, loai, id);
        TempData[ketQua.ThanhCong ? "ThongBao" : "Loi"] = ketQua.ThongBao;
        return RedirectToAction(nameof(LichSu));
    }
}
