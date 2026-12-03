# Quản lý thu mua vật tư khách sạn

Ứng dụng ASP.NET Core MVC (.NET 8), EF Core/Identity 8.0.19 và SQL Server. Các chức năng bám theo FR01–FR21: yêu cầu → phê duyệt → báo giá → đơn đặt hàng → tiếp nhận → hóa đơn → đối chiếu → công nợ → thanh toán.

## Chạy bản kiểm thử

Cần SDK build được net8.0 và SQL Server LocalDB. Mở thư mục này bằng VS Code.

```powershell
dotnet restore .\DAChuyenNganh.csproj
if (!(Test-Path .\appsettings.Development.json)) { Copy-Item .\appsettings.Development.example.json .\appsettings.Development.json }
dotnet run --project .\DAChuyenNganh.csproj --launch-profile kiemthu -- --tao-du-lieu-kiem-thu=true
dotnet run --project .\DAChuyenNganh.csproj --launch-profile kiemthu
```

Nếu có cấu hình Development riêng, kiểm tra trước khi sao chép đè. Website ở http://localhost:5176. Profile `kiemthu` ưu tiên CSDL riêng `ThuMuaKhachSan_KiemThu`, tránh kết nối SQL cũ trong User Secrets. Seeder chỉ chạy trong Development với tên CSDL chứa `KiemThu`; migration, thêm dữ liệu còn thiếu và thoát; không xóa hoặc đặt lại giao dịch đã thử.

VS Code có cấu hình F5 **Thu mua khách sạn - dữ liệu kiểm thử**. Đóng bản đang giữ cổng 5176 trước khi khởi chạy thêm một bản.

## Tài khoản demo

Mật khẩu chung: `ThuMua@Test2026!`. Các địa chỉ .test là dữ liệu giả dành riêng cho thử nghiệm.

| Email | Vai trò |
| --- | --- |
| admin@khachsan.test | Quản trị viên |
| nhanvien@khachsan.test | Nhân viên bộ phận |
| pheduyet@khachsan.test | Người phê duyệt |
| thumua@khachsan.test | Nhân viên thu mua |
| kho@khachsan.test | Nhân viên kho |
| ketoan@khachsan.test | Kế toán |
| quanly@khachsan.test | Quản lý khách sạn |

Quản trị không duyệt, nhập kho hoặc thanh toán thay vai trò nghiệp vụ. Các số liệu và chứng từ mẫu được mô tả trong [tài liệu kiểm thử](docs/KIEM_THU.html).

## Xác thực phê duyệt

Hai bước duyệt yêu cầu và đơn đặt hàng đều cần Windows Hello/passkey hoặc OTP email. Server kiểm tra quyền, trạng thái, chữ ký WebAuthn hoặc OTP và bằng chứng dùng một lần gắn với người dùng, phiên, nội dung chứng từ. Thay đổi nội dung yêu cầu xác thực lại. Ghi trạng thái và lịch sử trong transaction.

Passkey dùng Fido2.AspNet 4.0.0, yêu cầu user verification. Vân tay, Face ID hoặc mã mở khóa do thiết bị quyết định. Bảng `ThietBiXacThuc` chỉ lưu credential ID, khóa công khai, bộ đếm; không lưu mẫu sinh trắc. Đăng ký cần nhập lại **mật khẩu tài khoản web** rồi xác minh trên thiết bị.

Máy tính chưa có Windows Hello vẫn được chọn điện thoại hoặc thiết bị khác khi trình duyệt hỗ trợ. Để thử trên điện thoại thật, cần bật khóa màn hình/passkey và truy cập qua HTTPS hợp lệ; HTTP bằng IP Wi-Fi chỉ dùng thử giao diện/OTP. Xem [hướng dẫn điện thoại và HTTPS](docs/HUONG_DAN_SINH_TRAC_DIEN_THOAI.html), profile `dien-thoai-giao-dien` và `appsettings.Production.example.json`. Credential gắn với RP/domain; passkey localhost không tự dùng được trên tên miền mới. Chưa có kết quả thử cảm biến điện thoại thật.

