-- CHỈ ĐỌC. Chọn đúng CSDL dev trong SSMS; thay mã đơn bằng mã đang xem.
SELECT @@SERVERNAME AS MayChu, DB_NAME() AS CoSoDuLieu, SERVERPROPERTY('ProductVersion') AS PhienBan;
DECLARE @SoDon nvarchar(30)=N'TQ-DDH-KY0';
DECLARE @DonId int=(SELECT Id FROM dbo.DonDatHang WHERE SoDonDatHang=@SoDon);
;WITH Nhan AS (
 SELECT ChiTietDonDatHangId,SUM(SoLuongThucNhan) ThucNhan,SUM(SoLuongHong) Hong,SUM(SoLuongThucNhan-SoLuongHong) Tot
 FROM dbo.ChiTietPhieuNhap GROUP BY ChiTietDonDatHangId
),Dung AS (
 SELECT ct.ChiTietDonDatHangId,SUM(ct.SoLuong) DaDung FROM dbo.ChiTietHoaDonMuaHang ct
 JOIN dbo.HoaDonMuaHang hd ON hd.Id=ct.HoaDonMuaHangId AND hd.TrangThai=N'HopLe' GROUP BY ct.ChiTietDonDatHangId
)
SELECT d.SoDonDatHang,d.TrangThai,ct.Id DongDonId,v.MaVatTu,v.TenVatTu,v.DonViTinh,ct.SoLuong Dat,
 COALESCE(n.ThucNhan,0) ThucNhan,COALESCE(n.Hong,0) Hong,COALESCE(n.Tot,0) Tot,
 ct.SoLuong-COALESCE(n.Tot,0) ThieuTot,COALESCE(u.DaDung,0) DaDung,
 COALESCE(n.Tot,0)-COALESCE(u.DaDung,0) ConDuDoiChieu
FROM dbo.DonDatHang d JOIN dbo.ChiTietDonDatHang ct ON ct.DonDatHangId=d.Id
JOIN dbo.VatTu v ON v.Id=ct.VatTuId LEFT JOIN Nhan n ON n.ChiTietDonDatHangId=ct.Id LEFT JOIN Dung u ON u.ChiTietDonDatHangId=ct.Id WHERE d.Id=@DonId;

SELECT yc.Id YeuCauId,yc.SoYeuCau,bg.Id BaoGiaId,bg.SoBaoGia,bg.LyDoLuaChon,bg.NguoiLuaChonId,bg.ThoiDiemLuaChon,
 d.Id DonId,d.SoDonDatHang,pn.Id PhieuNhanId,pn.SoPhieuNhap,hd.Id HoaDonId,hd.SoHoaDon,hd.TongTien,hd.TrangThai
FROM dbo.DonDatHang d JOIN dbo.YeuCauMua yc ON yc.Id=d.YeuCauMuaId LEFT JOIN dbo.BaoGia bg ON bg.Id=d.BaoGiaId
LEFT JOIN dbo.PhieuNhapHang pn ON pn.DonDatHangId=d.Id LEFT JOIN dbo.HoaDonMuaHang hd ON hd.DonDatHangId=d.Id WHERE d.Id=@DonId;
-- Bảng trên thể hiện nhánh chứng từ, không cộng tiền trực tiếp sau phép nối nhiều nhánh.
SELECT hd.SoHoaDon,hd.TrangThai,k.Id LanDoiChieuId,k.HopLe,k.ThoiDiem,k.NguoiThucHienId,k.GhiChu FROM dbo.HoaDonMuaHang hd
LEFT JOIN dbo.KetQuaDoiChieu k ON k.HoaDonMuaHangId=hd.Id WHERE hd.DonDatHangId=@DonId ORDER BY hd.Id,k.Id;
SELECT bb.SoBienBan,bb.ChiTietPhieuNhapGocId,bb.SoLuongDuocBu,bb.NguoiLapId,bb.ThoiDiem,bb.LyDo,
 (SELECT COALESCE(SUM(ct.SoLuongThucNhan),0) FROM dbo.PhieuNhapHang pn JOIN dbo.ChiTietPhieuNhap ct ON ct.PhieuNhapHangId=pn.Id WHERE pn.BienBanGiaoBuId=bb.Id) DaNhanBu
FROM dbo.BienBanGiaoBu bb JOIN dbo.ChiTietPhieuNhap g ON g.Id=bb.ChiTietPhieuNhapGocId JOIN dbo.PhieuNhapHang p ON p.Id=g.PhieuNhapHangId WHERE p.DonDatHangId=@DonId;
SELECT n.Id CongNoId,hd.SoHoaDon,n.TongTienPhaiTra,COALESCE(tt.DaTra,0) DaTra,n.TongTienPhaiTra-COALESCE(tt.DaTra,0) ConNo
FROM dbo.CongNoPhaiTra n JOIN dbo.HoaDonMuaHang hd ON hd.Id=n.HoaDonMuaHangId
OUTER APPLY(SELECT SUM(t.SoTien) DaTra FROM dbo.GiaoDichThanhToan t WHERE t.CongNoPhaiTraId=n.Id) tt WHERE hd.DonDatHangId=@DonId;
