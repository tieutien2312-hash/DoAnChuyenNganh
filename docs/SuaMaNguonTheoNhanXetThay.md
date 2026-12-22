# Mã nguồn tương thích database gốc — đối chiếu nhận xét tuần 8

## Phạm vi

ASP.NET Core MVC: `Goc/Controllers`, `Goc/Models`, `Goc/Services`, `Views/Goc`; EF Core kết nối SQL Server. Không tạo database, không tự seed/migrate khi khởi động và không đổi schema gốc. Chốt **một yêu cầu mua tối đa một đơn**, đúng hướng xử lý FR09–FR12 trong bản Word tuần 8. Nếu ERD/UML vẫn vẽ một yêu cầu nhiều đơn, nhóm cần sửa phần thiết kế và mô tả giới hạn. Chưa triển khai chia đơn.

## Những trường hợp đã xử lý

| Nhận xét / yêu cầu | Hành vi của bản gốc sau sửa |
| --- | --- |
| R16, R18 — sử dụng báo giá | Chặn lựa chọn/lập đơn khi báo giá chưa có hiệu lực, hết hạn hoặc NCC ngừng hoạt động. Báo giá hết hạn về sau không vô hiệu đơn đã phát hành. |
| Quan hệ yêu cầu–đơn | Khóa yêu cầu trong transaction; hai thao tác lập đơn cùng lúc chỉ lưu một đơn; giữ unique index đang có. |
| R20, R32 — nhận hàng | Ngày nhận không trước ngày đơn; hàng tốt = thực nhận − hỏng. Không có hàng tốt giữ “Đã phê duyệt”; có một phần là giao một phần; đủ hàng tốt mới giao đủ. |
| Giao bù | Khi tổng thực nhận vượt lượng đặt, bắt buộc chọn đúng dòng phiếu hỏng cùng đơn, còn lượng chưa bù, lý do và thông tin NCC xác nhận. Lưu liên kết phiếu gốc, lượng bù, người và thời điểm trong nhật ký; hiển thị ở chi tiết phiếu mới. Đây là chứng cứ giao bù, chưa phải phân hệ trả hàng độc lập. |
| Gửi lại phiếu nhận | Mã biểu mẫu lưu cùng transaction, gửi lại trả phiếu cũ thay vì cộng nhận lần nữa. |
| Hóa đơn sai | Tiếp nhận tổng kê khai riêng với tổng chi tiết để đối chiếu. Hóa đơn chưa ghi nợ được sửa, hủy hoặc thay thế có lý do, phiên bản và lịch sử trước/sau. Bản hủy không được đối chiếu; bản thay thế tham chiếu bản cũ. |
| Một lượng hàng tốt cho nhiều hóa đơn | Lượng khả dụng = hàng tốt đã nhận − lượng của các hóa đơn hợp lệ khác. Khóa theo đơn nên hai đối chiếu đồng thời không dùng chung lượng khả dụng. |
| Công nợ | Chỉ hóa đơn đối chiếu hợp lệ tạo nợ; unique invoice–debt và kiểm tra trong transaction chặn nợ trùng. Sau ghi nợ khóa sửa/hủy/thay thế. Không sửa trực tiếp số nợ để bỏ qua đối chiếu. |
| R24, thanh toán | Không trước ngày hóa đơn, không ngày tương lai, không vượt số dư. Khóa cùng đơn trước đọc số dư. Mỗi biểu mẫu có mã nhận diện; gửi lại không ghi tiền lần nữa kể cả bỏ trống mã ngân hàng. Mã ngân hàng nếu nhập vẫn phải duy nhất. |
| Lỗi lưu | Phiếu, trạng thái, kết quả đối chiếu, công nợ, tiền và nhật ký được lưu nguyên tử. Có điểm gây lỗi chỉ thay qua DI của TestServer để kiểm tra rollback; không có công tắc gây lỗi từ web. |
| Báo cáo | Nhóm NCC theo định danh và mã, tách chờ đối chiếu khỏi không hợp lệ/hủy; chi phí theo ngày hóa đơn, thanh toán theo ngày giao dịch, công nợ là số dư hiện tại tất cả kỳ. Ngày yêu cầu và đơn lọc/hiển thị theo Việt Nam. Excel/PDF/CSV dùng cùng bộ tổng hợp. |
| Phân quyền và xác thực | Giữ 7 vai trò, CSRF, trạng thái tài khoản và cấm tự duyệt. Passkey dùng Fido2.Net 4.0 và bảng Identity có sẵn; yêu cầu xác minh người dùng trên thiết bị, kiểm tra origin/challenge và gắn bằng chứng với đúng chứng từ/phiên/người. Có đăng ký bằng mật khẩu web và gỡ khóa. Không lưu ảnh mặt hoặc vân tay. |
| Laptop không có PIN/vân tay | Người duyệt chọn nhập lại mật khẩu website để xác nhận chứng từ. Identity kiểm tra mật khẩu thật, khóa sau 5 lần sai; bằng chứng có hiệu lực 2 phút, đúng phiên/người/phiên bản chứng từ và dùng một lần. Lịch sử ghi rõ xác nhận lại mật khẩu, không gọi đây là xác thực hai lớp. Không tự động bỏ qua khi passkey không hỗ trợ. |

