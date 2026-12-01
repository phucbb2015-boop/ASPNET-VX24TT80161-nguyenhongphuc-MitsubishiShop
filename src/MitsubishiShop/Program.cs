using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Data;
using MitsubishiShop.Models;
using MitsubishiShop.Services;

var builder = WebApplication.CreateBuilder(args);

// Cơ sở dữ liệu: EF Core + SQL Server (chuỗi kết nối trong appsettings.json)
builder.Services.AddDbContext<ApplicationDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity: tài khoản, mật khẩu băm, vai trò, khóa tạm khi đăng nhập sai nhiều lần
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
    {
        o.Password.RequiredLength = 6;
        o.Password.RequireDigit = true;
        o.Password.RequireLowercase = true;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
        o.User.RequireUniqueEmail = true;
        o.Lockout.AllowedForNewUsers = true;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        o.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.LogoutPath = "/Account/Logout";
    o.AccessDeniedPath = "/Account/AccessDenied";
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
});

// MVC + kiểm tra Anti-forgery token cho mọi thao tác POST (chống CSRF)
builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    var m = o.ModelBindingMessageProvider;
    m.SetValueMustNotBeNullAccessor(_ => "Trường này là bắt buộc.");
    m.SetAttemptedValueIsInvalidAccessor((v, _) => $"Giá trị '{v}' không hợp lệ.");
    m.SetValueIsInvalidAccessor(v => $"Giá trị '{v}' không hợp lệ.");
    m.SetValueMustBeANumberAccessor(_ => "Vui lòng nhập số.");
    m.SetMissingBindRequiredValueAccessor(_ => "Thiếu dữ liệu bắt buộc.");
    m.SetMissingKeyOrValueAccessor(() => "Thiếu dữ liệu bắt buộc.");
    m.SetUnknownValueIsInvalidAccessor(_ => "Giá trị không hợp lệ.");
    m.SetNonPropertyAttemptedValueIsInvalidAccessor(v => $"Giá trị '{v}' không hợp lệ.");
    m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Giá trị không hợp lệ.");
    m.SetNonPropertyValueMustBeANumberAccessor(() => "Vui lòng nhập số.");
});

// Service nghiệp vụ (vòng đời Scoped theo từng request)
builder.Services.AddScoped<IYeuCauService, YeuCauService>();
builder.Services.AddScoped<IAnhXeService, AnhXeService>();

var app = builder.Build();

// Dùng định dạng số kiểu en-US khi nhận dữ liệu form (dấu chấm thập phân),
// còn hiển thị tiền Việt Nam được định dạng riêng trong Helpers/DinhDang.cs
var culture = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = new[] { culture },
    SupportedUICultures = new[] { culture }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Loi");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Loi", "?code={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Tạo cơ sở dữ liệu (nếu chưa có) và dữ liệu mẫu
await SeedData.KhoiTaoAsync(app.Services);

app.Run();
