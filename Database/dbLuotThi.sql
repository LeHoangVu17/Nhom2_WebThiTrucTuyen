USE ThiTracNghiemXML;
GO

IF OBJECT_ID(N'dbo.LuotThi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LuotThi
    (
        MaLuotThi VARCHAR(32) NOT NULL PRIMARY KEY,
        MaDeThi VARCHAR(32) NOT NULL,
        MaSinhVien NVARCHAR(30) NOT NULL,
        HoTen NVARCHAR(100) NOT NULL,
        ChuSoHuu VARCHAR(32) NOT NULL,
        BatDauUtc DATETIME2 NOT NULL,
        HanNopUtc DATETIME2 NOT NULL,
        BaiLamXml XML NOT NULL DEFAULT '<BaiLam />',
        NgayNopUtc DATETIME2 NULL,
        SoCauDung INT NULL,
        Diem DECIMAL(5,2) NULL,

        CONSTRAINT FK_LuotThi_DeThi
            FOREIGN KEY (MaDeThi)
            REFERENCES dbo.DeThi(MaDeThi),

        CONSTRAINT CK_LuotThi_ThoiGian
            CHECK (HanNopUtc > BatDauUtc),

        CONSTRAINT CK_LuotThi_Diem
            CHECK (Diem BETWEEN 0 AND 10)
    );
END;
GO