using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DAChuyenNganh.Goc.Services;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize]
public class TrangChuController : Controller
{
    private readonly CoSoDuLieuGoc _coSoDuLieu;

    private readonly BaoCaoService _baoCao;
    public TrangChuController(CoSoDuLieuGoc coSoDuLieu, BaoCaoService baoCao)
    {
        _coSoDuLieu = coSoDuLieu;
        _baoCao = baoCao;
    }

    public async Task<IActionResult> DanhSach()
    {
        var moHinh = new TrangChuViewModel
        {
            SoVatTu = await _coSoDuLieu.VatTu.CountAsync(x => x.DangHoatDong),
            SoNhaCungCap = await _coSoDuLieu.NhaCungCap.CountAsync(x => x.DangHoatDong),
            SoYeuCauChoDuyet = await _coSoDuLieu.YeuCauMua.CountAsync(x => x.TrangThai == "ChoPheDuyet"),
            SoHoaDonChoDoiChieu = await _coSoDuLieu.HoaDonMuaHang.CountAsync(x => x.TrangThai == "ChoDoiChieu")
        };

        moHinh.SoDonChoDuyet = await _coSoDuLieu.DonDatHang.CountAsync(x => x.TrangThai == "ChoPheDuyet");
        moHinh.SoDonChoNhan = await _coSoDuLieu.DonDatHang.CountAsync(x => x.TrangThai == "DaPheDuyet" || x.TrangThai == "DaGiaoMotPhan");
        if (User.IsInRole(VaiTroHeThong.QuanTriVien) || User.IsInRole(VaiTroHeThong.NhanVienBoPhan) || User.IsInRole(VaiTroHeThong.NguoiPheDuyet) || User.IsInRole(VaiTroHeThong.NhanVienThuMua))
        {
            var requests = _coSoDuLieu.YeuCauMua.AsNoTracking().Include(x => x.BoPhan).AsQueryable();
            if (User.IsInRole(VaiTroHeThong.NhanVienBoPhan) && !User.IsInRole(VaiTroHeThong.QuanTriVien))
            { var id = User.FindFirstValue(ClaimTypes.NameIdentifier); requests = requests.Where(x => x.NguoiTaoId == id); }
            moHinh.YeuCauGanDay = await requests.OrderByDescending(x => x.NgayTao).ThenByDescending(x => x.Id).Take(6).ToListAsync();
        }
        if (!User.IsInRole(VaiTroHeThong.NhanVienBoPhan) && !User.IsInRole(VaiTroHeThong.QuanLyKhachSan))
            moHinh.DonGanDay = await _coSoDuLieu.DonDatHang.AsNoTracking().Include(x => x.NhaCungCap).OrderByDescending(x => x.NgayLap).ThenByDescending(x => x.Id).Take(6).ToListAsync();
        if (User.IsInRole(VaiTroHeThong.QuanTriVien) || User.IsInRole(VaiTroHeThong.KeToan) || User.IsInRole(VaiTroHeThong.QuanLyKhachSan))
            moHinh.TaiChinh = await _baoCao.LayBaoCaoAsync(new DateTime(DAChuyenNganh.Services.QuyUoc.HomNay.Year, DAChuyenNganh.Services.QuyUoc.HomNay.Month, 1).AddMonths(-5), DAChuyenNganh.Services.QuyUoc.HomNay);
        return View(moHinh);
    }
}
