using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize(Roles = "QuanTriVien,KeToan,QuanLyKhachSan")]
public class CongNoController : Controller
{
    private readonly CoSoDuLieuGoc _coSoDuLieu;

    public CongNoController(CoSoDuLieuGoc coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(bool quaHan = false)
    {
        var truyVan = _coSoDuLieu.CongNoPhaiTra.AsNoTracking()
            .Include(x => x.NhaCungCap).Include(x => x.HoaDonMuaHang)
            .Include(x => x.GiaoDich).AsQueryable();
        if (quaHan)
        {
            truyVan = truyVan.Where(x => x.HanThanhToan < DAChuyenNganh.Services.QuyUoc.HomNay);
        }

        var danhSach = await truyVan.OrderBy(x => x.HanThanhToan).ToListAsync();
        var cacKhoan = danhSach.Select(x =>
        {
            var daThanhToan = x.GiaoDich.Sum(y => y.SoTien);
            return new CongNoItemViewModel
            {
                CongNo = x,
                DaThanhToan = daThanhToan,
                ConNo = Math.Max(0, x.TongTienPhaiTra - daThanhToan)
            };
        }).ToList();
        return View(new DanhSachCongNoViewModel
        {
            CongNo = cacKhoan,
            TongPhaiTra = cacKhoan.Sum(x => x.CongNo.TongTienPhaiTra),
            TongDaThanhToan = cacKhoan.Sum(x => x.DaThanhToan),
            TongConNo = cacKhoan.Sum(x => x.ConNo),
            SoKhoanQuaHan = cacKhoan.Count(x => x.ConNo > 0 && x.CongNo.HanThanhToan.Date < DAChuyenNganh.Services.QuyUoc.HomNay),
            ChiXemQuaHan = quaHan
        });
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var congNo = await _coSoDuLieu.CongNoPhaiTra.AsNoTracking()
            .Include(x => x.NhaCungCap).Include(x => x.HoaDonMuaHang).Include(x => x.GiaoDich)
            .SingleOrDefaultAsync(x => x.Id == id);
        if (congNo is null)
        {
            return NotFound();
        }

        var daThanhToan = congNo.GiaoDich.Sum(x => x.SoTien);
        return View(new ChiTietCongNoViewModel
        {
            CongNo = congNo,
            DaThanhToan = daThanhToan,
            ConNo = Math.Max(0, congNo.TongTienPhaiTra - daThanhToan)
        });
    }
}
