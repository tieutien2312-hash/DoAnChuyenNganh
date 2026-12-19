# Truy vết yêu cầu và nghiệm thu Tiên Quý

> Ma trận bên dưới là mốc mở rộng trước yêu cầu giữ cấu trúc DB gốc. Không tự nhận các tính năng cần bảng/cột bổ sung đã có ở chế độ Goc. Xem [trạng thái hiện hành](KhacPhucDatabaseGoc.md).

Nguồn FR01–21 theo báo cáo tuần 8 ngày 09/12/2026 và bản giao việc 17/12/2026. BR01–12 theo bản giao việc. R32 có nội dung được xác nhận trong báo cáo. **AC-TQ01–20 là bộ tiêu chí của bản triển khai này**, không thay thế hoặc tự nhận trùng nguyên văn AC01–20 trong SRS chưa được cung cấp. Cần nhóm đối chiếu lại mã AC/UC gốc trước khi ghép vào báo cáo chính thức.

## FR đến mã nguồn và phép kiểm tra

| FR | BR / nguồn quy tắc | Vai trò | Màn hình / route | Xử lý | Bảng và ràng buộc | AC-TQ | Ca kiểm tra |
| --- | --- | --- | --- | --- | --- | --- | --- |
| FR01 | BR01, giao việc mục 03 | Bảy vai trò | TaiKhoan/DangNhap | Identity SignInManager | AspNetUsers, lockout, hash | 01 | ChucNangTests.FR01*, T09 |
| FR02 | BR01 | Đã đăng nhập | TaiKhoan/DangXuat POST | SignInManager | Cookie, CSRF | 02 | FR02_dang_xuat_thu_hoi_phien |
| FR03 | BR01 | Admin; server mọi vai trò | TaiKhoan/QuanLy, CapNhat | Identity/stamp, quyền hành động | AspNetRoles/UserRoles/Users, concurrency stamp | 03 | T09, FR03*, PasskeyTests |
| FR04 | BR01, dữ liệu mục 04 | Admin/thu mua theo quyền | BoPhan, DanhMucVatTu, VatTu | Controller danh mục | Mã UNIQUE, FK, ngừng dùng | 04 | DanhMucTests.FR04*, DATA_FK/RESTRICT |
| FR05 | BR04 | Thu mua/admin | NhaCungCap | NhaCungCapController | NCC mã UNIQUE, MST lọc NULL | 05 | FR05_tao_sua_ngung_nha_cung_cap* |
| FR06 | BR02 | Nhân viên bộ phận | YeuCauMua/ThemMoi | KiemTraYeuCauAsync | Yêu cầu/chi tiết, bộ phận hồ sơ, CHECK lượng | 06 | T01, FR06_chan_so_luong* |
| FR07 | BR02/11 | Chủ phiếu | ChinhSua, GuiDuyet, Huy | Kiểm sở hữu, trạng thái, rowversion | Lịch sử duyệt yêu cầu, UNIQUE dòng | 07 | T04, FR07_nhan_vien_chi_xem*, FR06_FR07_huy* |
| FR08 | BR03 | Người duyệt | PheDuyetYeuCau, XacThucPheDuyet | ChungTuXacThucService | Bằng chứng ràng buộc phiên/người/phiên bản; lịch sử | 08 | T01, FR08*, PhienXacThucTests |
| FR09 | BR04 | Thu mua | BaoGia/ThemMoi | Kiểm đúng nguồn và hiệu lực | BaoGia/ChiTietBaoGia, FK, UNIQUE dòng | 09 | T01, FR09*, T05 |
| FR10 | BR04 | Thu mua; quản lý/kế toán đọc | BaoGia/DanhSach, LuaChon | Khóa yêu cầu, chọn một, lý do | UNIQUE lọc DuocChon; người/thời điểm | 10 | T01, FR10_so_sanh*, ảnh T11_02 |
| FR11 | BR05 | Thu mua | DonDatHang/ThemMoi | Khóa yêu cầu, lấy giá nguồn | UNIQUE YeuCauMuaId ở đơn | 11 | T01, FR11_yeu_cau_chua_duyet*, DATA_SCRIPT |
| FR12 | BR05/11 | Người duyệt; thu mua sửa nháp | PheDuyetDonHang, DonDatHang/ChinhSua, GuiDuyet | Bằng chứng, phiên bản mới cùng ID | LichSuPheDuyetDonHang, rowversion, snapshot audit | 12 | T01, T04_don_tu_choi_sua_phien_ban* |
| FR13 | BR06, **R32** | Kho | NhapHang, GiaoBu | NhapHangService + khóa đơn | Phiếu/chi tiết, BienBanGiaoBu, trigger cùng đơn | 13 | T02, T03, T07_nhan_hang*, ảnh T02 |
| FR14 | BR07 | Kế toán | HoaDonMuaHang/ThemMoi, ChinhSua, Huy | Giữ kê khai; snapshot sửa/hủy/thay thế | UNIQUE(NCC,số); FK thay thế; trigger dòng | 14 | T06_sua*, T06_thay_the*, DATA_* |
| FR15 | BR07/08 | Kế toán | DoiChieuChungTu/XemTruoc, DoiChieu | DoiChieuService, đọc lại khả dụng | Kết quả nhiều lần, khóa đơn | 15 | T02/T03, T07_hai_hoa_don*, T10 |
| FR16 | BR08 | Kế toán | Đối chiếu → CongNo/ChiTiet | Tạo nợ cùng giao dịch hợp lệ | UNIQUE HoaDonMuaHangId, FK | 16 | T01, T02, T10_loi_sau_tao_no* |
| FR17 | BR09/10 | Kế toán | ThanhToan/GhiNhan | Khóa nợ, đọc lại số dư, nonce | GiaoDichThanhToan, CHECK tiền, UNIQUE mã/nonce | 17 | T01, T07_hai_phien_tra*, T10_loi_sau_thanh_toan* |
| FR18 | BR10/11 | Kế toán/quản lý đọc | CongNo/DanhSach, ChiTiet | Tổng từng nợ, không nhân qua join | Nợ 1–N giao dịch | 18 | FR18_FR19_cong_no_khong_nhan_doi*, T08 |
| FR19 | BR12 | Quản lý/kế toán/admin đọc | TrangChu, BaoCao/DanhSach/Xuat | BaoCaoService/DieuHanhService | Chỉ HD hợp lệ; nhóm NCC ID/mã; ngày chứng từ | 19 | T08 độc lập, BaoCaoTests, T11 CSV |
| FR20 | BR11/12 | Theo quyền và chủ phiếu | TraCuu, bộ lọc/phân trang | Truy vấn scoped, TrangAsync | Index FK/trạng thái/ngày; SELECT không sửa | 19 | FR20_loc*, T11 tìm mã/viewport |
| FR21 | BR11, hướng dẫn thầy | Theo quyền; admin đọc audit | Chi tiết chứng từ, NhatKy | Audit cùng transaction, chain ViewComponent | Lịch sử duyệt/đối chiếu/LichSuThaoTac | 20 | T01/T06/T10, DATA_TRANSACTION |

