# Thiết kế triển khai Tiên Quý

> Tài liệu dưới đây mô tả mô hình mở rộng. Bản tương thích database gốc hiện dùng namespace Goc và ánh xạ từ master, không áp dụng các cột/bảng mới vào DB nhóm. Xem [mô tả hiện hành](KhacPhucDatabaseGoc.md).

Bản 17/12/2026 mở rộng ứng dụng .NET 8 hiện có. Cấu trúc và tên bảng dưới đây lấy từ DbContext, migrations và SQL thử; không dùng schema `Tuan4` của bản .NET 10 làm mô hình hiện hành.

## Kiến trúc và trách nhiệm

```mermaid
flowchart LR
  UI[Razor + Bootstrap cục bộ + CSS Tiên Quý] --> C[Controllers + Identity + CSRF]
  C --> S[NhapHangService / DoiChieuService / BaoCaoService]
  C --> X[ChungTuXacThucService + FIDO2]
  S --> EF[QuanLyThuMuaDbContext]
  EF --> DB[(SQL Server)]
  X --> EF
  X --> M[SMTP hoặc hộp thư Development]
```

Controller chịu quyền và đầu vào, ViewModel giới hạn trường được ghi, các service chứa tính toán/tổng lũy kế/giao dịch có trách nhiệm riêng. Một số thao tác chứng từ và thanh toán vẫn ở controller kế thừa; không tạo các tầng trống để đổi cấu trúc. `QuyUoc` thống nhất ngày Việt Nam, làm tròn, mã và khóa dòng cha. `BoLocLoi` chuyển lỗi thành trang hướng dẫn; log kỹ thuật tách khỏi nhật ký nghiệp vụ.

## Use Case và các luồng

Sáu cụm chức năng được tổ chức theo báo cáo tuần 8: tài khoản/danh mục; yêu cầu và duyệt; báo giá và đơn; nhận hàng/giao bù; hóa đơn/công nợ/thanh toán; báo cáo/tra cứu/lịch sử. Các tên này là cụm triển khai; chưa gán lại UC01–06 khi chưa có bảng đặc tả gốc đầy đủ.

Use Case lập yêu cầu: nhân viên đã có bộ phận đang hoạt động; nhập ngày cần, lý do, vật tư/lượng; lưu nháp rồi gửi. Ngoại lệ: trùng dòng, danh mục ngừng, số không dương/lẻ sai đơn vị, ngày cũ, không phải chủ phiếu hoặc gửi lại. Kết quả: một yêu cầu và lịch sử trong cùng giao dịch.

Use Case chọn và lập đơn: yêu cầu đã duyệt; thu mua ghi các báo giá đúng hàng/lượng, so sánh cùng khối lượng, chọn một báo giá và ghi lý do; máy chủ lấy giá nguồn, kiểm tra hiệu lực/NCC và UNIQUE yêu cầu. Đơn nháp/chờ được duyệt riêng. Từ chối được sửa phiên bản cùng ID và gửi lại; snapshot cũ giữ nguyên.

Use Case nhận và đối chiếu: xem sequence phía dưới và ca T02/T03. Use Case trả tiền: kế toán chọn khoản nợ hợp lệ, nhập số tiền/ngày/phương thức/mã; khóa nợ, đọc lại tổng đã trả, kiểm giới hạn, ghi payment và audit rồi commit. Ngoại lệ lỗi lưu rollback toàn bộ; nonce gửi lại trả về kết quả đã ghi.

```mermaid
sequenceDiagram
  actor KT as Kế toán
  participant C as DoiChieuChungTuController
  participant S as DoiChieuService
  participant DB as SQL Server
  KT->>C: POST + CSRF + ID hóa đơn
  C->>S: XacNhanAsync
  S->>DB: BEGIN + UPDLOCK,HOLDLOCK dòng đơn
  S->>DB: Đọc lại hóa đơn, tốt lũy kế, lượng đã dùng
  alt Có dòng sai hoặc sai tổng/NCC
    S->>DB: Kết quả không hợp lệ + trạng thái + audit
  else Đủ điều kiện và chưa có nợ
    S->>DB: Kết quả hợp lệ + một CongNoPhaiTra + audit
  end
  S->>DB: COMMIT
  C-->>KT: Chuyển về chứng từ và lịch sử
```

## ERD và bản số

Mô hình lớp tập trung vào trách nhiệm miền đang chạy:

```mermaid
classDiagram
  class NhapHangService {
    +NhanAsync(PhieuNhapFormViewModel, user) Task~int~
    +LapBienBanAsync(dongNhanId, luong, lyDo, user, nonce) Task~int~
  }
  class DoiChieuService {
    +XemAsync(id) Task~DoiChieuViewModel~
    +XacNhanAsync(id, user) Task~bool~
  }
  class BaoCaoService {
    +LayBaoCaoAsync(tuNgay, denNgay, boPhanId, nhaCungCapId, nhomId)
  }
  class ChungTuXacThucService {
    +LayAsync(loai, id)
    +DungBangChungAsync(phienId, loai, id)
  }
  class DonDatHang {
    int Id
    int YeuCauMuaId
    int PhienBanNoiDung
    string TrangThai
    byte[] RowVersion
  }
  class BienBanGiaoBu {
    int ChiTietPhieuNhapGocId
    decimal SoLuongDuocBu
    string NguoiLapId
  }
  NhapHangService --> DonDatHang : cập nhật theo hàng tốt
  NhapHangService --> BienBanGiaoBu : kiểm hạn mức
  NhapHangService --> QuanLyThuMuaDbContext
  DoiChieuService --> QuanLyThuMuaDbContext
  BaoCaoService --> QuanLyThuMuaDbContext
  ChungTuXacThucService --> QuanLyThuMuaDbContext
  ChungTuXacThucService --> PhienXacThucStore
```

