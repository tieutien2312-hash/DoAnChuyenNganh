# Sửa bàn giao để chạy với database gốc — 19/12/2026

> Cập nhật sau mốc chỉ đọc: người dùng đã cho phép bổ sung dữ liệu mẫu và bật đủ bảy vai trò. Đợt hoàn thiện mới đã chạy POST xuyên suốt quy trình trên bộ MAU26/KT26 trong database hiện có. Cấu trúc 53 bảng / 6 migrations vẫn giữ nguyên; không tạo DB mới. Xem [hướng dẫn hiện tại](HuongDanTestDuLieuMau.md); minh chứng mới giữ cục bộ ở docs/MinhChungHoanThienGoc. Các số đếm và giới hạn chỉ GET bên dưới là lịch sử của đợt khắc phục ban đầu.

## Lỗi đã xác định

Bản 927dbc2 chạy được trên máy phát triển nhưng profile và VS Code có kết nối DB demo bị ghi cứng. Code mở rộng đòi các bảng/cột mà DB gốc sáu migrations chưa có. `global.json` còn ghim SDK 8.0.419 trong một feature band. Vì thế, tải source không đồng nghĩa máy thành viên có sẵn đúng database/cấu hình để chạy. Không có thông báo lỗi máy thành viên, nên chưa khẳng định đây là toàn bộ nguyên nhân trên máy đó.

Database `ThuMuaVatTuKhachSan` trên máy chủ `LAPTOP-2M0DQDG7` vẫn có 53 bảng: dbo 28, Tuan4 25; sáu migrations; 2 yêu cầu, 0 đơn, 0 hóa đơn. Những số này khớp mốc đọc trước khi sửa. Chỉ từ số đếm không suy ra toàn bộ dữ liệu chưa từng thay đổi; bằng chứng ở đây là không có migration mở rộng trên DB gốc và các phép kiểm của đợt này không ghi dữ liệu.

## Bản sửa

- Profile mặc định `goc` dùng cấu hình của nhóm, không ép vào DB có ngày tạo riêng. `appsettings.Local.json` được bỏ qua bởi Git, có mẫu để mỗi máy đặt đúng tên SQL Server/instance.
- Chỉ SELECT nhận diện cấu trúc. Với bảng dbo gốc, dùng `Goc/Data/CoSoDuLieuGoc.cs`, các model/controller tương thích từ master 419fec5 và `Views/Goc`. Đây là **ASP.NET Core MVC**, cùng EF Core/Identity và SQL Server.
- Khởi động không tạo vai trò/admin, không seed, không tạo DB/bảng và không migration. Bản mở rộng được giữ riêng theo cấu trúc đã tồn tại, không tự nâng cấp DB gốc.
- Phê duyệt gốc giữ OTP dùng một lần, gắn tài khoản/phiên/nội dung chứng từ, chặn tự duyệt. Passkey cần bảng thiết bị nên không giả rằng schema gốc đã hỗ trợ. Giao bù có bảng riêng cũng không được đưa vào giao diện gốc khi chưa có cấu trúc tương ứng.
- Giữ giao diện Tiên Quý/ảnh thật. Báo cáo và điều kiện hàng tốt dùng các cột gốc; không đổi schema để thực hiện.
- Sửa typography bằng Be Vietnam Pro có đủ dấu tiếng Việt, lưu font tại máy chủ; thống nhất cỡ chữ, độ đậm, khoảng dòng và sửa tên thương hiệu bị ẩn ở khung 851–1024 px. Trang đăng nhập được kiểm tra tại 390/924/1440 px, không tràn ngang.
- `global.json` dùng SDK ổn định mới nhất đã cài, tối thiểu 8.0.100 (`latestMajor`), để C# Dev Kit mới có thể chọn SDK 10.0.400 trên máy này. Target ứng dụng vẫn là net8.0, không đổi schema/database.
- Công cụ EF cho bản mở rộng chặn database không có tên kiểm thử; script mở rộng có chốt ở từng batch. Chạy web gốc không cần dùng chúng.

## Dọn database theo yêu cầu

Đã xóa **64** DB khớp danh sách tên demo/GUID do phiên làm việc tạo. Giữ database gốc, DB hệ thống và các DB khác của người dùng. Không xóa schema Tuan4. Không tạo lại DB để chạy hồi quy sau khi người dùng yêu cầu dọn.

Trước và sau dọn: **53 bảng / 6 migrations / 2 yêu cầu / 0 đơn / 0 hóa đơn**. Xem `MinhChungDatabaseGoc/KetQuaDonDep.json`, ảnh SSMS và câu SELECT kèm theo.

Các bộ test SQL tạo DB được bỏ qua mặc định và có chốt ở fixture. Chỉ người vận hành môi trường thử riêng mới chủ động bật `THUMUA_CHO_PHEP_TEST_SQL=1`; không bật lại trên máy này. Mặc định chạy test không sinh lại hàng chục DB.

## Những gì đã kiểm tra

1. Build project và bộ test: 0 lỗi/0 cảnh báo.
2. Chạy lệnh mặc định, web mở tại localhost:5188; trang đăng nhập trả HTTP 200. `/HeThong/KetNoi` xác nhận `ThuMuaVatTuKhachSan`, Goc, sáu migrations, ASP.NET Core MVC và `tuDongSuaDatabase=false`.
3. **23 lượt GET** cho bảy vai trò và các trang nghiệp vụ trên DB gốc trả 200; EF có interceptor chặn SQL ngoài SELECT. Kiểm tra toàn bộ tên cột trong mô hình ánh xạ có trong DB. Kết quả **69 SELECT**, trạng thái trước/sau `53:6:2:0:0` không đổi. Xem `KiemTraMVC_ChiDoc.json`.
4. **16 ca đơn vị** về phiên xác thực đạt. Cùng phép kiểm đọc ở trên thành **17/17** ca được chọn đạt. Đây không phải 17 luồng ghi nghiệp vụ.

Phép kiểm GET dùng tác nhân giả lập **chỉ trong TestServer**, không sửa cơ chế đăng nhập của web thật và không tạo user/quyền trong DB gốc. Chưa kiểm đăng nhập bằng mật khẩu gốc của người dùng hoặc POST nghiệp vụ trên dữ liệu gốc; không reset mật khẩu hoặc tạo dữ liệu để làm việc đó. Các ca tích hợp ghi mới có source nhưng bị tắt theo yêu cầu không tạo DB. Mốc 153 ca trước đây không được chuyển thành kết luận cho bản gốc này.

Để chuyển cho thành viên: lấy bản mới trên Abu-dev, đọc README ở gốc, đặt Server đúng SSMS trong cấu hình riêng và dùng tài khoản vốn có. Nếu vẫn lỗi, cần nội dung lỗi thực tế để xử lý tiếp, không kết luận người chạy thao tác sai.

Lượt chạy mặc định sau khi tắt tạo DB: **16 ca đạt, 0 thất bại, 88 ca SQL/đọc DB cần bật riêng được bỏ qua**. Xem `MinhChungDatabaseGoc/mac-dinh-khong-tao-db.trx` (đường dẫn tương đối từ thư mục docs). Không cộng các ca bỏ qua thành đạt.
