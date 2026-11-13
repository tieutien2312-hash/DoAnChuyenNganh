# Hệ thống quản lý thu mua khách sạn

Ứng dụng ASP.NET Core MVC (.NET 8), Entity Framework Core, SQL Server và ASP.NET Core Identity.

## Khảo sát và thiết kế dữ liệu

Ứng dụng ban đầu là mẫu MVC mặc định, chưa có package dữ liệu, Identity, DbContext, migration hay mô hình nghiệp vụ. Bản thiết kế hiện tại dùng các bảng Identity tiêu chuẩn cho người dùng/vai trò và các bảng nghiệp vụ:

```text
BoPhan 1---n YeuCauMua 1---n ChiTietYeuCauMua n---1 VatTu n---1 DanhMucVatTu
YeuCauMua 1---n LichSuPheDuyetYeuCau
YeuCauMua 1---n BaoGia 1---n ChiTietBaoGia n---1 VatTu
YeuCauMua 1---0..1 DonDatHang n---1 NhaCungCap
BaoGia 0..1---n DonDatHang 1---n ChiTietDonDatHang n---1 VatTu
DonDatHang 1---n LichSuPheDuyetDonHang
DonDatHang 1---n PhieuNhapHang 1---n ChiTietPhieuNhap n---1 ChiTietDonDatHang
DonDatHang 1---n HoaDonMuaHang 1---n ChiTietHoaDonMuaHang n---1 ChiTietDonDatHang
HoaDonMuaHang 1---n KetQuaDoiChieu
HoaDonMuaHang 1---0..1 CongNoPhaiTra 1---n GiaoDichThanhToan
NhaCungCap 1---n HoaDonMuaHang
LichSuThaoTac ghi nhận dấu vết nghiệp vụ quan trọng
```

`ChiTietPhieuNhap` liên kết với dòng đơn đặt hàng để hỗ trợ nhiều đợt giao và cộng dồn số lượng đã nhận. `ChiTietHoaDonMuaHang` cũng liên kết dòng đơn đặt hàng để đối chiếu lượng/đơn giá với thực nhập. Công nợ có duy nhất một bản ghi trên mỗi hóa đơn; số đã thanh toán và số dư được tổng hợp từ giao dịch thanh toán, không lưu lặp.

### Ràng buộc nghiệp vụ cần duy trì

- Chỉ yêu cầu mua đã duyệt mới được tạo đơn; yêu cầu đã hủy không thể duyệt.
- Dòng yêu cầu, báo giá, đơn hàng, phiếu nhập và hóa đơn phải có số lượng dương; số lượng hỏng không được vượt số lượng thực nhận.
- Đơn giá và tổng tiền được tính/kiểm tra phía máy chủ. Không sửa đơn đã duyệt ngoài quy trình điều chỉnh có lịch sử.
- Tổng số lượng nhận lũy kế theo dòng đơn không được vượt số lượng đặt.
- Chỉ xác nhận hóa đơn khi nhà cung cấp, số lượng thực nhận còn khả dụng, đơn giá và tổng tiền khớp. Hệ thống hiện không có luồng duyệt ngoại lệ; hóa đơn lệch không thể phát sinh công nợ.
- Mỗi hóa đơn chỉ có tối đa một khoản công nợ. Thanh toán phải dương và không vượt số dư tại thời điểm ghi nhận.
- Dùng transaction cho thay đổi liên quan nhiều bảng và concurrency token để xử lý cập nhật đồng thời.
- Chứng từ lịch sử không xóa cứng; khóa ngoại dùng `Restrict`, mã/số chứng từ có unique index.

## Cấu hình và chạy

1. Cài .NET 8 SDK và SQL Server hoặc SQL Server LocalDB.
2. Cấu hình `ConnectionStrings:KetNoiMacDinh` trong `appsettings.json` hoặc dùng biến môi trường `ConnectionStrings__KetNoiMacDinh`. Không đưa mật khẩu thật vào Git.
3. Khôi phục package và cài/cập nhật EF CLI đúng major version 8:

   ```powershell
   dotnet restore
   dotnet tool install --global dotnet-ef --version 8.0.19
   ```

   Nếu `dotnet-ef` đã được cài, dùng `dotnet tool update --global dotnet-ef --version 8.0.19`.
4. Cập nhật cơ sở dữ liệu bằng các migration đã có:

   ```powershell
   dotnet ef database update
   ```

   Lệnh update áp dụng migration theo lịch sử EF Core; ứng dụng không tự xóa hoặc tạo lại database.

