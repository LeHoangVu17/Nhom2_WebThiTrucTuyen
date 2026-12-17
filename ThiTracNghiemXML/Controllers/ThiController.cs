using Microsoft.AspNetCore.Mvc;
using ThiTracNghiemXML.Models;
using ThiTracNghiemXML.Services;
using System.Security.Claims;
namespace ThiTracNghiemXML.Controllers;

public class ThiController : Controller
{
    private readonly ThiService _thiService;
    private readonly DeThiService _deThiService;

    public ThiController(
        ThiService thiService,
        DeThiService deThiService)
    {
        _thiService = thiService;
        _deThiService = deThiService;
    }

    private string ChuSoHuu()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Chưa đăng nhập.");
    }
    [HttpGet]
    public IActionResult BatDau(string maDe)
    {
        var deThi = _deThiService.LayTheoMa(maDe);
        if (deThi == null)
            return NotFound();

        ChuSoHuu();
        ViewData["DeThi"] = deThi;

        return View(new BatDauThiInput
        {
            MaDeThi = maDe,
            MaSinhVien = User.FindFirstValue("MaSinhVien") ?? "",
            HoTen = User.FindFirstValue(ClaimTypes.GivenName) ?? ""
        });

    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult BatDau(BatDauThiInput input)
    {
        input.MaSinhVien = User.FindFirstValue("MaSinhVien") ?? "";
        input.HoTen = User.FindFirstValue(ClaimTypes.GivenName) ?? "";
        ModelState.Clear();
        TryValidateModel(input);
        var deThi = _deThiService.LayTheoMa(input.MaDeThi);
        if (deThi == null)
            return NotFound();

        try
        {
            var ma = _thiService.BatDau(input, ChuSoHuu());
            return RedirectToAction(nameof(LamBai), new { ma });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            ViewData["DeThi"] = deThi;
            return View(input);
        }
    }

    public IActionResult LamBai(string ma)
    {
        var luot = _thiService.Lay(ma, ChuSoHuu());
        if (luot == null)
            return NotFound();

        if (luot.NgayNopUtc.HasValue)
            return RedirectToAction(nameof(KetQua), new { ma });

        return View(luot);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult LuuNhap(
        string ma, Dictionary<string, string>? dapAn)
    {
        var trangThai = _thiService.CapNhat(
            ma, ChuSoHuu(), dapAn ?? new(), false);

        return Json(new { trangThai });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult NopBai(
        string ma, Dictionary<string, string>? dapAn)
    {
        var trangThai = _thiService.CapNhat(
            ma, ChuSoHuu(), dapAn ?? new(), true);

        if (trangThai == "KhongTimThay")
            return NotFound();

        return RedirectToAction(nameof(KetQua), new { ma });
    }

    public IActionResult KetQua(string ma)
    {
        var luot = _thiService.Lay(ma, ChuSoHuu());
        if (luot == null)
            return NotFound();

        if (!luot.NgayNopUtc.HasValue)
            return RedirectToAction(nameof(LamBai), new { ma });

        return View(luot);
    }
}