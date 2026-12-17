# ExamXML - Hệ thống thi trắc nghiệm trực tuyến

Ứng dụng ASP.NET Core MVC (.NET 8), C# và SQL Server. XML phục vụ trao đổi dữ liệu và lưu nội dung đề thi, bài làm; XSD kiểm tra cấu trúc; XSLT chuyển dữ liệu thành HTML.

## Chức năng

- Đăng nhập, đăng xuất, đổi mật khẩu; phân quyền quản trị, giảng viên, sinh viên.
- Quản lý câu hỏi, tìm kiếm theo mã/nội dung, lọc học phần và mức độ.
- Nhập câu hỏi từ `Data/CauHoi.xml`, kiểm tra XSD, bỏ qua mã đã tồn tại; xuất XML và xem bằng XSLT.
- Tạo đề theo học phần và số câu dễ/trung bình/khó; trộn câu hỏi, đáp án; lưu bản chụp XML.
- Công bố đề, đặt giờ mở/đóng và giới hạn lượt làm.
- Làm bài có đếm ngược, tự lưu lựa chọn, điều hướng và chấm điểm thang 10.
- Xem lịch sử, quản lý kết quả và xuất bảng điểm CSV.
- API `/api/thi` hỗ trợ danh sách đề JSON/XML, bắt đầu, lưu nháp, nộp bài và xem kết quả.

## Cấu trúc mã nguồn

- `Controllers/`: nhận yêu cầu HTTP, kiểm tra quyền và trả giao diện/API.
- `Services/`: nghiệp vụ và truy cập SQL Server qua Microsoft.Data.SqlClient.
- `Models/`: mô hình dữ liệu và kiểm tra dữ liệu đầu vào.
- `Views/`: giao diện Razor và JavaScript làm bài.
- `Data/`: dữ liệu XML mẫu và XSD.
- `Xslt/`: stylesheet chuyển XML thành HTML.
- `Program.cs`: cấu hình dịch vụ, xác thực cookie, phân quyền và định tuyến.

## Phân chia nội dung hai nhánh

- `NQTrung`: ngân hàng câu hỏi, tạo đề, XML/XSD/XSLT; controller, service, model và view liên quan; README và quy tắc bỏ qua file cục bộ.
- `LHVu`: khung ứng dụng, tài khoản, phân quyền, quản lý kỳ thi, làm bài, chấm điểm, kết quả, API, giao diện chung và kịch bản demo.
- `main`: tích hợp hai nhóm chức năng bằng merge commit.

Đây là cách chia mã nguồn hiện có để tích hợp lên Git. Tên nhánh không xác nhận tác giả ban đầu của từng file.

## Chạy ứng dụng

Yêu cầu .NET 8 SDK hoặc SDK tương thích và SQL Server/LocalDB. Cấu hình `ConnectionStrings:DefaultConnection` trong `ThiTracNghiemXML/appsettings.json` cho máy chạy.

Chạy [Database/ThiTracNghiemXML.sql](Database/ThiTracNghiemXML.sql) bằng SQL Server Management Studio hoặc `sqlcmd`. File này tạo cơ sở dữ liệu, các bảng, ràng buộc và dữ liệu mẫu. Có thể chạy lại mà không tạo dữ liệu trùng.

```powershell
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -f 65001 -i .\Database\ThiTracNghiemXML.sql
```

Dữ liệu mẫu dùng cho môi trường học tập và demo. Ứng dụng tạo tài khoản mẫu khi chạy trong môi trường Development.

```powershell
dotnet build .\ThiTracNghiemXML\ThiTracNghiemXML.csproj --configuration Release
dotnet run --project .\ThiTracNghiemXML\ThiTracNghiemXML.csproj --launch-profile http
```

Mở http://localhost:5110. Profile `http` chạy môi trường Development.

## Tài khoản demo

Trong Development, ứng dụng tạo tài khoản mẫu nếu tên đăng nhập chưa tồn tại:

| Vai trò | Tài khoản | Mật khẩu mẫu |
| --- | --- | --- |
| Quản trị | admin | Admin@12345 |
| Giảng viên | giangvien | GiangVien@12345 |
| Sinh viên | sinhvien | SinhVien@12345 |

Tài khoản có sẵn giữ nguyên mật khẩu. Tài khoản mẫu chỉ dùng trong môi trường demo.

Kịch bản thao tác và lời thuyết trình nằm trong `docs/DEMO.md` trên nhánh tích hợp.


## Hồ sơ nộp bài

- [Báo cáo Word](submission/BaoCao_Nhom2.docx): giữ nguyên nội dung báo cáo gốc, chỉ thêm link GitHub và video ở cuối.
- [Phân công nhiệm vụ](submission/PhanCongNhiemVu_Nhom2.docx): file Word riêng, một trang, có họ tên, MSSV, nhiệm vụ và ô ký của hai thành viên.
- [Video demo](submission/Demo_ThiTracNghiemXML.webm): quay trực tiếp ứng dụng, khoảng 1 phút 31 giây, không có thuyết minh âm thanh. Nếu GitHub không phát trong trang, chọn tải file và mở bằng trình duyệt hoặc trình phát hỗ trợ WebM.

Theo yêu cầu nộp bài: nộp một file Word báo cáo có liên kết mã nguồn và video; không in quyển báo cáo. Chỉ in file phân công nhiệm vụ riêng để mang theo khi báo cáo. Hai thành viên kiểm tra nhiệm vụ và ký xác nhận trước buổi báo cáo.
