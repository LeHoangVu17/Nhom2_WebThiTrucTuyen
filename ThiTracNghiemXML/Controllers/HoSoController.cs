using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThiTracNghiemXML.Models;
using ThiTracNghiemXML.Services;

namespace ThiTracNghiemXML.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
public class HoSoController : Controller
{
    private readonly HoanThienService _service;

    public HoSoController(HoanThienService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult DoiMatKhau()
    {
        return View(new DoiMatKhauInput());
    }

    [HttpPost]
    public async Task<IActionResult> DoiMatKhau(DoiMatKhauInput input)
    {
        if (!ModelState.IsValid)
            return View(input);

        try
        {
            _service.DoiMatKhau(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                input);

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            TempData["ThongBao"] =
                "Đã đổi mật khẩu. Vui lòng đăng nhập lại.";

            return RedirectToAction("DangNhap", "TaiKhoan");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(input);
        }
    }
}