using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Models;

namespace MitsubishiShop.Data;

/// <summary>
/// Tạo cơ sở dữ liệu và dữ liệu thử nghiệm khi chạy lần đầu.
/// Dữ liệu chỉ mang tính minh họa, không phải giá bán chính thức của Mitsubishi.
/// </summary>
public static class SeedData
{
    public const string EmailAdmin = "admin@mitsubishishop.local";
    public const string MatKhauAdmin = "Admin@123";
    public const string EmailKhach = "khachhang@mitsubishishop.local";
    public const string MatKhauKhach = "Khach@123";

    public static async Task KhoiTaoAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

        // Tạo CSDL MitsubishiCarsDb và toàn bộ bảng theo mô hình Code First
        await db.Database.EnsureCreatedAsync();

        foreach (var role in new[] { VaiTro.Admin, VaiTro.Customer })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await TaoTaiKhoanAsync(userManager, EmailAdmin, MatKhauAdmin, "Quản trị viên", "0900000001", VaiTro.Admin);
        await TaoTaiKhoanAsync(userManager, EmailKhach, MatKhauKhach, "Nguyễn Hồng Phúc", "0900000002", VaiTro.Customer);

        if (await db.DongXe.AnyAsync())
        {
            return;
        }

        var dong = new Dictionary<string, DongXe>
        {
            ["xpander"] = new() { TenDongXe = "Xpander", MoTa = "MPV 7 chỗ đa dụng, phù hợp gia đình và kinh doanh dịch vụ." },
            ["xpander-cross"] = new() { TenDongXe = "Xpander Cross", MoTa = "Phiên bản phong cách crossover của Xpander, gầm cao hơn." },
            ["xforce"] = new() { TenDongXe = "Xforce", MoTa = "SUV cỡ nhỏ 5 chỗ, thiết kế trẻ trung." },
            ["attrage"] = new() { TenDongXe = "Attrage", MoTa = "Sedan hạng B tiết kiệm nhiên liệu." },
            ["triton"] = new() { TenDongXe = "Triton", MoTa = "Xe bán tải bền bỉ, phù hợp địa hình đa dạng." },
            ["outlander"] = new() { TenDongXe = "Outlander", MoTa = "SUV 7 chỗ cỡ C, vận hành êm ái." },
            ["destinator"] = new() { TenDongXe = "Destinator", MoTa = "SUV 7 chỗ cỡ trung, rộng rãi." }
        };
        db.DongXe.AddRange(dong.Values);

        PhienBanXe Xe(string dongXe, string ten, decimal gia, int nam, int odo, string mau, string dongCo,
            string hopSo, int soCho, string tinhTrang, string xuatXu, int soLuong = 1) => new()
        {
            DongXe = dong[dongXe],
            TenPhienBan = ten,
            GiaNiemYet = gia,
            NamSanXuat = nam,
            OdoKm = odo,
            MauSac = mau,
            DongCo = dongCo,
            HopSo = hopSo,
            SoCho = soCho,
            SoLuong = soLuong,
            HienThi = true,
            TinhTrang = tinhTrang,
            XuatXu = xuatXu,
            BaoHanh = "Bảo hành 12 tháng hoặc 20.000 km (tùy điều kiện nào đến trước)",
            HinhAnhs = new List<HinhAnhXe> { new() { DuongDan = $"/images/xe/{dongXe}.svg", ThuTu = 1 } }
        };

