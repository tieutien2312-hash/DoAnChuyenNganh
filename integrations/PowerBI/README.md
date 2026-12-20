# Power BI cho quy trình thu mua Tiên Quý

Dự án định nghĩa 3 trang và 12 visual, nguồn SQL Server chỉ đọc. Không chứa bản ghi database, tài khoản SQL, mật khẩu hoặc cache Power BI.

1. Giải nén cả thư mục, mở `TienQuy.pbip` bằng Power BI Desktop hỗ trợ PBIP/PBIR.
2. Sửa tham số `MayChu` và `CoSoDuLieu` trong Transform data → Edit parameters. Mặc định là localhost / ThuMuaVatTuKhachSan.
3. Chọn thông tin xác thực SQL Server của bạn rồi Refresh. Không chạy migration hoặc tạo bảng.
4. Xác nhận số liệu bằng `tools/KiemTra-PowerBI.ps1` trong source web và so với báo cáo web cùng phạm vi thời gian. Chi phí và thanh toán có ngày phát sinh khác nhau; công nợ là số dư tại lần Refresh.

## Mô hình

- DongTien: hóa đơn hợp lệ và các lần thanh toán ở hai loại dòng riêng, không cộng hai loại thành chi phí.
- CongNo: một dòng mỗi khoản phải trả, giao dịch được cộng trước khi JOIN để tránh nhân đôi số tiền.
- ChiPhi: từng dòng hóa đơn hợp lệ, nhóm theo mã kèm tên NCC/bộ phận/nhóm để không gộp các mã có tên giống nhau.
- YeuCau và DonHang: số chứng từ theo trạng thái.
- PhieuNhan: số phiếu nhận và số phiếu có hàng hỏng. Không cộng tổng số lượng khác đơn vị tính vào một chỉ số.

Ba trang phân tích toàn bộ dữ liệu đã tải. Nếu cần một kỳ riêng, đặt bộ lọc ngày trong Power BI; số dư công nợ vẫn là hiện tại và không tự phân bổ theo kỳ hóa đơn.

## Kết nối lên web

Sau khi báo cáo đã mở, Refresh, kiểm tra và được publish lên workspace của bạn, đặt `PowerBI:ReportId`, `PowerBI:WorkspaceId`, và tùy chọn `PowerBI:TenantId` trong cấu hình riêng của web. Các giá trị phải là GUID. Trang Báo cáo → Phân tích với Power BI dùng secure embed của Microsoft; người xem cần đăng nhập và quyền truy cập báo cáo tương ứng. Không dùng Publish to web công khai cho dữ liệu của nhóm.

## Mức kiểm chứng

Đã kiểm tra 21 file định nghĩa theo schema Microsoft chính thức, liên kết project/model, 6 bảng, 3 trang, 12 visual, các trường tham chiếu và gói tải trên web. Sáu truy vấn SELECT đã chạy thành công trên SQL Server gốc. Trong source web có tools/KiemTra-DinhDangPowerBI.ps1 (PowerShell 7.4+, Internet) và tools/KiemTra-PowerBI.ps1 để chạy lại. Những kiểm tra này chưa thay thế mở và Refresh thực tế bằng Power BI Desktop hoặc Power BI Service. Chưa có .pbix/cache dữ liệu hay báo cáo đã publish kèm dự án. Cần hoàn tất bước kiểm chứng trên tài khoản Microsoft của người vận hành trước khi ghi nhận nghiệm thu Power BI.

Nguồn định dạng: [Microsoft PBIP](https://learn.microsoft.com/en-us/power-bi/developer/projects/projects-overview), [semantic model](https://learn.microsoft.com/en-us/power-bi/developer/projects/projects-dataset), [PBIR](https://learn.microsoft.com/en-us/power-bi/developer/projects/projects-report), [secure embed](https://learn.microsoft.com/en-us/power-bi/collaborate-share/service-embed-secure).
