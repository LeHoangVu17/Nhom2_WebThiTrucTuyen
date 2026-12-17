using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Cryptography;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.Data.SqlClient;
using ThiTracNghiemXML.Models;

namespace ThiTracNghiemXML.Services;

public sealed class DeThiService
{
    private readonly string _connectionString;
    private readonly string _xsdPath;
    private readonly CauHoiService _cauHoiService;

    public DeThiService(
        IConfiguration configuration,
        IWebHostEnvironment environment,
        CauHoiService cauHoiService)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Chưa cấu hình kết nối SQL Server.");

        _xsdPath = Path.Combine(
            environment.ContentRootPath, "Data", "CauHoi.xsd");

        _cauHoiService = cauHoiService;
    }

    private static void Tron<T>(List<T> danhSach)
    {
        for (var i = danhSach.Count - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(i + 1);
            (danhSach[i], danhSach[j]) =
                (danhSach[j], danhSach[i]);
        }
    }

    public string Tao(TaoDeThiInput input)
    {
        Validator.ValidateObject(
            input, new ValidationContext(input), true);

        if (!_cauHoiService.LayHocPhan().ContainsKey(input.HocPhan))
            throw new InvalidOperationException("Học phần không hợp lệ.");

        var nguon = _cauHoiService.LayTatCa()
            .Where(c => c.HocPhan == input.HocPhan)
            .ToList();

        var daChon = new List<CauHoi>();

        void Chon(string mucDo, string tenMucDo, int soLuong)
        {
            var nhom = nguon
                .Where(c => c.MucDo == mucDo)
                .ToList();

            if (nhom.Count < soLuong)
            {
                throw new InvalidOperationException(
                    $"Cần {soLuong} câu {tenMucDo}, " +
                    $"nhưng học phần chỉ có {nhom.Count} câu.");
            }

            Tron(nhom);
            daChon.AddRange(nhom.Take(soLuong));
        }

        Chon("De", "dễ", input.SoCauDe);
        Chon("TrungBinh", "trung bình", input.SoCauTrungBinh);
        Chon("Kho", "khó", input.SoCauKho);

        Tron(daChon);

        var cauHoiDaTron = daChon.Select(c =>
        {
            var dapAn = c.CacDapAn.ToList();
            Tron(dapAn);

            // Giữ mã đáp án gốc để chấm đúng sau khi đổi thứ tự.
            return c with { CacDapAn = dapAn };
        }).ToList();

        var snapshot = new XDocument(
            new XElement("NganHangCauHoi",
                cauHoiDaTron.Select(c => new XElement("CauHoi",
                    new XAttribute("id", c.Id),
                    new XAttribute("hocPhan", c.HocPhan),
                    new XAttribute("mucDo", c.MucDo),
                    new XElement("NoiDung", c.NoiDung),
                    c.CacDapAn.Select(a => new XElement("DapAn",
                        new XAttribute("id", a.Id), a.NoiDung)),
                    new XElement("DapAnDung", c.DapAnDung)))));

        var schemas = new XmlSchemaSet();
        schemas.Add(null, _xsdPath);

        snapshot.Validate(schemas, (_, e) =>
            throw new XmlSchemaValidationException(e.Message));

        var ma = Guid.NewGuid().ToString("N");

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(
            """
            INSERT INTO dbo.DeThi
                (MaDeThi, TieuDe, MaHocPhan,
                 ThoiGianPhut, SoCau, NoiDungXml)
            VALUES
                (@ma, @ten, @hp, @phut, @soCau, @xml)
            """,
            connection);

        command.Parameters.Add(
            "@ma", SqlDbType.VarChar, 32).Value = ma;
        command.Parameters.Add(
            "@ten", SqlDbType.NVarChar, 150).Value = input.TieuDe.Trim();
        command.Parameters.Add(
            "@hp", SqlDbType.VarChar, 30).Value = input.HocPhan;
        command.Parameters.Add(
            "@phut", SqlDbType.Int).Value = input.ThoiGianPhut;
        command.Parameters.Add(
            "@soCau", SqlDbType.Int).Value = cauHoiDaTron.Count;
        command.Parameters.Add(
            "@xml", SqlDbType.Xml).Value =
            snapshot.ToString(SaveOptions.DisableFormatting);

        command.ExecuteNonQuery();
        return ma;
    }

    public IReadOnlyList<DeThiTomTat> LayDanhSach()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(
            """
            SELECT MaDeThi, TieuDe, MaHocPhan,
                   ThoiGianPhut, SoCau, NgayTao
            FROM dbo.DeThi
            ORDER BY NgayTao DESC
            """,
            connection);

        using var reader = command.ExecuteReader();
        var result = new List<DeThiTomTat>();

        while (reader.Read())
        {
            result.Add(new DeThiTomTat(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.GetDateTime(5)));
        }

        return result;
    }

    public DeThi? LayTheoMa(string ma)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(
            """
            SELECT MaDeThi, TieuDe, MaHocPhan,
                   ThoiGianPhut, NgayTao, NoiDungXml
            FROM dbo.DeThi
            WHERE MaDeThi = @ma
            """,
            connection);

        command.Parameters.Add(
            "@ma", SqlDbType.VarChar, 32).Value = ma;

        using var reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        var xml = XDocument.Parse(reader.GetSqlXml(5).Value);

        var cacCauHoi = xml.Root!
            .Elements("CauHoi")
            .Select(e => new CauHoi(
                (string?)e.Attribute("id") ?? "",
                (string?)e.Attribute("hocPhan") ?? "",
                (string?)e.Attribute("mucDo") ?? "",
                (string?)e.Element("NoiDung") ?? "",
                e.Elements("DapAn")
                    .Select(a => new DapAn(
                        (string?)a.Attribute("id") ?? "",
                        a.Value))
                    .ToList(),
                (string?)e.Element("DapAnDung") ?? ""))
            .ToList();

        return new DeThi(
            reader.GetString(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetInt32(3),
            reader.GetDateTime(4),
            cacCauHoi);
    }
}