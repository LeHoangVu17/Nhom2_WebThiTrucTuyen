using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.Data.SqlClient;
using ThiTracNghiemXML.Models;

namespace ThiTracNghiemXML.Services;

public sealed class CauHoiService
{
    private readonly string _connectionString;
    private readonly string _xmlPath;
    private readonly string _xsdPath;
    private readonly object _khoa = new();

    public CauHoiService(
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Chưa cấu hình DefaultConnection trong appsettings.json.");

        _xmlPath = Path.Combine(
            environment.ContentRootPath, "Data", "CauHoi.xml");

        _xsdPath = Path.Combine(
            environment.ContentRootPath, "Data", "CauHoi.xsd");
    }

    public Dictionary<string, string> LayHocPhan()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(
            "SELECT MaHocPhan, TenHocPhan FROM dbo.HocPhan ORDER BY TenHocPhan",
            connection);

        using var reader = command.ExecuteReader();

        var result = new Dictionary<string, string>();

        while (reader.Read())
            result.Add(reader.GetString(0), reader.GetString(1));

        return result;
    }

    public IReadOnlyList<CauHoi> LayTatCa()
    {
        using var connection = new SqlConnection(_connectionString);

        using var adapter = new SqlDataAdapter(
            """
            SELECT MaCauHoi, MaHocPhan, MucDo, NoiDung, DapAnDung
            FROM dbo.CauHoi
            ORDER BY MaCauHoi;

            SELECT MaCauHoi, MaDapAn, NoiDung
            FROM dbo.DapAn
            ORDER BY MaCauHoi, MaDapAn;
            """,
            connection);

        var data = new DataSet();
        adapter.Fill(data);

        var dapAnTheoCauHoi = data.Tables[1]
            .AsEnumerable()
            .ToLookup(
                row => row.Field<string>("MaCauHoi")!,
                StringComparer.OrdinalIgnoreCase);

        return data.Tables[0]
            .AsEnumerable()
            .Select(row =>
            {
                var ma = row.Field<string>("MaCauHoi")!;

                return new CauHoi(
                    ma,
                    row.Field<string>("MaHocPhan")!,
                    row.Field<string>("MucDo")!,
                    row.Field<string>("NoiDung")!,
                    dapAnTheoCauHoi[ma]
                        .Select(a => new DapAn(
                            a.Field<string>("MaDapAn")!,
                            a.Field<string>("NoiDung")!))
                        .ToList(),
                    row.Field<string>("DapAnDung")!);
            })
            .ToList();
    }

    public void Luu(ThemCauHoiInput input, bool sua)
    {
        lock (_khoa)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            GhiCauHoi(connection, transaction, input, sua);

            transaction.Commit();
        }
    }

    private static void GhiCauHoi(
        SqlConnection connection,
        SqlTransaction transaction,
        ThemCauHoiInput input,
        bool sua)
    {
        Validator.ValidateObject(
            input, new ValidationContext(input), validateAllProperties: true);

        var ma = input.Id.Trim().ToUpperInvariant();

        using var kiemTra = new SqlCommand(
            "SELECT COUNT(*) FROM dbo.CauHoi WHERE MaCauHoi = @ma",
            connection, transaction);

        kiemTra.Parameters.Add("@ma", SqlDbType.VarChar, 30).Value = ma;

        var tonTai = Convert.ToInt32(kiemTra.ExecuteScalar()) > 0;

        if (!sua && tonTai)
            throw new InvalidOperationException("Mã câu hỏi đã tồn tại.");

        if (sua && !tonTai)
            throw new InvalidOperationException("Không tìm thấy câu hỏi.");

        using var kiemTraHocPhan = new SqlCommand(
            "SELECT COUNT(*) FROM dbo.HocPhan WHERE MaHocPhan = @hp",
            connection, transaction);

        kiemTraHocPhan.Parameters.Add(
            "@hp", SqlDbType.VarChar, 30).Value = input.HocPhan;

        if (Convert.ToInt32(kiemTraHocPhan.ExecuteScalar()) == 0)
        {
            throw new InvalidOperationException(
                $"Học phần '{input.HocPhan}' chưa có trong cơ sở dữ liệu.");
        }

        var sql = sua
            ? """
              UPDATE dbo.CauHoi
              SET MaHocPhan = @hp, NoiDung = @nd,
                  MucDo = @md, DapAnDung = @dung
              WHERE MaCauHoi = @ma
              """
            : """
              INSERT INTO dbo.CauHoi
                  (MaCauHoi, MaHocPhan, NoiDung, MucDo, DapAnDung)
              VALUES (@ma, @hp, @nd, @md, @dung)
              """;

        using var command = new SqlCommand(sql, connection, transaction);

        command.Parameters.Add(
            "@ma", SqlDbType.VarChar, 30).Value = ma;

        command.Parameters.Add(
            "@hp", SqlDbType.VarChar, 30).Value = input.HocPhan;

        command.Parameters.Add(
            "@nd", SqlDbType.NVarChar, 2000).Value = input.NoiDung.Trim();

        command.Parameters.Add(
            "@md", SqlDbType.VarChar, 20).Value = input.MucDo;

        command.Parameters.Add(
            "@dung", SqlDbType.Char, 1).Value = input.DapAnDung;

        command.ExecuteNonQuery();

        using var xoaDapAn = new SqlCommand(
            "DELETE FROM dbo.DapAn WHERE MaCauHoi = @ma",
            connection, transaction);

        xoaDapAn.Parameters.Add(
            "@ma", SqlDbType.VarChar, 30).Value = ma;

        xoaDapAn.ExecuteNonQuery();

        var cacDapAn = new[]
        {
            (Ma: "A", NoiDung: input.A),
            (Ma: "B", NoiDung: input.B),
            (Ma: "C", NoiDung: input.C),
            (Ma: "D", NoiDung: input.D)
        };

        foreach (var dapAn in cacDapAn)
        {
            using var themDapAn = new SqlCommand(
                """
                INSERT INTO dbo.DapAn (MaCauHoi, MaDapAn, NoiDung)
                VALUES (@ma, @dapAn, @noiDung)
                """,
                connection, transaction);

            themDapAn.Parameters.Add(
                "@ma", SqlDbType.VarChar, 30).Value = ma;

            themDapAn.Parameters.Add(
                "@dapAn", SqlDbType.Char, 1).Value = dapAn.Ma;

            themDapAn.Parameters.Add(
                "@noiDung", SqlDbType.NVarChar, 2000).Value =
                dapAn.NoiDung.Trim();

            themDapAn.ExecuteNonQuery();
        }
    }

    public void Xoa(string ma)
    {
        lock (_khoa)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand(
                "DELETE FROM dbo.CauHoi WHERE MaCauHoi = @ma",
                connection);

            command.Parameters.Add(
                "@ma", SqlDbType.VarChar, 30).Value = ma;

            if (command.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Câu hỏi không còn tồn tại.");
        }
    }

    public int NhapTuXml()
    {
        lock (_khoa)
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                ValidationType = ValidationType.Schema
            };

            settings.Schemas.Add(null, _xsdPath);

            using var reader = XmlReader.Create(_xmlPath, settings);
            var document = XDocument.Load(reader);

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            var soLuong = 0;

            foreach (var element in document.Root!.Elements("CauHoi"))
            {
                var ma = ((string?)element.Attribute("id") ?? "")
                    .Trim().ToUpperInvariant();

                using var kiemTra = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.CauHoi WHERE MaCauHoi = @ma",
                    connection, transaction);

                kiemTra.Parameters.Add(
                    "@ma", SqlDbType.VarChar, 30).Value = ma;

                // Bỏ qua câu hỏi đã có, giữ dữ liệu đang lưu trong SQL.
                if (Convert.ToInt32(kiemTra.ExecuteScalar()) > 0)
                    continue;

                var dapAn = element.Elements("DapAn")
                    .ToDictionary(
                        a => (string?)a.Attribute("id") ?? "",
                        a => a.Value);

                if (dapAn.Count != 4 ||
                    new[] { "A", "B", "C", "D" }.Any(x => !dapAn.ContainsKey(x)))
                {
                    throw new InvalidOperationException(
                        $"Câu {ma} phải có đủ bốn đáp án A, B, C, D.");
                }

                var input = new ThemCauHoiInput
                {
                    Id = ma,
                    HocPhan = (string?)element.Attribute("hocPhan") ?? "",
                    MucDo = (string?)element.Attribute("mucDo") ?? "",
                    NoiDung = (string?)element.Element("NoiDung") ?? "",
                    A = dapAn["A"],
                    B = dapAn["B"],
                    C = dapAn["C"],
                    D = dapAn["D"],
                    DapAnDung = (string?)element.Element("DapAnDung") ?? ""
                };

                GhiCauHoi(connection, transaction, input, false);
                soLuong++;
            }

            transaction.Commit();
            return soLuong;
        }
    }
    public byte[] XuatXml()
    {
        var danhSach = LayTatCa();

        var document = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("NganHangCauHoi",
                danhSach.Select(c => new XElement("CauHoi",
                    new XAttribute("id", c.Id),
                    new XAttribute("hocPhan", c.HocPhan),
                    new XAttribute("mucDo", c.MucDo),
                    new XElement("NoiDung", c.NoiDung),
                    c.CacDapAn.Select(a => new XElement("DapAn",
                        new XAttribute("id", a.Id),
                        a.NoiDung)),
                    new XElement("DapAnDung", c.DapAnDung)
                ))
            )
        );

        var schemas = new XmlSchemaSet();
        schemas.Add(null, _xsdPath);

        document.Validate(schemas, (_, e) =>
            throw new XmlSchemaValidationException(e.Message));

        using var stream = new MemoryStream();
        document.Save(stream);
        return stream.ToArray();
    }
}