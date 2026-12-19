# Kiểm thử Tiên Quý và mức độ đã kiểm chứng

> Bản hiện hành đã chuyển về database gốc theo yêu cầu 19/12/2026. Các DB thử được nhắc bên dưới đã bị xóa. Mốc 153/22 ca thuộc bản mở rộng cũ; không dùng để khẳng định bản tương thích gốc đã qua toàn bộ các thao tác ghi đó. Xem [kết quả hiện hành](KhacPhucDatabaseGoc.md).

**Cập nhật giao diện sau mốc 153 ca:** đã chỉnh CSS/Razor, build 0 lỗi/0 cảnh báo và chạy lại 22/22 ca mở trang/đăng nhập đạt; xem [đợt giao diện](GiaoDienMoi.md). Bộ 153 bên dưới là mốc trước thay đổi giao diện này. Nghiệp vụ/controller/schema không thay đổi trong đợt giao diện.

## Kết quả thực chạy ngày 17 tháng 12 năm 2026

Lượt nghiệm thu toàn bộ cuối: **153/153 ca đạt, 0 thất bại, 0 bỏ qua**, bắt đầu **22:53:38**, kết thúc **22:54:42**, giờ Việt Nam. Dùng xUnit, ASP.NET TestServer và **SQL Server localhost thật**, không thay bằng mock/SQLite. Source đã build 0 lỗi/0 cảnh báo. Số 16 ca đơn vị xác thực nằm trong tổng 153, không cộng thêm thành các ca khác.

Minh chứng chính: `MinhChungTienQuy/KetQuaTuDong_153.trx`, `DanhSachTest_DaChay.csv`, `TomTatTuDong.json`, `T08-doclap.json`, `T11-thoigian-http.json`, `LamTronSQL.json`. Mỗi fixture kiểm tra tên DB GUID riêng trước migration và giữ DB để mở SSMS; không chạy trên DB chính.

Trong quá trình kiểm thử đã phát hiện và sửa lỗi đọc quan hệ vật tư khi sửa hóa đơn, lỗi dịch LINQ tổng hợp công nợ và sai precision/scale của tham số trong chính phép kiểm SQL làm tròn. Các ca đích đã chạy lại đạt, sau đó chạy toàn bộ 153 ca đạt. Hạn mức xét duyệt thực thi từng tạm chặn một lượt; đã chạy lại thành công sau khi hệ thống khôi phục. Không dùng kết quả build để thay cho test SQL.

Chạy lại từ terminal PowerShell:

```powershell
Set-Location -LiteralPath 'D:\Đồ Án Chuyên Ngành\DoAnChuyenNganh'
dotnet test .\Tests\ThuMua.Tests.csproj --logger 'trx;LogFileName=tienquy-toanbo.trx' --results-directory .\TestResults --verbosity minimal
```

Không cần reset DB hoặc đổi mật khẩu. Các ca là dữ liệu mô phỏng độc lập; 153 ca đạt không đồng nghĩa đã khảo sát doanh nghiệp, thử trên mọi thiết bị hoặc đối chiếu đủ bảng 35 quy tắc còn thiếu.

## Ma trận T01 đến T11

