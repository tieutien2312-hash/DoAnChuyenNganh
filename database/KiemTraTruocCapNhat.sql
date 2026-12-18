-- Chỉ SELECT. Chạy trên DB cần đánh giá trước khi xem xét migration.
SELECT @@SERVERNAME AS MayChu,DB_NAME() AS CoSoDuLieu,SERVERPROPERTY('ProductVersion') AS PhienBan;
SELECT s.name AS LuocDo,t.name AS Bang FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id ORDER BY s.name,t.name;
SELECT * FROM dbo.__EFMigrationsHistory ORDER BY MigrationId;
SELECT YeuCauMuaId,COUNT(*) AS SoDon FROM dbo.DonDatHang GROUP BY YeuCauMuaId HAVING COUNT(*)>1;
SELECT HoaDonMuaHangId,COUNT(*) AS SoNo FROM dbo.CongNoPhaiTra GROUP BY HoaDonMuaHangId HAVING COUNT(*)>1;
SELECT NhaCungCapId,SoHoaDon,COUNT(*) AS SoBan FROM dbo.HoaDonMuaHang GROUP BY NhaCungCapId,SoHoaDon HAVING COUNT(*)>1;
SELECT MaGiaoDich,COUNT(*) AS SoBan FROM dbo.GiaoDichThanhToan WHERE MaGiaoDich IS NOT NULL GROUP BY MaGiaoDich HAVING COUNT(*)>1;
SELECT ct.Id AS DongPhieuSaiDon FROM dbo.ChiTietPhieuNhap ct JOIN dbo.PhieuNhapHang pn ON pn.Id=ct.PhieuNhapHangId JOIN dbo.ChiTietDonDatHang d ON d.Id=ct.ChiTietDonDatHangId WHERE d.DonDatHangId<>pn.DonDatHangId;
SELECT ct.Id AS DongHoaDonSaiDon FROM dbo.ChiTietHoaDonMuaHang ct JOIN dbo.HoaDonMuaHang hd ON hd.Id=ct.HoaDonMuaHangId JOIN dbo.ChiTietDonDatHang d ON d.Id=ct.ChiTietDonDatHangId WHERE d.DonDatHangId<>hd.DonDatHangId;
SELECT n.Id AS KhoanTraVuot FROM dbo.CongNoPhaiTra n WHERE n.TongTienPhaiTra<(SELECT COALESCE(SUM(t.SoTien),0) FROM dbo.GiaoDichThanhToan t WHERE t.CongNoPhaiTraId=n.Id);
SELECT u.Email,u.DangHoatDong,u.BoPhanId,r.Name AS VaiTro FROM dbo.AspNetUsers u JOIN dbo.AspNetUserRoles ur ON ur.UserId=u.Id JOIN dbo.AspNetRoles r ON r.Id=ur.RoleId WHERE u.Email LIKE '%@khachsan.test' ORDER BY u.Email;
