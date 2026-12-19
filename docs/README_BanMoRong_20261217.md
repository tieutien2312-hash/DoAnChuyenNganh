# Hồ sơ lưu trữ của bản mở rộng

Tài liệu dưới đây là mốc trước khi người dùng yêu cầu dùng database gốc và xóa DB kiểm thử. Không dùng các lệnh seed/cập nhật trong bản lưu này để thiết lập máy của nhóm. Hướng dẫn hiện hành: [README ở gốc dự án](../README.md).

# Thu mua vật tư Tiên Quý

Đợt giao diện tiếp theo: ảnh phòng nghỉ thật, nền ngà/xanh ngọc, KPI và trang đăng nhập được tinh chỉnh. Đã lưu bản cũ, build và chạy lại 22/22 ca mở trang/đăng nhập; xem [giao diện mới](docs/GiaoDienMoi.md). ZIP bàn giao trước đợt này được giữ nguyên để đối chiếu.

Ứng dụng nội bộ đồ án Nhóm 6: ASP.NET Core MVC **.NET 8**, Razor, Identity/EF Core **8.0.19**, SQL Server và FIDO2.AspNet **4.0.0**. Luồng chính: yêu cầu → duyệt → báo giá → đơn → nhận hàng/giao bù → hóa đơn → đối chiếu → công nợ → thanh toán. Thương hiệu cấu hình trong `ThuongHieu:Ten` là **Tiên Quý**.

## Mở và chạy trên máy hiện tại

Mở đúng thư mục `D:\Đồ Án Chuyên Ngành\DoAnChuyenNganh` bằng Visual Studio Code xanh. Đây là bản .NET 8; không mở nhầm bản .NET 10/schema `Tuan4` lưu trữ.

```powershell
Set-Location -LiteralPath 'D:\Đồ Án Chuyên Ngành\DoAnChuyenNganh'
dotnet --version
dotnet restore .\DAChuyenNganh.csproj
dotnet tool restore
dotnet build .\DAChuyenNganh.csproj
dotnet run --project .\DAChuyenNganh.csproj --launch-profile tienquy
```

Profile `tienquy`: **http://localhost:5188**, Development, Windows Authentication đến SQL Server `localhost`, DB **ThuMuaVatTuKhachSan_KiemThu_TienQuy_20261217**. Đọc dòng `Now listening on` nếu cổng bị thay đổi. Dừng bằng Ctrl+C ở terminal đã chạy. F5 chọn **Tiên Quý - SQL Server demo**; task build đã cấu hình.

`global.json` ghim SDK 8.0.419 và cho bản vá tương thích. Các SDK khác trên máy được giữ nguyên. SSMS chỉ dùng xem/quản trị SQL, ứng dụng kết nối trực tiếp SQL Server qua EF. CSDL chính **ThuMuaVatTuKhachSan** và schema **Tuan4** chưa được cập nhật bởi bản này.

## Cấu hình và dữ liệu demo

Trên máy hiện tại đã tạo bảy tài khoản demo ở DB riêng, đang hoạt động; mật khẩu là giá trị người dùng cung cấp, lưu trong User Secrets, không nhúng source. Không reset mật khẩu/tự mở khóa tài khoản đã có. `appsettings.Development.json`, `.local`, `secrets.json`, bin/obj không đưa Git hoặc gói bàn giao.

Nếu cài ở máy mới, kiểm tra SQL Server và cấu hình kết nối Windows Authentication đúng instance. Profile hiện tại dùng instance mặc định; không đoán SQLEXPRESS hay dùng sa. Đặt mật khẩu demo riêng bằng nhập kín vào terminal, rồi chạy seed:

```powershell
$demoPassSecure = Read-Host 'Mật khẩu demo cục bộ cần tạo' -AsSecureString
$demoPassPointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($demoPassSecure)
try {
    $env:Demo__MatKhau = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($demoPassPointer)
    dotnet run --project .\DAChuyenNganh.csproj --launch-profile tienquy -- --tao-du-lieu-kiem-thu=true --demo-tien-quy=true
} finally {
    Remove-Item Env:Demo__MatKhau -ErrorAction SilentlyContinue
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($demoPassPointer)
}
```

Seed chỉ chạy trong Development và DB tên có `KiemThu`; migrations tăng dần. Chạy lặp không xóa hoặc đặt lại giao dịch/tài khoản. Khi DB đã có dữ liệu cần đọc kiểm tra, sao lưu và thử phục hồi trước; xem [hướng dẫn dữ liệu](database/README.md). Không dùng các lệnh xóa/reset DB để khắc phục lỗi.

| Email | Vai trò |
| --- | --- |
| nhanvien@khachsan.test | Nhân viên bộ phận |
| pheduyet@khachsan.test | Người phê duyệt |
| thumua@khachsan.test | Nhân viên thu mua |
| kho@khachsan.test | Nhân viên kho |
| ketoan@khachsan.test | Kế toán |
| quanly@khachsan.test | Quản lý khách sạn |
| admin@khachsan.test | Quản trị viên |

