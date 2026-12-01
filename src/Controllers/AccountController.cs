using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
namespace MitsubishiUsedCars.Controllers;
public class AccountController(UserManager<IdentityUser> users,SignInManager<IdentityUser> sign):Controller{
 public IActionResult Login()=>View(); public IActionResult Register()=>View("Login");
 [HttpPost] public async Task<IActionResult> Login(string email,string password){if((await sign.PasswordSignInAsync(email,password,false,true)).Succeeded)return RedirectToAction("Index","Xe");ModelState.AddModelError("","Đăng nhập thất bại");return View();}
 [HttpPost] public async Task<IActionResult> Register(string email,string password){if(!System.Net.Mail.MailAddress.TryCreate(email,out _)){ModelState.AddModelError("","Email không hợp lệ");return View("Login");}var u=new IdentityUser{UserName=email,Email=email};var r=await users.CreateAsync(u,password);if(r.Succeeded){await users.AddToRoleAsync(u,"Customer");return RedirectToAction("Login");}foreach(var e in r.Errors)ModelState.AddModelError("",e.Description);return View("Login");}
 [HttpPost] public async Task<IActionResult> Logout(){await sign.SignOutAsync();return RedirectToAction("Index","Xe");}
}
