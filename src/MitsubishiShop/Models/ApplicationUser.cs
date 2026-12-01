using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MitsubishiShop.Models;

/// <summary>Tài khoản người dùng (bảng AspNetUsers) mở rộng thêm cột HoTen.</summary>
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string HoTen { get; set; } = string.Empty;
}

/// <summary>Tên các vai trò trong hệ thống.</summary>
public static class VaiTro
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
}
