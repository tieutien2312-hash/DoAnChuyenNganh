# Tiên Quý — ASP.NET Core MVC, dùng database của nhóm

Hồ sơ nộp phần **02_SOURCE_CODE / 03_DATABASE**: xem [hướng dẫn bàn giao Nhóm 06](docs/NopBaiNhom06.md). Gói SQL nộp dùng database độc lập `HotelProcurement_Nhom06`; không phải lệnh nâng cấp/ghi đè database gốc hoặc hosting.

Admin đã có **Quản lý tài khoản → Vô hiệu hóa/Kích hoạt lại** với màn hình xác nhận. Tài khoản bị vô hiệu hóa không đăng nhập được, phiên cũ bị từ chối ở yêu cầu tiếp theo; kích hoạt lại giữ mật khẩu/vai trò và yêu cầu đăng nhập mới. Không cho tự vô hiệu hóa tài khoản đang đăng nhập.

Bản sửa 19/12/2026 dùng được **`ThuMuaVatTuKhachSan` với cấu trúc dbo gốc**, không bắt đổi sang DB demo. Đã xóa 64 database thử/demo tạo trong đợt trước theo yêu cầu người dùng. Schema `Tuan4` và sáu migrations gốc được giữ nguyên.

## Tải về và chạy

Cần .NET SDK 8 và SQL Server mà nhóm đang dùng. Mở thư mục có `DAChuyenNganh.csproj`:

```powershell
if (!(Test-Path -LiteralPath 'appsettings.Local.json')) {
    Copy-Item -LiteralPath 'appsettings.Local.example.json' -Destination 'appsettings.Local.json'
}
dotnet restore .\DAChuyenNganh.csproj
dotnet build .\DAChuyenNganh.csproj
dotnet run --project .\DAChuyenNganh.csproj
```

Trong `appsettings.Local.json`, sửa **Server** đúng tên máy/instance đang kết nối trong SSMS; giữ Database là database gốc của nhóm. Ví dụ instance mặc định dùng `localhost`, instance có tên phải ghi đúng tên đó. Cấu hình này không đưa Git. Biến môi trường và tham số dòng lệnh vẫn có thể ghi đè cấu hình, nên kiểm tra nếu đã đặt connection string ở máy khác.

Profile đầu tiên `goc` chỉ lắng nghe **http://localhost:5188** và không ép sang DB thử. F5 trong VS Code chọn **Tiên Quý - database nhóm (tự nhận diện)**. `global.json` dùng SDK ổn định mới nhất đã cài, tối thiểu 8.0.100 (`latestMajor`); máy có SDK 10.0.400 sẽ dùng bản đó để tương thích C# Dev Kit mới. Ứng dụng vẫn target `net8.0`, cần runtime ASP.NET Core 8.

Nếu build báo MSB3027/MSB3021, file exe đang bị một bản web đang chạy khóa: dừng bản đó bằng Ctrl+C trong terminal đã chạy web rồi chạy lại. Chỉ chạy một bản ở cổng 5188. Khi đổi SDK, VS Code có thể cần **Developer: Reload Window** rồi **C# Doctor: Recheck**.

Đăng nhập bằng **tài khoản đang có trong database gốc**. Theo yêu cầu mới, bảy tài khoản của nhóm đã được bật để thử đủ vai trò; danh sách và cách thao tác tại [hướng dẫn kiểm thử dữ liệu mẫu](docs/HuongDanTestDuLieuMau.md). Mật khẩu được cung cấp riêng, không lưu trong Git. Ứng dụng không reset mật khẩu, tạo admin hoặc gán vai trò tự động. OTP trên máy phát triển lưu vào hộp thư cục bộ; gửi Gmail thật cần cấu hình SMTP riêng theo [hướng dẫn Power BI và Gmail](docs/PowerBI_Gmail.md).

SQL Server đúng instance phải có trạng thái **Running**. Nếu chưa kết nối đúng, web hiển thị trang cấu hình hoặc thông báo kết nối thay cho stack trace. Không chạy `update-database` hoặc tạo DB mới để khắc phục. Có thể xem `/HeThong/KetNoi` trong Development để xác nhận database/mô hình, không chứa mật khẩu.

## Dữ liệu để sử dụng và kiểm thử

Đã bổ sung bộ **MAU26** theo yêu cầu: 48 vật tư, 12 nhà cung cấp, 60 yêu cầu, 114 báo giá, 30 đơn, 16 phiếu nhập, 16 hóa đơn và 8 công nợ kèm giao dịch thanh toán. Chứng từ có liên kết và nhiều trạng thái để tiếp tục xử lý. Đây là dữ liệu minh họa, không phải giao dịch khách sạn thật. Các hồ sơ **KT26** được tạo thêm bởi kiểm thử HTTP thực tế.

