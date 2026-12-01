using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MitsubishiUsedCars.Models;
namespace MitsubishiUsedCars.Controllers;
[Authorize] public class YeuCauController(AppDb db):Controller{
 string U=>User.FindFirstValue(ClaimTypes.NameIdentifier)!;
 public async Task<IActionResult> Index()=>View(await db.YeuCau.Include(x=>x.Xe).Where(x=>x.UserId==U).ToListAsync());
 [HttpPost] public async Task<IActionResult> Create(int id,string loai,string? ghiChu,DateTime? ngayHen){var x=await db.Xe.FindAsync(id);if(x==null||!x.HienThi||!x.ConXe)return BadRequest("Xe không khả dụng");if(!new[]{"Đặt xe","Lái thử","Báo giá"}.Contains(loai)||ghiChu?.Length>500|| (loai=="Lái thử"&&(!ngayHen.HasValue||ngayHen<=DateTime.Now)))return BadRequest("Dữ liệu không hợp lệ");db.YeuCau.Add(new YeuCau{UserId=U,PhienBanXeId=id,Loai=loai,GhiChu=ghiChu,NgayHen=ngayHen,GiaThamKhao=x.GiaNiemYet});await db.SaveChangesAsync();return RedirectToAction("Index");}
 [HttpPost] public async Task<IActionResult> Cancel(int id){var x=await db.YeuCau.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==U);if(x==null||x.TrangThai!="Chờ xử lý")return BadRequest();x.TrangThai="Đã hủy";await db.SaveChangesAsync();return RedirectToAction("Index");}
}
