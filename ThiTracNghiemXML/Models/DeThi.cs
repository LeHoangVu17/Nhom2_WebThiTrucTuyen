namespace ThiTracNghiemXML.Models;

public sealed record DeThi(
    string Ma,
    string TieuDe,
    string HocPhan,
    int ThoiGianPhut,
    DateTime NgayTao,
    IReadOnlyList<CauHoi> CacCauHoi);

public sealed record DeThiTomTat(
    string Ma,
    string TieuDe,
    string HocPhan,
    int ThoiGianPhut,
    int SoCau,
    DateTime NgayTao);  