## Hai mươi tiêu chí nghiệm thu của bản triển khai

| Mã | Điều kiện có thể kiểm tra | Minh chứng chính |
| --- | --- | --- |
| AC-TQ01 | Bảy tài khoản đúng vai trò đăng nhập; sai mật khẩu không có phiên | FR01 theories, T09 |
| AC-TQ02 | POST đăng xuất kết thúc phiên; CSRF không hợp lệ bị chặn | FR02, FR08_thieu_antiforgery |
| AC-TQ03 | Sai vai trò/khóa/mất quyền/IDOR/tự duyệt không ghi được | FR03, PasskeyTests, T09 |
| AC-TQ04 | Mã danh mục không trùng; ngừng dùng không xóa chứng từ cũ | DanhMucTests, DATA_FK/RESTRICT |
| AC-TQ05 | NCC phân biệt theo ID/mã dù trùng tên | FR05*, FR19_tach_nha_cung_cap_trung_ten |
| AC-TQ06 | Phiếu mới đúng bộ phận hồ sơ, ngày/lý do/lượng và dòng hợp lệ | T01/T04 |
| AC-TQ07 | Chỉ chủ phiếu sửa nháp/gửi/hủy đúng vòng đời; lịch sử còn | FR07*, FR06_FR07_huy* |
| AC-TQ08 | Duyệt ràng buộc người, chứng từ, phiên bản, hành động và bằng chứng một lần | PhienXacThucTests, FR08*, PasskeyTests |
| AC-TQ09 | Giá nguồn có đủ vật tư/lượng; hết hạn không chọn được | FR09*, T01/T05 |
| AC-TQ10 | So sánh cùng khối lượng; chọn một có lý do/người/thời điểm | T01, ảnh T11_02 |
| AC-TQ11 | Một yêu cầu tối đa một đơn; không nhận giá client | UNIQUE SQL, T01, FR11* |
| AC-TQ12 | Đơn từ chối sửa phiên bản cùng ID, gửi/duyệt lại, giữ lịch sử | T04_don_tu_choi_sua_phien_ban* |
| AC-TQ13 | 20 nhận/2 hỏng chỉ 18 tốt; bù có căn cứ, đúng hạn mức | T02, T03, T07 nhận đồng thời |
| AC-TQ14 | Giữ tổng NCC kê khai; sửa/hủy/thay thế chưa chốt có dấu vết; chốt thì khóa | T06_sua*, T06_thay_the* |
| AC-TQ15 | Đối chiếu từng dòng, không dùng lại tốt, không bù trừ sai giá | T03, T07_hai_hoa_don* |
| AC-TQ16 | Hóa đơn hợp lệ có tối đa một nợ; sai không tạo nợ | T01/T02, UNIQUE, T10 |
| AC-TQ17 | Nhiều lần trả; hai phiên không trả vượt số dư; gửi lại không nhân đôi | T01/T07/T10 |
| AC-TQ18 | Còn nợ tính đúng theo từng nợ và mọi kỳ | BaoCaoTests, T08 |
| AC-TQ19 | KPI, bộ lọc/CSV và SQL khớp; giao diện không tràn tại bốn viewport | T08/T11, ảnh và JSON |
| AC-TQ20 | Truy được trước/sau, người/thời điểm; lỗi lưu rollback cả audit | T01/T06/T10 |

Phần đạt của từng ca và phần chưa kiểm trên thiết bị/người dùng thật phải đọc cùng `KiemThu.md`; số lượng test tự động không thay thế việc đối chiếu bảng 35 quy tắc còn thiếu.
