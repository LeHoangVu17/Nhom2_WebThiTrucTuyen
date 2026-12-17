USE master;
GO

IF DB_ID(N'ThiTracNghiemXML') IS NULL
    CREATE DATABASE ThiTracNghiemXML;
GO

USE ThiTracNghiemXML;
GO

-- Danh sách học phần
IF OBJECT_ID(N'dbo.HocPhan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HocPhan
    (
        MaHocPhan VARCHAR(30) NOT NULL,
        TenHocPhan NVARCHAR(100) NOT NULL,

        CONSTRAINT PK_HocPhan PRIMARY KEY (MaHocPhan)
    );
END;
GO

-- Ngân hàng câu hỏi
IF OBJECT_ID(N'dbo.CauHoi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CauHoi
    (
        MaCauHoi VARCHAR(30) NOT NULL,
        MaHocPhan VARCHAR(30) NOT NULL,
        NoiDung NVARCHAR(2000) NOT NULL,
        MucDo VARCHAR(20) NOT NULL,
        DapAnDung CHAR(1) NOT NULL,
        NgayTao DATETIME2 NOT NULL
            CONSTRAINT DF_CauHoi_NgayTao DEFAULT SYSDATETIME(),

        CONSTRAINT PK_CauHoi PRIMARY KEY (MaCauHoi),

        CONSTRAINT FK_CauHoi_HocPhan
            FOREIGN KEY (MaHocPhan)
            REFERENCES dbo.HocPhan(MaHocPhan),

        CONSTRAINT CK_CauHoi_MucDo
            CHECK (MucDo IN ('De', 'TrungBinh', 'Kho')),

        CONSTRAINT CK_CauHoi_DapAnDung
            CHECK (DapAnDung IN ('A', 'B', 'C', 'D'))
    );
END;
GO

-- Các lựa chọn trả lời của từng câu hỏi
IF OBJECT_ID(N'dbo.DapAn', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DapAn
    (
        MaCauHoi VARCHAR(30) NOT NULL,
        MaDapAn CHAR(1) NOT NULL,
        NoiDung NVARCHAR(2000) NOT NULL,

        CONSTRAINT PK_DapAn
            PRIMARY KEY (MaCauHoi, MaDapAn),

        CONSTRAINT FK_DapAn_CauHoi
            FOREIGN KEY (MaCauHoi)
            REFERENCES dbo.CauHoi(MaCauHoi)
            ON DELETE CASCADE,

        CONSTRAINT CK_DapAn_Ma
            CHECK (MaDapAn IN ('A', 'B', 'C', 'D'))
    );
END;
GO

-- Học phần mẫu; chạy lại không tạo dữ liệu trùng
INSERT INTO dbo.HocPhan (MaHocPhan, TenHocPhan)
SELECT mau.Ma, mau.Ten
FROM
(
    VALUES
        ('CongNgheXML', N'Công nghệ XML'),
        ('LapTrinhCSharp', N'Lập trình C#'),
        ('CoSoDuLieu', N'Cơ sở dữ liệu'),
        ('LapTrinhWeb', N'Lập trình Web')
) AS mau(Ma, Ten)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.HocPhan AS hp
    WHERE hp.MaHocPhan = mau.Ma
);
GO

SELECT * FROM dbo.HocPhan;
SELECT * FROM dbo.CauHoi;
SELECT * FROM dbo.DapAn;