-- CHỈ ĐỌC. Đối soát bộ MAU26 và hồ sơ KT26 trên schema gốc; không tạo/sửa/xóa bảng.
SELECT DB_NAME() AS DatabaseName,
 (SELECT COUNT(*) FROM sys.tables) AS SoBang,
 (SELECT COUNT(*) FROM dbo.__EFMigrationsHistory) AS SoMigration,
 (SELECT COUNT(*) FROM dbo.AspNetUsers) AS SoTaiKhoan,
 (SELECT COUNT(*) FROM dbo.YeuCauMua WHERE SoYeuCau LIKE N'MAU26-%') AS YeuCauMau,
 (SELECT COUNT(*) FROM dbo.BaoGia WHERE SoBaoGia LIKE N'MAU26-%') AS BaoGiaMau,
 (SELECT COUNT(*) FROM dbo.DonDatHang WHERE SoDonDatHang LIKE N'MAU26-%') AS DonMau,
 (SELECT COUNT(*) FROM dbo.PhieuNhapHang WHERE SoPhieuNhap LIKE N'MAU26-%') AS PhieuNhapMau,
 (SELECT COUNT(*) FROM dbo.HoaDonMuaHang WHERE SoHoaDon LIKE N'MAU26-%') AS HoaDonMau;

SELECT N'TongDonKhongKhopChiTiet' AS PhepKiem,COUNT(*) AS SoLoi
FROM dbo.DonDatHang d
WHERE d.TongTien<>(SELECT COALESCE(SUM(ROUND(c.SoLuong*c.DonGia,2)),0) FROM dbo.ChiTietDonDatHang c WHERE c.DonDatHangId=d.Id)
UNION ALL
SELECT N'TongHoaDonKhongKhopChiTiet',COUNT(*) FROM dbo.HoaDonMuaHang h
WHERE h.TongTien<>(SELECT COALESCE(SUM(ROUND(c.SoLuong*c.DonGia,2)),0) FROM dbo.ChiTietHoaDonMuaHang c WHERE c.HoaDonMuaHangId=h.Id)
UNION ALL
SELECT N'CongNoTuHoaDonChuaHopLe',COUNT(*) FROM dbo.CongNoPhaiTra n JOIN dbo.HoaDonMuaHang h ON h.Id=n.HoaDonMuaHangId WHERE h.TrangThai<>N'HopLe' OR n.TongTienPhaiTra<>h.TongTien
UNION ALL
SELECT N'ThanhToanVuotCongNo',COUNT(*) FROM dbo.CongNoPhaiTra n
WHERE n.TongTienPhaiTra<(SELECT COALESCE(SUM(t.SoTien),0) FROM dbo.GiaoDichThanhToan t WHERE t.CongNoPhaiTraId=n.Id)
UNION ALL
SELECT N'HoaDonHopLeSaiNhaCungCap',COUNT(*) FROM dbo.HoaDonMuaHang h JOIN dbo.DonDatHang d ON d.Id=h.DonDatHangId WHERE h.TrangThai=N'HopLe' AND h.NhaCungCapId<>d.NhaCungCapId
UNION ALL
SELECT N'HoaDonHopLeSaiDonGia',COUNT(*) FROM dbo.ChiTietHoaDonMuaHang c JOIN dbo.HoaDonMuaHang h ON h.Id=c.HoaDonMuaHangId JOIN dbo.ChiTietDonDatHang d ON d.Id=c.ChiTietDonDatHangId WHERE h.TrangThai=N'HopLe' AND c.DonGia<>d.DonGia
UNION ALL
SELECT N'HoaDonHopLeVuotHangTot',COUNT(*) FROM dbo.ChiTietDonDatHang d
WHERE (SELECT COALESCE(SUM(c.SoLuong),0) FROM dbo.ChiTietHoaDonMuaHang c JOIN dbo.HoaDonMuaHang h ON h.Id=c.HoaDonMuaHangId WHERE c.ChiTietDonDatHangId=d.Id AND h.TrangThai=N'HopLe')
    >(SELECT COALESCE(SUM(p.SoLuongThucNhan-p.SoLuongHong),0) FROM dbo.ChiTietPhieuNhap p WHERE p.ChiTietDonDatHangId=d.Id)
UNION ALL
SELECT N'HangTotVuotSoLuongDat',COUNT(*) FROM dbo.ChiTietDonDatHang d
WHERE d.SoLuong<(SELECT COALESCE(SUM(p.SoLuongThucNhan-p.SoLuongHong),0) FROM dbo.ChiTietPhieuNhap p WHERE p.ChiTietDonDatHangId=d.Id);

SELECT N'ChiPhiHopLeTatCaKy' AS ChiSo,COALESCE(SUM(TongTien),0) AS GiaTri FROM dbo.HoaDonMuaHang WHERE TrangThai=N'HopLe'
UNION ALL SELECT N'TongCongNo',COALESCE(SUM(TongTienPhaiTra),0) FROM dbo.CongNoPhaiTra
UNION ALL SELECT N'DaThanhToan',COALESCE(SUM(SoTien),0) FROM dbo.GiaoDichThanhToan
UNION ALL SELECT N'ConNo',(SELECT COALESCE(SUM(TongTienPhaiTra),0) FROM dbo.CongNoPhaiTra)-(SELECT COALESCE(SUM(SoTien),0) FROM dbo.GiaoDichThanhToan);
