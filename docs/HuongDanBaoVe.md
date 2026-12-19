# Hướng dẫn hiểu và trình bày bài Tiên Quý

> Bản hiện hành dùng database gốc. Các tính năng mở rộng và 153 ca bên dưới là mốc trước khi xóa DB thử; cần phân biệt với khả năng thực tế của schema gốc. Xem [phần sửa tương thích](KhacPhucDatabaseGoc.md) để tránh trình bày nhầm.

Bạn có một hệ thống thông tin hỗ trợ quản lý **quy trình thu mua vật tư cho khách sạn**, viết bằng ASP.NET Core MVC và SQL Server. Phần mạnh cần trình bày là chuỗi nghiệp vụ, dữ liệu liên kết, kiểm soát sai sót và báo cáo có thể đối soát. Chưa đủ căn cứ gọi đây là phần mềm đã nghiệm thu sử dụng tại khách sạn thật.

## Bài hiện có những gì

| Phần | Chức năng cụ thể | Nên mở để giải thích |
| --- | --- | --- |
| Người dùng | Bảy vai trò; đăng nhập/đăng xuất; quản lý tài khoản, bộ phận, khóa và quyền | Tài khoản và trang đầu khác nhau theo vai trò |
| Danh mục | Bộ phận, nhóm vật tư, vật tư/đơn vị/quy cách, NCC | Mã không trùng; ngừng dùng vẫn giữ chứng từ cũ |
| Yêu cầu | Nháp, sửa, gửi, hủy đúng trạng thái; người tạo/bộ phận; nhiều dòng | `TQ-YC-TU-DEMO` để tự thao tác từ đầu |
| Phê duyệt | Duyệt/từ chối yêu cầu và đơn; lý do; xác thực bổ sung; lịch sử | Tài khoản `pheduyet`, nút Kiểm tra & duyệt |
| Thu mua | Ghi nhiều báo giá, so sánh hàng/giá/ngày/điều khoản, chọn có lý do | `TQ-YC-SOSANH`, `TQ-BG-2` đã được chọn qua UI |
| Đơn | Một yêu cầu tối đa một đơn; giá từ báo giá; nháp/gửi/duyệt; sửa lại phiên bản bị từ chối | Trang đơn, nguồn báo giá và lịch sử |
| Kho | Nhận nhiều lần, hỏng/tốt theo dòng, thiếu tốt, biên bản và nhận bù | `TQ-DDH-KY0`, `TQ-PN-KY0` |
| Kế toán | Nhập tổng NCC kê khai; đối chiếu ba bên; sửa/hủy/thay thế chưa chốt; một nợ/hóa đơn hợp lệ | `TQ-000326` có 20 trên hóa đơn nhưng chỉ 18 tốt |
| Thanh toán | Ghi nhiều lần, số dư, mã giao dịch và chống gửi trùng | Chi tiết công nợ và lịch sử trả |
| Quản lý | Dashboard, cảnh báo dẫn đến nguồn, lọc kỳ/bộ phận/NCC, phân tích nhóm vật tư, CSV/in | Tổng quan, báo cáo, hai NCC cùng tên nhưng khác mã |
| Truy vết | Chuỗi chứng từ trước/sau; audit người/thời điểm/hành động/snapshot | Chi tiết chứng từ, Nhật ký hệ thống |

Đây là các chức năng có trong mã nguồn. Các tình huống đã chạy được liệt kê ở phần kiểm thử bên dưới; việc có menu hoặc build được không thay cho phép kiểm cụ thể.

## Các bảng liên kết ra sao

Bạn nên nói được một câu xuyên suốt: yêu cầu có các dòng vật tư; báo giá thuộc yêu cầu; đơn lấy một báo giá đã chọn; phiếu nhận và hóa đơn đều tham chiếu **ID dòng đơn**; kết quả đối chiếu thuộc hóa đơn; hóa đơn hợp lệ có một nợ; nhiều lần trả thuộc cùng nợ.

Khi thầy hỏi “bảng nào chứng minh?”, mở `database/DoiChieuChungTu.sql`, nhập mã đơn đang demo. Không cộng tiền ngay sau phép nối cả nhiều phiếu nhận và nhiều lần trả vì số dòng có thể nhân chéo. Tổng payment cần gom theo nợ trước.

PK/FK chặn tham chiếu không tồn tại. UNIQUE chặn một yêu cầu có hai đơn, một hóa đơn có hai nợ và mã trùng. CHECK chặn miền lượng/tiền sai. Trigger bảo vệ trường hợp ID dòng tồn tại nhưng thuộc đơn khác. Quy tắc nhiều dòng như lượng tốt, giao bù và số dư trả cần transaction và khóa cha. ERD, sequence, lớp và ba nguồn BPMN nằm ở `ThietKe.md`/`SoDoTienQuy`.

## Đã test gì và test đó chứng minh điều gì

