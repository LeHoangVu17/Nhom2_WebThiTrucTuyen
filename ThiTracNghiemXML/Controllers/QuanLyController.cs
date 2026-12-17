using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThiTracNghiemXML.Models;
using ThiTracNghiemXML.Services;

namespace ThiTracNghiemXML.Controllers;

[Authorize(Roles = "QuanTri,GiangVien")]
[AutoValidateAntiforgeryToken]
public class QuanLyController : Controller
{
    private readonly HoanThienService _service;

    public QuanLyController(HoanThienService service)
    {
        _service = service;
    }

    public IActionResult KyThi()
    {
        return View(_service.DanhSachKyThi());
    }

    [HttpPost]
    public IActionResult LuuKyThi(CaiDatKyThiInput input)
    {
        if (!ModelState.IsValid)
        {
            TempData["Loi"] =
                "Kiểm tra lại thời gian và số lượt làm bài.";
            return RedirectToAction(nameof(KyThi));
        }

        try
        {
            _service.CaiDatKyThi(input);
            TempData["ThongBao"] = "Đã lưu thiết lập kỳ thi.";
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ValidationException)
        {
            TempData["Loi"] = ex.Message;
        }

        return RedirectToAction(nameof(KyThi));
    }

    public IActionResult KetQua(string? maDe, string? q)
    {
        ViewData["DeThi"] = _service.DanhSachKyThi();
        return View(_service.KetQua(null, maDe, q));
    }

    public IActionResult Csv(string? maDe, string? q)
    {
        var table = _service.KetQua(null, maDe, q);

        static string O(object value)
        {
            var text = Convert.ToString(
                value, CultureInfo.InvariantCulture) ?? "";

            var dau = text.TrimStart();

            if (dau.Length > 0 && "=+-@".Contains(dau[0]))
                text = "'" + text;

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        var csv = new StringBuilder();
        csv.AppendLine(
            "Ma sinh vien,Ho ten,De thi,So cau dung,Tong cau,Diem");

        foreach (DataRow r in table.Rows)
        {
            csv.AppendLine(string.Join(",",
                O(r["MaSinhVien"]),
                O(r["HoTen"]),
                O(r["TieuDe"]),
                O(r["SoCauDung"]),
                O(r["SoCau"]),
                O(r["Diem"])));
        }

        var encoding = new UTF8Encoding(true);
        var bytes = encoding.GetPreamble()
            .Concat(encoding.GetBytes(csv.ToString()))
            .ToArray();

        return File(
            bytes, "text/csv; charset=utf-8", "BangDiem.csv");
    }

    private IActionResult HienTaiKhoan(TaiKhoanInput input)
    {
        ViewData["DanhSach"] = _service.DanhSachTaiKhoan();
        return View("TaiKhoan", input);
    }

    [Authorize(Roles = "QuanTri")]
    [HttpGet]
    public IActionResult TaiKhoan(string? ma)
    {
        if (string.IsNullOrEmpty(ma))
            return HienTaiKhoan(new TaiKhoanInput());

        var input = _service.LayTaiKhoan(ma);

        return input == null
            ? NotFound()
            : HienTaiKhoan(input);
    }

    [Authorize(Roles = "QuanTri")]
    [HttpPost]
    public IActionResult TaiKhoan(TaiKhoanInput input)
    {
        if (!ModelState.IsValid)
            return HienTaiKhoan(input);

        try
        {
            _service.LuuTaiKhoan(
                input,
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            TempData["ThongBao"] = "Đã lưu tài khoản.";
            return RedirectToAction(nameof(TaiKhoan));
        }
        catch (Exception ex) when (
            ex is InvalidOperationException or ValidationException)
        {
            ModelState.AddModelError("", ex.Message);
            return HienTaiKhoan(input);
        }
    }
}