Các bản ghi cũ và cấu trúc **53 bảng / 6 migrations** được giữ. Khởi động bình thường không seed. Nếu thành viên cần thêm cùng bộ mẫu vào database của họ có đủ bảy vai trò, chạy một lần bằng profile Development:

```powershell
dotnet run --launch-profile goc -- --them-du-lieu-mau-goc=true --Logging:LogLevel:Microsoft.EntityFrameworkCore=Warning
dotnet run --launch-profile goc
```

Lệnh thêm mẫu chỉ chèn các mã MAU26, không tạo database, không đổi schema hay tạo tài khoản; chạy lại bộ đã tồn tại không thêm trùng. Source Git không tự mang dữ liệu SQL từ máy này sang máy khác.

Đã kiểm thử đăng nhập bảy vai trò, luồng yêu cầu đến thanh toán, số lượng hàng tốt, phân quyền/CSRF, xuất Excel/PDF/CSV và đối soát SQL. Kết quả cùng ảnh/báo cáo xuất được lưu cục bộ ở docs/MinhChungHoanThienGoc, không tự đưa lên Git vì lấy từ database. Source kiểm thử có trong Tests để thành viên chủ động chạy lại. Tài liệu kiểm tra chỉ đọc bên dưới ghi lại mốc trước khi được cho phép thêm mẫu.

## Có dùng MVC không?

**Có.** Bản tương thích gốc dùng `Goc/Controllers` → `Goc/Models` / `Goc/Data/CoSoDuLieuGoc.cs` → `Views/Goc`. EF Core kết nối SQL Server, Services chứa nghiệp vụ. Đây vẫn là ASP.NET Core MVC, không phải framework hoặc mô hình AI khác.

Khởi động chỉ SELECT để nhận diện cấu trúc. Với schema gốc, dùng ánh xạ từ master `419fec5`, không yêu cầu các cột `BoPhanId` trong tài khoản, `NgayDuKienGiao`, nonce hoặc bảng `BienBanGiaoBu`/`ThietBiXacThuc`. Phê duyệt yêu cầu xác nhận lại mật khẩu website, passkey hoặc OTP và chặn tự duyệt. Nhập lại mật khẩu là xác nhận bằng cùng yếu tố đăng nhập, không phải xác thực hai lớp. Nhận hàng xét hàng tốt; báo cáo dùng mã NCC và tách phát sinh kỳ với dư nợ hiện tại.

Code bản mở rộng vẫn được giữ để tham khảo; chỉ dùng nếu DB được cấu hình đã có cấu trúc mở rộng. Ứng dụng không tự nâng cấp DB gốc. Bản gốc hiện lưu khóa công khai passkey trong `AspNetUserTokens` và chứng cứ giao bù trong `LichSuThaoTac` đã có. Không có bảng biên bản trả hàng độc lập trên schema gốc. Hồ sơ 153 ca mô tả mốc mở rộng trước đây, không chứng minh toàn bộ tính năng đó có trên DB gốc.

Bản sửa theo nhận xét thầy: [phạm vi, các lỗi đã sửa và cách kiểm thử](docs/SuaMaNguonTheoNhanXetThay.md). Chốt một yêu cầu tối đa một đơn theo hướng xử lý trong báo cáo Word tuần 8; ERD/UML bản còn vẽ nhiều đơn cần được nhóm đồng bộ lại.

## Kiểm chứng và database

- Build ứng dụng và bộ test: 0 lỗi/0 cảnh báo.
- Đã chạy web trên `ThuMuaVatTuKhachSan`; HTTP đăng nhập trả 200, API xác nhận MVC/gốc/sáu migrations.
- Phép kiểm GET các trang MVC có interceptor chặn SQL ngoài SELECT; kiểm ánh xạ cột và số bảng/migration/chứng từ trước–sau. Chi tiết tại [khắc phục database gốc](docs/KhacPhucDatabaseGoc.md).
- Mặc định `dotnet test .\Tests\ThuMua.Tests.csproj` chỉ chạy ca không tạo DB; các ca SQL tạo DB được đánh dấu bỏ qua. Không bật `THUMUA_CHO_PHEP_TEST_SQL` trên máy này sau yêu cầu dọn DB. Không đánh đồng bỏ qua với kiểm thử đã đạt.

[Ảnh SSMS và minh chứng](docs/MinhChungDatabaseGoc/) · [Giải thích bản sửa](docs/KhacPhucDatabaseGoc.md) · [Hồ sơ bản mở rộng trước đây](docs/README_BanMoRong_20261217.md)
