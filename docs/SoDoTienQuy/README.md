# Sơ đồ Tiên Quý ngày 17 tháng 12 năm 2026

Ba tệp `.bpmn` là XML BPMN 2.0 có lane, node, sequence flow và BPMN DI để mở trong công cụ hỗ trợ BPMN. Đây là mô hình đề xuất của nhóm đồng bộ các bước phần mềm, không gán lại số UC01–06 của SRS. Chưa xác minh hiển thị bằng một trình biên tập BPMN độc lập; tọa độ có thể cần sắp lại khi ghép báo cáo.

- `YeuCauVaPheDuyet.bpmn`: lập/gửi, kiểm tra, xác thực, duyệt/từ chối.
- `DatHangVaNhanHang.bpmn`: chọn báo giá, một đơn/phiên bản, duyệt, nhận, hỏng và giao bù theo hạn mức.
- `HoaDonCongNoThanhToan.bpmn`: đối chiếu từng dòng, sai cần xử lý, hợp lệ tạo nợ, trả nhiều lần và báo cáo.

Phát sinh lại bằng `python tools/tao_bpmn_tienquy.py` với Python tiêu chuẩn. Không dùng hình mẫu giao diện làm ảnh bằng chứng chạy thật. ERD, sequence và mô tả lớp/trách nhiệm trong `../ThietKe.md` là nguồn có thể chỉnh sửa cùng phiên bản. Các alias trong sơ đồ là ID kỹ thuật, không phải mã ràng buộc R của thầy.