Cấu hình mẫu dùng **PickupDirectory**: thư OTP được ghi vào `.local/mail/*.eml`, nằm ngoài wwwroot và không phục vụ qua HTTP. Đây chưa phải Gmail chuyển phát thật. Hướng dẫn cấu hình SMTP/Gmail bằng User Secrets và các mục cần thử phần cứng nằm trong [KIEM_THU.html](docs/KIEM_THU.html). Khi đổi host/port, cập nhật `Passkey:Domain` và `Passkey:Origins`; triển khai thực tế cần HTTPS.

OTP 6 số hết hạn sau 5 phút, tối đa 5 lần sai. Tối đa 3 lần gửi/5 phút, cách ít nhất 30 giây. Bằng chứng sau xác minh có hạn 2 phút và dùng một lần. Phiên xác thực lưu trong bộ nhớ một tiến trình; nhiều máy chủ cần kho dùng chung với thao tác tiêu thụ nguyên tử.

## Kiểm thử và tài liệu

```powershell
dotnet test .\Tests\ThuMua.Tests.csproj --logger "trx;LogFileName=kiem-thu.trx" --results-directory .\TestResults
node --test --test-reporter=junit --test-reporter-destination=TestResults/TrinhDuyet.xml Tests/approval-browser.test.cjs
```

Fixture tạo CSDL `ThuMua_KiemThu_Auto_<guid>` riêng với SQL LocalDB thật. Sau khi chạy chỉ xóa đúng CSDL do fixture tạo; không dùng CSDL demo đang mở. Đồng hồ và hộp thư được thay thế để kiểm tra hạn dùng mà không chờ nhiều phút hoặc gửi thư thật. Thiết bị ảo ký ES256 đi qua bộ kiểm tra WebAuthn thật của server; Windows Hello trên phần cứng và Gmail thật cần thử riêng.

Lần bàn giao ngày 04/12/2026: **107/107 ca .NET đạt** (16 đơn vị, 91 tích hợp) và **5/5 ca JavaScript đạt**. Có luồng qua 7 vai trò, báo cáo so 10 chỉ số và nhóm tháng/nhà cung cấp với SQL độc lập ở 4 kỳ, ràng buộc SQL, rollback, rowversion và script tạo CSDL chạy lại. Thiết bị passkey ảo kiểm tra chữ ký thật; Node VM mô phỏng logic trình duyệt. Đây không phải tỷ lệ bao phủ mã nguồn hoặc nghiệm thu phần cứng thật.

- [Chương kiểm thử Word](docs/Chuong_4_Kiem_thu_he_thong.docx)
- [Dữ liệu, cấu hình và kết quả](docs/KIEM_THU.html)
- [Đối chiếu FR, use case, code và bảng dữ liệu](docs/DOI_CHIEU_THIET_KE.html)
- [112 ca kiểm thử CSV](docs/CaKiemThu.csv)
- [Tình huống dữ liệu mẫu](docs/DuLieuTheoChucNang.csv)
- [TRX thực chạy](docs/MinhChung/KetQuaTuDong.trx)
- [JUnit logic trình duyệt](docs/MinhChung/TrinhDuyet.xml)
- [Đối chiếu báo cáo với SQL và số thực tế](docs/DOI_CHIEU_BAO_CAO_SQL.html)
- [Hồ sơ đối chiếu các bước trong tài liệu của thầy](docs/HO_SO_NGHIEM_THU.html)
- [Ma trận BR/NFR → FR → code → ca kiểm thử](docs/MaTranYeuCauQuyTacKiemThu.csv)
- [Từ điển dữ liệu từ schema thật](docs/ThietKe/TuDienDuLieu.html)
- [Ảnh ERD](docs/ThietKe/ERDTrienKhai.svg), [lớp dữ liệu miền](docs/ThietKe/SoDoLopMien.svg), [use case](docs/ThietKe/UseCaseTheoVaiTro.svg), [activity](docs/ThietKe/ActivityThuMua.svg), [sequence duyệt](docs/ThietKe/SequenceXacThucPheDuyet.svg). Nguồn `.puml` cùng tên để sửa; [ERD Mermaid](docs/LienKetBangThucTe.mmd) cũng được xuất từ FK.
- [Phiếu thử người dùng để ghi thời gian và nhận xét](docs/PhieuThuNghiemNguoiDung.csv)
- [Nguồn tham khảo để đưa vào báo cáo](docs/TaiLieuThamKhao.txt)