```mermaid
erDiagram
  BoPhan ||--o{ AspNetUsers : thuoc
  BoPhan ||--o{ YeuCauMua : de_nghi
  DanhMucVatTu ||--o{ VatTu : gom
  YeuCauMua ||--|{ ChiTietYeuCauMua : co
  YeuCauMua ||--o{ LichSuPheDuyetYeuCau : xu_ly
  YeuCauMua ||--o{ BaoGia : tham_khao
  NhaCungCap ||--o{ BaoGia : bao_gia
  BaoGia ||--|{ ChiTietBaoGia : co
  YeuCauMua ||--o| DonDatHang : toi_da_mot
  BaoGia o|--o{ DonDatHang : nguon
  DonDatHang ||--|{ ChiTietDonDatHang : co
  DonDatHang ||--o{ LichSuPheDuyetDonHang : xu_ly
  DonDatHang ||--o{ PhieuNhapHang : tung_dot
  PhieuNhapHang ||--|{ ChiTietPhieuNhap : co
  ChiTietDonDatHang ||--o{ ChiTietPhieuNhap : dung_dong
  ChiTietPhieuNhap ||--o{ BienBanGiaoBu : hang_hong_goc
  BienBanGiaoBu o|--o{ PhieuNhapHang : nhan_bu
  DonDatHang ||--o{ HoaDonMuaHang : nhan
  HoaDonMuaHang ||--|{ ChiTietHoaDonMuaHang : co
  ChiTietDonDatHang ||--o{ ChiTietHoaDonMuaHang : dung_dong
  HoaDonMuaHang ||--o{ KetQuaDoiChieu : cac_lan
  HoaDonMuaHang ||--o| CongNoPhaiTra : toi_da_mot
  CongNoPhaiTra ||--o{ GiaoDichThanhToan : cac_lan_tra
  AspNetUsers ||--o{ ThietBiXacThuc : khoa_cong_khai
```

BaoGiaId ở đơn còn nullable để tương thích dữ liệu cũ; luồng tạo mới bắt buộc một báo giá nguồn. Quan hệ bảng đơn–báo giá trong SQL cho phép nhiều đơn tham chiếu một báo giá cũ, nhưng một báo giá thuộc một yêu cầu và UNIQUE yêu cầu ở đơn cùng kiểm tra giao dịch giới hạn luồng mới. Hóa đơn thay thế tham chiếu gốc bằng FK `HoaDonGocId`, UNIQUE lọc không NULL. Nháp có thể tồn tại thiếu dòng ở mức SQL, bước gửi/chốt kiểm tra ít nhất một dòng.

`AspNetUserRoles` là bảng nối N–N người dùng/vai trò, không nhân bản người dùng theo từng vai trò. FK người dùng/bộ phận và các chứng từ dùng Restrict/NO ACTION khi có dữ liệu tham chiếu. Quan hệ vật tư với ba loại chi tiết và hóa đơn thể hiện bằng ID dòng đơn; tên/đơn vị để trình bày lấy từ vật tư.

## Lược đồ quan hệ và chuẩn hóa

Các PK ID xác định toàn bộ thuộc tính không khóa trong từng bảng. Các khóa ứng viên: mã bộ phận/nhóm/vật tư/NCC; số yêu cầu/báo giá/đơn/phiếu; `(NhaCungCapId,SoHoaDon)`; `HoaDonMuaHangId` ở nợ; mã giao dịch có giá trị. Chi tiết có UNIQUE `(ID cha, ID vật tư)` hoặc `(ID phiếu/hóa đơn, ID dòng đơn)`.

Ví dụ phụ thuộc hàm: `VatTuId → MaVatTu,TenVatTu,DonViTinh,DanhMucVatTuId`; `DanhMucVatTuId → MaDanhMuc,TenDanhMuc`; `DonId → YeuCauMuaId,BaoGiaId,NccId,NgayLap,...`; `(DonId,VatTuId) → SoLuong,DonGia`; `CongNoId → HoaDonId,NccId,TongTienPhaiTra,HanThanhToan`; `GiaoDichId → CongNoId,SoTien,NgayThanhToan,...`. Chi tiết tách nhiều dòng giúp tránh nhóm lặp; tên NCC và bộ phận không sao chép vào các dòng chi tiết.

