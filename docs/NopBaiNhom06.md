# Bàn giao mã nguồn và CSDL — Nhóm 06

Phạm vi: mục 1.2 (mã nguồn) và 1.3 (CSDL), tương ứng thư mục 02_SOURCE_CODE và 03_DATABASE trong yêu cầu nộp. Phiếu tiến độ do thành viên tự chuẩn bị. Báo cáo, slide và phụ lục kiểm thử do nhóm ghép vào các thư mục còn lại.

## Công nghệ và mô hình

- C# / ASP.NET Core MVC, đích `net8.0`; cần ASP.NET Core Runtime 8 và .NET SDK từ 8.0.100. `global.json` cho phép dùng SDK mới hơn. Máy đóng gói dùng SDK 10.0.400.
- Entity Framework Core SQL Server + Identity 8.0.19; SQL Server 2022 (16.x), Windows Authentication cho bản chạy thử cục bộ.
- Razor Views, JavaScript, CSS; Fido2.AspNet 4.0.0; DocumentFormat.OpenXml 3.4.1; PDFsharp 6.2.4.
- Bản nộp dùng `Goc/Controllers`, `Goc/Models`, `Goc/Data`, `Goc/Services`, `Views/Goc`. Không dùng AI trong xử lý nghiệp vụ.

## Tổ chức file nộp

```text
02_SOURCE_CODE/
  Nhom06_SourceCode.zip
  Nhom06_README.md
03_DATABASE/
  Nhom06_Database.sql
  Nhom06_DuLieuMau.sql
  Nhom06_KiemTra.sql
  Nhom06_KhoiTaoCSDL.ps1
  Nhom06_TaiKhoanDemo.md
  Nhom06_DanhMucDuLieu.json
  README.md
  Migrations_Goc/  (6 migration và snapshot gốc)
```

Source ZIP chứa mã chương trình, ảnh/font giao diện được sử dụng, cấu hình mẫu, source kiểm thử và hướng dẫn. Không chứa bin/obj, .git, cấu hình riêng, hộp thư OTP, log, backup SQL, khóa, token hoặc mật khẩu hosting. Tài khoản demo được tạo mới bằng tên miền dành cho thử nghiệm; không lấy password hash/passkey của người dùng gốc.

## Dựng CSDL để chạy lại

Cần SQL Server 2022 và công cụ `sqlcmd` hoặc SSMS. SQL Server phải Running. Trong thư mục 03_DATABASE:

```powershell
.\Nhom06_KhoiTaoCSDL.ps1 -Server 'localhost'
```

Nếu dùng instance có tên, thay đúng tên, ví dụ `localhost\SQLEXPRESS`. Script dùng Windows Authentication, chỉ tạo **HotelProcurement_Nhom06**, dừng nếu tên này đã tồn tại. Không xóa/ghi đè database, không phục hồi đè lên ThuMuaVatTuKhachSan hoặc HotelProcurement trên Somee.

Cách SSMS: bật **Query → SQLCMD Mode**, chạy lần lượt `Nhom06_Database.sql`, `Nhom06_DuLieuMau.sql`, `Nhom06_KiemTra.sql` trên đúng server. Các file có `:On Error exit`; thiếu SQLCMD Mode sẽ không chạy đúng. Không chạy lặp lại khi database đã có dữ liệu; giữ database đó và kiểm tra trước.

SQL cấu trúc bao gồm đủ 53 bảng của bản gốc (dbo: 28, Tuan4: 25), khóa chính/ngoại, chỉ mục, ràng buộc/default thực có. Bản này không dùng View/Procedure/Trigger riêng. Tuan4 là lược đồ lịch sử được giữ cấu trúc; bản MVC đang chạy đọc/ghi dbo. Không đưa dữ liệu tài khoản của lược đồ lịch sử vào gói mẫu.

Bộ MAU26 gồm 60 yêu cầu, 114 báo giá, 30 đơn, 16 phiếu nhận, 16 hóa đơn, 8 công nợ và thanh toán minh họa, cùng danh mục/vật tư/NCC liên kết. Có trạng thái nháp, chờ duyệt, từ chối, giao một phần, hàng hỏng, hóa đơn chờ/không hợp lệ và nợ chưa trả hết. Ngày mẫu được dịch theo ngày nhập để thử thao tác tiếp; mã MAU26 giúp nhận diện dữ liệu minh họa. Xem JSON kèm gói để biết số dòng thực tế từng bảng.

## Migrations

Database nộp có đúng 6 migration từ `20261105142037_KhoiTao` đến `20261105144605_ThemChiMucThanhToan`; file C# và snapshot được đặt ở `03_DATABASE/Migrations_Goc`. Hai script SQL đã chứa cấu trúc và lịch sử tương ứng, không cần áp dụng EF lần nữa.

Thư mục `Migrations` trong source còn các migration 7–9 của nhánh mở rộng lịch sử. **Không chạy `dotnet ef database update` vào bản nộp/gốc**: DbContext mở rộng hiện hành có ánh xạ khác. Để tái hiện bản nộp, dùng đúng hai script SQL đã cung cấp. Ứng dụng không tự migrate/seed khi chạy bình thường.

## Cấu hình và chạy source

