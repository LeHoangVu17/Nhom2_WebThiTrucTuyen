using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThiTracNghiemXML.Models;
using ThiTracNghiemXML.Services;

namespace ThiTracNghiemXML.Controllers;

public class TaiKhoanController : Controller
{
    private readonly TaiKhoanService _service;

    public TaiKhoanController(TaiKhoanService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult DangNhap(string? returnUrl)
    {
        return View(new DangNhapInput { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(DangNhapInput input)
    {
        if (!ModelState.IsValid)
            return View(input);

        var taiKhoan = _service.XacThuc(
            input.TenDangNhap, input.MatKhau);

        if (taiKhoan == null)
        {
            ModelState.AddModelError(
                "", "Tên đăng nhập hoặc mật khẩu không đúng.");

            return View(input);
        }

        var claims = new List<Claim>
        {
            new("PhienBan",
    HttpContext.RequestServices
        .GetRequiredService<HoanThienService>()
        .PhienBan(taiKhoan.Ma)
        .ToString()),
            new(ClaimTypes.NameIdentifier, taiKhoan.Ma),
            new(ClaimTypes.Name, taiKhoan.TenDangNhap),
            new(ClaimTypes.GivenName, taiKhoan.HoTen),
            new(ClaimTypes.Role, taiKhoan.VaiTro),
            new("MaSinhVien",
                taiKhoan.MaSinhVien ?? taiKhoan.TenDangNhap)
        };

        var identity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = false });

        if (!string.IsNullOrEmpty(input.ReturnUrl) &&
            Url.IsLocalUrl(input.ReturnUrl))
        {
            return LocalRedirect(input.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangXuat()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        HttpContext.Session.Clear();

        return RedirectToAction(nameof(DangNhap));
    }

    public IActionResult TuChoi()
    {
        Response.StatusCode = 403;
        return View();
    }
}