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
        var hetKy = denNgay.Date.AddDays(1);
        var hoaDonHopLe = _coSoDuLieu.HoaDonMuaHang.AsNoTracking()
            .Where(x => x.TrangThai == "HopLe" && x.NgayHoaDon >= dauKy && x.NgayHoaDon < hetKy);

        var chiPhiTheoThang = await hoaDonHopLe
            .GroupBy(x => new { x.NgayHoaDon.Year, x.NgayHoaDon.Month })
            .Select(x => new BaoCaoTheoThangViewModel
            {
                Nam = x.Key.Year,
                Thang = x.Key.Month,
                TongTien = x.Sum(y => y.TongTien)
            }).OrderBy(x => x.Nam).ThenBy(x => x.Thang).ToListAsync();

        var thanhToanTheoThang = await _coSoDuLieu.GiaoDichThanhToan.AsNoTracking()
            .Where(x => x.NgayThanhToan >= dauKy && x.NgayThanhToan < hetKy)
            .GroupBy(x => new { x.NgayThanhToan.Year, x.NgayThanhToan.Month })
            .Select(x => new BaoCaoTheoThangViewModel
            {
                Nam = x.Key.Year,
                Thang = x.Key.Month,
                TongTien = x.Sum(y => y.SoTien)
            }).OrderBy(x => x.Nam).ThenBy(x => x.Thang).ToListAsync();

        var muaTheoNhaCungCap = await hoaDonHopLe
            .GroupBy(x => x.NhaCungCap!.TenNhaCungCap)
            .Select(x => new BaoCaoTheoNhaCungCapViewModel
            {
                TenNhaCungCap = x.Key,
                TongTien = x.Sum(y => y.TongTien)
            }).OrderByDescending(x => x.TongTien).ToListAsync();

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
            SoYeuCau = await _coSoDuLieu.YeuCauMua.CountAsync(x => x.NgayTao >= dauKy && x.NgayTao < hetKy),
            SoDonDatHang = await _coSoDuLieu.DonDatHang.CountAsync(x => x.NgayLap >= dauKy && x.NgayLap < hetKy),
            SoPhieuNhap = await _coSoDuLieu.PhieuNhapHang.CountAsync(x => x.NgayNhap >= dauKy && x.NgayNhap < hetKy),
            SoHoaDonChuaDoiChieu = await _coSoDuLieu.HoaDonMuaHang.CountAsync(x => x.TrangThai != "HopLe"),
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
