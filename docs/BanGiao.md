# Bàn giao Tiên Quý ngày 17/12/2026

Mã nguồn phát triển ở nhánh `Abu-dev`. Bản bàn giao cục bộ được chốt ngày 17/12; ngày 18/12/2026, người dùng yêu cầu commit và đẩy bản hiện tại, gồm giao diện mới, lên đúng nhánh này. Website dùng profile `tienquy`, http://localhost:5188, DB demo riêng. Báo cáo Word gốc và DB chính được giữ nguyên.

## Nên đọc theo thứ tự

1. [Hướng dẫn bảo vệ](HuongDanBaoVe.md): bài có gì, giải thích nghiệp vụ, test chứng minh gì và mức độ thực tế.
2. [Demo](Demo.md): thao tác bảy vai trò trong 7–10 phút, các mã chứng từ thật trong DB demo.
3. [Kiểm thử](KiemThu.md): 153/153 ca đạt, 0 thất bại/0 bỏ qua, minh chứng TRX/CSV/JSON và các giới hạn.
4. [Truy vết](TruyVet.md), [thiết kế](ThietKe.md), [nghiệp vụ](NghiepVu.md): liên kết yêu cầu → quy tắc → giao diện/code → bảng → phép kiểm.
5. [README](../README.md) và [SQL](../database/README.md): chạy, cấu hình kín, seed, truy vấn đối soát, sao lưu/phục hồi.

## Gói mã nguồn

`BanGiao_TienQuy_20261217.zip` đặt ở thư mục `D:\Đồ Án Chuyên Ngành`, chứa source, tests, migrations, SQL, tài liệu mới, sơ đồ và minh chứng. Giải nén rồi mở thư mục `DoAnChuyenNganh` bằng VS Code. Cần SDK .NET 8 và SQL Server phù hợp; cài máy mới theo README, không tự có dữ liệu/tài khoản chỉ từ việc giải nén ZIP.

Gói không chứa `.git`, bin/obj/out, User Secrets, cấu hình riêng, email cục bộ, backup/DB, mật khẩu hoặc bản Word cá nhân. Source trên máy và ZIP không bao gồm các thao tác nghiệp vụ đã lưu trong SQL; dữ liệu demo được tạo bằng seed có chốt tên DB và không reset dữ liệu cũ. Lượt test giữ DB GUID riêng để đối soát trên máy hiện tại.

Danh mục ảnh và kích thước thực ở [minh chứng](MinhChungTienQuy/README.md). Ảnh được chụp từ website, không dùng ảnh mẫu làm kết quả. Viewport mô phỏng không chứng minh đã thử điện thoại vật lý. Sinh trắc thật, Gmail thật, người dùng thực và đủ bảng gốc 35 quy tắc vẫn là phần cần kiểm chứng thêm; xem giới hạn trong hướng dẫn bảo vệ.
