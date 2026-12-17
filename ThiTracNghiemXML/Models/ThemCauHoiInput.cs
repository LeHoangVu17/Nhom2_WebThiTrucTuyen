using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiemXML.Models;

public class ThemCauHoiInput
{
    [Required(ErrorMessage = "Vui lòng nhập mã câu hỏi.")]
    [RegularExpression(@"[A-Za-z0-9_-]+",
        ErrorMessage = "Mã chỉ gồm chữ không dấu, số, dấu gạch dưới hoặc gạch ngang.")]
    [StringLength(30)]
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập học phần.")]
    [StringLength(100)]
    public string HocPhan { get; set; } = "";

    [Required]
    [RegularExpression("De|TrungBinh|Kho",
        ErrorMessage = "Mức độ không hợp lệ.")]
    public string MucDo { get; set; } = "De";

    [Required(ErrorMessage = "Vui lòng nhập nội dung câu hỏi.")]
    [StringLength(2000)]
    public string NoiDung { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập đáp án A.")]
    [StringLength(2000)]
    public string A { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập đáp án B.")]
    [StringLength(2000)]
    public string B { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập đáp án C.")]
    [StringLength(2000)]
    public string C { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập đáp án D.")]
    [StringLength(2000)]
    public string D { get; set; } = "";

    [Required]
    [RegularExpression("A|B|C|D",
        ErrorMessage = "Đáp án đúng phải từ A đến D.")]
    public string DapAnDung { get; set; } = "A";
}