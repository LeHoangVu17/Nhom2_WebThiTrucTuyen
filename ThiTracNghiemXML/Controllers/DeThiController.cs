using Microsoft.AspNetCore.Mvc;
using ThiTracNghiemXML.Models;
using ThiTracNghiemXML.Services;
using Microsoft.AspNetCore.Authorization;
namespace ThiTracNghiemXML.Controllers;

public class DeThiController : Controller
{
    private readonly DeThiService _deThiService;
    private readonly CauHoiService _cauHoiService;

    public DeThiController(
        DeThiService deThiService,
        CauHoiService cauHoiService)
    {
        _deThiService = deThiService;
        _cauHoiService = cauHoiService;
    }

    private IActionResult HienTrang(TaoDeThiInput input)
    {
        ViewData["HocPhan"] = _cauHoiService.LayHocPhan();
        ViewData["DanhSachDe"] = _deThiService.LayDanhSach();
        return View("Index", input);
    }

    public IActionResult Index()
    {
        if (User.IsInRole("SinhVien"))
            return RedirectToAction("Index", "SinhVien");

        return HienTrang(new TaoDeThiInput());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "QuanTri,GiangVien")]
    public IActionResult Tao(TaoDeThiInput input)
    {
        if (!ModelState.IsValid)
            return HienTrang(input);

        try
        {
            var ma = _deThiService.Tao(input);
            return RedirectToAction(nameof(ChiTiet), new { ma });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return HienTrang(input);
        }
    }
    [Authorize(Roles = "QuanTri,GiangVien")]
    public IActionResult ChiTiet(string ma)
    {
        if (string.IsNullOrWhiteSpace(ma) || ma.Length != 32)
            return NotFound();

        var deThi = _deThiService.LayTheoMa(ma);

        if (deThi == null)
            return NotFound();

        return View(deThi);
    }
}