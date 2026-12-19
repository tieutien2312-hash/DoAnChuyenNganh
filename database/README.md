# Cơ sở dữ liệu Tiên Quý

> Cập nhật 19/12/2026: DB demo và các DB thử đã được xóa theo yêu cầu. Bản hiện hành chạy schema gốc, không cần các script tạo/cập nhật bên dưới. Không áp dụng migration mở rộng vào ThuMuaVatTuKhachSan. Xem [README hiện hành](../README.md).

Ứng dụng hiện chạy trên SQL Server mặc định `localhost`, Windows Authentication, máy đã xác minh `LAPTOP-2M0DQDG7`, SQL Server `16.0.1000.6`.

- DB chính `ThuMuaVatTuKhachSan`: chỉ đọc để xác minh; không áp dụng migration mới, không sửa dữ liệu hoặc schema `Tuan4`.
- DB demo: `ThuMuaVatTuKhachSan_KiemThu_TienQuy_20261217`, có 9 migrations. Profile `tienquy` chọn đúng DB này.
- DB tích hợp: tên duy nhất `ThuMuaVatTuKhachSan_Test_KiemThu_<guid>`; fixture kiểm tra tên trước migration. DB được giữ sau khi test. DB thử script dùng tiền tố `ThuMua_KiemThu_Script_`.

## Tạo và cập nhật bản thử

Chạy `KiemTraTruocCapNhat.sql` trong đúng DB của SSMS. Đối chiếu tên máy, tên DB, lịch sử migration, dòng trùng và dòng sai nguồn. Nếu có xung đột, giữ nguyên DB, xử lý trên bản phục hồi riêng và lập phương án trước khi sửa nguồn.

`TaoCoSoDuLieu.sql` là script idempotent tạo từ EF Core 8.0.19, gồm 9 migrations và bốn trigger kiểm tra chi tiết cùng đơn cha. Script có chốt tên `KiemThu`, không tạo/xóa database. Đọc script trước khi chạy; không dùng bản này trên DB chính. Cách phát sinh lại:

```powershell
dotnet tool restore
dotnet ef migrations list --project .\DAChuyenNganh.csproj --context QuanLyThuMuaDbContext
dotnet ef migrations script --idempotent --project .\DAChuyenNganh.csproj --context QuanLyThuMuaDbContext --output .\sql\TaoCoSoDuLieu.sql
```

Seed dùng lệnh trong README gốc, chỉ Development và tên có `KiemThu`. Mật khẩu đọc từ User Secrets; không có lệnh reset mật khẩu cũ. Chạy lại giữ các giao dịch đã có.

## Sao lưu và phục hồi

```powershell
.\database\SaoLuuPhucHoi.ps1 -ThuPhucHoi
```

Script chỉ nhận DB dev theo tiền tố đã định, dùng thư mục backup/data/log do SQL Server cung cấp, tạo tên `.bak` GUID mới, `COPY_ONLY,CHECKSUM`, `RESTORE VERIFYONLY`, rồi phục hồi sang DB thử GUID mới bằng `MOVE`. Không dùng `REPLACE`, không ghi đè DB đang có và không xóa DB thử.

Đã thực chạy ngày 17/12/2026: backup `TienQuy_62491abc999d479792664fdc18e93918.bak`; phục hồi thành `ThuMuaVatTuKhachSan_Test_KiemThu_PhucHoi_45156e9501534d57821f7c736fe71db1`, đọc lại được 20 yêu cầu. Backup nằm trong thư mục Backup của instance SQL, không đóng gói hoặc đưa Git. Kiểm tra này chứng minh bản sao dev phục hồi được trên chính instance; chưa chứng minh phục hồi ở máy khác hay kế hoạch RPO/RTO sản xuất.

## Đối soát

`DoiChieuChungTu.sql`: thay mã đơn để lần theo FK và tính hàng tốt, lượng đã dùng, biên bản bù, lịch sử và nợ. `DoiChieuBaoCao.sql`: đối chiếu KPI theo kỳ và nợ hiện tại. Ca T08 chính xác 2.000.000 / 1.200.000 / 1.600.000 dùng DB độc lập ghi trong `docs/MinhChungTienQuy/T08-doclap.json`.

Tài liệu kỹ thuật: Microsoft, “Restore a Database Backup Using SSMS”, [Online]. Available: https://learn.microsoft.com/en-us/sql/relational-databases/backup-restore/restore-a-database-backup-using-ssms?view=sql-server-ver16. Truy cập 17/12/2026.
