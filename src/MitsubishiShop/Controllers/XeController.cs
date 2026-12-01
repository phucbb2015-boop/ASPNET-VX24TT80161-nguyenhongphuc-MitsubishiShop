using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Models;
using MitsubishiShop.ViewModels;

namespace MitsubishiShop.Controllers;

/// <summary>Danh sách, tìm kiếm, lọc và chi tiết xe công khai.</summary>
public class XeController : Controller
{
    private const int SoXeMoiTrang = 9;
    private readonly ApplicationDbContext _db;

    public XeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? tuKhoa, int? dongXeId, int? giaTu, int? giaDen,
        int? namTu, int? odoToiDa, string? sapXep, int trang = 1)
    {
        // QT01: chỉ hiển thị xe đang công khai
        IQueryable<PhienBanXe> q = _db.PhienBanXe.AsNoTracking()
            .Include(x => x.DongXe)
            .Include(x => x.HinhAnhs)
            .Where(x => x.HienThi && x.DongXe!.HienThi);

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            q = q.Where(x => x.TenPhienBan.Contains(k) || x.DongXe!.TenDongXe.Contains(k) || x.MauSac.Contains(k));
        }
        if (dongXeId.HasValue)
        {
            q = q.Where(x => x.DongXeId == dongXeId.Value);
        }
        if (giaTu.HasValue)
        {
            var tu = giaTu.Value * 1_000_000m;
            q = q.Where(x => x.GiaNiemYet >= tu);
        }
        if (giaDen.HasValue)
        {
            var den = giaDen.Value * 1_000_000m;
            q = q.Where(x => x.GiaNiemYet <= den);
        }
        if (namTu.HasValue)
        {
            q = q.Where(x => x.NamSanXuat >= namTu.Value);
        }
        if (odoToiDa.HasValue)
        {
            q = q.Where(x => x.OdoKm <= odoToiDa.Value);
        }

        sapXep ??= "gia-tang";
        q = sapXep switch
        {
            "gia-giam" => q.OrderByDescending(x => x.GiaNiemYet).ThenBy(x => x.Id),
            "nam-moi" => q.OrderByDescending(x => x.NamSanXuat).ThenBy(x => x.Id),
            "odo-thap" => q.OrderBy(x => x.OdoKm).ThenBy(x => x.Id),
            _ => q.OrderBy(x => x.GiaNiemYet).ThenBy(x => x.Id)
        };

        var tongSo = await q.CountAsync();
        var tongTrang = Math.Max(1, (int)Math.Ceiling(tongSo / (double)SoXeMoiTrang));
        trang = Math.Clamp(trang, 1, tongTrang);

        var vm = new DanhSachXeViewModel
        {
            TuKhoa = tuKhoa,
            DongXeId = dongXeId,
            GiaTu = giaTu,
            GiaDen = giaDen,
            NamTu = namTu,
            OdoToiDa = odoToiDa,
            SapXep = sapXep,
            Trang = trang,
            TongSo = tongSo,
            TongTrang = tongTrang,
            DanhSach = await q.Skip((trang - 1) * SoXeMoiTrang).Take(SoXeMoiTrang).ToListAsync(),
            DongXes = await _db.DongXe.AsNoTracking().Where(d => d.HienThi).OrderBy(d => d.TenDongXe).ToListAsync()
        };
        return View(vm);
    }

    public async Task<IActionResult> ChiTiet(int id)
    {
        var xe = await _db.PhienBanXe.AsNoTracking()
            .Include(x => x.DongXe)
            .Include(x => x.HinhAnhs)
            .FirstOrDefaultAsync(x => x.Id == id && x.HienThi && x.DongXe!.HienThi);

        // TC07: xe ẩn không được công khai chi tiết
        if (xe == null)
        {
            return NotFound();
        }

        var bayGio = DateTime.Now;
        var vm = new ChiTietXeViewModel
        {
            Xe = xe,
            KhuyenMais = await _db.KhuyenMai.AsNoTracking()
                .Where(k => (k.PhienBanXeId == id || k.PhienBanXeId == null) && k.BatDau <= bayGio && k.KetThuc >= bayGio)
                .OrderBy(k => k.KetThuc)
                .ToListAsync(),
            XeTuongTu = await _db.PhienBanXe.AsNoTracking()
                .Include(x => x.DongXe)
                .Include(x => x.HinhAnhs)
                .Where(x => x.DongXeId == xe.DongXeId && x.Id != id && x.HienThi && x.SoLuong > 0)
                .OrderBy(x => x.GiaNiemYet)
                .Take(3)
                .ToListAsync()
        };
        return View(vm);
    }
}
