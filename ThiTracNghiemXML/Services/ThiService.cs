using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using ThiTracNghiemXML.Models;

namespace ThiTracNghiemXML.Services;

public sealed class ThiService
{
    private readonly string _connectionString;
    private readonly DeThiService _deThiService;

    private const string CacCot = """
        MaLuotThi, MaDeThi, MaSinhVien, HoTen,
        HanNopUtc, BaiLamXml, NgayNopUtc, SoCauDung, Diem
        """;

    public ThiService(
        IConfiguration configuration,
        DeThiService deThiService)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Chưa cấu hình kết nối SQL Server.");

        _deThiService = deThiService;
    }

    public string BatDau(BatDauThiInput input, string chuSoHuu)
    {
        Validator.ValidateObject(
            input, new ValidationContext(input), true);

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var transaction =
            connection.BeginTransaction(IsolationLevel.Serializable);

        int thoiGian;
        int soLuot;
        bool congBo;
        DateTime? mo;
        DateTime? dong;

        using (var command = new SqlCommand(
            """
        SELECT CongBo, ThoiGianPhut,
               MoThiUtc, DongThiUtc, SoLuotToiDa
        FROM dbo.DeThi WITH (UPDLOCK, HOLDLOCK)
        WHERE MaDeThi = @de
        """,
            connection, transaction))
        {
            command.Parameters.Add(
                "@de", SqlDbType.VarChar, 32).Value = input.MaDeThi;

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                throw new InvalidOperationException("Đề thi không tồn tại.");

            congBo = reader.GetBoolean(0);
            thoiGian = reader.GetInt32(1);
            mo = reader.IsDBNull(2) ? null : reader.GetDateTime(2);
            dong = reader.IsDBNull(3) ? null : reader.GetDateTime(3);
            soLuot = reader.GetInt32(4);
        }

        var bayGio = DateTime.UtcNow;

        if (!congBo)
            throw new InvalidOperationException("Đề thi chưa được công bố.");

        if (mo.HasValue && bayGio < mo.Value)
            throw new InvalidOperationException("Chưa đến thời gian mở bài thi.");

        if (dong.HasValue && bayGio >= dong.Value)
            throw new InvalidOperationException("Bài thi đã đóng.");

        using (var dangLam = new SqlCommand(
            """
        SELECT TOP (1) MaLuotThi
        FROM dbo.LuotThi
        WHERE MaDeThi = @de
          AND ChuSoHuu = @owner
          AND NgayNopUtc IS NULL
          AND HanNopUtc > @now
        ORDER BY BatDauUtc DESC
        """,
            connection, transaction))
        {
            dangLam.Parameters.AddWithValue("@de", input.MaDeThi);
            dangLam.Parameters.AddWithValue("@owner", chuSoHuu);
            dangLam.Parameters.AddWithValue("@now", bayGio);

            var cu = dangLam.ExecuteScalar();

            if (cu is string maCu)
            {
                transaction.Commit();
                return maCu;
            }
        }

        using (var dem = new SqlCommand(
            """
        SELECT COUNT(*)
        FROM dbo.LuotThi
        WHERE MaDeThi = @de AND ChuSoHuu = @owner
        """,
            connection, transaction))
        {
            dem.Parameters.AddWithValue("@de", input.MaDeThi);
            dem.Parameters.AddWithValue("@owner", chuSoHuu);

            if (Convert.ToInt32(dem.ExecuteScalar()) >= soLuot)
            {
                throw new InvalidOperationException(
                    $"Bạn đã sử dụng hết {soLuot} lượt làm bài.");
            }
        }

        var han = bayGio.AddMinutes(thoiGian);

        if (dong.HasValue && dong.Value < han)
            han = dong.Value;

        var ma = Guid.NewGuid().ToString("N");

        using var insert = new SqlCommand(
            """
        INSERT INTO dbo.LuotThi
            (MaLuotThi, MaDeThi, MaSinhVien, HoTen,
             ChuSoHuu, BatDauUtc, HanNopUtc)
        VALUES
            (@ma, @de, @sv, @ten, @owner, @batDau, @han)
        """,
            connection, transaction);

        insert.Parameters.AddWithValue("@ma", ma);
        insert.Parameters.AddWithValue("@de", input.MaDeThi);
        insert.Parameters.AddWithValue("@sv", input.MaSinhVien.Trim());
        insert.Parameters.AddWithValue("@ten", input.HoTen.Trim());
        insert.Parameters.AddWithValue("@owner", chuSoHuu);
        insert.Parameters.AddWithValue("@batDau", bayGio);
        insert.Parameters.AddWithValue("@han", han);

        insert.ExecuteNonQuery();
        transaction.Commit();

        return ma;
    }
    private LuotThiViewModel DocLuotThi(SqlDataReader reader)
    {
        var deThi = _deThiService.LayTheoMa(reader.GetString(1))
            ?? throw new InvalidOperationException("Không tìm thấy đề thi.");

        var baiLam = XDocument.Parse(reader.GetSqlXml(5).Value);

        var dapAn = baiLam.Root!
            .Elements("TraLoi")
            .ToDictionary(
                e => (string)e.Attribute("cauHoiId")!,
                e => (string)e.Attribute("dapAnId")!);

        return new LuotThiViewModel(
            reader.GetString(0),
            reader.GetString(2),
            reader.GetString(3),
            deThi,
            DateTime.SpecifyKind(
                reader.GetDateTime(4), DateTimeKind.Utc),
            dapAn,
            reader.IsDBNull(6) ? null : reader.GetDateTime(6),
            reader.IsDBNull(7) ? null : reader.GetInt32(7),
            reader.IsDBNull(8) ? null : reader.GetDecimal(8));
    }

    public LuotThiViewModel? Lay(string ma, string chuSoHuu)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(
            $"""
            SELECT {CacCot}
            FROM dbo.LuotThi
            WHERE MaLuotThi = @ma AND ChuSoHuu = @owner
            """,
            connection);

        command.Parameters.Add(
            "@ma", SqlDbType.VarChar, 32).Value = ma;
        command.Parameters.Add(
            "@owner", SqlDbType.VarChar, 32).Value = chuSoHuu;

        using var reader = command.ExecuteReader();

        return reader.Read() ? DocLuotThi(reader) : null;
    }

    public string CapNhat(
        string ma,
        string chuSoHuu,
        Dictionary<string, string> dapAnGuiLen,
        bool nopBai)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();

        LuotThiViewModel luot;

        // Khóa lượt thi trong khi lưu/chấm để tránh nộp trùng.
        using (var command = new SqlCommand(
            $"""
            SELECT {CacCot}
            FROM dbo.LuotThi WITH (UPDLOCK, HOLDLOCK)
            WHERE MaLuotThi = @ma AND ChuSoHuu = @owner
            """,
            connection, transaction))
        {
            command.Parameters.Add(
                "@ma", SqlDbType.VarChar, 32).Value = ma;
            command.Parameters.Add(
                "@owner", SqlDbType.VarChar, 32).Value = chuSoHuu;

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return "KhongTimThay";

            luot = DocLuotThi(reader);
        }

        if (luot.NgayNopUtc.HasValue)
            return "DaNop";

        var bayGio = DateTime.UtcNow;
        var hetGio = bayGio >= luot.HanNopUtc;

        if (hetGio && !nopBai)
            return "HetGio";

        // Hết giờ: chỉ dùng dữ liệu đã lưu trước hạn.
        var dapAn = hetGio
            ? luot.DapAn
            : LocDapAn(luot.DeThi, dapAnGuiLen);

        var xml = new XElement("BaiLam",
            dapAn.Select(a => new XElement("TraLoi",
                new XAttribute("cauHoiId", a.Key),
                new XAttribute("dapAnId", a.Value))));

        int? soDung = null;
        decimal? diem = null;

        if (nopBai)
        {
            soDung = luot.DeThi.CacCauHoi.Count(c =>
                dapAn.TryGetValue(c.Id, out var chon) &&
                chon == c.DapAnDung);

            diem = Math.Round(
                (decimal)soDung.Value /
                luot.DeThi.CacCauHoi.Count * 10,
                2, MidpointRounding.AwayFromZero);
        }

        using var update = new SqlCommand(
            """
            UPDATE dbo.LuotThi
            SET BaiLamXml = @xml,
                NgayNopUtc = @ngayNop,
                SoCauDung = @soDung,
                Diem = @diem
            WHERE MaLuotThi = @ma AND ChuSoHuu = @owner
            """,
            connection, transaction);

        update.Parameters.Add(
            "@xml", SqlDbType.Xml).Value =
            xml.ToString(SaveOptions.DisableFormatting);

        update.Parameters.Add(
            "@ngayNop", SqlDbType.DateTime2).Value =
            nopBai ? (object)bayGio : DBNull.Value;

        update.Parameters.Add(
            "@soDung", SqlDbType.Int).Value =
            soDung.HasValue ? (object)soDung.Value : DBNull.Value;

        var diemParameter = update.Parameters.Add("@diem", SqlDbType.Decimal);
        diemParameter.Precision = 5;
        diemParameter.Scale = 2;
        diemParameter.Value = diem.HasValue
            ? (object)diem.Value : DBNull.Value;

        update.Parameters.Add(
            "@ma", SqlDbType.VarChar, 32).Value = ma;
        update.Parameters.Add(
            "@owner", SqlDbType.VarChar, 32).Value = chuSoHuu;

        update.ExecuteNonQuery();
        transaction.Commit();

        return nopBai ? "DaNop" : "DaLuu";
    }

    private static Dictionary<string, string> LocDapAn(
        DeThi deThi,
        Dictionary<string, string> guiLen)
    {
        var result = new Dictionary<string, string>();

        foreach (var cauHoi in deThi.CacCauHoi)
        {
            if (guiLen.TryGetValue(cauHoi.Id, out var chon) &&
                cauHoi.CacDapAn.Any(a => a.Id == chon))
            {
                result[cauHoi.Id] = chon;
            }
        }

        return result;
    }
}