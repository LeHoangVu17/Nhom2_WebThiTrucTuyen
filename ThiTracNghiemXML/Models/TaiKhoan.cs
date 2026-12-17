using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiemXML.Models;

public sealed record TaiKhoan(
    string Ma,
    string TenDangNhap,
    string MatKhauHash,
    string HoTen,
    string VaiTro,
    string? MaSinhVien);

public class DangNhapInput
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    [StringLength(50)]
    public string TenDangNhap { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(128)]
    [DataType(DataType.Password)]
    public string MatKhau { get; set; } = "";

    public string? ReturnUrl { get; set; }
}