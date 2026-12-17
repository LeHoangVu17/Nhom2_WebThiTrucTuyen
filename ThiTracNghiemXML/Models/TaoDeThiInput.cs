using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiemXML.Models;

public class TaoDeThiInput : IValidatableObject
{
    [Required(ErrorMessage = "Vui lòng nhập tên đề thi.")]
    [StringLength(150)]
    public string TieuDe { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng chọn học phần.")]
    [StringLength(30)]
    public string HocPhan { get; set; } = "";

    [Range(1, 180, ErrorMessage = "Thời gian từ 1 đến 180 phút.")]
    public int ThoiGianPhut { get; set; } = 15;

    [Range(0, 100)]
    public int SoCauDe { get; set; } = 1;

    [Range(0, 100)]
    public int SoCauTrungBinh { get; set; } = 1;

    [Range(0, 100)]
    public int SoCauKho { get; set; }

    public int TongCau => SoCauDe + SoCauTrungBinh + SoCauKho;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (TongCau < 1 || TongCau > 100)
        {
            yield return new ValidationResult(
                "Tổng số câu phải từ 1 đến 100.");
        }
    }
}