-- Khởi tạo cơ sở dữ liệu ThiTracNghiemXML và dữ liệu mẫu.
-- Chạy toàn bộ file bằng SQL Server Management Studio hoặc sqlcmd.
-- Có thể chạy lại: các bảng và dữ liệu mẫu đã có sẽ được giữ nguyên.
-- Ứng dụng tạo tài khoản thử khi chạy ở môi trường Development.

-- 1. Nội dung từ dbThiTracNghiemXML.sql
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
GO

-- 2. Nội dung từ dbDeThi.sql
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

-- 3. Nội dung từ dbLuotThi.sql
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

-- 4. Nội dung từ dbTaiKhoan.sql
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

-- 5. Nội dung từ CapNhatTrangThaicuadbDeThi.sql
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

-- 6. Nội dung từ DuLieuMau.sql
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- 1. HỌC PHẦN
INSERT INTO dbo.HocPhan (MaHocPhan, TenHocPhan)
SELECT m.Ma, m.Ten
FROM
(
    VALUES
        ('CongNgheXML', N'Công nghệ XML'),
        ('LapTrinhCSharp', N'Lập trình C#'),
        ('CoSoDuLieu', N'Cơ sở dữ liệu'),
        ('LapTrinhWeb', N'Lập trình Web')
) AS m(Ma, Ten)
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.HocPhan h
    WHERE h.MaHocPhan = m.Ma
);

-- 2. DỮ LIỆU CÂU HỎI MẪU
DECLARE @Mau TABLE
(
    Ma VARCHAR(30) PRIMARY KEY,
    HocPhan VARCHAR(30),
    MucDo VARCHAR(20),
    NoiDung NVARCHAR(2000),
    A NVARCHAR(2000),
    B NVARCHAR(2000),
    C NVARCHAR(2000),
    D NVARCHAR(2000),
    Dung CHAR(1)
);

INSERT INTO @Mau
    (Ma, HocPhan, MucDo, NoiDung, A, B, C, D, Dung)
VALUES

-- CÔNG NGHỆ XML: 3 dễ, 3 trung bình, 2 khó
('XML001', 'CongNgheXML', 'De',
 N'Tên thẻ trong XML có phân biệt chữ hoa và chữ thường không?',
 N'Không phân biệt', N'Có phân biệt',
 N'Chỉ phân biệt ở thẻ gốc', N'Chỉ phân biệt ở thuộc tính', 'B'),

('XML002', 'CongNgheXML', 'De',
 N'Thực thể nào biểu diễn ký tự nhỏ hơn trong nội dung XML?',
 N'&gt;', N'&amp;', N'&lt;', N'&quot;', 'C'),

('XML003', 'CongNgheXML', 'De',
 N'Một tài liệu XML hợp khuôn dạng có bao nhiêu phần tử gốc?',
 N'Một', N'Hai', N'Không giới hạn', N'Không cần phần tử gốc', 'A'),

('XML004', 'CongNgheXML', 'TrungBinh',
 N'Trong XSD, kiểu nào phù hợp để biểu diễn ngày theo dạng năm-tháng-ngày?',
 N'xs:boolean', N'xs:integer', N'xs:decimal', N'xs:date', 'D'),

('XML005', 'CongNgheXML', 'TrungBinh',
 N'Biểu thức XPath nào chọn tất cả phần tử CauHoi ở mọi cấp trong tài liệu?',
 N'/CauHoi', N'//CauHoi', N'@CauHoi', N'CauHoi[0]', 'B'),

('XML006', 'CongNgheXML', 'TrungBinh',
 N'Phần tử XSLT nào xuất giá trị chuỗi của biểu thức được chọn?',
 N'xsl:if', N'xsl:sort', N'xsl:value-of', N'xsl:choose', 'C'),

('XML007', 'CongNgheXML', 'Kho',
 N'Khi truy vấn XML có namespace mặc định bằng XPath trong .NET, cách làm phù hợp là gì?',
 N'Đăng ký một tiền tố với namespace và dùng tiền tố đó trong XPath',
 N'Luôn bỏ qua namespace',
 N'Đổi tên tất cả các phần tử',
 N'Chuyển toàn bộ tài liệu thành thuộc tính', 'A'),

('XML008', 'CongNgheXML', 'Kho',
 N'Trong XSD, phần tử chứa các phần tử con thường được định nghĩa bằng kiểu nào?',
 N'xs:string', N'xs:boolean', N'xs:date', N'xs:complexType', 'D'),

-- LẬP TRÌNH C#: 3 dễ, 3 trung bình, 2 khó
('CS001', 'LapTrinhCSharp', 'De',
 N'Kiểu nào biểu diễn số nguyên có dấu 32 bit trong C#?',
 N'int', N'string', N'bool', N'char', 'A'),