- **Luồng bảy vai trò**: cùng một chuỗi dữ liệu đi từ yêu cầu 20 khăn đến trả đủ nợ, kiểm FK và lịch sử. Không phải bảy form độc lập.
- **R32/giao bù**: nhận 20 hỏng 2 chỉ có 18 tốt; hóa đơn 20 bị chặn; không nhận thường thêm để lách hạn mức; nhận bù đúng căn cứ rồi kế toán đối chiếu lại.
- **Lượng đã dùng và giá từng dòng**: hóa đơn trước dùng 10 trong 18 tốt thì chỉ còn 8; hóa đơn 9 không đạt. Hai giá sai bù trừ cùng tổng vẫn không đạt.
- **Đồng thời**: khi còn 800.000, hai lần 600.000 không được cùng ghi; hai hóa đơn cũng không cùng chiếm lượng tốt đã nhận. Đây là test SQL thật, không chỉ khóa nút ở giao diện.
- **Lỗi giữa chừng**: cố ý ném lỗi sau tạo nợ hoặc payment trước audit; SQL rollback, không còn bản ghi dở hoặc lịch sử thành công giả.
- **Báo cáo**: T08 độc lập cho chi phí 2 triệu, đã trả 1,2 triệu, còn nợ 1,6 triệu; so sánh bằng SQL riêng. Test cả ngày cuối kỳ và NCC trùng tên.
- **Quyền/xác thực**: sai role, CSRF, phiếu người khác, bằng chứng khác chứng từ/phiên, hết hạn và dùng lại. Test passkey dùng chữ ký kiểm thử đúng giao thức, không phải vân tay thật.
- **Giao diện**: đăng nhập đủ bảy tài khoản, mở 18 menu quản trị, theo liên kết nguồn, CSV lọc NCC; desktop/mobile. Không suy ra mọi thao tác chỉnh sửa đã được bấm thử trên mọi trình duyệt.

Lượt nghiệm thu cuối: **153/153 ca đạt**, 0 thất bại, 0 bỏ qua; source build 0 lỗi/0 cảnh báo. Đã bổ sung biến thể tự duyệt, danh mục ngừng dùng, sửa giá từ client, trùng số hóa đơn theo NCC, tổng kê khai sai, tiền/ngày/mã thanh toán sai và thu hồi role/khóa phiên. Các lỗi phát hiện trong quá trình đã sửa và chạy hồi quy đạt. Xem bảng T01–T11 và minh chứng trong `KiemThu.md`; không diễn giải 153 ca là mọi tình huống thực tế đều đã được bao phủ.

## Giải thích năm con số và quyết định

1. **20−2=18**: thực nhận không bằng lượng đáp ứng nhu cầu khi có hỏng. Trạng thái giao đủ xét mọi dòng tốt đủ, không chỉ tổng số kiện.
2. **80.000 chênh giá**: 20 ×(100.000−96.000). Có thể chọn giá cao hơn vì giao kịp; hệ thống hỗ trợ so sánh và giữ lý do, con người quyết định.
3. **Một hóa đơn tối đa một nợ**: tránh ghi trùng nghĩa vụ phải trả; nhiều lần đối chiếu được giữ riêng trong lịch sử.
4. **800.000−600.000=200.000**: sau lần trả đầu của hai người cùng thao tác, người thứ hai phải đọc số dư mới và bị chặn nếu vẫn nhập 600.000.
5. **800.000+2.000.000−1.200.000=1.600.000**: dư nợ gồm kỳ trước. Không lấy chi phí trong kỳ trừ thanh toán trong kỳ làm công nợ hiện tại.

## Đúng với thực tế đến mức nào

Các quy tắc trên phù hợp mô hình thu mua nội bộ tham khảo và đã có nhiều ca kiểm chứng trên SQL. Hệ thống vẫn là **bản đồ án dùng dữ liệu mô phỏng**. Chưa có xác nhận khảo sát một khách sạn cụ thể, chưa có thuế/chiết khấu/quy đổi đơn vị/phân chia đơn, chưa chuyển tiền thật hoặc kế toán tổng hợp. Không dùng kết quả này để khẳng định sẵn sàng triển khai doanh nghiệp.

Sinh trắc thật cần thiết bị được cài khóa màn hình/Windows Hello và origin HTTPS phù hợp. Máy hiện chưa có cấu hình đó; Gmail thật cũng chưa cấu hình. Chưa thử trên điện thoại vật lý, chỉ đã kiểm responsive 390×844 và test giao thức. Chưa khảo sát người dùng hoặc đo hiệu quả công việc ngoài thực tế; số đo HTTP chỉ là thời gian xử lý máy trong điều kiện thử.

## Trước khi bảo vệ cần chốt

1. Diễn tập lại bộ dữ liệu bạn sẽ dùng trước buổi báo cáo. Bộ tự động 153 ca đã đạt; khi sửa code tiếp cần chạy lại lệnh trong README/KiemThu.md.
2. Đối chiếu bảng gốc đủ 35 quy tắc, AC01–20 và UC01–06; bản hiện tại dùng AC-TQ có ghi rõ nguồn, không tự nhận đó là số của thầy.
3. Ghép báo cáo theo BUSINESS–DATA–SYSTEM–INTELLIGENCE–VALUE, dùng ảnh thật và số liệu thực chạy; không chép ảnh mẫu như kết quả phần mềm.
4. Diễn tập kịch bản `Demo.md`, kiểm tra bản in/PDF và trình duyệt cần dùng. Nếu chưa thử sinh trắc/Gmail thật thì trình bày đúng hạn chế.
5. Dùng người thử để ghi lỗi thao tác và góp ý nếu có điều kiện. Chỉ nêu lợi ích dự kiến; không tự ghi phần trăm tiết kiệm.

Bạn có thể trình bày trung thực: “Nhóm đã xây dựng và kiểm chứng nhiều quy tắc của quy trình thu mua xuyên suốt, có SQL đối soát và test đồng thời/rollback. Bản hiện tại đã qua 153 ca tự động, còn cần đối chiếu đầy đủ tài liệu nguồn và diễn tập trước nghiệm thu; các chức năng trên thiết bị và giá trị tại doanh nghiệp chưa được xác nhận.”
