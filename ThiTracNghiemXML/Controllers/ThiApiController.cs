using System.Data;
using System.Security.Claims;
using System.Xml.Linq;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThiTracNghiemXML.Models;
using ThiTracNghiemXML.Services;

namespace ThiTracNghiemXML.Controllers;

[ApiController]
[Route("api/thi")]
[Authorize]
[AutoValidateAntiforgeryToken]
public class ThiApiController : ControllerBase
{
    private readonly HoanThienService _service;
    private readonly ThiService _thiService;

    public ThiApiController(
        HoanThienService service,
        ThiService thiService)
    {
        _service = service;
        _thiService = thiService;
    }

    private string ChuSoHuu =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("csrf")]
    public IActionResult Csrf([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { token = tokens.RequestToken });
    }

    [HttpGet("de")]
    public IActionResult DanhSach()
    {
        var table = _service.DeCongBo(null);

        return Ok(table.AsEnumerable().Select(r => new
        {
            ma = (string)r["MaDeThi"],
            tieuDe = (string)r["TieuDe"],
            hocPhan = (string)r["TenHocPhan"],
            soCau = (int)r["SoCau"],
            thoiGianPhut = (int)r["ThoiGianPhut"],
            trangThai = (string)r["TrangThai"]
        }));
    }

    [HttpGet("de.xml")]
    public IActionResult DanhSachXml()
    {
        var table = _service.DeCongBo(null);

        var xml = new XElement("DanhSachDeThi",
            table.AsEnumerable().Select(r => new XElement("DeThi",
                new XAttribute("ma", (string)r["MaDeThi"]),
                new XElement("TieuDe", (string)r["TieuDe"]),
                new XElement("HocPhan", (string)r["TenHocPhan"]),
                new XElement("SoCau", (int)r["SoCau"]),
                new XElement("ThoiGianPhut", (int)r["ThoiGianPhut"]),
                new XElement("TrangThai", (string)r["TrangThai"]))));

        return new ContentResult
        {
            ContentType = "application/xml; charset=utf-8",
            Content = xml.ToString()
        };
    }

    [HttpPost("bat-dau")]
    public IActionResult BatDau([FromBody] ApiBatDauInput input)
    {
        try
        {
            var ma = _thiService.BatDau(new BatDauThiInput
            {
                MaDeThi = input.MaDeThi,
                HoTen = User.FindFirstValue(ClaimTypes.GivenName) ?? "",
                MaSinhVien = User.FindFirstValue("MaSinhVien") ?? ""
            }, ChuSoHuu);

            return Ok(new { maLuotThi = ma });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { loi = ex.Message });
        }
    }

    [HttpGet("{ma}/bai")]
    public IActionResult Bai(string ma)
    {
        if (ma.Length != 32)
            return NotFound();

        var luot = _thiService.Lay(ma, ChuSoHuu);

        if (luot == null)
            return NotFound();

        if (luot.NgayNopUtc.HasValue)
            return Conflict(new { loi = "Bài đã được nộp." });

        if (DateTime.UtcNow >= luot.HanNopUtc)
        {
            return Conflict(new
            {
                loi = "Đã hết giờ. Gửi yêu cầu nộp để nhận kết quả."
            });
        }

        // Chỉ trả nội dung làm bài, không trả DapAnDung.
        return Ok(new
        {
            ma = luot.Ma,
            tieuDe = luot.DeThi.TieuDe,
            hanNopUtc = luot.HanNopUtc,
            daChon = luot.DapAn,
            cauHoi = luot.DeThi.CacCauHoi.Select(c => new
            {
                ma = c.Id,
                noiDung = c.NoiDung,
                dapAn = c.CacDapAn.Select((a, index) => new
                {
                    ma = a.Id,
                    nhan = ((char)('A' + index)).ToString(),
                    noiDung = a.NoiDung
                })
            })
        });
    }

    [HttpPost("{ma}/luu-nhap")]
    public IActionResult LuuNhap(
        string ma,
        [FromBody] Dictionary<string, string> dapAn)
    {
        if (ma.Length != 32)
            return NotFound();

        var trangThai = _thiService.CapNhat(
            ma, ChuSoHuu, dapAn ?? new(), false);

        if (trangThai == "KhongTimThay")
            return NotFound();

        return Ok(new { trangThai });
    }

    [HttpPost("{ma}/nop-bai")]
    public IActionResult NopBai(
        string ma,
        [FromBody] Dictionary<string, string> dapAn)
    {
        if (ma.Length != 32)
            return NotFound();

        var trangThai = _thiService.CapNhat(
            ma, ChuSoHuu, dapAn ?? new(), true);

        if (trangThai == "KhongTimThay")
            return NotFound();

        return KetQua(ma);
    }

    [HttpGet("{ma}/ket-qua")]
    public IActionResult KetQua(string ma)
    {
        if (ma.Length != 32)
            return NotFound();

        var luot = _thiService.Lay(ma, ChuSoHuu);

        if (luot == null)
            return NotFound();

        if (!luot.NgayNopUtc.HasValue)
            return Conflict(new { loi = "Bài chưa được nộp." });

        return Ok(new
        {
            ma = luot.Ma,
            soCau = luot.DeThi.CacCauHoi.Count,
            soCauDung = luot.SoCauDung,
            diem = luot.Diem
        });
    }
}