('CS002', 'LapTrinhCSharp', 'De',
 N'Kiểu nào dùng để biểu diễn giá trị true hoặc false?',
 N'decimal', N'char', N'bool', N'double', 'C'),

('CS003', 'LapTrinhCSharp', 'De',
 N'Lệnh nào ghi một dòng ra cửa sổ console?',
 N'Console.ReadLine()', N'Console.Clear()',
 N'Console.ReadKey()', N'Console.WriteLine()', 'D'),

('CS004', 'LapTrinhCSharp', 'TrungBinh',
 N'Phương thức LINQ nào lọc phần tử theo điều kiện?',
 N'Select', N'Where', N'Count', N'OrderBy', 'B'),

('CS005', 'LapTrinhCSharp', 'TrungBinh',
 N'Cấu trúc nào lưu các cặp khóa và giá trị với khóa duy nhất?',
 N'Dictionary<TKey, TValue>', N'List<T>', N'Queue<T>', N'Stack<T>', 'A'),

('CS006', 'LapTrinhCSharp', 'TrungBinh',
 N'Khối using thường được dùng với đối tượng IDisposable nhằm mục đích gì?',
 N'Tự tạo luồng mới', N'Tự chuyển kiểu dữ liệu',
 N'Gọi Dispose khi rời phạm vi', N'Tự bắt mọi ngoại lệ', 'C'),

('CS007', 'LapTrinhCSharp', 'Kho',
 N'Khi await một thao tác I/O bất đồng bộ chưa hoàn thành, điều gì xảy ra?',
 N'Luôn tạo một luồng riêng cho mỗi lời gọi',
 N'Khóa toàn bộ ứng dụng cho đến khi hoàn thành',
 N'Bỏ qua phần mã còn lại vĩnh viễn',
 N'Tạm dừng phương thức mà không phải chặn luồng trong thời gian chờ', 'D'),

('CS008', 'LapTrinhCSharp', 'Kho',
 N'Với truy vấn LINQ trên IEnumerable, gọi ToList() có tác dụng gì?',
 N'Tạo một truy vấn chưa được thực thi',
 N'Duyệt truy vấn và tạo danh sách kết quả tại thời điểm gọi',
 N'Luôn cập nhật trực tiếp cơ sở dữ liệu',
 N'Chuyển mọi phần tử thành chuỗi', 'B'),

-- CƠ SỞ DỮ LIỆU: 3 dễ, 3 trung bình, 2 khó
('DB001', 'CoSoDuLieu', 'De',
 N'Câu lệnh SQL nào dùng để truy vấn dữ liệu?',
 N'DELETE', N'SELECT', N'UPDATE', N'DROP', 'B'),

('DB002', 'CoSoDuLieu', 'De',
 N'Khóa chính của một bảng phải bảo đảm điều gì?',
 N'Cho phép mọi giá trị trùng nhau',
 N'Luôn có kiểu dữ liệu số nguyên',
 N'Luôn được tự động tăng',
 N'Giá trị hoặc tổ hợp giá trị là duy nhất và không NULL', 'D'),

('DB003', 'CoSoDuLieu', 'De',
 N'Khóa ngoại chủ yếu dùng để làm gì?',
 N'Bảo đảm quan hệ tham chiếu giữa các bảng',
 N'Sắp xếp dữ liệu mặc định',
 N'Mã hóa toàn bộ dữ liệu',
 N'Thay thế mọi chỉ mục', 'A'),

('DB004', 'CoSoDuLieu', 'TrungBinh',
 N'INNER JOIN trả về những dòng nào?',
 N'Mọi dòng của bảng bên trái',
 N'Mọi dòng của bảng bên phải',
 N'Những dòng khớp theo điều kiện nối ở cả hai bảng',
 N'Chỉ những dòng không khớp', 'C'),

('DB005', 'CoSoDuLieu', 'TrungBinh',
 N'Mệnh đề nào thường dùng để lọc các nhóm sau GROUP BY?',
 N'ORDER BY', N'HAVING', N'VALUES', N'TOP', 'B'),

('DB006', 'CoSoDuLieu', 'TrungBinh',
 N'COUNT(*) đếm gì trong tập kết quả?',
 N'Chỉ các giá trị không NULL của cột đầu tiên',
 N'Chỉ những dòng có khóa ngoại',
 N'Chỉ những dòng khác nhau',
 N'Tất cả các dòng, kể cả dòng có cột chứa NULL', 'D'),

('DB007', 'CoSoDuLieu', 'Kho',
 N'Cách phù hợp để đưa dữ liệu người dùng vào câu lệnh SQL là gì?',
 N'Ghép trực tiếp dữ liệu vào chuỗi SQL',
 N'Chỉ xóa dấu cách trong dữ liệu',
 N'Sử dụng tham số của câu lệnh SQL',
 N'Đổi mọi ký tự thành chữ hoa', 'C'),

