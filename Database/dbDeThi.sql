USE ThiTracNghiemXML;
GO

IF OBJECT_ID(N'dbo.DeThi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DeThi
    (
        MaDeThi VARCHAR(32) NOT NULL PRIMARY KEY,
        TieuDe NVARCHAR(150) NOT NULL,
        MaHocPhan VARCHAR(30) NOT NULL,
        ThoiGianPhut INT NOT NULL,
        SoCau INT NOT NULL,
        NoiDungXml XML NOT NULL,
        NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

        CONSTRAINT FK_DeThi_HocPhan
            FOREIGN KEY (MaHocPhan)
            REFERENCES dbo.HocPhan(MaHocPhan),

        CONSTRAINT CK_DeThi_ThoiGian
            CHECK (ThoiGianPhut BETWEEN 1 AND 180),

        CONSTRAINT CK_DeThi_SoCau
            CHECK (SoCau BETWEEN 1 AND 100)
    );
END;
GO