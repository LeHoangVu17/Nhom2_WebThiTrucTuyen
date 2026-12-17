using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiemXML.Models;

public class CaiDatKyThiInput : IValidatableObject
{
    [Required]
    [StringLength(32, MinimumLength = 32)]
    public string Ma { get; set; } = "";

    public bool CongBo { get; set; }

    public DateTime? MoThi { get; set; }

    public DateTime? DongThi { get; set; }

    [Range(1, 10, ErrorMessage = "Số lượt làm bài từ 1 đến 10.")]
    public int SoLuotToiDa { get; set; } = 1;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (MoThi.HasValue && DongThi.HasValue &&
            DongThi <= MoThi)
        {
            yield return new ValidationResult(
                "Thời gian đóng phải sau thời gian mở.");
        }
    }
}

public class TaiKhoanInput : IValidatableObject
{
    public string? Ma { get; set; }

    [Required(ErrorMessage = "Nhập tên đăng nhập.")]
    [StringLength(50)]
    [RegularExpression(
        @"[A-Za-z0-9_.@-]+",
        ErrorMessage = "Tên đăng nhập không chứa khoảng trắng hoặc dấu tiếng Việt.")]
    public string TenDangNhap { get; set; } = "";

    [Required(ErrorMessage = "Nhập họ tên.")]
    [StringLength(100)]
    public string HoTen { get; set; } = "";

    [Required]
    [RegularExpression("QuanTri|GiangVien|SinhVien")]
    public string VaiTro { get; set; } = "SinhVien";

    [StringLength(30)]
    public string? MaSinhVien { get; set; }

    [MinLength(10, ErrorMessage = "Mật khẩu ít nhất 10 ký tự.")]
    [MaxLength(128)]
    public string? MatKhauMoi { get; set; }

    public bool KichHoat { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (string.IsNullOrEmpty(Ma) &&
            string.IsNullOrWhiteSpace(MatKhauMoi))
        {
            yield return new ValidationResult(
                "Tài khoản mới phải có mật khẩu.");
        }

        if (VaiTro == "SinhVien" &&
            string.IsNullOrWhiteSpace(MaSinhVien))
        {
            yield return new ValidationResult(
                "Tài khoản sinh viên phải có mã sinh viên.");
        }
    }
}

public class DoiMatKhauInput
{
    [Required(ErrorMessage = "Nhập mật khẩu hiện tại.")]
    public string MatKhauCu { get; set; } = "";

    [Required]
    [MinLength(10, ErrorMessage = "Mật khẩu mới ít nhất 10 ký tự.")]
    [MaxLength(128)]
    public string MatKhauMoi { get; set; } = "";

    [Compare(
        nameof(MatKhauMoi),
        ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string XacNhan { get; set; } = "";
}

public class ApiBatDauInput
{
    [Required]
    [StringLength(32, MinimumLength = 32)]
    public string MaDeThi { get; set; } = "";
}