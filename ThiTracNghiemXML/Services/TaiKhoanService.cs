using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using ThiTracNghiemXML.Models;

namespace ThiTracNghiemXML.Services;

public sealed class TaiKhoanService
{
    private readonly string _connectionString;

    public TaiKhoanService(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Chưa cấu hình kết nối SQL Server.");
    }

    public TaiKhoan? XacThuc(string tenDangNhap, string matKhau)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        TaiKhoan taiKhoan;

        using (var command = new SqlCommand(
            """
            SELECT MaTaiKhoan, TenDangNhap, MatKhauHash,
                   HoTen, VaiTro, MaSinhVien
            FROM dbo.TaiKhoan
            WHERE TenDangNhap = @ten AND KichHoat = 1
            """,
            connection))
        {
            command.Parameters.Add(
                "@ten", SqlDbType.NVarChar, 50).Value = tenDangNhap.Trim();

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            taiKhoan = new TaiKhoan(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.IsDBNull(5) ? null : reader.GetString(5));
        }

        var hasher = new PasswordHasher<TaiKhoan>();

        var ketQua = hasher.VerifyHashedPassword(
            taiKhoan, taiKhoan.MatKhauHash, matKhau);

        if (ketQua == PasswordVerificationResult.Failed)
            return null;

        if (ketQua == PasswordVerificationResult.SuccessRehashNeeded)
        {
            using var update = new SqlCommand(
                """
                UPDATE dbo.TaiKhoan
                SET MatKhauHash = @hash
                WHERE MaTaiKhoan = @ma
                """,
                connection);

            update.Parameters.Add(
                "@hash", SqlDbType.NVarChar, 500).Value =
                hasher.HashPassword(taiKhoan, matKhau);

            update.Parameters.Add(
                "@ma", SqlDbType.VarChar, 32).Value = taiKhoan.Ma;

            update.ExecuteNonQuery();
        }

        return taiKhoan;
    }

    public void TaoTaiKhoanMau()
    {
        var danhSach = new[]
        {
            (Ten: "admin", MatKhau: "Admin@12345",
             HoTen: "Quản trị viên", VaiTro: "QuanTri", MaSV: ""),

            (Ten: "giangvien", MatKhau: "GiangVien@12345",
             HoTen: "Giảng viên mẫu", VaiTro: "GiangVien", MaSV: ""),

            (Ten: "sinhvien", MatKhau: "SinhVien@12345",
             HoTen: "Nguyễn Văn An", VaiTro: "SinhVien", MaSV: "SV001")
        };

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        foreach (var item in danhSach)
        {
            var taiKhoan = new TaiKhoan(
                Guid.NewGuid().ToString("N"),
                item.Ten, "", item.HoTen, item.VaiTro, item.MaSV);

            var hasher = new PasswordHasher<TaiKhoan>();
            var hash = hasher.HashPassword(taiKhoan, item.MatKhau);

            using var command = new SqlCommand(
                """
                INSERT INTO dbo.TaiKhoan
                    (MaTaiKhoan, TenDangNhap, MatKhauHash,
                     HoTen, VaiTro, MaSinhVien)
                SELECT @ma, @ten, @hash, @hoTen, @vaiTro, @maSV
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM dbo.TaiKhoan
                    WHERE TenDangNhap = @ten
                )
                """,
                connection);

            command.Parameters.Add(
                "@ma", SqlDbType.VarChar, 32).Value = taiKhoan.Ma;
            command.Parameters.Add(
                "@ten", SqlDbType.NVarChar, 50).Value = item.Ten;
            command.Parameters.Add(
                "@hash", SqlDbType.NVarChar, 500).Value = hash;
            command.Parameters.Add(
                "@hoTen", SqlDbType.NVarChar, 100).Value = item.HoTen;
            command.Parameters.Add(
                "@vaiTro", SqlDbType.VarChar, 20).Value = item.VaiTro;
            command.Parameters.Add(
                "@maSV", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrEmpty(item.MaSV)
                    ? (object)DBNull.Value : item.MaSV;

            command.ExecuteNonQuery();
        }
    }
}