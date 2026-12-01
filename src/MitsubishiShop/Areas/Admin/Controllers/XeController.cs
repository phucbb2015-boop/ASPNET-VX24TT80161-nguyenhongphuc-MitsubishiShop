using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Models;
using MitsubishiShop.Services;
using MitsubishiShop.ViewModels;

namespace MitsubishiShop.Areas.Admin.Controllers;

/// <summary>Quản lý từng chiếc xe đăng bán (UC05): thêm, sửa, ảnh, ẩn/hiện, xóa có kiểm tra lịch sử.</summary>
[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public class XeController : Controller
{
    private const int SoDongMoiTrang = 15;
    private readonly ApplicationDbContext _db;
    private readonly IAnhXeService _anh;

    public XeController(ApplicationDbContext db, IAnhXeService anh)
    {
        _db = db;
        _anh = anh;
    }

    public async Task<IActionResult> Index(string? tuKhoa, int? dongXeId, int trang = 1)
    {
        IQueryable<PhienBanXe> q = _db.PhienBanXe.AsNoTracking()
            .Include(x => x.DongXe)
            .Include(x => x.HinhAnhs);

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            q = q.Where(x => x.TenPhienBan.Contains(k) || x.MauSac.Contains(k));
        }
        if (dongXeId.HasValue)
        {
            q = q.Where(x => x.DongXeId == dongXeId.Value);
        }

        var tongSo = await q.CountAsync();
        var tongTrang = Math.Max(1, (int)Math.Ceiling(tongSo / (double)SoDongMoiTrang));
        trang = Math.Clamp(trang, 1, tongTrang);

        ViewBag.TuKhoa = tuKhoa;
        ViewBag.DongXeId = dongXeId;
        ViewBag.Trang = trang;
        ViewBag.TongTrang = tongTrang;
        ViewBag.DanhSachDongXe = await DanhSachDongXeAsync(dongXeId ?? 0);

        var ds = await q.OrderByDescending(x => x.Id)
            .Skip((trang - 1) * SoDongMoiTrang).Take(SoDongMoiTrang)
            .ToListAsync();
        return View(ds);
    }

    private async Task<List<SelectListItem>> DanhSachDongXeAsync(int dangChon)
    {
        return await _db.DongXe.AsNoTracking()
            .OrderBy(d => d.TenDongXe)
            .Select(d => new SelectListItem(d.TenDongXe, d.Id.ToString(), d.Id == dangChon))
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Tao()
    {
        var vm = new XeFormViewModel
        {
            DanhSachDongXe = await DanhSachDongXeAsync(0),
            BaoHanh = "Bảo hành 12 tháng hoặc 20.000 km"
        };
        return View("Form", vm);
    }

    [HttpPost]
    public async Task<IActionResult> Tao(XeFormViewModel vm)
    {
        await KiemTraDongXeAsync(vm);
        if (!ModelState.IsValid)
        {
            vm.DanhSachDongXe = await DanhSachDongXeAsync(vm.DongXeId);
            return View("Form", vm);
        }

        var xe = new PhienBanXe();
        GanDuLieu(xe, vm);
        _db.PhienBanXe.Add(xe);
        await _db.SaveChangesAsync();

        var loiAnh = await LuuAnhMoiAsync(xe.Id, vm.AnhMoi, 1);
        TempData["ThongBao"] = "Đã thêm xe mới." + loiAnh;
        return RedirectToAction(nameof(Sua), new { id = xe.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Sua(int id)
    {
        var xe = await _db.PhienBanXe.AsNoTracking()
            .Include(x => x.HinhAnhs)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (xe == null)
        {
            return NotFound();
        }

        var vm = new XeFormViewModel
        {
            Id = xe.Id,
            DongXeId = xe.DongXeId,
            TenPhienBan = xe.TenPhienBan,
            GiaNiemYet = xe.GiaNiemYet,
            NamSanXuat = xe.NamSanXuat,
            OdoKm = xe.OdoKm,
            MauSac = xe.MauSac,
            DongCo = xe.DongCo,
            HopSo = xe.HopSo,
            SoCho = xe.SoCho,
            TinhTrang = xe.TinhTrang,
            BaoHanh = xe.BaoHanh,
            XuatXu = xe.XuatXu,
            ConXe = xe.SoLuong > 0,
            HienThi = xe.HienThi,
            HinhAnhs = xe.HinhAnhs.OrderBy(h => h.ThuTu).ToList(),
            DanhSachDongXe = await DanhSachDongXeAsync(xe.DongXeId)
        };
        return View("Form", vm);
    }

    [HttpPost]
    public async Task<IActionResult> Sua(int id, XeFormViewModel vm)
    {
        var xe = await _db.PhienBanXe.Include(x => x.HinhAnhs).FirstOrDefaultAsync(x => x.Id == id);
        if (xe == null)
        {
            return NotFound();
        }

        vm.Id = id;
        await KiemTraDongXeAsync(vm);
        if (!ModelState.IsValid)
        {
            vm.HinhAnhs = xe.HinhAnhs.OrderBy(h => h.ThuTu).ToList();
            vm.DanhSachDongXe = await DanhSachDongXeAsync(vm.DongXeId);
            return View("Form", vm);
        }

        GanDuLieu(xe, vm);
        await _db.SaveChangesAsync();

        var thuTuTiepTheo = xe.HinhAnhs.Any() ? xe.HinhAnhs.Max(h => h.ThuTu) + 1 : 1;
        var loiAnh = await LuuAnhMoiAsync(xe.Id, vm.AnhMoi, thuTuTiepTheo);
        TempData["ThongBao"] = "Đã lưu thông tin xe." + loiAnh;
        return RedirectToAction(nameof(Sua), new { id });
    }

    private static void GanDuLieu(PhienBanXe xe, XeFormViewModel vm)
    {
        xe.DongXeId = vm.DongXeId;
        xe.TenPhienBan = vm.TenPhienBan.Trim();
        xe.GiaNiemYet = vm.GiaNiemYet;
        xe.NamSanXuat = vm.NamSanXuat;
        xe.OdoKm = vm.OdoKm;
        xe.MauSac = vm.MauSac.Trim();
        xe.DongCo = vm.DongCo;
        xe.HopSo = vm.HopSo;
        xe.SoCho = vm.SoCho;
        xe.TinhTrang = vm.TinhTrang.Trim();
        xe.BaoHanh = vm.BaoHanh;
        xe.XuatXu = vm.XuatXu;
        xe.SoLuong = vm.ConXe ? 1 : 0;
        xe.HienThi = vm.HienThi;
    }

    private async Task KiemTraDongXeAsync(XeFormViewModel vm)
    {
        if (vm.DongXeId > 0 && !await _db.DongXe.AnyAsync(d => d.Id == vm.DongXeId))
        {
            ModelState.AddModelError(nameof(vm.DongXeId), "Dòng xe không tồn tại.");
        }
    }

    /// <summary>Lưu các ảnh mới; trả về chuỗi thông báo lỗi (nếu có ảnh không hợp lệ).</summary>
    private async Task<string> LuuAnhMoiAsync(int xeId, List<IFormFile>? anhMoi, int thuTuBatDau)
    {
        if (anhMoi == null || anhMoi.Count == 0)
        {
            return string.Empty;
        }

        var loi = new List<string>();
        var thuTu = thuTuBatDau;
        foreach (var tep in anhMoi.Take(10))
        {
            var ketQua = await _anh.LuuAnhAsync(tep);
            if (ketQua.ThanhCong && ketQua.DuLieu != null)
            {
                _db.HinhAnhXe.Add(new HinhAnhXe { PhienBanXeId = xeId, DuongDan = ketQua.DuLieu, ThuTu = thuTu++ });
            }
            else
            {
                loi.Add(ketQua.ThongBao ?? tep.FileName);
            }
        }
        await _db.SaveChangesAsync();
        return loi.Count == 0 ? string.Empty : " Một số ảnh không được lưu: " + string.Join(" ", loi);
    }

    [HttpPost]
    public async Task<IActionResult> XoaAnh(int id)
    {
        var anh = await _db.HinhAnhXe.FindAsync(id);
        if (anh == null)
        {
            return NotFound();
        }

        _db.HinhAnhXe.Remove(anh);
        await _db.SaveChangesAsync();
        _anh.XoaAnh(anh.DuongDan);
        TempData["ThongBao"] = "Đã xóa ảnh.";
        return RedirectToAction(nameof(Sua), new { id = anh.PhienBanXeId });
    }

    [HttpPost]
    public async Task<IActionResult> AnHien(int id)
    {
        var xe = await _db.PhienBanXe.FindAsync(id);
        if (xe == null)
        {
            return NotFound();
        }

        xe.HienThi = !xe.HienThi;
        await _db.SaveChangesAsync();
        TempData["ThongBao"] = xe.HienThi ? "Xe đã được hiển thị trên website." : "Xe đã được ẩn khỏi website.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>QT06: không xóa cứng xe đã có lịch sử yêu cầu, chỉ chuyển sang ẩn (TC16).</summary>
    [HttpPost]
    public async Task<IActionResult> Xoa(int id)
    {
        var xe = await _db.PhienBanXe.Include(x => x.HinhAnhs).FirstOrDefaultAsync(x => x.Id == id);
        if (xe == null)
        {
            return NotFound();
        }

        var coLichSu = await _db.DatXe.AnyAsync(x => x.PhienBanXeId == id)
                       || await _db.LaiThu.AnyAsync(x => x.PhienBanXeId == id)
                       || await _db.BaoGia.AnyAsync(x => x.PhienBanXeId == id);

        if (coLichSu)
        {
            xe.HienThi = false;
            await _db.SaveChangesAsync();
            TempData["Loi"] = "Xe đã có lịch sử yêu cầu nên không thể xóa. Hệ thống đã chuyển xe sang trạng thái ẩn.";
            return RedirectToAction(nameof(Index));
        }

        var duongDanAnh = xe.HinhAnhs.Select(h => h.DuongDan).ToList();
        _db.PhienBanXe.Remove(xe);
        await _db.SaveChangesAsync();
        foreach (var duongDan in duongDanAnh)
        {
            _anh.XoaAnh(duongDan);
        }

        TempData["ThongBao"] = "Đã xóa xe.";
        return RedirectToAction(nameof(Index));
    }
}
