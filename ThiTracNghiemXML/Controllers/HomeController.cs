using System.Data;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ThiTracNghiemXML.Models;
using ThiTracNghiemXML.Services;

namespace ThiTracNghiemXML.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CauHoiService _cauHoiService;
        private readonly HoanThienService _hoanThienService;

        public HomeController(
            ILogger<HomeController> logger,
            CauHoiService cauHoiService,
            HoanThienService hoanThienService)
        {
            _logger = logger;
            _cauHoiService = cauHoiService;
            _hoanThienService = hoanThienService;
        }

        public IActionResult Index()
        {
            if (User.IsInRole("SinhVien"))
                return RedirectToAction("Index", "SinhVien");

            try
            {
                ViewData["SoCauHoi"] = _cauHoiService.LayTatCa().Count;

                var kyThi = _hoanThienService.DanhSachKyThi();
                ViewData["TongDeThi"] = kyThi.Rows.Count;
                ViewData["DeCongBo"] = kyThi.AsEnumerable()
                    .Count(r => (bool)r["CongBo"]);

                var ketQua = _hoanThienService.KetQua(null);
                ViewData["TongLuotThi"] = ketQua.Rows.Count;
                ViewData["LuotDaNop"] = ketQua.AsEnumerable()
                    .Count(r => !r.IsNull("NgayNopUtc"));

                if (User.IsInRole("QuanTri"))
                {
                    var taiKhoan = _hoanThienService.DanhSachTaiKhoan();
                    ViewData["TongTaiKhoan"] = taiKhoan.Rows.Count;
                    ViewData["TaiKhoanHoatDong"] = taiKhoan.AsEnumerable()
                        .Count(r => (bool)r["KichHoat"]);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không tải được số liệu tổng quan từ cơ sở dữ liệu.");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