5. Tạo tài khoản quản trị đầu tiên bằng User Secrets (không lưu mật khẩu trong tệp cấu hình):

   ```powershell
   dotnet user-secrets set "KhoiTaoQuanTri:Email" "admin@example.com"
   dotnet user-secrets set "KhoiTaoQuanTri:MatKhau" "<mat-khau-manh-tu-tao>"
   ```

   Các vai trò được khởi tạo khi ứng dụng kết nối được database. Tài khoản quản trị chỉ được bootstrap nếu chưa có email đó; cấu hình không tự nâng quyền một tài khoản hiện hữu. Xóa giá trị bootstrap sau lần chạy đầu bằng `dotnet user-secrets remove "KhoiTaoQuanTri:Email"` và `dotnet user-secrets remove "KhoiTaoQuanTri:MatKhau"`.

6. Chạy ứng dụng:

   ```powershell
   dotnet run
   ```

Identity được cấu hình với mật khẩu tối thiểu 10 ký tự, có chữ hoa/thường, chữ số và ký tự đặc biệt; cookie HTTP-only. Quản trị viên có thể tạo các tài khoản còn lại và cấp một vai trò nghiệp vụ. Không có tài khoản/mật khẩu mặc định được nhúng trong mã nguồn.

## Trạng thái triển khai

Đã triển khai đăng nhập Identity/khóa tài khoản, khởi tạo vai trò và bootstrap quản trị an toàn; quản lý bộ phận, nhóm vật tư, vật tư và nhà cung cấp; tạo/sửa/gửi/hủy yêu cầu và phê duyệt; báo giá/so sánh/lựa chọn; tạo và phê duyệt đơn; nhập nhiều đợt; hóa đơn và đối chiếu 3 bên; công nợ, thanh toán từng phần/toàn phần; dashboard và báo cáo truy vấn SQL Server.

Migration hiện có: `KhoiTao`, `ThemPhienBanYeuCau`, `RangBuocLuaChonBaoGia`, `ThemChiMucPhieuNhap`, `HoanThienChungTuHoaDon`, `ThemChiMucThanhToan`. Không có tài khoản mẫu hoặc dữ liệu nghiệp vụ mẫu được nhúng trong mã nguồn. Cần chạy `dotnet ef database update`, cấu hình tài khoản quản trị đầu tiên, rồi kiểm thử theo từng vai trò trên database của môi trường triển khai; các giao dịch production chưa được thực hiện trong môi trường phát triển này.

Kiểm chứng trong workspace: `dotnet build` thành công không cảnh báo; sáu migration đã áp dụng vào LocalDB mới và EF Core xác nhận không còn thay đổi model chưa migration. Smoke test đăng nhập đúng/sai, dashboard, báo cáo và các trang nghiệp vụ bằng tài khoản quản trị tạm thời đã qua; tài khoản thử đã được xóa sau kiểm tra. Workspace ban đầu không có test project, vì vậy các kịch bản giao dịch đầy đủ và kiểm thử đồng thời (đặc biệt nhập nhiều đợt, đối chiếu lệch, thanh toán vượt số dư) vẫn cần chạy trong môi trường kiểm thử có dữ liệu.

## Kịch bản demo tuần 5

Chạy `dotnet run` và mở địa chỉ hiện trong terminal. Dùng ba tài khoản đã được cấp vai trò Quản trị viên, Nhân viên bộ phận và Người phê duyệt. Admin chuẩn bị bộ phận Buồng phòng, nhóm Đồ vải khách sạn và vật tư Khăn tắm cotton.

1. Nhập sai mật khẩu để xem thông báo lỗi. Đăng nhập bằng quản trị viên và mở trang **Tài khoản** để xem vai trò của người dùng.
2. Mở cửa sổ riêng và đăng nhập bằng nhân viên bộ phận. Truy cập `/TaiKhoan/QuanLy` để thấy thông báo từ chối truy cập.
3. Vào **Yêu cầu mua → Lập yêu cầu**, chọn Buồng phòng và Khăn tắm cotton. Thử để thiếu ngày cần hàng hoặc nhập số lượng 0, sau đó nhập dữ liệu hợp lệ và lưu bản nháp.
4. Mở lại yêu cầu trong danh sách, kiểm tra chi tiết rồi bấm **Gửi phê duyệt**. Đăng nhập bằng người phê duyệt, vào **Phê duyệt yêu cầu** và duyệt phiếu.
5. Mở lại chi tiết bằng tài khoản nhân viên để xem trạng thái **Đã phê duyệt**. Đăng xuất rồi mở lại trang nội bộ để kiểm tra hệ thống yêu cầu đăng nhập.
