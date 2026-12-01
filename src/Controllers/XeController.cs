using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiUsedCars.Models;
namespace MitsubishiUsedCars.Controllers;
public class XeController(AppDb db):Controller {
 public async Task<IActionResult> Index(string? q, decimal? max, int? year, int? odo){var cars=db.Xe.AsNoTracking().Where(x=>x.HienThi);if(!string.IsNullOrWhiteSpace(q))cars=cars.Where(x=>x.TenPhienBan.Contains(q));if(max.HasValue)cars=cars.Where(x=>x.GiaNiemYet<=max.Value);if(year.HasValue)cars=cars.Where(x=>x.NamSanXuat==year.Value);if(odo.HasValue)cars=cars.Where(x=>x.OdoKm<=odo.Value);return View(await cars.OrderBy(x=>x.Id).ToListAsync());}
 public async Task<IActionResult> Details(int id){var x=await db.Xe.FirstOrDefaultAsync(x=>x.Id==id&&x.HienThi);return x==null?NotFound():View(x);}
}
