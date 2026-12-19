# Kịch bản demo Tiên Quý trong 7 đến 10 phút

> Kịch bản dưới đây là hồ sơ của DB demo trước đây, đã xóa theo yêu cầu. Các mã TQ không còn là dữ liệu của DB gốc. Chạy bản hiện hành theo [README](../README.md), dùng tài khoản/chứng từ đang có trong database nhóm.

Mở `http://localhost:5188`. Bản demo dùng SQL Server riêng `ThuMuaVatTuKhachSan_KiemThu_TienQuy_20261217`. Mật khẩu đã được người dùng cung cấp và lưu cấu hình riêng, không ghi vào tài liệu. Các email được liệt kê trong README.

## Trình tự trình bày

| Thời gian dự kiến | Tài khoản / thao tác | Điều cần giải thích |
| --- | --- | --- |
| 0:00–1:00 | `quanly@khachsan.test`: tổng quan và bộ lọc ngày | Chi phí/đã trả theo kỳ, dư nợ mọi kỳ. Bấm cảnh báo để mở đúng danh sách nguồn |
| 1:00–2:00 | `nhanvien@khachsan.test`: mở `TQ-YC-TU-DEMO`, xem/sửa nháp, gửi | Bộ phận từ hồ sơ, ngày cần và lý do, 20 khăn. Không dùng request so sánh đã duyệt để giả việc vừa duyệt |
| 2:00–3:00 | `pheduyet@khachsan.test`: hàng chờ, mở yêu cầu vừa gửi, bước xác thực | Chỉ người có quyền, không tự duyệt. Xác thực gắn đúng nội dung. Xem lưu ý thiết bị phía dưới |
| 3:00–4:30 | `thumua@khachsan.test`: tìm `TQ-YC-SOSANH`, so sánh `TQ-BG-1/2/3` | 96.000 giao trễ; 100.000 kịp hạn, chênh 80.000 cho 20 khăn; báo giá thứ ba hết hạn. Lựa chọn An Phú đã lưu qua UI ngày 17/12, có thể xem lý do/người/thời điểm. Có thể lập đơn nháp rồi gửi từ yêu cầu này |
| 4:30–6:00 | `kho@khachsan.test`: `TQ-DDH-KY0`, `TQ-PN-KY0`, hàng hỏng/giao bù | 20 nhận −2 hỏng=18 tốt, còn thiếu 2. Không nhận thường thêm. Lập biên bản đúng 2, nhận bù theo biên bản. Dữ liệu thay đổi thật khi bấm; không chạy lại seed để xóa các thao tác |
| 6:00–7:30 | `ketoan@khachsan.test`: tìm `TQ-000326`, xem đối chiếu | Trước bù: hóa đơn 20 không được ghi nợ; sau bù, chủ động đối chiếu lại, vẫn còn lịch sử sai. Mở nợ và ghi một phần theo số dư; chỉ là ghi sổ mô phỏng, không chuyển tiền |
| 7:30–8:30 | `quanly@khachsan.test`: báo cáo và CSV; mở SSMS | Đối soát T08 2.000.000 /1.200.000 /1.600.000 trong DB độc lập, không nhầm với tổng demo có nhiều kỳ |
| 8:30–9:30 | `admin@khachsan.test`: tài khoản, bộ phận, nhật ký | Quyền/khóa có dấu vết; admin không tự có quyền nghiệp vụ; xem snapshot sửa đơn/hóa đơn |

Thời gian trên là phân bổ trình bày dự kiến, không phải phép đo người dùng. T01 tự động dùng một chuỗi độc lập từ đầu với đủ bảy vai trò, hai báo giá, nhận 8+12, nợ 2 triệu, trả 1,2 triệu rồi 800 nghìn; kết quả có trong TRX. Có thể diễn lại toàn bộ nếu buổi bảo vệ có đủ thời gian.

## Xác thực và điện thoại

Trang xác thực có WebAuthn/passkey với xác minh người dùng và phương án email. Máy hiện chưa cấu hình PIN/Windows Hello nên chưa xác nhận vân tay/khuôn mặt thật. Các test passkey tạo khóa và chữ ký kiểm thử để xác minh giao thức, không phải thao tác vân tay của người dùng. Không giả thành công hoặc gỡ bước xác thực để demo.

Để thử trên điện thoại thật cần HTTPS với tên miền/origin ổn định, chứng chỉ được thiết bị tin cậy, RP/origin khớp cấu hình và thiết bị có khóa màn hình/passkey. `localhost` trên điện thoại chỉ chính điện thoại; không thể mở localhost của laptop bằng cùng địa chỉ này. Không công khai hoặc mở cổng máy tự động. Bộ kiểm tra 390×844 chứng minh responsive; chưa chứng minh sinh trắc trên điện thoại thật. Gmail SMTP thật chưa cấu hình; hộp thư `.local/mail` chỉ là chế độ Development và không nằm trong wwwroot. Không dùng ảnh/mã email cục bộ để khẳng định đã thử Gmail thật.

## SQL để giải thích

Trong SSMS chọn đúng DB demo, chạy `database/DoiChieuChungTu.sql` với `@SoDon=N'TQ-DDH-KY0'`. Kết quả cho từng dòng: đặt/thực nhận/hỏng/tốt/đã dùng/khả dụng, nguồn FK, lịch sử đối chiếu và số dư nợ. Sau giao bù, lượng tốt tăng nhưng hạn mức nhận thường không tăng.

Mở DB T08 có tên chính xác trong `MinhChungTienQuy/T08-doclap.json`; chạy `database/DoiChieuBaoCao.sql` với kỳ 01/05/2025–31/05/2025. Đây là ca độc lập chỉ có nợ trước 800.000, nợ mới 2 triệu, trả 1,2 triệu trong kỳ. Không đổi kỳ demo chính để kỳ vọng ra cùng tổng này.

## Câu hỏi thường gặp khi bảo vệ

- Vì sao nhận 20 vẫn thiếu? Hai khăn hỏng chưa đáp ứng nhu cầu, tốt chỉ 18. R32 xét tốt theo từng dòng.
- Vì sao không nhận thường thêm 2? Đợt thường đã đủ 20 vật lý; cần căn cứ trả hỏng/thỏa thuận bù để không nhận vượt đơn không kiểm soát.
- Vì sao một hóa đơn chỉ một nợ? Đó là cùng nghĩa vụ phải trả; UNIQUE `CongNoPhaiTra.HoaDonMuaHangId` và transaction chặn đối chiếu trùng.
- Hai người cùng trả thì sao? Khóa dòng nợ, đọc lại tổng trong giao dịch. Ca còn 800.000, hai lệnh 600.000 chỉ một thành công, còn 200.000 đã được test trên SQL Server.
- Vì sao chi phí trừ thanh toán trong kỳ khác nợ? Nợ chứa cả kỳ trước; ngày trả có thể khác ngày hóa đơn. T08 cho chênh trong kỳ 800.000 nhưng nợ thực 1.600.000.
- Đã chứng minh giá trị doanh nghiệp chưa? Đã chứng minh tính đúng và thời gian xử lý trên dữ liệu/tải thử. Chưa có khảo sát người dùng/doanh nghiệp và chưa có cơ sở kết luận phần trăm tiết kiệm.
