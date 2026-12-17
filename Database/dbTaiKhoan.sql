USE ThiTracNghiemXML;
GO

IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan
    (
        MaTaiKhoan VARCHAR(32) NOT NULL PRIMARY KEY,
        TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
        MatKhauHash NVARCHAR(500) NOT NULL,
        HoTen NVARCHAR(100) NOT NULL,
        VaiTro VARCHAR(20) NOT NULL,
        MaSinhVien NVARCHAR(30) NULL,
        KichHoat BIT NOT NULL DEFAULT 1,

        CONSTRAINT CK_TaiKhoan_VaiTro
            CHECK (VaiTro IN ('QuanTri', 'GiangVien', 'SinhVien'))
    );
END;
GO