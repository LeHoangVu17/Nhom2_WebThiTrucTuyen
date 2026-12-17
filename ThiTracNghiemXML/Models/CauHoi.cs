namespace ThiTracNghiemXML.Models;
public sealed record DapAn(string Id, string NoiDung);
public sealed record CauHoi
(
    string Id,
    string HocPhan,
    string MucDo,
    string NoiDung,
    IReadOnlyList<DapAn> CacDapAn,
    string DapAnDung
);