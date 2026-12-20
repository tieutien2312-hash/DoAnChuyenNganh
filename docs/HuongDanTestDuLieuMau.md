# Kiểm thử Tiên Quý trên database của nhóm

Mốc hoàn thiện 19/12/2026. Đối chiếu phạm vi trong báo cáo tuần 8: quản lý thu mua từ yêu cầu đến nhận hàng, đối chiếu hóa đơn, công nợ và ghi nhận thanh toán. Đây là ASP.NET Core MVC với EF Core/Identity và SQL Server. Không mở rộng schema của nhóm.

## Mở chương trình

SQL Server đúng instance cần đang Running. Mở terminal ở thư mục chứa DAChuyenNganh.csproj, dừng bản web cũ bằng Ctrl+C nếu đang chạy rồi dùng:

```powershell
dotnet restore
dotnet run --launch-profile goc
```

Mở http://localhost:5188. appsettings.Local.json chứa kết nối riêng của từng máy, không đưa Git. Database hiện tại là ThuMuaVatTuKhachSan, 53 bảng, 6 migrations. Không cần lệnh migration để chạy bản này.

## Bảy vai trò đã hoạt động

Mật khẩu kiểm thử được cung cấp riêng cho nhóm; source không chứa mật khẩu chung. Đăng xuất rồi đăng nhập lại để chuyển vai trò.

| Email | Vai trò | Ví dụ thao tác |
|---|---|---|
| admin1@gmail.com | Quản trị viên | Xem các màn hình, quản lý danh mục và tài khoản; dùng người phê duyệt để thử bước duyệt |
| nhanvien1@gmail.com | Nhân viên bộ phận | Mở yêu cầu nháp, sửa vật tư/số lượng và gửi duyệt; xem yêu cầu của mình |
| pheduyet1@gmail.com | Người phê duyệt | Duyệt hoặc từ chối yêu cầu/đơn hàng, xác thực OTP trước khi duyệt |
| thumua1@gmail.com | Nhân viên thu mua | Xem yêu cầu đã duyệt, nhập/so sánh/chọn báo giá, lập hoặc gửi đơn duyệt |
| kho1@gmail.com | Nhân viên kho | Xem đơn đã duyệt, ghi nhận hàng nhận, hàng hỏng và đợt giao tiếp theo |
| ketoan1@gmail.com | Kế toán | Nhập hóa đơn, đối chiếu, xem công nợ, ghi nhận thanh toán và xuất báo cáo |
| quanly1@gmail.com | Quản lý khách sạn | Theo dõi tổng quan, chi phí/công nợ và xuất báo cáo |

Bốn tài khoản thu mua, kho, kế toán và quản lý được bật lại theo xác nhận của người dùng; quyền vai trò được giữ. Việc bật và đổi mật khẩu không tự lặp lại khi khởi động web.

## Chọn dữ liệu có thể làm tiếp ngay

Bộ MAU26 gồm 8 bộ phận, 8 nhóm, 48 vật tư, 12 nhà cung cấp, 60 yêu cầu, 114 báo giá, 30 đơn, 16 phiếu nhập, 16 hóa đơn, 8 công nợ và 8 giao dịch mẫu. Tên nhà cung cấp/địa chỉ/lịch sử đã duyệt là minh họa. Các bản ghi gốc được giữ; mã KT26 là hồ sơ tạo trong kiểm thử. Số tổng trong giao diện có thể lớn hơn bộ MAU26.

