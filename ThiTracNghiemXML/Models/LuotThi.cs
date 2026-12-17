using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiemXML.Models;

public class BatDauThiInput
{
    [Required]
    [StringLength(32)]
    public string MaDeThi { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên.")]
    [StringLength(30)]
    public string MaSinhVien { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(100)]
    public string HoTen { get; set; } = "";
}

public sealed record LuotThiViewModel(
    string Ma,
    string MaSinhVien,
    string HoTen,
    DeThi DeThi,
    DateTime HanNopUtc,
    Dictionary<string, string> DapAn,
    DateTime? NgayNopUtc,
    int? SoCauDung,
    decimal? Diem);