| Ca | Điều kiện và đầu vào | Bước / mong đợi | Thực tế đã quan sát | Trạng thái |
| --- | --- | --- | --- | --- |
| T01 | Nhân viên, yêu cầu 20 khăn, hai giá 96.000/100.000; cùng chuỗi FK | Bảy vai trò; duyệt, chọn có lý do, đơn 2 triệu; nhận 8+12; một nợ; trả 1,2 triệu rồi 800.000 | Test HTTP xuyên suốt đạt; kiểm trạng thái sau hai đợt, FK, hai lần trả và lịch sử | Đạt ở lượt cuối 153 |
| T02 | Đơn 20, nhận 20 hỏng 2, hóa đơn 20 | 18 tốt/thiếu 2; không nợ; nhận thường thêm bị chặn; căn cứ 2; bù 3/dùng lại bị chặn; bù 2 và chủ động đối chiếu lại | Test service + SQL đạt; giữ kết quả sai trước và kết quả đúng sau | Đạt, gồm bù vẫn hỏng, căn cứ mới và gửi lại nonce biên bản |
| T03 | Tốt 18; hóa đơn 10,9,8; đơn hai dòng | 10 đạt; 9 không đạt; 8 đạt; chưa đủ mọi dòng không giao đủ; sai giá ±10.000 không bù trừ | Đối chiếu từng dòng và số nợ đúng, test SQL đạt | Đạt ở lượt cuối 153 |
| T04 | Sở hữu/trạng thái/phiếu hủy/từ chối | Sai lượng, sai chủ, lý do trống, duyệt/gửi lặp bị chặn; đơn từ chối sửa phiên bản cùng ID | Test quyền/CSRF/hủy và phiên bản đơn đạt | Đạt các biến thể đã nêu: ngày/lý do/dòng trùng, vật tư/nhóm ngừng, lẻ chiếc, sở hữu và tự duyệt |
| T05 | Yêu cầu chưa duyệt, báo giá hết hạn, nhận vượt | Không lập đơn trước duyệt, không chọn hết hạn, không nhận vượt | Các test nhận sai miền, nguồn giá, hiệu lực tương lai/hết hạn, NCC ngừng và thiếu/vượt lượng đã chạy đạt | Đạt các biến thể liệt kê trong TRX |
| T06 | Hóa đơn sai, sửa từ 20 xuống 18, hóa đơn thay thế, dòng sai đơn | Giữ lịch sử; chốt nợ khóa sửa/hủy; gốc thay thế giữ FK; SQL trigger từ chối dòng sai cha | Test HTTP sửa/thay thế và trigger SQL đạt; lịch sử sai vẫn còn | Đạt, gồm sửa/hủy/thay thế và hóa đơn có nợ bị khóa |
| T07 | Hai người cùng trả 600.000 khi còn 800.000; nhận đồng thời; hai hóa đơn 12 dùng chung tốt 20 | Một khoản 600.000 ghi, còn 200.000; không nhận/dùng tốt vượt; nonce không nhân đôi | Ba tranh chấp SQL và gửi lại nhận/trả đạt | Đạt, gồm tạo đơn/duyệt đồng thời, tiền 0/âm/vượt, ngày sai, mã trùng và sau tất toán |
| T08 | DB độc lập: nợ trước 800.000, hóa đơn kỳ này 2 triệu, trả kỳ này 1,2 triệu; NCC trùng tên và HD chờ/sai/hủy | Chi phí 2.000.000; trả 1.200.000; nợ hiện tại 1.600.000; SQL khớp; loại sai/chờ/hủy | Kết quả JSON ghi đúng ba con số, SQL độc lập khớp; report khác kỳ/biên ngày/nhóm NCC cũng đạt | Đạt; không nhầm với tổng demo chính nhiều kỳ |
| T09 | Anonymous, sai quyền, CSRF, IDOR, passkey sai origin/UV, quản lý chỉ đọc | Không ghi ngoài quyền; bằng chứng không dùng sai tài liệu/phiên; khóa phải mất phiên | Các test quyền/xác thực, quản lý chỉ đọc, thu hồi role và khóa phiên đang mở đã chạy đạt | Đạt tự động và đăng nhập bảy vai trò trên UI; phần cứng sinh trắc chưa thử |
| T10 | Ném lỗi sau tạo nợ hoặc sau payment trước audit qua DI trong test | Không bản ghi dở, không audit thành công giả; thử lại ghi một lần | Hai điểm rollback đã chạy trên SQL thật, retry hợp lệ đúng một bản ghi | Đạt ở lượt cuối 153 |
| T11 | GET có đăng nhập; tìm mã; CSV; viewport 1440,1366,1024,390 | Trang mở, quyền đúng, CSV có BOM/chống công thức, không tràn toàn trang; đo dưới 3s trong tải thử | Test HTTP/CSV và 18 menu quản trị đã mở; có ảnh dashboard, so sánh, đối chiếu và bảy vai trò. CSV lọc NCC được tải thật | Đạt các phép kiểm được ghi; chưa thử Chrome/Edge riêng hoặc điện thoại vật lý |