Hồ sơ giao bù và mã biểu mẫu nằm ở nhật ký ứng dụng hiện có, không thêm cột hay giả định có bảng mở rộng. Các kiểm tra nghiệp vụ nhiều chứng từ được thực hiện trong transaction của ứng dụng, cùng FK, unique, check và rowversion sẵn có trong SQL Server; không khẳng định SQL tự chặn được mọi thao tác sửa tay ngoài ứng dụng.

## Kiểm thử

`HeThongGocThucTeTests`: đăng nhập thật 7 vai trò, phân quyền/CSRF, danh mục, độ chính xác số và toàn quy trình HTTP: yêu cầu → OTP kiểm thử → duyệt → báo giá → đơn → nhận 20 hỏng 2 → giao bù → hóa đơn → đối chiếu → công nợ → trả nhiều đợt → xuất file.

`NhanXetThayGocTests`: các nhánh R16/R18/R20/R24/R32; sai tổng kê khai; lý do/phiên bản sửa hóa đơn; hủy/thay thế; giữ lịch sử; giao bù sai phiếu; ngày thanh toán; nhận/lập đơn/đối chiếu/thanh toán đồng thời; gửi lại cùng biểu mẫu; rollback sau SaveChanges; báo cáo so SQL, trùng tên NCC và múi giờ; đăng ký, xác thực, dùng một lần và gỡ passkey.

Kiểm thử passkey dùng thiết bị giả lập có chữ ký được thư viện FIDO2 thật xác minh. Đây **không phải** kết quả thử Face ID/vân tay trên điện thoại/laptop vật lý. OTP dùng hộp thư thay thế trong TestServer; chưa phải bằng chứng gửi Gmail thật.

`XacNhanMatKhauGocTests` bổ sung duyệt yêu cầu/đơn bằng mật khẩu thật, giữ cách ghi lịch sử, chặn sai vai trò/CSRF/tự duyệt, khóa tài khoản sau 5 lần sai, tài khoản tắt và bằng chứng sai phiên/chứng từ/phiên bản/hết hạn. Tài khoản dùng thử khóa chỉ tạo riêng cho ca test rồi xóa; không khóa hay đổi mật khẩu bảy tài khoản demo đang dùng.

Chủ động chạy trên các chứng từ KT riêng trong bản dữ liệu học tập, sau khi cấu hình SQL Server của nhóm và đặt `THUMUA_MATKHAU_TEST` trong phiên terminal riêng:

```powershell
$env:THUMUA_KIEM_THU_TREN_MAU='1'
$env:THUMUA_KIEM_TRA_DOC_DB_GOC='1'
dotnet test .\Tests\ThuMua.Tests.csproj --logger trx
```

Không bật `THUMUA_CHO_PHEP_TEST_SQL`: những ca cũ của bản mở rộng tạo DB thử riêng, không thuộc chứng cứ chạy trên schema gốc. Không coi ca bỏ qua là đạt. Kết quả chạy và dữ liệu lấy từ SQL lưu cục bộ, không đưa vào Git.

## Trước khi ghi kết luận báo cáo

- Đồng bộ ERD/UML/phụ thuộc hàm/RBTV với giới hạn một yêu cầu–một đơn, một hóa đơn–tối đa một nợ và cách lưu giao bù/passkey ở bản gốc. Không dùng số bảng/cột của bản mở rộng để mô tả bản đang chạy.
- Ngưỡng tiền duyệt, nếu nhóm muốn áp dụng, cần có quy tắc và ma trận thẩm quyền được chốt; hiện phân quyền theo vai trò và phân tách người lập/người duyệt, chưa tự đặt ngưỡng tiền.
- Gửi Gmail thật cần SMTP và email nhận thật của người duyệt; địa chỉ demo không được dùng làm người nhận SMTP. Cấu hình bí mật chỉ nằm trên máy/hosting, không vào Git.
- Trên HTTPS, người dùng đăng ký passkey bằng thiết bị đã bật khóa màn hình. PIN, vân tay hay Face ID phụ thuộc thiết bị. Cần thử thủ công trên máy/điện thoại dự định trình bày.
- Power BI có bộ dự án và dữ liệu xuất từ nghiệp vụ; nhúng dashboard trực tuyến cần báo cáo/workspace và quyền Power BI riêng. Không gọi Power BI là AI.
- Khảo sát người dùng thật, đo hiệu quả và hoàn thiện Chương 5/6/kết luận cần chứng cứ riêng; kết quả kiểm thử phần mềm không thay cho các phần này.
