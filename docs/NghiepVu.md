# Nghiệp vụ thu mua vật tư Tiên Quý

Hệ thống phục vụ nhân sự nội bộ đi từ nhu cầu vật tư đến khoản đã trả cho nhà cung cấp. Bản triển khai ngày 17/12/2026 ưu tiên tính đúng của một quy trình xuyên suốt và cảnh báo theo quy tắc, phù hợp hướng A kết hợp BI trong hướng dẫn của ThS. Phan Đức Trí.

## Căn cứ và giới hạn

1. Tài liệu thầy `CÁC NỘI DUNG CẦN NGHIÊM TÚC BÁM SÁT.docx`, bản người dùng cung cấp, đã đọc trực tiếp: BUSINESS → DATA → SYSTEM → INTELLIGENCE → VALUE; ưu tiên nghiệp vụ, dữ liệu, hệ thống hoạt động và đánh giá có minh chứng.
2. Báo cáo `DACN_Nhom6_BaoCao_Tuan8.docx`, ngày 09/12/2026, Nguyễn Thị Thủy Tiên và Nguyễn Thanh Hoàng Quý: 21 FR, 20 AC, sáu nhóm Use Case, ba BPMN, 35 ràng buộc; nêu cụ thể lỗi R32 và thiếu xử lý tiếp hóa đơn sai. Bản Word gốc được giữ nguyên.
3. Bản giao việc 17/12/2026 và ba ảnh giao diện: nguồn quy tắc triển khai, ca T01–T11 và bố cục. Tên khách sạn sửa theo yêu cầu trực tiếp thành **Tiên Quý**. Các mã BR01–12 trong bảng truy vết là mã của bản giao việc này, không phải số R của thầy.
4. Biểu mẫu tham khảo thu mua đã có trong tài liệu cũ và liên kết tại `TaiLieuThamKhao.txt`. Chưa có biên bản phỏng vấn/khảo sát khách sạn thật. Tiên Quý là thương hiệu cho bản mô phỏng đồ án, không xác nhận đây là khách sạn được khảo sát.

Chưa nhận được bảng SRS gốc ghi đầy đủ từng AC01–20, nội dung sáu mã UC và 35 ràng buộc. Vì vậy giữ R32 có nguồn; các AC-TQ dưới đây là tiêu chí kiểm tra do nhóm triển khai đề xuất. Không tự gán các quy tắc mới thành R01–35 hay đánh lại mã UC của báo cáo.

## Quy trình tham khảo trước và sau

AS-IS là mô hình tham khảo: nhân viên gửi nhu cầu; người duyệt xác nhận; thu mua thu thập báo giá rồi đặt; kho ghi nhận; kế toán kiểm chứng từ và theo dõi trả tiền trên các bảng rời. Điểm dễ sai là không lần được nguồn, nhận đủ số kiện nhưng có hàng hỏng, dùng lại hàng nhận cho nhiều hóa đơn và cộng công nợ lặp qua nhiều lần trả. Đây là giả thuyết nghiệp vụ để thiết kế, chưa phải kết quả quan sát tại doanh nghiệp.

TO-BE: một yêu cầu được duyệt có tối đa một đơn. Báo giá và lý do chọn được giữ. Từng lần nhận tham chiếu dòng đơn; hàng hỏng không làm tăng lượng tốt. Hóa đơn được đối chiếu với đơn và lượng tốt chưa sử dụng. Hóa đơn hợp lệ có tối đa một nợ; một nợ được trả nhiều lần trong giới hạn còn lại. Quản lý thấy nguồn số liệu và cảnh báo, người có vai trò nghiệp vụ quyết định bước tiếp theo.

```mermaid
flowchart LR
  A[Nhân viên lập yêu cầu] --> B{Người duyệt}
  B -->|Từ chối và lý do| R[Giữ lịch sử]
  B -->|Duyệt + xác thực| C[Thu mua so sánh giá và lập đơn]
  C --> D{Duyệt đơn}
  D -->|Từ chối| V[Sửa phiên bản cùng ID]
  V --> C
  D -->|Đã duyệt| E[Kho nhận từng đợt]
  E --> H{Hàng hỏng?}
  H -->|Có| G[Biên bản trả hỏng và giao bù]
  G --> E
  H --> F[Kế toán đối chiếu hóa đơn]
  F -->|Sai| S[Sửa/hủy/thay thế có dấu vết]
  S --> F
  F -->|Đạt| N[Công nợ]
  N --> P[Thanh toán nhiều lần]
  P --> K[Quản lý theo dõi và kiểm tra nguồn]
```

## Vai trò

| Người dùng | Được thực hiện | Giới hạn chính |
| --- | --- | --- |
| Nhân viên bộ phận | Lập, sửa nháp, gửi, hủy đúng trạng thái, xem tiến độ của mình | Bộ phận lấy từ hồ sơ; không sửa phiếu khác |
| Người phê duyệt | Duyệt/từ chối yêu cầu và đơn chờ, xem căn cứ | Không tự duyệt; bằng chứng xác thực ràng buộc chứng từ và phiên |
| Thu mua | NCC, báo giá, so sánh, chọn có lý do, lập/sửa phiên bản/gửi đơn | Giá lấy từ báo giá; một yêu cầu tối đa một đơn |
| Kho | Nhận từng đợt, ghi hỏng, xác nhận căn cứ và nhận bù | Không nhận trước duyệt; không tự nâng hạn mức |
| Kế toán | Nhập/sửa chứng từ chưa chốt, đối chiếu, công nợ, trả tiền, báo cáo | Không tạo nợ từ hóa đơn sai; không trả vượt hoặc sửa nợ đã chốt |
| Quản lý | Tổng quan, cảnh báo, tra cứu nguồn, báo cáo/CSV/in | Chỉ đọc; không tự duyệt/nhận/ghi nợ/trả tiền |
| Quản trị | Tài khoản, bộ phận, vật tư, NCC, danh mục, nhật ký chỉ đọc | Không có quyền nghiệp vụ ghi mặc định; không tự cấp thêm quyền |