| Màn hình / mã mẫu | Có sẵn | Thao tác tiếp |
|---|---|---|
| Yêu cầu MAU26-YC-001 đến 008 | 8 bản nháp | Nhân viên sửa và gửi duyệt |
| Yêu cầu MAU26-YC-009 đến 018 | 10 chờ duyệt | Người duyệt mở chi tiết, xác thực rồi duyệt; có thể từ chối kèm lý do |
| Yêu cầu MAU26-YC-019 đến 022 | 4 bị từ chối | Xem lý do và lịch sử |
| Yêu cầu MAU26-YC-023 đến 060 | 38 đã duyệt, mỗi yêu cầu có 3 báo giá | Thu mua xem bảng so sánh và nguồn báo giá |
| Yêu cầu MAU26-YC-053 đến 060 | 8 yêu cầu có báo giá, chưa lập đơn | Thu mua chọn báo giá còn hạn rồi lập đơn |
| Đơn MAU26-DDH-001 đến 004 | 4 bản nháp | Thu mua bấm Gửi duyệt |
| Đơn MAU26-DDH-005 đến 008 | 4 chờ duyệt | Người duyệt xác thực rồi duyệt |
| Đơn MAU26-DDH-009 đến 010 | 2 từ chối | Xem lý do/lịch sử |
| Đơn MAU26-DDH-011 đến 014 | 4 đã duyệt, chưa nhận | Kho lập phiếu nhận |
| Đơn MAU26-DDH-015 đến 018 | 4 giao một phần, có hàng hỏng | Kho nhận phần còn thiếu; giao bù phải ghi rõ lý do khi vượt lượng nhận vật lý ban đầu |
| Đơn MAU26-DDH-019 đến 030 | 12 đã nhận đủ | Xem liên kết phiếu nhập/hóa đơn; không nhập vượt lượng hàng tốt đã đặt |
| Hóa đơn MAU26-HD-001 đến 016 | 8 hợp lệ, 3 chờ đối chiếu, 5 không hợp lệ | Kế toán xem chênh lệch; chứng từ sai không được tạo công nợ |
| Công nợ / Thanh toán | Có khoản trả một phần, trả đủ và quá hạn | Chọn khoản còn dư để trả tiếp; xem lịch sử giao dịch |
| Báo cáo | Có phát sinh nhiều tháng | Lọc ngày/NCC/bộ phận/nhóm, tải Excel/PDF/CSV |

Trạng thái sẽ thay đổi khi bạn thao tác. Các mã trên mô tả thời điểm tạo mẫu. Báo giá có thời hạn; nếu kiểm tra vào ngày sau khi hết hạn, nhập báo giá mới còn hiệu lực.

## Một kịch bản xuyên suốt để trình bày

1. Nhân viên tạo yêu cầu 20 khăn tắm, ngày cần hàng hợp lệ, gửi duyệt.
2. Người phê duyệt mở chứng từ, lấy OTP và duyệt.
3. Thu mua thêm báo giá 100.000 đồng/chiếc, tổng 2.000.000 đồng; chọn báo giá kèm lý do và lập đơn.
4. Người phê duyệt xác thực lần nữa cho đơn hàng.
5. Kho nhận thực tế 20 chiếc, trong đó 2 hỏng. Hàng tốt = 18, đơn vẫn giao một phần.
6. Kế toán nhập hóa đơn 20 chiếc. Đối chiếu phải không hợp lệ, không sinh công nợ vì chỉ có 18 hàng tốt.
7. Kho nhận thêm 2 chiếc tốt, ghi rõ nhà cung cấp giao bù 2 chiếc hỏng, không phát sinh tiền bổ sung. Tổng hàng tốt thành 20.
8. Kế toán nhập hóa đơn điều chỉnh/thay thế với số hóa đơn riêng và đối chiếu lại. Hóa đơn hợp lệ tạo đúng một công nợ 2.000.000 đồng; hóa đơn sai cũ giữ lại lịch sử.
9. Ghi nhận trả 1.200.000 đồng rồi 800.000 đồng; dư nợ về 0. Thử trả vượt hoặc gửi lại thao tác hoàn tất phải bị chặn.
10. Quản lý mở báo cáo và tải Excel/PDF; đối chiếu số liệu với SQL.

Kịch bản HTTP tự động đã thực hiện các bước tương ứng, kèm trường hợp sai và kiểm tra kết quả trực tiếp trên SQL. ID hồ sơ mới nhất nằm trong MinhChungHoanThienGoc/LuongGocThucTe.json. Đây là mô phỏng nghiệp vụ, không có chuyển tiền ngân hàng thật.

## Xác thực và giới hạn kiểm chứng