('DB008', 'CoSoDuLieu', 'Kho',
 N'Vì sao việc lưu câu hỏi và các đáp án nên nằm trong cùng một transaction?',
 N'Để các thay đổi cùng thành công hoặc cùng được hoàn tác',
 N'Để tự động bỏ mọi khóa ngoại',
 N'Để không cần kiểm tra dữ liệu đầu vào',
 N'Để luôn tránh mọi tình huống deadlock', 'A'),

-- LẬP TRÌNH WEB: 3 dễ, 3 trung bình, 2 khó
('WEB001', 'LapTrinhWeb', 'De',
 N'Phương thức HTTP nào thường dùng để lấy tài nguyên?',
 N'GET', N'DELETE', N'PATCH', N'PUT', 'A'),

('WEB002', 'LapTrinhWeb', 'De',
 N'CSS chủ yếu được dùng để làm gì?',
 N'Tạo khóa chính cho bảng dữ liệu',
 N'Quản lý giao dịch SQL',
 N'Định dạng giao diện và bố cục trang',
 N'Thay thế toàn bộ mã phía máy chủ', 'C'),

('WEB003', 'LapTrinhWeb', 'De',
 N'Phương thức JavaScript nào tìm phần tử theo thuộc tính id?',
 N'document.createElement()',
 N'document.getElementById()',
 N'JSON.parse()',
 N'window.print()', 'B'),

('WEB004', 'LapTrinhWeb', 'TrungBinh',
 N'Mã trạng thái HTTP 404 thường có ý nghĩa gì?',
 N'Yêu cầu thành công',
 N'Yêu cầu được chuyển hướng',
 N'Người dùng chưa xác thực',
 N'Không tìm thấy tài nguyên được yêu cầu', 'D'),

('WEB005', 'LapTrinhWeb', 'TrungBinh',
 N'HTTPS chủ yếu giúp bảo vệ điều gì?',
 N'Dữ liệu truyền giữa trình duyệt và máy chủ',
 N'Tự động sửa mọi lỗi lập trình',
 N'Loại bỏ nhu cầu xác thực người dùng',
 N'Bảo đảm dữ liệu đầu vào luôn hợp lệ', 'A'),

('WEB006', 'LapTrinhWeb', 'TrungBinh',
 N'Anti-forgery token trong biểu mẫu giúp giảm nguy cơ tấn công nào?',
 N'SQL Injection', N'DDoS', N'CSRF', N'Đoán mật khẩu', 'C'),

('WEB007', 'LapTrinhWeb', 'Kho',
 N'Khi tổ chức thi có giới hạn thời gian, hệ thống nên xác định hạn nộp bài dựa trên đâu?',
 N'Chỉ dựa trên đồng hồ JavaScript của trình duyệt',
 N'Thời điểm bắt đầu và hạn nộp được lưu, kiểm tra tại máy chủ',
 N'Thời gian do người thi nhập khi nộp bài',
 N'Chỉ dựa trên thời gian máy tính cá nhân của người thi', 'B'),

('WEB008', 'LapTrinhWeb', 'Kho',
 N'Khi hiển thị văn bản do người dùng nhập trong Razor, cách nào giúp giảm nguy cơ XSS?',
 N'Dùng Html.Raw cho mọi nội dung',
 N'Chèn trực tiếp nội dung vào thẻ script',
 N'Tắt mã hóa HTML mặc định',
 N'Giữ cơ chế mã hóa HTML mặc định khi xuất văn bản', 'D');


-- 3. CHỈ THÊM CÂU HỎI CHƯA CÓ
-- Ghi lại mã mới để không thay đổi đáp án của câu hỏi đang tồn tại.
DECLARE @CauMoi TABLE
(
    Ma VARCHAR(30) PRIMARY KEY
);

INSERT INTO dbo.CauHoi
    (MaCauHoi, MaHocPhan, NoiDung, MucDo, DapAnDung)
OUTPUT inserted.MaCauHoi INTO @CauMoi(Ma)
SELECT
    m.Ma, m.HocPhan, m.NoiDung, m.MucDo, m.Dung
FROM @Mau m
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.CauHoi c
    WHERE c.MaCauHoi = m.Ma
);

DECLARE @SoCauThem INT = @@ROWCOUNT;


-- 4. THÊM BỐN ĐÁP ÁN CHO MỖI CÂU MỚI
INSERT INTO dbo.DapAn (MaCauHoi, MaDapAn, NoiDung)
SELECT m.Ma, a.MaDapAn, a.NoiDung
FROM @Mau m
INNER JOIN @CauMoi moi ON moi.Ma = m.Ma
CROSS APPLY
(
    VALUES
        ('A', m.A),
        ('B', m.B),
        ('C', m.C),
        ('D', m.D)
) a(MaDapAn, NoiDung);

