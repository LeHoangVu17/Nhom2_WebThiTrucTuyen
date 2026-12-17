USE ThiTracNghiemXML;
GO

IF COL_LENGTH('dbo.DeThi', 'CongBo') IS NULL
BEGIN
    ALTER TABLE dbo.DeThi
    ADD CongBo BIT NOT NULL
        CONSTRAINT DF_DeThi_CongBo DEFAULT 0;
END;
GO

IF COL_LENGTH('dbo.DeThi', 'MoThiUtc') IS NULL
    ALTER TABLE dbo.DeThi ADD MoThiUtc DATETIME2 NULL;
GO

IF COL_LENGTH('dbo.DeThi', 'DongThiUtc') IS NULL
    ALTER TABLE dbo.DeThi ADD DongThiUtc DATETIME2 NULL;
GO

IF COL_LENGTH('dbo.DeThi', 'SoLuotToiDa') IS NULL
BEGIN
    ALTER TABLE dbo.DeThi
    ADD SoLuotToiDa INT NOT NULL
        CONSTRAINT DF_DeThi_SoLuot DEFAULT 1;
END;
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.check_constraints
    WHERE name = 'CK_DeThi_LichThi'
)
BEGIN
    ALTER TABLE dbo.DeThi
    ADD CONSTRAINT CK_DeThi_LichThi
    CHECK
    (
        MoThiUtc IS NULL
        OR DongThiUtc IS NULL
        OR DongThiUtc > MoThiUtc
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.check_constraints
    WHERE name = 'CK_DeThi_SoLuot'
)
BEGIN
    ALTER TABLE dbo.DeThi
    ADD CONSTRAINT CK_DeThi_SoLuot
    CHECK (SoLuotToiDa BETWEEN 1 AND 10);
END;
GO

IF COL_LENGTH('dbo.TaiKhoan', 'PhienBan') IS NULL
BEGIN
    ALTER TABLE dbo.TaiKhoan
    ADD PhienBan INT NOT NULL
        CONSTRAINT DF_TaiKhoan_PhienBan DEFAULT 1;
END;
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_LuotThi_ChuSoHuu_DeThi'
      AND object_id = OBJECT_ID('dbo.LuotThi')
)
BEGIN
    CREATE INDEX IX_LuotThi_ChuSoHuu_DeThi
    ON dbo.LuotThi(ChuSoHuu, MaDeThi);
END;
GO