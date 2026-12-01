using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;

namespace MitsubishiShop.ViewComponents;

/// <summary>Menu dòng xe trên thanh điều hướng (lấy từ CSDL).</summary>
public class MenuDongXeViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _db;

    public MenuDongXeViewComponent(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var ds = await _db.DongXe.AsNoTracking()
            .Where(d => d.HienThi)
            .OrderBy(d => d.TenDongXe)
            .ToListAsync();
        return View(ds);
    }
}