Xuất lại tài liệu từ TRX, JUnit và JSON thực chạy bằng `tools/xuat_tai_lieu_kiem_thu.py` với Python có python-docx. Chương Word là tệp riêng, không sửa báo cáo gốc. Nhóm ghép sơ đồ vào báo cáo cuối, thống nhất UC06 đang trùng hai nội dung và phần hóa đơn lặp ở UC08/UC13. Khảo sát AS-IS/TO-BE, KPI vận hành, đánh giá người dùng, Gmail và sinh trắc phần cứng thật cần bằng chứng thực tế; hồ sơ không ghi giả các kết quả này.

Ảnh UML xuất bằng [PlantUML chính thức](https://plantuml.com/command-line), ví dụ `java -jar plantuml.jar -Playout=smetana -charset UTF-8 -tsvg "docs/ThietKe/*.puml"`. ERD chỉ hiện cột PK/FK cho dễ đọc; từ điển dữ liệu giữ toàn bộ cột và ràng buộc. Bội số SQL thể hiện giới hạn vật lý; điều kiện nghiệp vụ bắt buộc có dòng chi tiết được kiểm tra thêm ở controller/transaction.

Giao diện dùng tông kem/xanh nhạt, ảnh phòng thật có ghi [nguồn và tác giả](wwwroot/images/NGUON_ANH.txt); có bố cục điện thoại và chế độ tối.

## Ràng buộc nghiệp vụ

- Chỉ yêu cầu đã duyệt, báo giá được chọn còn hạn và nhà cung cấp hoạt động mới lập đơn; mỗi yêu cầu tối đa một đơn.
- Chỉ người tạo sửa yêu cầu nháp. Từ chối cần lý do. Chứng từ lịch sử không xóa cứng.
- Đơn đã duyệt mới nhận; nhận nhiều đợt không vượt lượng đặt. Hàng hỏng được ghi riêng và loại khỏi lượng đối chiếu.
- Đơn, hàng đạt chất lượng và hóa đơn phải khớp để tạo công nợ. Phiên bản này chưa có duyệt ngoại lệ.
- Mỗi hóa đơn tối đa một công nợ. Số đã trả cộng từ giao dịch; thanh toán dương, không vượt số dư.
- Transaction, rowversion, chỉ mục duy nhất và khóa ngoại bảo vệ chuỗi dữ liệu. Quan hệ thực tế nằm trong `Data/QuanLyThuMuaDbContext.cs` và migration.
- Chi phí và thanh toán theo ngày chứng từ trong kỳ; công nợ/chờ đối chiếu phản ánh hiện tại mọi kỳ. Hóa đơn sai không tính vào số chờ. Nhà cung cấp trùng tên vẫn tách bằng ID/mã.

## Môi trường khác

Đặt `ConnectionStrings:KetNoiMacDinh` riêng, chạy `dotnet ef database update` vào đúng CSDL dự định. Ứng dụng chạy thông thường không tự migration. Quản trị đầu tiên có thể cấp qua cấu hình riêng `KhoiTaoQuanTri:Email` và `KhoiTaoQuanTri:MatKhau`; không tự nâng quyền tài khoản hiện hữu. Không dùng mật khẩu demo cho triển khai thật.

Có thể dùng [script SQL idempotent](sql/TaoCoSoDuLieu.sql) trên CSDL đã chọn thay cho `dotnet ef database update`. Script chỉ tạo/cập nhật schema, không chứa dữ liệu tài khoản demo; dữ liệu demo do seeder riêng tạo trong Development. [SQL đối chiếu báo cáo](sql/DoiChieuBaoCao.sql) chạy ở cùng CSDL và kỳ ngày với ứng dụng.
