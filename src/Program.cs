using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MitsubishiUsedCars.Models;
var b = WebApplication.CreateBuilder(args);
b.Services.AddControllersWithViews(o => o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
b.Services.AddDbContext<AppDb>(o => o.UseSqlServer(b.Configuration.GetConnectionString("Default")));
b.Services.AddIdentity<IdentityUser,IdentityRole>().AddEntityFrameworkStores<AppDb>();
b.Services.ConfigureApplicationCookie(o => o.LoginPath="/Account/Login");
var app=b.Build();
app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute("default","{controller=Xe}/{action=Index}/{id?}");
using(var scope=app.Services.CreateScope()) {
 var db=scope.ServiceProvider.GetRequiredService<AppDb>(); await db.Database.EnsureCreatedAsync();
 var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
 foreach(var r in new[]{"Admin","Customer"}) if(!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));
 var users=scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
 var password=b.Configuration["AdminPassword"];
 if(!string.IsNullOrEmpty(password) && await users.FindByNameAsync("admin@example.test")==null){var u=new IdentityUser{UserName="admin@example.test",Email="admin@example.test"}; var result=await users.CreateAsync(u,password); if(!result.Succeeded) throw new Exception(string.Join(";",result.Errors.Select(e=>e.Description))); await users.AddToRoleAsync(u,"Admin");}
 if(!db.Xe.Any()){db.Xe.AddRange(new PhienBanXe{TenPhienBan="Xpander AT",NamSanXuat=2022,OdoKm=42000,GiaNiemYet=495000000,MauSac="Trắng"},new PhienBanXe{TenPhienBan="Triton AT",NamSanXuat=2021,OdoKm=55000,GiaNiemYet=520000000,MauSac="Đen"});await db.SaveChangesAsync();}
}
app.Run();
