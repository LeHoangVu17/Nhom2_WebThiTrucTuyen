# Kịch bản demo ExamXML (7–10 phút)

## Chuẩn bị

1. Chuẩn bị SQL Server và cơ sở dữ liệu theo README; dự án hiện không có script khởi tạo.
2. Chạy ứng dụng với profile `http`, mở http://localhost:5110.
3. Dùng cửa sổ trình duyệt riêng cho giảng viên và sinh viên để tránh thay đổi phiên đăng nhập.
4. Đảm bảo học phần `LapTrinhCSharp` tồn tại trước khi nhập XML mẫu.
5. XML mẫu có một câu dễ và một câu trung bình. Tạo đề hai câu, không chọn câu khó nếu ngân hàng chưa có.

## 1. Giới thiệu (1 phút)

“Em xin trình bày hệ thống thi trắc nghiệm trực tuyến ExamXML. Hệ thống hỗ trợ quản lý câu hỏi, tạo đề, tổ chức thi và chấm điểm tự động. SQL Server lưu dữ liệu chính. XML phục vụ trao đổi dữ liệu và lưu nội dung đề, bài làm. XSD kiểm tra cấu trúc; XSLT chuyển XML thành HTML.”

## 2. Ngân hàng câu hỏi (1–2 phút)

Đăng nhập `giangvien`. Mở ngân hàng câu hỏi, tìm kiếm và lọc theo học phần/mức độ. Thêm một câu mã `DEMO001` nếu mã chưa tồn tại, nhập đủ bốn lựa chọn và một đáp án đúng. Sửa nội dung để minh họa cập nhật.

“Giảng viên quản lý câu hỏi theo học phần và mức độ. Dữ liệu đầu vào được kiểm tra trước khi lưu.”

## 3. XML, XSD và XSLT (2 phút)

Chọn **Nhập XML (CauHoi.xml)**. Chức năng đọc file cố định trong `Data`, không phải tải file bất kỳ từ trình duyệt. Các mã đã có được bỏ qua; vì vậy lần nhập sau có thể báo không có câu mới.

Chọn **Xuất XML**, mở file tải về. Chọn **Xem bằng XSLT** để trình bày cùng dữ liệu dạng HTML. Mở `Data/CauHoi.xsd` và `Xslt/CauHoi.xsl` trong trình soạn thảo.

“XML biểu diễn dữ liệu. XSD quy định cấu trúc, số lượng đáp án và giá trị đáp án đúng. Code bổ sung kiểm tra mã lựa chọn A, B, C, D và học phần. XSLT quy định cách hiển thị.”

## 4. Tạo và công bố đề (1 phút)

Tạo đề mới tên **Demo thi trắc nghiệm XML**, học phần `LapTrinhCSharp`, thời gian 3 phút, một câu dễ, một câu trung bình, không có câu khó. Nếu ngân hàng có nhiều dữ liệu hơn, điều chỉnh số câu tương ứng.

Mở quản lý kỳ thi, công bố đề và đặt số lượt tối đa. Có thể để trống giờ mở/đóng khi không cần khung giờ.

“Hệ thống chọn câu theo cấu hình, trộn câu hỏi và đáp án, rồi lưu bản chụp XML. Sửa ngân hàng sau đó không thay đổi nội dung đề đã tạo. Mã đáp án gốc vẫn được giữ để chấm đúng sau khi trộn.”

## 5. Sinh viên làm bài (1–2 phút)

Đăng nhập `sinhvien` trong cửa sổ riêng. Chọn đề vừa công bố và bắt đầu. Chọn một đáp án, chờ **Đã lưu lựa chọn**, tải lại trang để kiểm tra phục hồi. Chỉ tải lại sau khi máy chủ báo lưu thành công.

“Giao diện hiển thị đồng hồ, tiến độ và điều hướng câu hỏi. Mỗi lần đổi lựa chọn, trình duyệt gửi yêu cầu lưu nháp. Máy chủ kiểm tra chủ sở hữu lượt thi và hạn nộp.”

Nộp bài, xem số câu đúng, điểm và lịch sử. Điểm bằng số câu đúng chia tổng số câu, nhân 10; làm tròn hai chữ số thập phân.

Nếu minh họa hết giờ: giữ trang mở đến khi đồng hồ về 0. JavaScript gửi nộp tự động. Máy chủ chỉ chấm đáp án đã lưu trước hạn. Khi trình duyệt đã đóng, lượt quá hạn được chốt lúc truy cập lịch sử hoặc bảng kết quả; đây không phải tác vụ nền liên tục.

## 6. Tổng hợp kết quả (1 phút)

Quay lại giảng viên, mở bảng kết quả, lọc theo đề và xuất CSV để mở bằng Excel.

“Hệ thống hỗ trợ quy trình từ quản lý câu hỏi, tổ chức thi đến tổng hợp kết quả. API lấy nội dung bài không trả đáp án đúng cho người đang thi.”

## Code nên mở khi giải thích

- `Services/CauHoiService.cs`: `NhapTuXml()` và `XuatXml()`.
- `Controllers/CauHoiController.cs`: `XemXslt()`.
- `Services/DeThiService.cs`: `Tron()` và `Tao()`.
- `Services/ThiService.cs`: `BatDau()`, `CapNhat()` và `LocDapAn()`.
- `Views/Thi/LamBai.cshtml`: tự lưu lựa chọn, đếm giờ, xác nhận nộp.
- `Controllers/ThiApiController.cs`: dữ liệu làm bài không có `DapAnDung`.

## Câu hỏi bảo vệ

- **Vì sao dùng cả SQL và XML?** SQL quản lý, truy vấn dữ liệu; XML trao đổi và giữ cấu trúc đề, bài làm.
- **Sửa câu hỏi có đổi đề cũ?** Không, đề có bản chụp XML riêng.
- **Trộn đáp án có chấm sai?** Không, mã đáp án gốc được giữ.
- **Đóng trình duyệt có mất bài?** Các lựa chọn đã lưu vẫn còn. Có thể tiếp tục nếu lượt thi chưa hết hạn.
- **XSD đã kiểm tra hết nghiệp vụ?** Chưa. Code còn kiểm tra học phần, mã đáp án và dữ liệu đầu vào.

Kết quả thao tác demo phải được kiểm tra trên cơ sở dữ liệu thực tế. Tài liệu này không khẳng định đã kiểm thử đầy đủ bằng trình duyệt.
