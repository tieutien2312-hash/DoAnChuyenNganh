# Tiên Quý — ASP.NET Core MVC, dùng database của nhóm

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

Đăng nhập bằng **tài khoản đang có trong database gốc**. Không dùng danh sách bảy tài khoản demo của DB đã xóa. Không reset mật khẩu, tạo admin hoặc gán vai trò tự động. Để nhận OTP qua email cần cấu hình gửi thư riêng; không gửi mật khẩu ứng dụng Gmail lên Git/chat.

Nếu chưa kết nối đúng, web hiển thị trang cấu hình thay cho lỗi khởi động. Không chạy `update-database`, seed hoặc tạo DB mới để khắc phục. Có thể xem `/HeThong/KetNoi` trong Development để xác nhận database/mô hình, không chứa mật khẩu.

## Có dùng MVC không?

**Có.** Bản tương thích gốc dùng `Goc/Controllers` → `Goc/Models` / `Goc/Data/CoSoDuLieuGoc.cs` → `Views/Goc`. EF Core kết nối SQL Server, Services chứa nghiệp vụ. Đây vẫn là ASP.NET Core MVC, không phải framework hoặc mô hình AI khác.

Khởi động chỉ SELECT để nhận diện cấu trúc. Với schema gốc, dùng ánh xạ từ master `419fec5`, không yêu cầu các cột `BoPhanId` trong tài khoản, `NgayDuKienGiao`, nonce hoặc bảng `BienBanGiaoBu`/`ThietBiXacThuc`. Phê duyệt vẫn giữ bước OTP và chặn tự duyệt. Nhận hàng xét hàng tốt; báo cáo dùng mã NCC và tách phát sinh kỳ với dư nợ hiện tại.

Code bản mở rộng vẫn được giữ để tham khảo; chỉ dùng nếu DB được cấu hình đã có cấu trúc mở rộng. Ứng dụng không tự nâng cấp DB gốc. Passkey và biên bản giao bù có cấu trúc riêng không được giả là đã có trên schema gốc. Hồ sơ 153 ca mô tả mốc mở rộng trước đây, không chứng minh toàn bộ tính năng đó có trên DB gốc.

## Kiểm chứng và database

- Build ứng dụng và bộ test: 0 lỗi/0 cảnh báo.
- Đã chạy web trên `ThuMuaVatTuKhachSan`; HTTP đăng nhập trả 200, API xác nhận MVC/gốc/sáu migrations.
- Phép kiểm GET các trang MVC có interceptor chặn SQL ngoài SELECT; kiểm ánh xạ cột và số bảng/migration/chứng từ trước–sau. Chi tiết tại [khắc phục database gốc](docs/KhacPhucDatabaseGoc.md).
- Mặc định `dotnet test .\Tests\ThuMua.Tests.csproj` chỉ chạy ca không tạo DB; các ca SQL tạo DB được đánh dấu bỏ qua. Không bật `THUMUA_CHO_PHEP_TEST_SQL` trên máy này sau yêu cầu dọn DB. Không đánh đồng bỏ qua với kiểm thử đã đạt.

[Ảnh SSMS và minh chứng](docs/MinhChungDatabaseGoc/) · [Giải thích bản sửa](docs/KhacPhucDatabaseGoc.md) · [Hồ sơ bản mở rộng trước đây](docs/README_BanMoRong_20261217.md)
