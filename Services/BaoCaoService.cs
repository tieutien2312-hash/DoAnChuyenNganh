using DAChuyenNganh.Data;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Services;

public class BaoCaoService
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public BaoCaoService(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    public async Task<BaoCaoViewModel> LayBaoCaoAsync(DateTime tuNgay, DateTime denNgay)
    {
        var dauKy = tuNgay.Date;
        var yeuCauTrongKy = _coSoDuLieu.YeuCauMua.AsNoTracking().Where(x=>x.NgayTao>=dauKy);
        var donTrongKy = _coSoDuLieu.DonDatHang.AsNoTracking().Where(x=>x.NgayLap>=dauKy);
        var phieuTrongKy = _coSoDuLieu.PhieuNhapHang.AsNoTracking().Where(x=>x.NgayNhap>=dauKy);
        var thanhToanTrongKy = _coSoDuLieu.GiaoDichThanhToan.AsNoTracking().Where(x=>x.NgayThanhToan>=dauKy);
        var hoaDonHopLe = _coSoDuLieu.HoaDonMuaHang.AsNoTracking()
            .Where(x => x.TrangThai == "HopLe" && x.NgayHoaDon >= dauKy);
        // An inclusive end date must also work for 31/12/9999, without AddDays overflowing.
        if(denNgay.Date<DateTime.MaxValue.Date)
        {
            var hetKy=denNgay.Date.AddDays(1);
            hoaDonHopLe=hoaDonHopLe.Where(x=>x.NgayHoaDon<hetKy);
            yeuCauTrongKy=yeuCauTrongKy.Where(x=>x.NgayTao<hetKy);
            donTrongKy=donTrongKy.Where(x=>x.NgayLap<hetKy);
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

        var cacKhoanCongNo = await _coSoDuLieu.CongNoPhaiTra.AsNoTracking()
            .Select(x => new
            {
                x.TongTienPhaiTra,
                x.HanThanhToan,
                DaThanhToan = x.GiaoDich.Sum(y => (decimal?)y.SoTien) ?? 0
            }).ToListAsync();
        var soDuCongNo = cacKhoanCongNo.Select(x => new
        {
            ConNo = Math.Max(0, x.TongTienPhaiTra - x.DaThanhToan),
            QuaHan = x.HanThanhToan.Date < DateTime.Today
        }).ToList();

        return new BaoCaoViewModel
        {
            TuNgay = dauKy,
            DenNgay = denNgay.Date,
            SoYeuCau = await yeuCauTrongKy.CountAsync(),
            SoDonDatHang = await donTrongKy.CountAsync(),
            SoPhieuNhap = await phieuTrongKy.CountAsync(),
            SoHoaDonChuaDoiChieu = await _coSoDuLieu.HoaDonMuaHang.CountAsync(x => x.TrangThai == "ChoDoiChieu"),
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