Tên role kỹ thuật trong `VaiTroHeThong` được giữ nguyên. Trong bản mô phỏng, vai trò người phê duyệt được giao phạm vi toàn khách sạn; chưa có ma trận phân công duyệt riêng theo từng bộ phận. Kho và kế toán chỉ đọc yêu cầu đã duyệt để kiểm tra nguồn. Thu hồi role/khóa làm mất hiệu lực phiên; dữ liệu người dùng không nhận từ hidden field để cấp quyền.

## Trạng thái và quyết định

- Yêu cầu: `Nhap → ChoPheDuyet → DaPheDuyet/TuChoi`; người lập chỉ hủy `Nhap/ChoPheDuyet`. Lịch sử từ chối được giữ. Chưa cung cấp nút sao chép yêu cầu từ chối thành yêu cầu mới.
- Đơn: nháp → chờ → duyệt/từ chối; có nút tạo và gửi ngay khi người dùng chủ động chọn. Đơn từ chối phải sửa thành phiên bản nháp mới trên cùng ID, chưa có phiếu nhận/hóa đơn; snapshot trước/sau và quyết định cũ được giữ. Không có đơn thứ hai cho cùng yêu cầu.
- R32: từng dòng đạt đủ lượng tốt mới được giao đủ. Không cộng các đơn vị khác nhau để xác định trạng thái. `0 tốt → DaPheDuyet`; có tốt nhưng còn thiếu ít nhất một dòng → `DaGiaoMotPhan`; mọi dòng đủ → `DaGiaoDu`.
- Nhận thường cộng **thực nhận thường**, tối đa lượng đặt. Nhận 20, hỏng 2 chỉ có 18 tốt và không được nhận thường thêm 2.
- Biên bản xác nhận trả hỏng/thỏa thuận giao bù tham chiếu một dòng nhận đã tồn tại. Tổng căn cứ không vượt hỏng của dòng gốc. Nhận bù bị chặn bởi cả hạn mức vật lý của biên bản và phần thiếu tốt. Hỏng ở lần bù tiêu hao biên bản đó; muốn bù tiếp phải lập căn cứ từ dòng bù hỏng mới. Không sửa phiếu nhận đã chốt.
- Hóa đơn: `ChoDoiChieu → KhongHopLe/HopLe`. Sửa bản nhập quay lại chờ, giữ snapshot và kết quả đối chiếu cũ. Hủy/thay thế chỉ khi chưa hợp lệ/chưa có nợ. Hóa đơn gốc thay thế chuyển `Huy`, bản mới lưu `HoaDonGocId`. Hóa đơn hợp lệ/nợ khóa sửa.
- Khả dụng mỗi dòng = `min(đặt, tổng tốt) − lượng của các hóa đơn hợp lệ khác`. Đúng từng giá dòng, đúng NCC, đúng tổng kê khai đã làm tròn. Hai dòng lệch giá đối nhau không được bù trừ để hợp lệ.
- Nợ = một hóa đơn hợp lệ. Còn nợ = phải trả − tổng các lần trả. Không tự chuyển tiền ngân hàng. Mã giao dịch có nội dung là duy nhất toàn hệ thống; rỗng chuẩn hóa NULL.

## Ưu tiên MoSCoW

| Mức | Phạm vi |
| --- | --- |
| Must | Bảy vai trò, chuỗi FK, nguồn báo giá, R32, giao bù có căn cứ, đối chiếu, một nợ/hóa đơn, trả trong số dư, transaction và SQL kiểm chứng |
| Should | Cảnh báo, so sánh theo hạn cần, lịch sử phiên bản, tìm kiếm, lọc, phân trang, in/CSV, giao diện điện thoại |
| Could | WebAuthn/Windows Hello đã có; xác thực trên thiết bị thật khi người dùng có cấu hình bảo mật và HTTPS phù hợp |
| Chưa làm trong phạm vi | Đặt phòng, tồn kho/xuất kho toàn diện, kế toán tổng hợp, chuyển tiền thật, chatbot/dự báo hoặc cổng nhà cung cấp |

## KPI và giá trị cần đánh giá

Chi phí trong kỳ lấy ngày hóa đơn hợp lệ. Đã trả trong kỳ lấy ngày thanh toán. Công nợ hiện tại lấy tất cả kỳ. Đơn trễ: hẹn giao trước hôm nay và chưa đủ tốt. Cảnh báo nợ sắp đến hạn trong bảy ngày là ngưỡng mô phỏng do nhóm chọn; không phải chính sách khách sạn đã xác minh.

Các test chứng minh chặn ghi nợ sai, chặn trả vượt khi đồng thời, phục hồi dữ liệu thử và đối chiếu số liệu. Phép đo HTTP dùng để đánh giá thời gian máy xử lý với quy mô và tải đã nêu trong `KiemThu.md`. Chưa có người dùng doanh nghiệp đánh giá, không kết luận giảm một tỷ lệ thời gian hay chi phí thực tế.