Giải nén Nhom06_SourceCode.zip, mở thư mục có DAChuyenNganh.csproj trong VS Code. Sao chép `appsettings.Local.example.json` thành `appsettings.Local.json`, sửa kết nối thành:

```json
{
  "ConnectionStrings": {
    "KetNoiMacDinh": "Server=localhost;Database=HotelProcurement_Nhom06;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=False"
  },
  "CoSoDuLieu": { "CheDo": "Goc" }
}
```

Thay Server theo instance thực tế; `TrustServerCertificate=True` dành cho SQL Server thử nghiệm cục bộ. Với server công khai dùng chứng chỉ hợp lệ theo quản trị hosting. Không đưa cấu hình có mật khẩu thật lên Git hay vào hồ sơ nộp.

```powershell
dotnet restore .\DAChuyenNganh.csproj
dotnet build .\DAChuyenNganh.csproj -c Release
dotnet run --project .\DAChuyenNganh.csproj --launch-profile goc
```

Mở **http://localhost:5188**; giữ terminal chạy. Dừng bằng Ctrl+C trước khi build/chạy lại để tránh MSB3027/MSB3021. Xem `Nhom06_TaiKhoanDemo.md` trong 03_DATABASE để thử từng vai trò. Tài khoản demo của bản SQL mới có email khác bảy tài khoản đang có trên máy/hosting.

## Các bước thử chính

1. Nhân viên bộ phận: lập/lưu nháp yêu cầu → gửi duyệt.
2. Người phê duyệt: duyệt/từ chối; dùng mật khẩu website để xác nhận. Không tự duyệt hồ sơ do mình tạo.
3. Thu mua: lập và so sánh báo giá, chọn NCC còn hoạt động/báo giá còn hiệu lực → lập đơn → gửi duyệt.
4. Người phê duyệt: duyệt đơn với xác nhận danh tính.
5. Kho: nhận hàng nhiều đợt; ghi thực nhận/hỏng; giao bù phải có xác nhận. Tính tiến độ theo hàng tốt.
6. Kế toán: tạo hóa đơn → đối chiếu đúng đơn và lượng hàng tốt chưa dùng → ghi nợ duy nhất → thanh toán từng phần. Thử số tiền vượt dư nợ và gửi lặp.
7. Quản lý: lọc báo cáo và xuất Excel/PDF/CSV; tải dự án Power BI.
8. Admin: tạo tài khoản thử → vô hiệu hóa → thử đăng nhập/cookie cũ → kích hoạt lại → đăng nhập mới. Mỗi lần đổi trạng thái có nhật ký; mật khẩu, vai trò và chứng từ cũ được giữ. Admin không tự vô hiệu hóa mình.

Một yêu cầu tối đa một đơn; một đơn có thể nhận nhiều đợt. Chưa hỗ trợ chia một yêu cầu thành nhiều đơn theo nhiều NCC. Giao diện sáng/tối và nhớ vị trí cuộn menu đã có.

## Xác thực, email và Power BI

Xác nhận lại mật khẩu hoạt động không cần PIN/vân tay. Passkey cần HTTPS (hoặc localhost) và thiết bị hỗ trợ; web không thu ảnh khuôn mặt hay lưu mẫu sinh trắc. OTP phát triển dùng thư cục bộ; Gmail thật cần SMTP/mật khẩu ứng dụng cấu hình riêng, chưa có trong file nộp. Đọc docs/PowerBI_Gmail.md. Power BI có dự án tải xuống và dữ liệu xuất/kết nối; cần Power BI Desktop để mở, không khẳng định đã có báo cáo Power BI Service nhúng.

## Kiểm thử và giới hạn kiểm chứng

Lệnh mặc định: `dotnet test .\Tests\ThuMua.Tests.csproj -c Release`. Các ca tự tạo database hoặc thao tác SQL được tắt mặc định và ghi Skip; không coi Skip là đạt. Không bật `THUMUA_CHO_PHEP_TEST_SQL` trên máy có database gốc.

Hai ca mới trong TaiKhoanGocTests kiểm chứng qua HTTP việc khóa/mở lại, CSRF, quyền của cả 7 vai trò, phiên bản cũ, chặn tự khóa, cookie cũ và nhật ký; chỉ dùng tài khoản KT tạm trên môi trường đã được cho phép. Bộ kiểm thử thực tế cũ có kết nối cứng tới database gốc trên máy phát triển; không bật hàng loạt trên database khác khi chưa sửa cấu hình fixture.

Gói SQL được kiểm tra cú pháp và quan hệ dữ liệu xuất. Việc xuất chỉ đọc database gốc. Không tạo thêm database trên máy chủ gốc để thử phục hồi vì yêu cầu giữ nguyên môi trường của chủ máy. Thành viên/thầy có thể thực hiện kiểm tra dựng mới bằng các lệnh ở trên trên máy nộp.

## Hosting và phương án dự phòng

Website tham khảo: https://hotelprocurement.somee.com/. Bản chạy lại cục bộ là phương án tái hiện chính, không phụ thuộc tài khoản Somee hay thời hạn gói miễn phí. File nộp không chứa FTP, SMTP hoặc SQL hosting credentials. Nếu chuyển lên hosting mới: publish Release, cấu hình kết nối riêng và tên miền/origin passkey khớp HTTPS; không đồng bộ dữ liệu demo đè lên hosting hiện tại.