        var danhSachXe = new List<PhienBanXe>
        {
            Xe("xpander", "Xpander Premium 1.5L AT", 545_000_000m, 2022, 9_500, "Trắng", "1.5L MIVEC", "Tự động 4 cấp", 7, "Đã kiểm tra 176 hạng mục, nội thất sạch", "Nhập khẩu Indonesia"),
            Xe("xpander", "Xpander 1.5L MT", 455_000_000m, 2021, 32_000, "Bạc", "1.5L MIVEC", "Số sàn 5 cấp", 7, "Máy zin, bảo dưỡng định kỳ tại hãng", "Lắp ráp trong nước"),
            Xe("xpander-cross", "Xpander Cross 1.5L AT", 595_000_000m, 2023, 15_200, "Cam", "1.5L MIVEC", "Tự động 4 cấp", 7, "Như mới, còn bảo hành hãng", "Nhập khẩu Indonesia"),
            Xe("xforce", "Xforce Premium 1.5L CVT", 610_000_000m, 2024, 6_800, "Xanh", "1.5L MIVEC", "CVT", 5, "Một chủ từ đầu, chưa va chạm", "Nhập khẩu Indonesia"),
            Xe("xforce", "Xforce GLX 1.5L CVT", 560_000_000m, 2024, 11_000, "Đen", "1.5L MIVEC", "CVT", 5, "Đã kiểm tra kỹ thuật toàn diện", "Nhập khẩu Indonesia"),
            Xe("attrage", "Attrage Premium 1.2L CVT", 365_000_000m, 2022, 28_500, "Đỏ", "1.2L MIVEC", "CVT", 5, "Tiết kiệm nhiên liệu, lốp mới thay", "Nhập khẩu Thái Lan"),
            Xe("attrage", "Attrage 1.2L MT", 295_000_000m, 2020, 54_000, "Trắng", "1.2L MIVEC", "Số sàn 5 cấp", 5, "Xe gia đình, giấy tờ đầy đủ", "Nhập khẩu Thái Lan", soLuong: 0),
            Xe("triton", "Triton Athlete 4WD AT", 780_000_000m, 2023, 21_000, "Xám", "2.4L Diesel MIVEC", "Tự động 6 cấp", 5, "Đã lắp nắp thùng, gầm khô ráo", "Nhập khẩu Thái Lan"),
            Xe("triton", "Triton GLX 4x2 AT", 590_000_000m, 2021, 45_000, "Trắng", "2.4L Diesel", "Tự động 6 cấp", 5, "Máy zin, bảo dưỡng đầy đủ", "Nhập khẩu Thái Lan"),
            Xe("outlander", "Outlander 2.0 CVT Premium", 795_000_000m, 2022, 26_000, "Trắng", "2.0L MIVEC", "CVT", 7, "Nội thất da, cửa sổ trời", "Lắp ráp trong nước"),
            Xe("destinator", "Destinator Premium 1.5L Turbo CVT", 860_000_000m, 2025, 3_500, "Bạc", "1.5L Turbo MIVEC", "CVT", 7, "Gần như mới, còn bảo hành hãng", "Nhập khẩu Indonesia")
        };
        db.PhienBanXe.AddRange(danhSachXe);

        db.KhuyenMai.AddRange(
            new KhuyenMai
            {
                TieuDe = "Tặng gói bảo dưỡng 10.000 km",
                PhienBanXe = danhSachXe[0],
                BatDau = DateTime.Today.AddDays(-7),
                KetThuc = DateTime.Today.AddDays(60),
                NoiDung = "Áp dụng cho khách hàng đặt xe trong thời gian chương trình. Chi tiết do nhân viên tư vấn xác nhận."
            },
            new KhuyenMai
            {
                TieuDe = "Hỗ trợ phí sang tên",
                PhienBanXe = null,
                BatDau = DateTime.Today.AddDays(-3),
                KetThuc = DateTime.Today.AddDays(30),
                NoiDung = "Hỗ trợ một phần phí làm thủ tục sang tên cho mọi xe đang bán. Mức hỗ trợ cụ thể được xác nhận khi ký hợp đồng."
            });

        db.TinTuc.AddRange(
            new TinTuc
            {
                TieuDe = "Kinh nghiệm chọn mua xe Mitsubishi đã qua sử dụng",
                NoiDung = "Khi mua xe đã qua sử dụng, khách hàng nên kiểm tra lịch sử bảo dưỡng, số ODO, tình trạng khung gầm và giấy tờ xe.\nNên lái thử và yêu cầu kiểm tra kỹ thuật trước khi quyết định.",
                NgayDang = DateTime.Now.AddDays(-10)
            },
            new TinTuc
            {
                TieuDe = "Lịch bảo dưỡng định kỳ cho Xpander",
                NoiDung = "Xpander nên được bảo dưỡng mỗi 10.000 km hoặc 6 tháng.\nCác hạng mục chính gồm thay dầu động cơ, lọc dầu, kiểm tra phanh và hệ thống treo.",
                NgayDang = DateTime.Now.AddDays(-4)
            },
            new TinTuc
            {
                TieuDe = "Quy trình đặt xe và lái thử tại showroom",
                NoiDung = "Khách hàng gửi yêu cầu trên website, nhân viên sẽ liên hệ xác nhận trong giờ làm việc.\nYêu cầu đặt xe trên website không phải là hợp đồng mua bán.",
                NgayDang = DateTime.Now.AddDays(-1)
            });

        await db.SaveChangesAsync();
    }

    private static async Task TaoTaiKhoanAsync(UserManager<ApplicationUser> userManager, string email,
        string matKhau, string hoTen, string soDienThoai, string vaiTro)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                HoTen = hoTen,
                PhoneNumber = soDienThoai
            };
            var ketQua = await userManager.CreateAsync(user, matKhau);
            if (!ketQua.Succeeded)
            {
                throw new InvalidOperationException("Không tạo được tài khoản mẫu: " +
                    string.Join("; ", ketQua.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(user, vaiTro))
        {
            await userManager.AddToRoleAsync(user, vaiTro);
        }
    }
}
