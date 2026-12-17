using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThiTracNghiemXML.Services;

namespace ThiTracNghiemXML.Controllers;

[Authorize(Roles = "SinhVien")]
public class SinhVienController : Controller
{
    private readonly HoanThienService _service;
    private readonly CauHoiService _cauHoiService;

    public SinhVienController(
        HoanThienService service,
        CauHoiService cauHoiService)
    {
        _service = service;
        _cauHoiService = cauHoiService;
    }

    public IActionResult Index(string? hocPhan)
    {
        ViewData["HocPhan"] = _cauHoiService.LayHocPhan();
        return View(_service.DeCongBo(hocPhan));
    }

    public IActionResult LichSu()
    {
        var ma = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return View(_service.KetQua(ma));
    }
}