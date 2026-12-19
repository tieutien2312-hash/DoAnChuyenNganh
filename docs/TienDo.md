# Tiến độ bản Tiên Quý — 17/12/2026

> 19/12/2026: đã xóa 64 database do phiên làm việc tạo theo yêu cầu, giữ ThuMuaVatTuKhachSan; sửa tương thích schema gốc, bỏ kết nối demo bị ép và bỏ khởi tạo dữ liệu lúc chạy. Các mốc dưới đây là lịch sử.

**Bàn giao Git ngày 18/12/2026:** người dùng đã yêu cầu commit và đẩy code hiện tại lên nhánh `Abu-dev`. Những dòng “không push/chưa push” bên dưới ghi lại phạm vi được yêu cầu tại thời điểm chốt cục bộ ngày 17/12, không phải hạn chế cho yêu cầu mới.

**Cập nhật mới hơn:** người dùng đã yêu cầu tinh chỉnh giao diện sau bàn giao. CSS và ba tệp Razor được sửa; build 0 lỗi/0 cảnh báo, 22/22 ca mở trang/đăng nhập đạt. Bản chốt giao diện cũ đã lưu riêng. Các kết luận “không sửa Razor sau 153” bên dưới mô tả mốc bàn giao trước yêu cầu mới, không mô tả source giao diện hiện tại. Xem `GiaoDienMoi.md`.

Nguồn: báo cáo Tuần 8 ngày 09/12/2026 và bản giao việc người dùng ngày 17/12/2026. Bốn tệp giao việc có nội dung giống nhau. Thương hiệu theo yêu cầu trực tiếp: **Tiên Quý**, tên ngắn chức năng: **Thu mua vật tư**. Không tự push.

## Hiện trạng bàn giao cuối

**153/153 ca đạt, 0 thất bại, 0 bỏ qua**, lượt toàn bộ 22:53:38–22:54:42 ngày 17/12/2026 giờ Việt Nam; source build 0 lỗi/0 cảnh báo. Sau lượt này không sửa C#/Razor. Web đã chạy lại từ bản build chính qua profile `tienquy`, tại http://localhost:5188; đã dừng bản preview cũ.

Đã mở lại giao diện của bản cuối: dashboard, hóa đơn, đối chiếu ba bên, báo cáo lọc NCC và công nợ. Ca `TQ-000326` hiển thị 20 đặt/18 tốt/20 hóa đơn, giá trị khả dụng 1.800.000, chênh 200.000 và khóa ghi nợ. Báo cáo `TQ-NCC2` có 4.600.000 chi phí, 2.300.000 đã trả, 2.300.000 còn nợ, 0 hóa đơn chờ. Menu mobile mở và đóng bằng Escape; không tràn ngang toàn trang; không có lỗi console trong lượt rà cuối. Xem `MinhChungTienQuy/T11_XacMinhGiaoDienCuoi.json`.

Đã thử backup/verify/restore sang DB mới; DB chính chỉ đọc xác minh. Bảy vai trò đã đăng nhập trên UI. Sinh trắc phần cứng, điện thoại vật lý, Gmail SMTP, người dùng doanh nghiệp và bảng gốc đủ 35 quy tắc còn chưa được kiểm chứng đầy đủ. Tài liệu `HuongDanBaoVe.md`, `KiemThu.md`, `TruyVet.md`, `ThietKe.md` ghi rõ căn cứ và giới hạn. Giữ nguyên báo cáo Word; mã nguồn chưa push.

Các mục phía dưới là lịch sử triển khai, không thay cho kết luận cuối ở trên.

| Nhóm | Hiện trạng trước sửa | Công việc và cách kiểm |
| --- | --- | --- |
| FR01–03 | Identity, bảy vai trò, passkey; chưa chặn tự duyệt | Kiểm tra từng hành động, khóa phiên, quản trị cuối cùng; thử HTTP và SQL |
| FR04–05 | Có danh mục | Chuẩn hóa đầu vào; danh mục ngừng dùng; tra cứu và phân trang |
| FR06–12 | Có yêu cầu, báo giá, một đơn/yêu cầu | Khóa cùng chứng từ, nguồn giá, ngày giao, lịch sử lựa chọn, sửa lại đơn bị từ chối |
| FR13 / R32 | Trạng thái đang cộng thực nhận | Tính theo từng dòng hàng tốt; biên bản giao bù và hạn mức riêng; T02, T03, T07 |
| FR14–18 | Có đối chiếu, nợ, trả nhiều lần | Giữ tổng kê khai; sửa/hủy/thay thế có dấu vết; khóa cha và rollback; T06, T07, T10 |
| FR19–21 | Đã sửa nhóm NCC và đối chiếu SQL ở bản trước | Dashboard/cảnh báo từ SQL, in/xuất đúng quyền; truy vết AC-TQ, chưa đồng nhất với số AC gốc |
| Giao diện | Kem/xanh nhạt, ảnh phòng | Áp dụng mẫu xanh dầu/ngọc/champagne, logo Tiên Quý, responsive, so sánh và đối chiếu |

Đã xác minh SQL Server `LAPTOP-2M0DQDG7`, phiên bản `16.0.1000.6`, CSDL chính `ThuMuaVatTuKhachSan`, có cả schema dbo và Tuan4. Cấu hình dự án trước sửa lại trỏ LocalDB `ThuMuaKhachSan_KiemThu`. Chưa thay đổi CSDL chính. Phần phát triển dùng CSDL riêng trên SQL Server hiện có; giữ schema Tuan4.

Mốc trước sửa: restore đạt, build 0 cảnh báo/0 lỗi; 16/16 ca đơn vị phiên xác thực đạt. Chưa chạy lại test tích hợp cũ vì fixture tự xóa DB; sẽ thay bằng giữ DB thử và kiểm tra tên đích trước khi chạy.

Không ghi đè báo cáo Word. Chỉ báo cáo kết quả thực chạy; chưa có bảng gốc đầy đủ 35 quy tắc nên chỉ dùng R32 có trong báo cáo và quy tắc xác định từ bản giao việc, không tự gán R01–R35.

## Mốc trung gian sau kiểm thử nghiệp vụ (đã được mốc cuối thay thế)

- 121/121 test .NET đạt ở lần toàn bộ gần nhất; các thay đổi giao diện/bộ lọc sau đó cần lượt kiểm cuối.
- T02, T03, nhận/đối chiếu/trả tiền đồng thời, T08 độc lập và hai điểm rollback T10 đã chạy trên SQL Server thật.
- Đã thử backup COPY_ONLY/CHECKSUM, VERIFYONLY và phục hồi sang DB mới có 20 yêu cầu; xem database/README.md.
- Đã dùng trình duyệt lưu lựa chọn TQ-BG-2 cho TQ-YC-SOSANH, giữ lý do, người và thời điểm. Chưa lập đơn từ yêu cầu này; nháp TQ-YC-TU-DEMO vẫn dành cho người demo.
- Dashboard đã chụp 1440×900, 1366×768, 1024×768, 390×844; DOM không tràn toàn trang. Đang rà đối chiếu và vai trò còn lại.
- Phiên web preview đang chạy 5188 bằng bản sao build trong out/tienquy-preview; sau sửa C#/Razor cần dừng đúng phiên, chép build mới và chạy lại.
- Chưa xác nhận Windows Hello/điện thoại sinh trắc thật, Gmail SMTP thật, người dùng doanh nghiệp hoặc bảng gốc đầy đủ 35 quy tắc. Không push.
