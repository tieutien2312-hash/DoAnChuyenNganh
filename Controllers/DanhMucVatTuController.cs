using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,NhanVienThuMua")]
public class DanhMucVatTuController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public DanhMucVatTuController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        return View(new DanhMucVatTuViewModel
        {
            DanhMuc = await _coSoDuLieu.DanhMucVatTu.AsNoTracking()
                .OrderBy(x => x.TenDanhMuc).ToListAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemMoi(DanhMucVatTuViewModel moHinh)
    {
        var maDanhMuc = (moHinh.MaDanhMuc ?? "").Trim();
        if (await _coSoDuLieu.DanhMucVatTu.AnyAsync(x => x.MaDanhMuc == maDanhMuc))
        {
            ModelState.AddModelError(nameof(moHinh.MaDanhMuc), "Mã danh mục đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            moHinh.DanhMuc = await _coSoDuLieu.DanhMucVatTu.AsNoTracking()
                .OrderBy(x => x.TenDanhMuc).ToListAsync();
            return View("DanhSach", moHinh);
        }

        _coSoDuLieu.DanhMucVatTu.Add(new DanhMucVatTu
        {
            MaDanhMuc = maDanhMuc,
            TenDanhMuc = moHinh.TenDanhMuc.Trim()
        });
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã thêm danh mục vật tư.";
        return RedirectToAction(nameof(DanhSach));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NgungHoatDong(int id)
    {
        var danhMuc = await _coSoDuLieu.DanhMucVatTu
            .SingleOrDefaultAsync(x => x.Id == id && x.DangHoatDong);
        if (danhMuc is null)
        {
            return NotFound();
        }

        danhMuc.DangHoatDong = false;
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã ngừng sử dụng danh mục.";
        return RedirectToAction(nameof(DanhSach));
    }
}
