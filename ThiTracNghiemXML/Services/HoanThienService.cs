using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using ThiTracNghiemXML.Models;

namespace ThiTracNghiemXML.Services;

public sealed class HoanThienService
{
    private readonly string _connectionString;
    private readonly ThiService _thiService;

    public HoanThienService(
        IConfiguration configuration,
        ThiService thiService)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Chưa cấu hình kết nối SQL Server.");

        _thiService = thiService;
    }

    private DataTable Bang(
        string sql,
        params (string Ten, object? GiaTri)[] thamSo)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);

        foreach (var p in thamSo)
            command.Parameters.AddWithValue(
                p.Ten, p.GiaTri ?? DBNull.Value);

        using var adapter = new SqlDataAdapter(command);
        var result = new DataTable();
        adapter.Fill(result);
        return result;
    }

    private int Lenh(
        string sql,
        params (string Ten, object? GiaTri)[] thamSo)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(sql, connection);

        foreach (var p in thamSo)
            command.Parameters.AddWithValue(
                p.Ten, p.GiaTri ?? DBNull.Value);

        return command.ExecuteNonQuery();
    }

    // Các thời gian nhập trên giao diện là giờ Việt Nam, UTC+7.
    private static DateTime? SangUtc(DateTime? value)
    {
        if (!value.HasValue)
            return null;

        var gioVietNam = DateTime.SpecifyKind(
            value.Value, DateTimeKind.Unspecified);

        return DateTime.SpecifyKind(
            gioVietNam.AddHours(-7), DateTimeKind.Utc);
    }

    public DataTable DanhSachKyThi()
    {
        return Bang(
            """
            SELECT MaDeThi, TieuDe, MaHocPhan,
                   SoCau, ThoiGianPhut, CongBo,
                   MoThiUtc, DongThiUtc, SoLuotToiDa
            FROM dbo.DeThi
            ORDER BY NgayTao DESC
            """);
    }

    public DataTable DeCongBo(string? hocPhan)
    {
        return Bang(
            """
            SELECT d.MaDeThi, d.TieuDe,
                   hp.TenHocPhan, d.MaHocPhan,
                   d.SoCau, d.ThoiGianPhut,
                   d.MoThiUtc, d.DongThiUtc, d.SoLuotToiDa,
                   CASE
                       WHEN d.MoThiUtc > SYSUTCDATETIME()
                           THEN N'Chưa mở'
                       WHEN d.DongThiUtc <= SYSUTCDATETIME()
                           THEN N'Đã đóng'
                       ELSE N'Đang mở'
                   END AS TrangThai
            FROM dbo.DeThi d
            INNER JOIN dbo.HocPhan hp
                ON hp.MaHocPhan = d.MaHocPhan
            WHERE d.CongBo = 1
              AND (@hp IS NULL OR d.MaHocPhan = @hp)
            ORDER BY d.NgayTao DESC
            """,
            ("@hp", string.IsNullOrWhiteSpace(hocPhan)
                ? null : hocPhan));
    }

    public void CaiDatKyThi(CaiDatKyThiInput input)
    {
        Validator.ValidateObject(
            input, new ValidationContext(input), true);

        var soDong = Lenh(
            """
            UPDATE dbo.DeThi
            SET CongBo = @congBo,
                MoThiUtc = @mo,
                DongThiUtc = @dong,
                SoLuotToiDa = @luot
            WHERE MaDeThi = @ma
            """,
            ("@ma", input.Ma),
            ("@congBo", input.CongBo),
            ("@mo", SangUtc(input.MoThi)),
            ("@dong", SangUtc(input.DongThi)),
            ("@luot", input.SoLuotToiDa));

        if (soDong == 0)
            throw new InvalidOperationException("Đề thi không tồn tại.");
    }

    private void ChotLuotHetHan(string? chuSoHuu)
    {
        var hetHan = Bang(
            """
            SELECT MaLuotThi, ChuSoHuu
            FROM dbo.LuotThi
            WHERE NgayNopUtc IS NULL
              AND HanNopUtc <= SYSUTCDATETIME()
              AND (@owner IS NULL OR ChuSoHuu = @owner)
            """,
            ("@owner", chuSoHuu));

        foreach (DataRow row in hetHan.Rows)
        {
            _thiService.CapNhat(
                (string)row["MaLuotThi"],
                (string)row["ChuSoHuu"],
                new Dictionary<string, string>(),
                true);
        }
    }

    public DataTable KetQua(
        string? chuSoHuu,
        string? maDe = null,
        string? q = null)
    {
        // Chốt các lượt đã hết giờ nhưng trình duyệt chưa gửi nộp.
        ChotLuotHetHan(chuSoHuu);

        return Bang(
            """
            SELECT l.MaLuotThi, l.MaSinhVien, l.HoTen,
                   d.MaDeThi, d.TieuDe, d.SoCau,
                   l.SoCauDung, l.Diem,
                   l.BatDauUtc, l.HanNopUtc, l.NgayNopUtc
            FROM dbo.LuotThi l
            INNER JOIN dbo.DeThi d
                ON d.MaDeThi = l.MaDeThi
            WHERE (@owner IS NULL OR l.ChuSoHuu = @owner)
              AND (@de IS NULL OR l.MaDeThi = @de)
              AND
              (
                  l.HoTen LIKE @q
                  OR l.MaSinhVien LIKE @q
                  OR d.TieuDe LIKE @q
              )
            ORDER BY l.BatDauUtc DESC
            """,
            ("@owner", chuSoHuu),
            ("@de", string.IsNullOrWhiteSpace(maDe) ? null : maDe),
            ("@q", "%" + (q ?? "").Trim() + "%"));
    }

    public DataTable DanhSachTaiKhoan()
    {
        return Bang(
            """
            SELECT MaTaiKhoan, TenDangNhap, HoTen,
                   VaiTro, MaSinhVien, KichHoat
            FROM dbo.TaiKhoan
            ORDER BY VaiTro, TenDangNhap
            """);
    }

    public TaiKhoanInput? LayTaiKhoan(string ma)
    {
        var table = Bang(
            """
            SELECT MaTaiKhoan, TenDangNhap, HoTen,
                   VaiTro, MaSinhVien, KichHoat
            FROM dbo.TaiKhoan
            WHERE MaTaiKhoan = @ma
            """,
            ("@ma", ma));

        if (table.Rows.Count == 0)
            return null;

        var r = table.Rows[0];

        return new TaiKhoanInput
        {
            Ma = (string)r["MaTaiKhoan"],
            TenDangNhap = (string)r["TenDangNhap"],
            HoTen = (string)r["HoTen"],
            VaiTro = (string)r["VaiTro"],
            MaSinhVien = r.IsNull("MaSinhVien")
                ? null : (string)r["MaSinhVien"],
            KichHoat = (bool)r["KichHoat"]
        };
    }

    private static TaiKhoan NguoiDungBam(string ma, string hash = "")
    {
        return new TaiKhoan(ma, "", hash, "", "", null);
    }

    private static string BamMatKhau(string ma, string matKhau)
    {
        return new PasswordHasher<TaiKhoan>()
            .HashPassword(NguoiDungBam(ma), matKhau);
    }

    public void LuuTaiKhoan(TaiKhoanInput input, string maNguoiSua)
    {
        Validator.ValidateObject(
            input, new ValidationContext(input), true);

        var taoMoi = string.IsNullOrEmpty(input.Ma);
        var ma = taoMoi
            ? Guid.NewGuid().ToString("N")
            : input.Ma!;

        // Người quản trị không tự khóa hoặc tự hạ quyền của mình.
        if (ma == maNguoiSua &&
            (!input.KichHoat || input.VaiTro != "QuanTri"))
        {
            throw new InvalidOperationException(
                "Bạn không thể tự khóa hoặc tự hạ quyền tài khoản của mình.");
        }

        string hash;

        if (taoMoi)
        {
            hash = BamMatKhau(ma, input.MatKhauMoi!);
        }
        else
        {
            var cu = Bang(
                """
                SELECT MatKhauHash
                FROM dbo.TaiKhoan
                WHERE MaTaiKhoan = @ma
                """,
                ("@ma", ma));

            if (cu.Rows.Count == 0)
                throw new InvalidOperationException(
                    "Tài khoản không tồn tại.");

            hash = string.IsNullOrWhiteSpace(input.MatKhauMoi)
                ? (string)cu.Rows[0]["MatKhauHash"]
                : BamMatKhau(ma, input.MatKhauMoi);
        }

        try
        {
            Lenh(
                taoMoi
                    ? """
                      INSERT INTO dbo.TaiKhoan
                          (MaTaiKhoan, TenDangNhap, MatKhauHash,
                           HoTen, VaiTro, MaSinhVien, KichHoat)
                      VALUES
                          (@ma, @ten, @hash,
                           @hoTen, @vaiTro, @sv, @kichHoat)
                      """
                    : """
                      UPDATE dbo.TaiKhoan
                      SET TenDangNhap = @ten,
                          MatKhauHash = @hash,
                          HoTen = @hoTen,
                          VaiTro = @vaiTro,
                          MaSinhVien = @sv,
                          KichHoat = @kichHoat,
                          PhienBan = PhienBan + 1
                      WHERE MaTaiKhoan = @ma
                      """,
                ("@ma", ma),
                ("@ten", input.TenDangNhap.Trim()),
                ("@hash", hash),
                ("@hoTen", input.HoTen.Trim()),
                ("@vaiTro", input.VaiTro),
                ("@sv", input.VaiTro == "SinhVien"
                    ? input.MaSinhVien!.Trim() : null),
                ("@kichHoat", input.KichHoat));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException(
                "Tên đăng nhập đã tồn tại.");
        }
    }

    public void DoiMatKhau(string ma, DoiMatKhauInput input)
    {
        Validator.ValidateObject(
            input, new ValidationContext(input), true);

        var table = Bang(
            """
            SELECT MatKhauHash
            FROM dbo.TaiKhoan
            WHERE MaTaiKhoan = @ma AND KichHoat = 1
            """,
            ("@ma", ma));

        if (table.Rows.Count == 0)
            throw new InvalidOperationException(
                "Tài khoản không còn hoạt động.");

        var hashCu = (string)table.Rows[0]["MatKhauHash"];
        var hasher = new PasswordHasher<TaiKhoan>();

        var ketQua = hasher.VerifyHashedPassword(
            NguoiDungBam(ma, hashCu), hashCu, input.MatKhauCu);

        if (ketQua == PasswordVerificationResult.Failed)
            throw new InvalidOperationException(
                "Mật khẩu hiện tại không đúng.");

        var soDong = Lenh(
            """
            UPDATE dbo.TaiKhoan
            SET MatKhauHash = @moi,
                PhienBan = PhienBan + 1
            WHERE MaTaiKhoan = @ma AND MatKhauHash = @cu
            """,
            ("@ma", ma),
            ("@cu", hashCu),
            ("@moi", BamMatKhau(ma, input.MatKhauMoi)));

        if (soDong == 0)
            throw new InvalidOperationException(
                "Thông tin tài khoản vừa thay đổi. Hãy đăng nhập lại.");
    }

    public int PhienBan(string ma)
    {
        var table = Bang(
            "SELECT PhienBan FROM dbo.TaiKhoan WHERE MaTaiKhoan = @ma",
            ("@ma", ma));

        return table.Rows.Count == 0
            ? 0 : (int)table.Rows[0]["PhienBan"];
    }

    public bool CookieHopLe(ClaimsPrincipal? user)
    {
        var ma = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        var phienBan = user?.FindFirstValue("PhienBan");
        var vaiTro = user?.FindFirstValue(ClaimTypes.Role);

        if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(phienBan))
            return false;

        var table = Bang(
            """
            SELECT PhienBan, KichHoat, VaiTro
            FROM dbo.TaiKhoan
            WHERE MaTaiKhoan = @ma
            """,
            ("@ma", ma));

        if (table.Rows.Count == 0)
            return false;

        var row = table.Rows[0];

        return (bool)row["KichHoat"]
            && row["PhienBan"].ToString() == phienBan
            && (string)row["VaiTro"] == vaiTro;
    }
}