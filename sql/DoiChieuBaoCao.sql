-- Chon dung CSDL kiem thu trong SSMS. Doi khoang ngay theo kich ban can doi chieu.
-- So lieu trong ky: ngay chung tu. Cong no/cho doi chieu: hien tai, tat ca cac ky.
DECLARE @TuNgay date=DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1);
DECLARE @DenNgay date=CONVERT(date,GETDATE());
DECLARE @HomNay date=CONVERT(date,GETDATE());
-- BAT_DAU_TRUY_VAN
;WITH DaTra AS (
    SELECT CongNoPhaiTraId,SUM(SoTien) AS SoTien FROM GiaoDichThanhToan GROUP BY CongNoPhaiTraId
), SoDu AS (
    SELECT c.Id,c.TongTienPhaiTra,COALESCE(t.SoTien,0) AS DaTra,
        CASE WHEN c.TongTienPhaiTra>COALESCE(t.SoTien,0) THEN c.TongTienPhaiTra-COALESCE(t.SoTien,0) ELSE 0 END AS ConNo,
        c.HanThanhToan
    FROM CongNoPhaiTra c LEFT JOIN DaTra t ON t.CongNoPhaiTraId=c.Id
)
SELECT
 (SELECT COUNT(*) FROM YeuCauMua WHERE CONVERT(date,NgayTao) BETWEEN @TuNgay AND @DenNgay) AS SoYeuCau,
 (SELECT COUNT(*) FROM DonDatHang WHERE CONVERT(date,NgayLap) BETWEEN @TuNgay AND @DenNgay) AS SoDonDatHang,
 (SELECT COUNT(*) FROM PhieuNhapHang WHERE CONVERT(date,NgayNhap) BETWEEN @TuNgay AND @DenNgay) AS SoPhieuNhap,
 (SELECT COUNT(*) FROM HoaDonMuaHang WHERE TrangThai='ChoDoiChieu') AS SoHoaDonChuaDoiChieu,
 (SELECT COALESCE(SUM(TongTien),0) FROM HoaDonMuaHang WHERE TrangThai='HopLe' AND CONVERT(date,NgayHoaDon) BETWEEN @TuNgay AND @DenNgay) AS TongChiPhi,
 (SELECT COALESCE(SUM(SoTien),0) FROM GiaoDichThanhToan WHERE CONVERT(date,NgayThanhToan) BETWEEN @TuNgay AND @DenNgay) AS TongThanhToanTrongKy,
 COALESCE(SUM(TongTienPhaiTra),0) AS TongCongNo,COALESCE(SUM(DaTra),0) AS TongDaThanhToan,
 COALESCE(SUM(ConNo),0) AS TongConNo,
 COALESCE(SUM(CASE WHEN CONVERT(date,HanThanhToan)<@HomNay THEN ConNo ELSE 0 END),0) AS CongNoQuaHan
FROM SoDu;
SELECT YEAR(NgayHoaDon) AS Nam,MONTH(NgayHoaDon) AS Thang,SUM(TongTien) AS TongTien
FROM HoaDonMuaHang WHERE TrangThai='HopLe' AND CONVERT(date,NgayHoaDon) BETWEEN @TuNgay AND @DenNgay
GROUP BY YEAR(NgayHoaDon),MONTH(NgayHoaDon) ORDER BY Nam,Thang;
SELECT YEAR(NgayThanhToan) AS Nam,MONTH(NgayThanhToan) AS Thang,SUM(SoTien) AS TongTien
FROM GiaoDichThanhToan WHERE CONVERT(date,NgayThanhToan) BETWEEN @TuNgay AND @DenNgay
GROUP BY YEAR(NgayThanhToan),MONTH(NgayThanhToan) ORDER BY Nam,Thang;
SELECT n.Id AS NhaCungCapId,n.MaNhaCungCap,n.TenNhaCungCap,SUM(h.TongTien) AS TongTien
FROM HoaDonMuaHang h JOIN NhaCungCap n ON n.Id=h.NhaCungCapId
WHERE h.TrangThai='HopLe' AND CONVERT(date,h.NgayHoaDon) BETWEEN @TuNgay AND @DenNgay
GROUP BY n.Id,n.MaNhaCungCap,n.TenNhaCungCap ORDER BY TongTien DESC,n.MaNhaCungCap;