DECLARE @SoDapAnThem INT = @@ROWCOUNT;


-- 5. CHUẨN BỊ BỐN ĐỀ THI MẪU
DECLARE @DeMau TABLE
(
    Ma VARCHAR(32) PRIMARY KEY,
    Ten NVARCHAR(150),
    HocPhan VARCHAR(30)
);

INSERT INTO @DeMau (Ma, Ten, HocPhan)
VALUES
('00000000000000000000000000000001',
 N'Kiểm tra kiến thức Công nghệ XML', 'CongNgheXML'),

('00000000000000000000000000000002',
 N'Kiểm tra kiến thức Lập trình C#', 'LapTrinhCSharp'),

('00000000000000000000000000000003',
 N'Kiểm tra kiến thức Cơ sở dữ liệu', 'CoSoDuLieu'),

('00000000000000000000000000000004',
 N'Kiểm tra kiến thức Lập trình Web', 'LapTrinhWeb');


-- Lưu thứ tự câu hỏi ngẫu nhiên cho từng đề.
DECLARE @CauTrongDe TABLE
(
    MaDe VARCHAR(32),
    MaCauHoi VARCHAR(30),
    ThuTu INT
);

INSERT INTO @CauTrongDe (MaDe, MaCauHoi, ThuTu)
SELECT
    d.Ma,
    c.MaCauHoi,
    ROW_NUMBER() OVER
    (
        PARTITION BY d.Ma
        ORDER BY NEWID()
    )
FROM @DeMau d
INNER JOIN @Mau m ON m.HocPhan = d.HocPhan
INNER JOIN dbo.CauHoi c
    ON c.MaCauHoi = m.Ma
    AND c.MaHocPhan = d.HocPhan;


-- Tạo XML chứa nội dung đề và thứ tự đáp án đã trộn.
INSERT INTO dbo.DeThi
    (MaDeThi, TieuDe, MaHocPhan,
     ThoiGianPhut, SoCau, NoiDungXml)
SELECT
    d.Ma,
    d.Ten,
    d.HocPhan,
    20,

    (
        SELECT COUNT(*)
        FROM @CauTrongDe ct
        WHERE ct.MaDe = d.Ma
    ),

    (
        SELECT
            c.MaCauHoi AS [@id],
            c.MaHocPhan AS [@hocPhan],
            c.MucDo AS [@mucDo],
            c.NoiDung AS [NoiDung],

            (
                SELECT
                    a.MaDapAn AS [@id],
                    a.NoiDung AS [text()]
                FROM dbo.DapAn a
                WHERE a.MaCauHoi = c.MaCauHoi
                ORDER BY NEWID()
                FOR XML PATH('DapAn'), TYPE
            ),

            c.DapAnDung AS [DapAnDung]

        FROM @CauTrongDe ct
        INNER JOIN dbo.CauHoi c
            ON c.MaCauHoi = ct.MaCauHoi
        WHERE ct.MaDe = d.Ma
        ORDER BY ct.ThuTu
        FOR XML PATH('CauHoi'),
                ROOT('NganHangCauHoi'), TYPE
    )

FROM @DeMau d
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.DeThi de
    WHERE de.MaDeThi = d.Ma
)
AND EXISTS
(
    SELECT 1 FROM @CauTrongDe ct
    WHERE ct.MaDe = d.Ma
);

DECLARE @SoDeThem INT = @@ROWCOUNT;

COMMIT TRANSACTION;


-- 6. KIỂM TRA KẾT QUẢ
SELECT
    @SoCauThem AS SoCauHoiVuaThem,
    @SoDapAnThem AS SoDapAnVuaThem,
    @SoDeThem AS SoDeThiVuaThem;

SELECT
    hp.TenHocPhan,
    COUNT(c.MaCauHoi) AS TongSoCau,
    SUM(CASE WHEN c.MucDo = 'De' THEN 1 ELSE 0 END) AS CauDe,
    SUM(CASE WHEN c.MucDo = 'TrungBinh' THEN 1 ELSE 0 END) AS CauTrungBinh,
    SUM(CASE WHEN c.MucDo = 'Kho' THEN 1 ELSE 0 END) AS CauKho
FROM dbo.HocPhan hp
LEFT JOIN dbo.CauHoi c
    ON c.MaHocPhan = hp.MaHocPhan
GROUP BY hp.MaHocPhan, hp.TenHocPhan;

SELECT
    TieuDe, SoCau, ThoiGianPhut, NgayTao
FROM dbo.DeThi
ORDER BY NgayTao DESC;
GO