Thử **quanly@khachsan.test** trước để xem tổng quan. Dùng **thumua@khachsan.test** tìm `TQ-YC-SOSANH` để xem bảng so sánh. Dùng **ketoan@khachsan.test** tìm hóa đơn `TQ-000326` để thấy ca nhận 20 hỏng 2 chỉ có 18 tốt. Nhân viên có nháp `TQ-YC-TU-DEMO` để tự đi từ đầu.

## Xác thực khi duyệt

Giữ WebAuthn/passkey và email OTP có CSRF, giới hạn tần suất, hết hạn và chống dùng lại; bằng chứng gắn người, phiên và nội dung chứng từ. Máy hiện chưa cấu hình Windows Hello/PIN nên chưa thử vân tay/khuôn mặt thật. Kiểm thử chữ ký FIDO2 không phải minh chứng sinh trắc phần cứng.

Development có thể dùng `Email:Mode=PickupDirectory`, `Email:From` một địa chỉ demo, email lưu ở `.local/mail`, ngoài wwwroot. Đây không phải gửi Gmail thật. SMTP thực dùng các khóa `Email:Host`, `Port`, `Username`, `Password`, `From` trong cấu hình riêng; không gửi mật khẩu ứng dụng qua chat/Git. Điện thoại cần HTTPS đáng tin cậy, RP/origin khớp và thiết bị có khóa màn hình; bản localhost không tự truy cập từ điện thoại khác. Không tự công khai máy để thử.

## Kiểm tra và bàn giao

```powershell
dotnet test .\Tests\ThuMua.Tests.csproj --logger 'trx;LogFileName=tienquy-toanbo.trx' --results-directory .\TestResults
```

Test tích hợp dùng **SQL Server thật** với DB tên GUID riêng và chốt đích; giữ DB sau test. Chưa phải thử tải sản xuất. Lượt nghiệm thu 17/12/2026: **153/153 ca đạt**, build 0 lỗi/0 cảnh báo. Kết quả và giới hạn xem [Kiểm thử](docs/KiemThu.md). Các file TRX/JSON mới trong `docs/MinhChungTienQuy`, bản trung gian `TestResults` không đưa Git.

- [Nghiệp vụ và căn cứ](docs/NghiepVu.md)
- [Thiết kế, ERD, bản số, chuẩn hóa và giao dịch](docs/ThietKe.md)
- [Truy vết FR, quy tắc, AC và mã nguồn](docs/TruyVet.md)
- [Kịch bản demo và giải thích số liệu](docs/Demo.md)
- [Bài có gì, test gì và trình bày trước thầy](docs/HuongDanBaoVe.md)
- [Tiến độ và những việc cần đối chiếu thêm](docs/TienDo.md)

Báo cáo Word gốc của nhóm được giữ nguyên. Tài liệu/ảnh trong `docs/MinhChung` và `docs/ThietKe` có trước 17/12 là hồ sơ lịch sử, không thay cho kết quả của bản Tiên Quý. Chưa có bảng chi tiết gốc đủ 35 ràng buộc và từng AC/UC; không khẳng định đã đối chiếu toàn bộ khi nguồn còn thiếu. Chưa khảo sát người dùng/doanh nghiệp thật. Theo yêu cầu mới ngày 18/12/2026, mã nguồn được bàn giao qua nhánh `Abu-dev`; ứng dụng vẫn chạy cục bộ, chưa triển khai Internet.

## Xử lý lỗi thường gặp

- Không kết nối SQL: kiểm tra dịch vụ SQL Server/instance, Windows Authentication và tên DB từ profile `tienquy`; đừng dùng mật khẩu web cho SQL.
- Thiếu SDK: cài đúng SDK .NET 8 tương thích `global.json` từ Microsoft; không cần đổi framework để hết lỗi.
- Cổng 5188 đã dùng: dừng đúng tiến trình web của dự án ở terminal cũ rồi chạy lại; không tắt tiến trình lạ.
- Tài khoản không vào được: kiểm tra DB đang dùng, trạng thái và vai trò trong quản trị; không thử lặp hoặc reset tài khoản cũ tự động.
- Nhân viên chưa có bộ phận: admin vào Chỉnh sửa tài khoản và gán bộ phận đang hoạt động.
- Báo giá hết hạn: chọn báo giá còn hiệu lực của đúng yêu cầu; đơn đã chốt không bị vô hiệu hóa ngược vì giá hết hạn sau này.
- Xung đột dữ liệu: mở lại chứng từ để đọc phiên bản và số dư mới; không gửi lại biểu mẫu cũ bằng cách sửa hidden field.
