# Bổ sung Power BI và OTP Gmail

## Phần đã có trong code

- Báo cáo → Phân tích với Power BI: tải dự án Power BI PBIP và file kết nối SQL PBIDS; ba vai trò được phép là Admin, Kế toán, Quản lý khách sạn.
- Dự án có 6 bảng đọc SQL, 3 trang, 12 thẻ/biểu đồ. File nguồn chỉ chứa truy vấn SELECT và cấu trúc báo cáo, không chứa bản ghi database hoặc mật khẩu.
- Trang web hỗ trợ secure embed theo ReportId/WorkspaceId/TenantId từ cấu hình riêng. Khi chưa có định danh báo cáo, giao diện hiển thị đúng trạng thái chưa liên kết, không giả số liệu Power BI.
- Gửi OTP bằng SMTP có TLS và hủy sau tối đa 15 giây. Chế độ thư cục bộ chỉ chạy trong Development; chế độ cấu hình sai không tự rơi về thư cục bộ.
- Chặn gửi đến bảy Gmail mẫu và tên miền .test trong chế độ gửi thật. Có ánh xạ một tài khoản thử tới email thực tế, chỉ trong Development, không đổi email hay cấu trúc database.

## Cấu hình Gmail trên laptop

Google cần bật xác minh 2 bước và tạo mật khẩu ứng dụng nếu tài khoản cho phép. Người dùng tự nhập bí mật trên máy, không gửi mật khẩu Gmail hoặc mật khẩu ứng dụng vào chat.

Chạy trong terminal tại thư mục source bằng PowerShell:

```powershell
& .\tools\CauHinh-Gmail.ps1
```

Nhập Gmail gửi, địa chỉ nhận thực tế và mật khẩu ứng dụng. Công cụ chỉ cập nhật mục Email trong appsettings.Local.json đang được Git bỏ qua. Cấu hình này dành cho laptop Development và tài khoản pheduyet1@gmail.com. Không tự chạy công cụ khi chưa có địa chỉ nhận được người dùng chỉ định.

Khởi động lại web; vào một yêu cầu chờ duyệt bằng tài khoản người phê duyệt; bấm Gửi mã; kiểm tra Inbox/Spam; nhập mã để duyệt. Kiểm tra thêm sai mã, gửi lại, hết hạn và dùng lại. Gửi thư thành công ở SMTP chưa đủ chứng minh Inbox đã nhận; cần người dùng xác nhận mã nhận thực tế. Mã chỉ có hiệu lực 5 phút, gắn với đúng tài khoản/phiên/chứng từ.

Khi triển khai Production, dùng email thật đã xác nhận của tài khoản và cấu hình SMTP riêng. Chốt ánh xạ email thử sẽ từ chối chạy ở Production. Chưa thay đổi dữ liệu tài khoản của database gốc để phục vụ Production.

## Mở và kiểm tra Power BI

Trong Power BI Desktop, mở integrations/PowerBI/TienQuy.pbip. Sửa hai tham số SQL theo máy, dùng quyền đọc, Refresh và xem cả ba trang. Có thể dùng tools/KiemTra-PowerBI.ps1 để kiểm tra riêng sáu truy vấn đọc. So sánh chi phí hóa đơn với chi phí chi tiết; so sánh dư nợ và phát sinh cùng kỳ với báo cáo web.

Chạy tools/KiemTra-DinhDangPowerBI.ps1 bằng PowerShell 7.4 trở lên để kiểm tra 21 file theo schema Microsoft chính thức (cần Internet). Phép kiểm này đã đạt sau khi bổ sung themeCollection còn thiếu. Sáu truy vấn SELECT cũng đã chạy thành công trên database gốc; bước Refresh trong Desktop vẫn cần thực hiện riêng.

Khi có Power BI Service, publish vào workspace được cấp quyền và lưu GUID báo cáo/workspace vào appsettings.Local.json hoặc cấu hình hosting riêng. Web chỉ dựng URL tại app.powerbi.com; không nhận iframe tùy ý và không dùng liên kết công bố dữ liệu công khai. Điều kiện tài khoản/giấy phép xem báo cáo tuân theo dịch vụ Microsoft.

## Các mục còn cần nghiệm thu thực tế

1. Mở và Refresh dự án trong Power BI Desktop, xác nhận không lỗi định dạng/M/SQL/DAX, các biểu đồ có số liệu đúng.
2. Publish và xem qua secure embed bằng tài khoản Microsoft có quyền. Hiện chưa có báo cáo đã publish để đưa vào cấu hình.
3. Nhận OTP trong Gmail thật do người dùng chỉ định. Hiện chưa có cấu hình Gmail thực tế hoặc xác nhận nhận thư.

## Kết quả kiểm tra trên máy nhóm

Đã chạy lại đăng nhập bảy vai trò, CRUD danh mục, phân quyền, CSRF và quy trình HTTP từ yêu cầu mua đến thanh toán trên SQL Server gốc. Kịch bản nhận 20 món có 2 món hỏng xác nhận chỉ 18 món tốt được dùng để đối chiếu; hóa đơn vượt số lượng bị từ chối ghi nợ, sau giao bù mới tiếp tục được. Các lần thanh toán từng phần được cộng đúng và thanh toán vượt số dư bị chặn. Hộp thư trong ca HTTP là giả lập, không phải Gmail thật.

Đã tải PDF, XLSX và CSV từ dữ liệu SQL qua HTTP; kiểm tra riêng cấu trúc XLSX, số thập phân, chống công thức trong tên, BOM CSV và khả năng đọc PDF. Bổ sung chặn ngày thiếu/sai, kỳ đảo ngược, quá 366 ngày và định dạng xuất trống/không hỗ trợ trước khi truy vấn SQL.

Các ca kiểm thử không tạo database hoặc chạy migration. Phép đọc các màn hình kiểm tra ánh xạ và giữ nguyên số bảng/migration; ca nghiệp vụ thêm hồ sơ KT26 riêng vào database hiện có. Minh chứng chứa dữ liệu SQL và kết quả kiểm thử được lưu cục bộ trong TestResults, không đưa Git. Không kết luận đã kiểm hết mọi tổ hợp thao tác hoặc đã nghiệm thu vận hành khách sạn thật.

Bản database gốc đã có passkey qua FIDO2, dùng khóa công khai trong bảng Identity hiện có; cần người dùng đăng ký trên thiết bị hỗ trợ để thử Face ID/vân tay thực tế. Laptop chưa thiết lập khóa màn hình có thể xác nhận lại mật khẩu website để duyệt. Xác nhận lại mật khẩu không phải xác thực hai lớp. Gmail thật vẫn cần cấu hình SMTP và xác nhận nhận thư riêng.

Tài liệu chính thức: [Google app passwords](https://support.google.com/mail/answer/185833), [Microsoft PBIP](https://learn.microsoft.com/en-us/power-bi/developer/projects/projects-overview), [secure embed](https://learn.microsoft.com/en-us/power-bi/collaborate-share/service-embed-secure).
