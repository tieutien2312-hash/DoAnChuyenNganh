using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize(Roles = VaiTroHeThong.QuanTriVien)]
public class BoPhanController : Controller
{
    private readonly CoSoDuLieuGoc _coSoDuLieu;

    public BoPhanController(CoSoDuLieuGoc coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        return View(new BoPhanViewModel
        {
            BoPhan = await _coSoDuLieu.BoPhan.AsNoTracking().OrderBy(x => x.TenBoPhan).ToListAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemMoi(BoPhanViewModel moHinh)
    {
        var maBoPhan = (moHinh.MaBoPhan ?? string.Empty).Trim();
        if (await _coSoDuLieu.BoPhan.AnyAsync(x => x.MaBoPhan == maBoPhan))
        {
            ModelState.AddModelError(nameof(moHinh.MaBoPhan), "Mã bộ phận đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            moHinh.BoPhan = await _coSoDuLieu.BoPhan.AsNoTracking().OrderBy(x => x.TenBoPhan).ToListAsync();
            return View("DanhSach", moHinh);
        }

        _coSoDuLieu.BoPhan.Add(new BoPhan
        {
            MaBoPhan = maBoPhan,
            TenBoPhan = (moHinh.TenBoPhan ?? string.Empty).Trim()
        });
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã thêm bộ phận.";
        return RedirectToAction(nameof(DanhSach));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NgungHoatDong(int id)
    {
        var boPhan = await _coSoDuLieu.BoPhan.SingleOrDefaultAsync(x => x.Id == id && x.DangHoatDong);
        if (boPhan is null)
        {
            return NotFound();
        }

        boPhan.DangHoatDong = false;
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã ngừng hoạt động bộ phận.";
        return RedirectToAction(nameof(DanhSach));
    }
}
