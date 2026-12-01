using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MitsubishiUsedCars.Models;
namespace MitsubishiUsedCars.Controllers;
[Authorize(Roles="Admin")] public class AdminController(AppDb db):Controller{
 public async Task<IActionResult> Index()=>View(await db.Xe.ToListAsync());
 public async Task<IActionResult> Edit(int? id)=>View(id.HasValue?await db.Xe.FindAsync(id.Value):new PhienBanXe());
 [HttpPost] public async Task<IActionResult> Edit(PhienBanXe x){if(!ModelState.IsValid)return View(x);if(x.Id==0)db.Xe.Add(x);else db.Xe.Update(x);await db.SaveChangesAsync();return RedirectToAction("Index");}
 public async Task<IActionResult> Requests()=>View(await db.YeuCau.Include(x=>x.Xe).ToListAsync());
 [HttpPost] public async Task<IActionResult> Status(int id,string status){var x=await db.YeuCau.FindAsync(id);if(x==null||x.TrangThai!="Chờ xử lý"||!new[]{"Đã xác nhận","Từ chối"}.Contains(status))return BadRequest();x.TrangThai=status;await db.SaveChangesAsync();return RedirectToAction("Requests");}
}
