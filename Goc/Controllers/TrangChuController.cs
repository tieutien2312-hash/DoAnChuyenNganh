using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize]
public class TrangChuController : Controller
{
    private readonly CoSoDuLieuGoc _coSoDuLieu;

    public TrangChuController(CoSoDuLieuGoc coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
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

        return View(moHinh);
    }
}
