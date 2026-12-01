using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MitsubishiShop.Models;

namespace MitsubishiShop.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<DongXe> DongXe => Set<DongXe>();
    public DbSet<PhienBanXe> PhienBanXe => Set<PhienBanXe>();
    public DbSet<HinhAnhXe> HinhAnhXe => Set<HinhAnhXe>();
    public DbSet<DatXe> DatXe => Set<DatXe>();
    public DbSet<LaiThu> LaiThu => Set<LaiThu>();
    public DbSet<BaoGia> BaoGia => Set<BaoGia>();
    public DbSet<KhuyenMai> KhuyenMai => Set<KhuyenMai>();
    public DbSet<TinTuc> TinTuc => Set<TinTuc>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<DongXe>(e =>
        {
            e.ToTable("DongXe");
            e.Property(x => x.TenDongXe).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.TenDongXe).IsUnique();
        });

        b.Entity<PhienBanXe>(e =>
        {
            e.ToTable("PhienBanXe", t =>
            {
                t.HasCheckConstraint("CK_PhienBanXe_GiaNiemYet", "[GiaNiemYet] >= 0");
                t.HasCheckConstraint("CK_PhienBanXe_SoCho", "[SoCho] > 0");
                t.HasCheckConstraint("CK_PhienBanXe_SoLuong", "[SoLuong] IN (0, 1)");
                t.HasCheckConstraint("CK_PhienBanXe_OdoKm", "[OdoKm] >= 0");
            });
            e.Property(x => x.GiaNiemYet).HasPrecision(18, 2);
            e.HasOne(x => x.DongXe)
                .WithMany(d => d.PhienBanXes)
                .HasForeignKey(x => x.DongXeId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.HienThi, x.GiaNiemYet });
        });

        b.Entity<HinhAnhXe>(e =>
        {
            e.ToTable("HinhAnhXe");
            e.HasOne(x => x.PhienBanXe)
                .WithMany(p => p.HinhAnhs)
                .HasForeignKey(x => x.PhienBanXeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Khóa ngoại Restrict: không thể xóa xe / tài khoản khi đã có lịch sử yêu cầu (QT06)
        b.Entity<DatXe>(e =>
        {
            e.ToTable("DatXe");
            e.Property(x => x.GiaThamKhao).HasPrecision(18, 2);
            e.HasOne(x => x.PhienBanXe).WithMany().HasForeignKey(x => x.PhienBanXeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.UserId, x.TrangThai });
        });

        b.Entity<LaiThu>(e =>
        {
            e.ToTable("LaiThu");
            e.HasOne(x => x.PhienBanXe).WithMany().HasForeignKey(x => x.PhienBanXeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.UserId, x.TrangThai });
        });

        b.Entity<BaoGia>(e =>
        {
            e.ToTable("BaoGia");
            e.Property(x => x.GiaTuVan).HasPrecision(18, 2);
            e.HasOne(x => x.PhienBanXe).WithMany().HasForeignKey(x => x.PhienBanXeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.UserId, x.TrangThai });
        });

        b.Entity<KhuyenMai>(e =>
        {
            e.ToTable("KhuyenMai");
            e.HasOne(x => x.PhienBanXe)
                .WithMany(p => p.KhuyenMais)
                .HasForeignKey(x => x.PhienBanXeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<TinTuc>(e => e.ToTable("TinTuc"));
    }
}
