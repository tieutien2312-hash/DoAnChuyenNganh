using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Services;

public class BaoCaoService
{
    private readonly CoSoDuLieuGoc _coSoDuLieu;

    public BaoCaoService(CoSoDuLieuGoc coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    public async Task<BaoCaoViewModel> LayBaoCaoAsync(DateTime tuNgay, DateTime denNgay,int? boPhanId=null,int? nhaCungCapId=null,int? nhomId=null)
    {
        var dauKy = tuNgay.Date;
        var dauKyUtc = DAChuyenNganh.Services.QuyUoc.DauNgayUtc(tuNgay);
        var yeuCauTrongKy = _coSoDuLieu.YeuCauMua.AsNoTracking().Where(x=>x.NgayTao>=dauKyUtc);
        var donTrongKy = _coSoDuLieu.DonDatHang.AsNoTracking().Where(x=>x.NgayLap>=dauKyUtc);
        var phieuTrongKy = _coSoDuLieu.PhieuNhapHang.AsNoTracking().Where(x=>x.NgayNhap>=dauKy);
        var thanhToanTrongKy = _coSoDuLieu.GiaoDichThanhToan.AsNoTracking().Where(x=>x.NgayThanhToan>=dauKy);
        var hoaDonHopLe = _coSoDuLieu.HoaDonMuaHang.AsNoTracking()
            .Where(x => x.TrangThai == "HopLe" && x.NgayHoaDon >= dauKy);
        var congNo=_coSoDuLieu.CongNoPhaiTra.AsNoTracking().AsQueryable();
        var choDoiChieu=_coSoDuLieu.HoaDonMuaHang.AsNoTracking().Where(x=>x.TrangThai=="ChoDoiChieu");
        if(boPhanId.HasValue)choDoiChieu=choDoiChieu.Where(x=>x.DonDatHang!.YeuCauMua!.BoPhanId==boPhanId);
        if(nhaCungCapId.HasValue)choDoiChieu=choDoiChieu.Where(x=>x.NhaCungCapId==nhaCungCapId);
        if(boPhanId.HasValue){hoaDonHopLe=hoaDonHopLe.Where(x=>x.DonDatHang!.YeuCauMua!.BoPhanId==boPhanId);thanhToanTrongKy=thanhToanTrongKy.Where(x=>x.CongNoPhaiTra!.HoaDonMuaHang!.DonDatHang!.YeuCauMua!.BoPhanId==boPhanId);congNo=congNo.Where(x=>x.HoaDonMuaHang!.DonDatHang!.YeuCauMua!.BoPhanId==boPhanId);yeuCauTrongKy=yeuCauTrongKy.Where(x=>x.BoPhanId==boPhanId);donTrongKy=donTrongKy.Where(x=>x.YeuCauMua!.BoPhanId==boPhanId);phieuTrongKy=phieuTrongKy.Where(x=>x.DonDatHang!.YeuCauMua!.BoPhanId==boPhanId);}
        if(nhaCungCapId.HasValue){hoaDonHopLe=hoaDonHopLe.Where(x=>x.NhaCungCapId==nhaCungCapId);thanhToanTrongKy=thanhToanTrongKy.Where(x=>x.CongNoPhaiTra!.NhaCungCapId==nhaCungCapId);congNo=congNo.Where(x=>x.NhaCungCapId==nhaCungCapId);donTrongKy=donTrongKy.Where(x=>x.NhaCungCapId==nhaCungCapId);phieuTrongKy=phieuTrongKy.Where(x=>x.DonDatHang!.NhaCungCapId==nhaCungCapId);yeuCauTrongKy=yeuCauTrongKy.Where(x=>_coSoDuLieu.DonDatHang.Any(d=>d.YeuCauMuaId==x.Id&&d.NhaCungCapId==nhaCungCapId));}
        // An inclusive end date must also work for 31/12/9999, without AddDays overflowing.
        if(denNgay.Date<DateTime.MaxValue.Date)
        {
            var hetKy=denNgay.Date.AddDays(1);
            var hetKyUtc=DAChuyenNganh.Services.QuyUoc.DauNgayUtc(hetKy);
            hoaDonHopLe=hoaDonHopLe.Where(x=>x.NgayHoaDon<hetKy);
            yeuCauTrongKy=yeuCauTrongKy.Where(x=>x.NgayTao<hetKyUtc);
            donTrongKy=donTrongKy.Where(x=>x.NgayLap<hetKyUtc);
            phieuTrongKy=phieuTrongKy.Where(x=>x.NgayNhap<hetKy);
            thanhToanTrongKy=thanhToanTrongKy.Where(x=>x.NgayThanhToan<hetKy);
        }

        var chiPhiTheoThang = await hoaDonHopLe
            .GroupBy(x => new { x.NgayHoaDon.Year, x.NgayHoaDon.Month })
            .Select(x => new BaoCaoTheoThangViewModel
            {
                Nam = x.Key.Year,
                Thang = x.Key.Month,
                TongTien = x.Sum(y => y.TongTien)
            }).OrderBy(x => x.Nam).ThenBy(x => x.Thang).ToListAsync();

        var thanhToanTheoThang = await thanhToanTrongKy
            .GroupBy(x => new { x.NgayThanhToan.Year, x.NgayThanhToan.Month })
            .Select(x => new BaoCaoTheoThangViewModel
            {
                Nam = x.Key.Year,
                Thang = x.Key.Month,
                TongTien = x.Sum(y => y.SoTien)
            }).OrderBy(x => x.Nam).ThenBy(x => x.Thang).ToListAsync();

        var muaTheoNhaCungCap = await hoaDonHopLe
            .GroupBy(x => new {x.NhaCungCapId,x.NhaCungCap!.MaNhaCungCap,x.NhaCungCap.TenNhaCungCap})
            .Select(x => new BaoCaoTheoNhaCungCapViewModel
            {
                NhaCungCapId=x.Key.NhaCungCapId,
                MaNhaCungCap=x.Key.MaNhaCungCap,
                TenNhaCungCap = x.Key.TenNhaCungCap,
                TongTien = x.Sum(y => y.TongTien)
            }).OrderByDescending(x => x.TongTien).ThenBy(x=>x.MaNhaCungCap).ToListAsync();

        var chiTiet=_coSoDuLieu.ChiTietHoaDonMuaHang.AsNoTracking().Where(x=>hoaDonHopLe.Select(h=>h.Id).Contains(x.HoaDonMuaHangId));
        if(nhomId.HasValue)chiTiet=chiTiet.Where(x=>x.ChiTietDonDatHang!.VatTu!.DanhMucVatTuId==nhomId);
        var theoBo=await chiTiet.GroupBy(x=>new{x.HoaDonMuaHang!.DonDatHang!.YeuCauMua!.BoPhanId,x.HoaDonMuaHang.DonDatHang.YeuCauMua.BoPhan!.MaBoPhan,x.HoaDonMuaHang.DonDatHang.YeuCauMua.BoPhan.TenBoPhan}).Select(g=>new ChiPhiPhanTich(g.Key.BoPhanId,g.Key.MaBoPhan,g.Key.TenBoPhan,g.Sum(x=>Math.Round(x.SoLuong*x.DonGia,2)))).ToListAsync();
        var theoNhom=await chiTiet.GroupBy(x=>new{x.ChiTietDonDatHang!.VatTu!.DanhMucVatTuId,x.ChiTietDonDatHang.VatTu.DanhMucVatTu!.MaDanhMuc,x.ChiTietDonDatHang.VatTu.DanhMucVatTu.TenDanhMuc}).Select(g=>new ChiPhiPhanTich(g.Key.DanhMucVatTuId,g.Key.MaDanhMuc,g.Key.TenDanhMuc,g.Sum(x=>Math.Round(x.SoLuong*x.DonGia,2)))).ToListAsync();
        var cacKhoanCongNo = await congNo
            .Select(x => new
            {
                x.TongTienPhaiTra,
                x.HanThanhToan,
                DaThanhToan = x.GiaoDich.Sum(y => (decimal?)y.SoTien) ?? 0
            }).ToListAsync();
        var soDuCongNo = cacKhoanCongNo.Select(x => new
        {
            ConNo = Math.Max(0, x.TongTienPhaiTra - x.DaThanhToan),
            QuaHan = x.HanThanhToan.Date < DAChuyenNganh.Services.QuyUoc.HomNay
        }).ToList();

        return new BaoCaoViewModel
        {
            BoPhanId=boPhanId,NhaCungCapId=nhaCungCapId,NhomId=nhomId,TheoBoPhan=theoBo.OrderByDescending(x=>x.SoTien).ToList(),TheoNhom=theoNhom.OrderByDescending(x=>x.SoTien).ToList(),
            BoPhan=await _coSoDuLieu.BoPhan.OrderBy(x=>x.TenBoPhan).Select(x=>new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(x.MaBoPhan+" · "+x.TenBoPhan,x.Id.ToString())).ToListAsync(),
            Nhom=await _coSoDuLieu.DanhMucVatTu.OrderBy(x=>x.TenDanhMuc).Select(x=>new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(x.MaDanhMuc+" · "+x.TenDanhMuc,x.Id.ToString())).ToListAsync(),
            NhaCungCap=await _coSoDuLieu.NhaCungCap.OrderBy(x=>x.MaNhaCungCap).Select(x=>new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(x.MaNhaCungCap+" · "+x.TenNhaCungCap,x.Id.ToString())).ToListAsync(),
            TuNgay = dauKy,
            DenNgay = denNgay.Date,
            SoYeuCau = await yeuCauTrongKy.CountAsync(),
            SoDonDatHang = await donTrongKy.CountAsync(),
            SoPhieuNhap = await phieuTrongKy.CountAsync(),
            SoHoaDonChuaDoiChieu = await choDoiChieu.CountAsync(),
            TongCongNo = cacKhoanCongNo.Sum(x => x.TongTienPhaiTra),
            TongDaThanhToan = cacKhoanCongNo.Sum(x => x.DaThanhToan),
            TongConNo = soDuCongNo.Sum(x => x.ConNo),
            CongNoQuaHan = soDuCongNo.Where(x => x.QuaHan).Sum(x => x.ConNo),
            TongChiPhi = chiPhiTheoThang.Sum(x => x.TongTien),
            TongThanhToanTrongKy = thanhToanTheoThang.Sum(x => x.TongTien),
            ChiPhiTheoThang = chiPhiTheoThang,
            ThanhToanTheoThang = thanhToanTheoThang,
            MuaHangTheoNhaCungCap = muaTheoNhaCungCap
        };
    }
}