Chi tiết tên từng test, thời gian và outcome lấy nguyên từ TRX tại `DanhSachTest_DaChay.csv`. Các test “MOBILE_PASSKEY” kiểm chữ ký/HTTPS/origin trong môi trường kiểm thử; tên test không có nghĩa đã đặt ngón tay lên điện thoại thật.

## Giao diện và dữ liệu minh họa

Dashboard đã thử 1440×900, 1366×768, 1024×768, 390×844 bằng Chromium trong trình duyệt nhúng. DOM lần lượt có scrollWidth 1425/1351/1009/375, không vượt chiều rộng viewport. Bảng/biểu đồ có vùng cuộn riêng. Đã thử tìm `TQ-YC-SOSANH`, mở yêu cầu → báo giá, đăng nhập thu mua, chọn `TQ-BG-2` và lưu lý do/người/thời điểm thật vào DB demo. Hình mẫu người dùng không được tính là ảnh kiểm thử.

Ảnh ở `MinhChungTienQuy`, không chụp mật khẩu/OTP. Ảnh `docs/MinhChung` cũ là hồ sơ 04/12, không đưa làm bằng chứng mới. Chỉ có session Chromium nhúng được kết nối, chưa kết luận tương thích native Chrome/Edge khi chưa có kiểm tra riêng, cũng chưa có buổi thử trên điện thoại vật lý.

## Hiệu năng đã đo

Máy `LAPTOP-2M0DQDG7`; SQL Server localhost; fixture đo có 32 đơn tại thời điểm chạy. Tải **một người dùng tuần tự**, một lượt làm nóng và 15 phép đo mỗi route. Đơn vị ms, p95 dùng nearest rank với n=15 nên trùng mẫu lớn nhất. Số dưới đây là TestServer + SQL, không gồm mạng Internet, thời gian render trình duyệt hoặc thời gian con người:

| Thao tác | Trung vị | p95 |
| --- | ---: | ---: |
| Dashboard | 121,8389 | 206,8081 |
| Danh sách đơn trang 1 | 11,0043 | 17,186 |
| Tra cứu mã KT | 13,1889 | 16,7152 |

Nguồn `T11-thoigian-http.json`, lấy từ lượt nghiệm thu cuối. Không suy rộng thành thử tải nhiều người dùng hay phần trăm tiết kiệm thời gian cho khách sạn. Chưa đo riêng thao tác ghi trong cùng bộ thời gian và chưa có đánh giá người dùng thật.

## Sao lưu, dữ liệu và bí mật

Đã COPY_ONLY/CHECKSUM + VERIFYONLY rồi restore sang DB mới có 20 yêu cầu; xem `database/README.md`. DB chính chỉ dùng truy vấn đọc xác minh, không chạy migration/xóa/reset. DB thử được giữ cho SSMS đối soát. Mật khẩu seed đã bỏ khỏi các file văn bản theo dõi; nguồn lấy từ cấu hình riêng. Không đóng gói User Secrets, hộp email, `.git`, bin/obj hoặc backup.

## Phần cần kiểm chứng thêm trước sử dụng thực tế

Đã chạy đủ 153 ca và mở bản build mới để rà giao diện. Trước bảo vệ còn cần: thử bản in/PDF bằng trình duyệt sẽ dùng và Chrome/Edge riêng; ghép lại AC/UC và đủ 35 quy tắc nguồn; có người dùng thử nếu muốn đánh giá khả dụng; thử sinh trắc thật và SMTP thật nếu trình bày chúng như chức năng đã vận hành trên thiết bị thật. Không cần thêm chatbot để thay cho các phần kiểm chứng này.

Tài liệu kỹ thuật đã kiểm tra: Microsoft, “Using Transactions”, https://learn.microsoft.com/en-us/ef/core/saving/transactions; MDN, “Web Authentication API”, https://developer.mozilla.org/en-US/docs/Web/API/Web_Authentication_API. Truy cập 17/12/2026. Cơ chế transaction và xác thực trong code là quyết định triển khai; kết quả pass phải dựa trên test của nhóm, không suy ra từ tài liệu nhà cung cấp.