Trên máy phát triển, Email.Mode=PickupDirectory lưu thư OTP ở .local/mail. Mở thư mới nhất gửi cho pheduyet1@gmail.com để lấy mã. Nếu chưa có cấu hình cục bộ, đặt Email.Mode và Email.From phù hợp trong appsettings.Development.json. Không đưa thư OTP hay cấu hình bí mật lên Git. Thư thử trong TestServer được thay bằng hộp thư giả lập; phép kiểm này xác nhận xử lý mã, phiên, sai mã và chống dùng lại, chưa xác nhận giao thư qua Gmail thật.

Bản tương thích schema gốc đang dùng OTP; sinh trắc học/Windows Hello chưa có trong bản này. Giao bù lưu ghi chú và số lượng trên các cột hiện có, chưa có biên bản đổi/trả hay quy trình duyệt giao bù riêng. Phần thanh toán là ghi nhận kế toán, không tích hợp ngân hàng; hóa đơn là chứng từ nội bộ, không phát hành hóa đơn điện tử thuế.

Excel là file .xlsx thật với 5 sheet (TongQuan, ChiPhiThang, NhaCungCap, BoPhan, NhomVatTu); PDF có font tiếng Việt và phân trang; CSV có BOM. Bản bổ sung có dự án Power BI PBIP gồm 3 trang, 12 thẻ/biểu đồ và 6 bảng đọc SQL, tải tại Báo cáo → Phân tích với Power BI. Các file đã được kiểm tra schema và truy vấn SQL; vẫn cần mở/Refresh trong Desktop trước khi nghiệm thu và chưa có dashboard được publish. Cách cấu hình Gmail thật và Power BI tại [hướng dẫn bổ sung](PowerBI_Gmail.md).

Chi phí kỳ lấy theo ngày hóa đơn hợp lệ, thanh toán kỳ theo ngày giao dịch, công nợ hiện tại lấy tất cả kỳ. Bộ lọc nhóm vật tư áp dụng phần phân tích chi phí, không phân bổ giả định khoản thanh toán/công nợ cho từng nhóm.

## Chạy lại kiểm thử có ghi dữ liệu mẫu

Chỉ bật các biến sau khi chủ động muốn tạo thêm hồ sơ KT26 trên database hiện có. Mật khẩu nhập qua Read-Host, không ghi vào script/Git:

```powershell
$env:THUMUA_KIEM_THU_TREN_MAU='1'
$env:THUMUA_KIEM_TRA_DOC_DB_GOC='1'
$env:THUMUA_MATKHAU_TEST=Read-Host 'Mật khẩu tài khoản kiểm thử' -MaskInput
dotnet test .\Tests\ThuMua.Tests.csproj -c Release --filter 'FullyQualifiedName~HeThongGocThucTeTests|FullyQualifiedName~DatabaseGocChiDocTests|FullyQualifiedName~XuatBaoCaoTests|FullyQualifiedName~LoiKetNoiTests|FullyQualifiedName~PhienXacThucTests'
Remove-Item Env:THUMUA_MATKHAU_TEST,Env:THUMUA_KIEM_THU_TREN_MAU,Env:THUMUA_KIEM_TRA_DOC_DB_GOC
```

Dùng PowerShell 7 cho -MaskInput. Các ca này không tạo/xóa database hay chạy migration; có chèn hồ sơ KT26 và cập nhật trạng thái của chính hồ sơ kiểm thử. Mặc định chúng bị bỏ qua. Không bật THUMUA_CHO_PHEP_TEST_SQL trên máy này vì bộ cũ dành cho môi trường tạo DB riêng.

SQL chỉ đọc để đối soát: sql/DoiSoatDuLieuMauGoc.sql. Kết quả và ảnh/báo cáo lấy từ database được lưu cục bộ ở docs/MinhChungHoanThienGoc, không tự đưa lên Git. Source các ca kiểm thử có trong Tests. Không dùng hồ sơ 153 ca của bản mở rộng làm bằng chứng cho bản gốc. Chưa có thử nghiệm trên khách sạn thật, đo hiệu quả người dùng hoặc xác nhận tất cả tổ hợp thao tác trên mọi thiết bị.
