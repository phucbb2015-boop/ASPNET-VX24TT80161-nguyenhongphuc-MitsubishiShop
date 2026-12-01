using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MitsubishiShop.Models;
using MitsubishiShop.ViewModels;

namespace MitsubishiShop.Controllers;

/// <summary>Đăng ký, đăng nhập (UC01), đăng xuất, hồ sơ và đổi mật khẩu.</summary>
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View(new DangKyViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Register(DangKyViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var user = new ApplicationUser
        {
            UserName = vm.Email.Trim(),
            Email = vm.Email.Trim(),
            HoTen = vm.HoTen.Trim(),
            PhoneNumber = vm.SoDienThoai.Trim()
        };

        var ketQua = await _userManager.CreateAsync(user, vm.MatKhau);
        if (!ketQua.Succeeded)
        {
            foreach (var loi in ketQua.Errors)
            {
                ModelState.AddModelError(string.Empty, DichLoiIdentity(loi));
            }
            return View(vm);
        }

        await _userManager.AddToRoleAsync(user, VaiTro.Customer);
        await _signInManager.SignInAsync(user, isPersistent: false);
        TempData["ThongBao"] = "Đăng ký tài khoản thành công. Chào mừng bạn!";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new DangNhapViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> Login(DangNhapViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        // lockoutOnFailure: khóa tạm tài khoản khi nhập sai quá 5 lần (chống dò mật khẩu)
        var ketQua = await _signInManager.PasswordSignInAsync(vm.Email.Trim(), vm.MatKhau, vm.GhiNho, lockoutOnFailure: true);

        if (ketQua.Succeeded)
        {
            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            {
                return LocalRedirect(vm.ReturnUrl);
            }

            var user = await _userManager.FindByEmailAsync(vm.Email.Trim());
            if (user != null && await _userManager.IsInRoleAsync(user, VaiTro.Admin))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
            return RedirectToAction("Index", "Home");
        }

        if (ketQua.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Tài khoản tạm thời bị khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau 5 phút.");
        }
        else
        {
            // Thông báo chung, không tiết lộ email có tồn tại hay không
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
        }
        return View(vm);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> HoSo()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }
        return View(new HoSoViewModel
        {
            Email = user.Email ?? string.Empty,
            HoTen = user.HoTen,
            SoDienThoai = user.PhoneNumber ?? string.Empty
        });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> HoSo(HoSoViewModel vm)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        vm.Email = user.Email ?? string.Empty; // email không cho sửa
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        user.HoTen = vm.HoTen.Trim();
        user.PhoneNumber = vm.SoDienThoai.Trim();
        var ketQua = await _userManager.UpdateAsync(user);
        if (!ketQua.Succeeded)
        {
            foreach (var loi in ketQua.Errors)
            {
                ModelState.AddModelError(string.Empty, DichLoiIdentity(loi));
            }
            return View(vm);
        }

        TempData["ThongBao"] = "Đã cập nhật hồ sơ.";
        return RedirectToAction(nameof(HoSo));
    }

    [HttpGet]
    [Authorize]
    public IActionResult DoiMatKhau() => View(new DoiMatKhauViewModel());

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var ketQua = await _userManager.ChangePasswordAsync(user, vm.MatKhauCu, vm.MatKhauMoi);
        if (!ketQua.Succeeded)
        {
            foreach (var loi in ketQua.Errors)
            {
                ModelState.AddModelError(string.Empty, DichLoiIdentity(loi));
            }
            return View(vm);
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["ThongBao"] = "Đổi mật khẩu thành công.";
        return RedirectToAction(nameof(HoSo));
    }

    /// <summary>Chuyển thông báo lỗi Identity (tiếng Anh) sang tiếng Việt.</summary>
    private static string DichLoiIdentity(IdentityError loi) => loi.Code switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Email này đã được sử dụng.",
        "InvalidEmail" or "InvalidUserName" => "Email không hợp lệ.",
        "PasswordTooShort" => "Mật khẩu phải có ít nhất 6 ký tự.",
        "PasswordRequiresDigit" => "Mật khẩu phải có ít nhất một chữ số (0-9).",
        "PasswordRequiresLower" => "Mật khẩu phải có ít nhất một chữ thường (a-z).",
        "PasswordRequiresUpper" => "Mật khẩu phải có ít nhất một chữ hoa (A-Z).",
        "PasswordRequiresNonAlphanumeric" => "Mật khẩu phải có ít nhất một ký tự đặc biệt.",
        "PasswordMismatch" => "Mật khẩu hiện tại không đúng.",
        _ => loi.Description
    };
}
