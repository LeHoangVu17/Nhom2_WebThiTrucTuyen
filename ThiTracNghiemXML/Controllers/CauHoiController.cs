using Microsoft.AspNetCore.Mvc;
using ThiTracNghiemXML.Models;
using ThiTracNghiemXML.Services;
using System.ComponentModel.DataAnnotations;
using System.Xml;
using System.Xml.Xsl;
using Microsoft.AspNetCore.Authorization;
namespace ThiTracNghiemXML.Controllers;
[Authorize(Roles = "QuanTri,GiangVien")]
public class CauHoiController : Controller
{
    private readonly CauHoiService _service;

    public CauHoiController(CauHoiService service)
    {
        _service = service;
    }

    public IActionResult Index(
        string? q, string? hocPhan, string? mucDo)
    {
        var tatCa = _service.LayTatCa();

        ViewData["DanhSachHocPhan"] = tatCa
            .Select(x => x.HocPhan)
            .Distinct()
            .OrderBy(x => x)
            .ToArray();

        IEnumerable<CauHoi> ketQua = tatCa;

        if (!string.IsNullOrWhiteSpace(q))
        {
            ketQua = ketQua.Where(x =>
                x.Id.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase) ||
                x.NoiDung.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(hocPhan))
            ketQua = ketQua.Where(x => x.HocPhan == hocPhan);

        if (!string.IsNullOrWhiteSpace(mucDo))
            ketQua = ketQua.Where(x => x.MucDo == mucDo);

        return View(ketQua.ToList());
    }

    private IActionResult HienForm(ThemCauHoiInput input, bool sua)
    {
        ViewData["DangSua"] = sua;
        ViewData["HocPhan"] = _service.LayHocPhan();
        return View("Form", input);
    }
    [HttpGet]
    public IActionResult Them()
    {
        return HienForm(new ThemCauHoiInput(), false);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Them(ThemCauHoiInput input)
    {
        if (!ModelState.IsValid)
            return HienForm(input, false);

        try
        {
            _service.Luu(input, false);
            TempData["ThongBao"] = "Đã thêm câu hỏi.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return HienForm(input, false);
        }
    }

    [HttpGet]
    public IActionResult Sua(string ma)
    {
        var cauHoi = _service.LayTatCa()
            .FirstOrDefault(x => x.Id == ma);

        if (cauHoi == null)
            return NotFound();

        string DapAn(string id) =>
            cauHoi.CacDapAn.FirstOrDefault(x => x.Id == id)?.NoiDung ?? "";

        return HienForm(new ThemCauHoiInput
        {
            Id = cauHoi.Id,
            HocPhan = cauHoi.HocPhan,
            MucDo = cauHoi.MucDo,
            NoiDung = cauHoi.NoiDung,
            A = DapAn("A"),
            B = DapAn("B"),
            C = DapAn("C"),
            D = DapAn("D"),
            DapAnDung = cauHoi.DapAnDung
        }, true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sua(string ma, ThemCauHoiInput input)
    {
        if (ma != input.Id)
            ModelState.AddModelError("", "Mã câu hỏi không khớp.");

        if (!ModelState.IsValid)
            return HienForm(input, true);

        try
        {
            _service.Luu(input, true);
            TempData["ThongBao"] = "Đã cập nhật câu hỏi.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return HienForm(input, true);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Xoa(string ma)
    {
        try
        {
            _service.Xoa(ma);
            TempData["ThongBao"] = "Đã xóa câu hỏi.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Loi"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult NhapXml()
    {
        try
        {
            var soLuong = _service.NhapTuXml();

            TempData["ThongBao"] =
                $"Đã nhập {soLuong} câu hỏi từ XML vào SQL Server. " +
                "Các mã đã tồn tại được bỏ qua.";
        }
        catch (Exception ex) when (
            ex is InvalidOperationException
            or ValidationException
            or XmlException
            or System.Xml.Schema.XmlSchemaException
            or ArgumentException
            or IOException)
        {
            TempData["Loi"] =
                "Nhập XML thất bại, chưa lưu các câu hỏi mới. " + ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public IActionResult XuatXml()
    {
        return File(
            _service.XuatXml(),
            "application/xml",
            "NganHangCauHoi.xml");
    }

    [HttpGet]
    public IActionResult XemXslt(
        [FromServices] IWebHostEnvironment environment)
    {
        var duongDanXsl = Path.Combine(
            environment.ContentRootPath,
            "Xslt",
            "CauHoi.xsl");

        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        var transform = new XslCompiledTransform();

        using (var xslReader = XmlReader.Create(duongDanXsl, settings))
        {
            transform.Load(xslReader, XsltSettings.Default, null);
        }

        using var xmlStream = new MemoryStream(_service.XuatXml());
        using var xmlReader = XmlReader.Create(xmlStream, settings);
        using var output = new MemoryStream();

        transform.Transform(xmlReader, null, output);

        return File(output.ToArray(), "text/html; charset=utf-8");
    }
}