Phần danh mục/chi tiết đáp ứng cách phân rã 3NF theo các phụ thuộc nêu trên. Không tuyên bố mọi bảng vật lý là 3NF tuyệt đối: `NhaCungCapId` được giữ ở đơn, hóa đơn và nợ để tương thích, định danh hóa đơn theo NCC và truy vấn; tổng tiền và hạn trả được lưu như snapshot nghiệp vụ. Đây là các phụ thuộc/dữ liệu dư có kiểm soát, được đối chiếu trong service và báo cáo. Nếu chuẩn hóa tiếp phải có migration và kiểm tra dữ liệu cũ. Đơn vị tính vẫn là thuộc tính của vật tư vì phạm vi chưa có quy đổi nhiều đơn vị; không tạo bảng trùng chỉ để tăng số lượng bảng.

## Ràng buộc dữ liệu

| Quy tắc | Cơ chế | Lý do |
| --- | --- | --- |
| Khóa, nguồn tồn tại, không xóa chứng từ đã tham chiếu | PK/FK + Restrict | Kiểm tra một tham chiếu trên mọi đường ghi |
| Một yêu cầu tối đa một đơn; một hóa đơn tối đa một nợ | UNIQUE FK + transaction | Chặn cả đua giữa hai phiên |
| Không lặp vật tư/dòng đơn trong một chứng từ | UNIQUE cặp | Không phụ thuộc kiểm tra giao diện |
| Một báo giá được chọn cho yêu cầu | UNIQUE lọc `DuocChon=1` | Lựa chọn cập nhật trong transaction khóa yêu cầu |
| Số lượng/tiền dương; 0≤hỏng≤nhận | CHECK + ViewModel/service | Miền giá trị tại SQL và lỗi dễ hiểu trước khi lưu |
| Chi tiết phiếu/hóa đơn cùng đơn cha | 4 trigger INSERT/UPDATE | FK đơn lẻ chưa chặn được tham chiếu dòng tồn tại nhưng sai đơn |
| Hàng tốt, hạn mức bù, lượng hóa đơn đã dùng | Service + khóa dòng đơn | Phụ thuộc nhiều bản ghi, CHECK một dòng không đủ |
| Không trả quá số dư | Transaction + khóa nợ | Đọc lại tổng và ghi trong cùng vùng khóa |
| Tự duyệt, IDOR, mất quyền, CSRF | Identity + server authorization + sở hữu | Không tin trường client và không chỉ ẩn nút |
| Sửa nội dung, phiên đã thay đổi | rowversion/concurrency stamp + snapshot | Chặn ghi đè, giữ trách nhiệm |

Khóa cha dùng SELECT WITH `(UPDLOCK,HOLDLOCK)` bên trong transaction. Quy tắc thứ tự: khóa yêu cầu khi chọn/tạo đơn, khóa đơn khi nhận/đối chiếu/sửa hóa đơn, khóa nợ khi trả. Nhật ký và dữ liệu chốt cùng transaction. T10 thay thế `DiemKiemThu` qua DI trong test để ném lỗi giữa hai lần SaveChanges; không có endpoint hay cấu hình gây lỗi trong sản phẩm.

Tiền `decimal(18,2)`, lượng `decimal(18,3)`. Thành tiền làm tròn từng dòng 2 chữ số, AwayFromZero, rồi cộng. Ngày nghiệp vụ là ngày Việt Nam; sự kiện mới UTC, hiển thị giờ Việt Nam. Ngày dữ liệu cũ được giữ quy ước hiện hành; không chuyển toàn bộ lịch sử tự động. Mã chứng từ dùng ngày và GUID; không COUNT+1.

## Khác báo cáo cũ và minh họa ID

Đã thêm `BienBanGiaoBu`, FK từ phiếu bù, metadata phiên bản đơn, điều khoản/lựa chọn báo giá, người và snapshot đối chiếu, sửa/thay thế hóa đơn, nonce nhận/trả, bộ phận hồ sơ và snapshot audit. R32 đổi từ thực nhận sang hàng tốt. Các migration bổ sung là `TienQuyGiaoBuVaTruyVet` và `RangBuocDongChungTuDungDon`; không reset migration hoặc sửa schema `Tuan4`.

Ví dụ thực tế bản demo: `TQ-DDH-KY0` (ID 14 lúc khởi tạo) nối yêu cầu `TQ-YC-KY0`, báo giá `TQ-BG-KY0`, phiếu `TQ-PN-KY0`, hóa đơn `TQ-000326`. Mở chuỗi chứng từ trên giao diện hoặc chạy `database/DoiChieuChungTu.sql` để lấy ID ở thời điểm demo. 20 nhận −2 hỏng =18 tốt; hóa đơn 20 chưa có nợ. Sau biên bản/nhận bù hợp lệ, kế toán phải bấm đối chiếu lại; hệ thống không tự chấp nhận hóa đơn.

Các sơ đồ Mermaid ở đây có thể chỉnh sửa. Sơ đồ `.puml/.svg` cũ trong `docs/ThietKe` là bản 04/12 trước phần giao bù; không dùng chúng để mô tả schema mới mà chưa cập nhật. [Bảng truy vết](TruyVet.md) và SQL/migration là căn cứ đối chiếu triển khai hiện tại.
