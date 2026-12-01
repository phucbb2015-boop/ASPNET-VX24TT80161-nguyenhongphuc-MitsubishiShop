using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Models;
using MitsubishiShop.ViewModels;

namespace MitsubishiShop.Areas.Admin.Controllers;

/// <summary>Quản lý người dùng: tìm kiếm, cấp/gỡ quyền Admin, khóa/mở khóa tài khoản.</summary>
[Area("Admin")]
[Authorize(Roles = VaiTro.Admin)]
public class NguoiDungController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public NguoiDungController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? tuKhoa)
    {
        IQueryable<ApplicationUser> q = _userManager.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            q = q.Where(u => u.HoTen.Contains(k) || u.Email!.Contains(k) || u.PhoneNumber!.Contains(k));
        }

        var users = await q.OrderBy(u => u.Email).Take(200).ToListAsync();
        var admins = (await _userManager.GetUsersInRoleAsync(VaiTro.Admin)).Select(u => u.Id).ToHashSet();
        var toiId = _userManager.GetUserId(User);

        var ds = users.Select(u => new NguoiDungViewModel
        {
            Id = u.Id,
            HoTen = u.HoTen,
            Email = u.Email ?? string.Empty,
            SoDienThoai = u.PhoneNumber,
            LaAdmin = admins.Contains(u.Id),
            BiKhoa = u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow,
            LaToi = u.Id == toiId
        }).ToList();

        ViewBag.TuKhoa = tuKhoa;
        return View(ds);
    }

    [HttpPost]
    public async Task<IActionResult> CapQuyenAdmin(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        if (!await _userManager.IsInRoleAsync(user, VaiTro.Admin))
        {
            await _userManager.AddToRoleAsync(user, VaiTro.Admin);
        }
        TempData["ThongBao"] = $"Đã cấp quyền quản trị cho {user.Email}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> GoQuyenAdmin(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        // Không cho gỡ quyền của quản trị viên cuối cùng
        var soAdmin = (await _userManager.GetUsersInRoleAsync(VaiTro.Admin)).Count;
        if (soAdmin <= 1)
        {
            TempData["Loi"] = "Không thể gỡ quyền của quản trị viên cuối cùng.";
            return RedirectToAction(nameof(Index));
        }

        await _userManager.RemoveFromRoleAsync(user, VaiTro.Admin);
        if (!await _userManager.IsInRoleAsync(user, VaiTro.Customer))
        {
            await _userManager.AddToRoleAsync(user, VaiTro.Customer);
        }
        TempData["ThongBao"] = $"Đã gỡ quyền quản trị của {user.Email}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> KhoaMoKhoa(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["Loi"] = "Bạn không thể tự khóa tài khoản của mình.";
            return RedirectToAction(nameof(Index));
        }

        var dangKhoa = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;
        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, dangKhoa ? null : DateTimeOffset.MaxValue);
        if (!dangKhoa)
        {
            // Đăng xuất phiên hiện tại của tài khoản bị khóa
            await _userManager.UpdateSecurityStampAsync(user);
        }

        TempData["ThongBao"] = dangKhoa ? $"Đã mở khóa {user.Email}." : $"Đã khóa {user.Email}.";
        return RedirectToAction(nameof(Index));
    }
}
