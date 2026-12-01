using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Models;

namespace MitsubishiShop.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public class DongXeController : Controller
{
    private readonly ApplicationDbContext _db;

    public DongXeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var ds = await _db.DongXe.AsNoTracking()
            .Include(d => d.PhienBanXes)
            .OrderBy(d => d.TenDongXe)
            .ToListAsync();
        return View(ds);
    }

    [HttpGet]
    public IActionResult Tao() => View("Form", new DongXe());

    [HttpPost]
    public async Task<IActionResult> Tao([Bind("TenDongXe,MoTa,HienThi")] DongXe dongXe)
    {
        await KiemTraTrungTenAsync(dongXe);
        if (!ModelState.IsValid)
        {
            return View("Form", dongXe);
        }

        dongXe.TenDongXe = dongXe.TenDongXe.Trim();
        _db.DongXe.Add(dongXe);
        await _db.SaveChangesAsync();
        TempData["ThongBao"] = $"Đã thêm dòng xe {dongXe.TenDongXe}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sua(int id)
    {
        var dongXe = await _db.DongXe.FindAsync(id);
        return dongXe == null ? NotFound() : View("Form", dongXe);
    }

    [HttpPost]
    public async Task<IActionResult> Sua(int id, [Bind("Id,TenDongXe,MoTa,HienThi")] DongXe duLieu)
    {
        var dongXe = await _db.DongXe.FindAsync(id);
        if (dongXe == null)
        {
            return NotFound();
        }

        duLieu.Id = id;
        await KiemTraTrungTenAsync(duLieu);
        if (!ModelState.IsValid)
        {
            return View("Form", duLieu);
        }

        dongXe.TenDongXe = duLieu.TenDongXe.Trim();
        dongXe.MoTa = duLieu.MoTa;
        dongXe.HienThi = duLieu.HienThi;
        await _db.SaveChangesAsync();
        TempData["ThongBao"] = "Đã cập nhật dòng xe.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Xoa(int id)
    {
        var dongXe = await _db.DongXe.Include(d => d.PhienBanXes).FirstOrDefaultAsync(d => d.Id == id);
        if (dongXe == null)
        {
            return NotFound();
        }

        if (dongXe.PhienBanXes.Any())
        {
            // Không xóa dòng xe đang có xe, chỉ ẩn khỏi website
            dongXe.HienThi = false;
            await _db.SaveChangesAsync();
            TempData["Loi"] = $"Dòng xe {dongXe.TenDongXe} đang có xe nên không thể xóa. Hệ thống đã chuyển sang ẩn.";
        }
        else
        {
            _db.DongXe.Remove(dongXe);
            await _db.SaveChangesAsync();
            TempData["ThongBao"] = $"Đã xóa dòng xe {dongXe.TenDongXe}.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task KiemTraTrungTenAsync(DongXe dongXe)
    {
        var ten = dongXe.TenDongXe?.Trim() ?? string.Empty;
        if (await _db.DongXe.AnyAsync(d => d.TenDongXe == ten && d.Id != dongXe.Id))
        {
            ModelState.AddModelError(nameof(DongXe.TenDongXe), "Tên dòng xe đã tồn tại.");
        }
    }
}
