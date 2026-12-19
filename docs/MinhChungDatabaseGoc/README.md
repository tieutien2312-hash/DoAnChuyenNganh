# Minh chứng database gốc sau dọn và sửa tương thích

- `01_DanhSachDatabase_SauKhiDon.png`: SSMS đã refresh, không còn DB demo/kiểm thử đã xóa.
- `02_KetQuaSELECT_DatabaseGoc.png`: query chỉ đọc, 53 bảng, 6 migrations, 2 yêu cầu/0 đơn/0 hóa đơn; chỉ còn một DB tên bắt đầu ThuMua; dbo 28 bảng và Tuan4 25.
- `03_Web_DatabaseGoc.jpg`: trang đăng nhập web đang chạy với database gốc.
- `04_Web_XacNhanKetNoi.jpg`: API chẩn đoán xác nhận MVC/Goc/database/sáu migrations/không tự sửa DB.
- `05_DangNhap_FontTiengViet.jpg`: đăng nhập sau sửa font, khung rộng 924 px; tên Tiên Quý không còn bị ẩn ở điểm chuyển bố cục.
- `06_DangNhap_DienThoai.jpg`: bố cục đăng nhập ở 390 px, không tràn ngang.
- `07_DangNhap_Desktop.jpg`: bố cục đăng nhập ở 1440 px, tiêu đề tiếng Việt chia dòng chủ động.
- `KetQuaDonDep.json`: tổng kết xóa 64 DB do phiên làm việc tạo, số kiểm tra gốc trước/sau.
- `KiemTraMVC_ChiDoc.json`: 23 GET và kiểm ánh xạ cột, có chặn lệnh ghi; tác nhân giả lập chỉ trong TestServer.
- `database-goc-chi-doc.trx`: 16 ca đơn vị và một phép kiểm đọc gộp đạt, không phải thử POST dữ liệu gốc.
- `DoiChieuChiDoc.sql`: đúng câu SELECT được chạy trong ảnh; không có lệnh ghi.

Ảnh là ảnh thật từ SSMS/trình duyệt. Chưa dùng mật khẩu gốc để đăng nhập và chưa thao tác ghi trên DB gốc. Không lấy ảnh này để chứng minh toàn bộ luồng nghiệp vụ hoặc sinh trắc thiết bị đã được thử.

Font Be Vietnam Pro được lưu cùng source (400/600/700, kèm giấy phép OFL); không phụ thuộc tải font từ CDN. Đã kiểm tra trang đăng nhập ở ba chiều rộng 390/924/1440 px trong trình duyệt máy tính, chưa phải thử trên điện thoại vật lý. Cùng CSS được dùng cho layout gốc và mở rộng. Xem nguồn tại `wwwroot/fonts/be-vietnam-pro/NGUON_FONT.md` từ gốc repository.

Lượt chạy mặc định sau khi tắt tạo DB: **16 ca đạt, 0 thất bại, 88 ca SQL/đọc DB cần bật riêng được bỏ qua**. Xem `MinhChungDatabaseGoc/mac-dinh-khong-tao-db.trx` (đường dẫn tương đối từ thư mục docs). Không cộng các ca bỏ qua thành đạt.
