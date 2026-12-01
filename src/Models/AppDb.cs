using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace MitsubishiUsedCars.Models;
public class PhienBanXe {
 public int Id {get;set;}
 [Required,StringLength(150)] public string TenPhienBan {get;set;}="";
 [Range(1990,2100)] public int NamSanXuat {get;set;}
 [Range(0,2000000)] public int OdoKm {get;set;}
 [Range(typeof(decimal),"1","100000000000")] public decimal GiaNiemYet {get;set;}
 [Required] public string MauSac {get;set;}="";
 public bool HienThi {get;set;}=true;
 public bool ConXe {get;set;}=true;
}
public class YeuCau {
 public int Id {get;set;} public string UserId {get;set;}="";
 public int PhienBanXeId {get;set;} public PhienBanXe? Xe {get;set;}
 public string Loai {get;set;}=""; public string TrangThai {get;set;}="Chờ xử lý";
 public string? GhiChu {get;set;} public DateTime? NgayHen {get;set;}
 public decimal GiaThamKhao {get;set;}
}
public class AppDb(DbContextOptions<AppDb> options):IdentityDbContext(options){
 public DbSet<PhienBanXe> Xe=>Set<PhienBanXe>(); public DbSet<YeuCau> YeuCau=>Set<YeuCau>();
 protected override void OnModelCreating(ModelBuilder m){base.OnModelCreating(m);m.Entity<PhienBanXe>().Property(x=>x.GiaNiemYet).HasPrecision(18,2);m.Entity<YeuCau>().Property(x=>x.GiaThamKhao).HasPrecision(18,2);m.Entity<YeuCau>().HasOne(x=>x.Xe).WithMany().HasForeignKey(x=>x.PhienBanXeId).OnDelete(DeleteBehavior.Restrict);}
}
