using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize(Roles = "QuanTriVien,NhanVienThuMua")]
public class VatTuController : Controller
{
    private const int SoDongMoiTrang = 20;
    private readonly CoSoDuLieuGoc _coSoDuLieu;

    public VatTuController(CoSoDuLieuGoc coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(string? timKiem, int? danhMucVatTuId, int trang = 1)
    {
        trang = Math.Max(1, trang);
        var truyVan = _coSoDuLieu.VatTu.AsNoTracking().Include(x => x.DanhMucVatTu)
            .Where(x => x.DangHoatDong);
        if (!string.IsNullOrWhiteSpace(timKiem))
        {
            var tuKhoa = timKiem.Trim();
            truyVan = truyVan.Where(x => x.MaVatTu.Contains(tuKhoa) || x.TenVatTu.Contains(tuKhoa));
        }

        if (danhMucVatTuId.HasValue)
        {
            truyVan = truyVan.Where(x => x.DanhMucVatTuId == danhMucVatTuId);
        }

        var tongSoDong = await truyVan.CountAsync();
        var moHinh = new DanhSachVatTuViewModel
        {
            VatTu = await truyVan.OrderBy(x => x.TenVatTu).Skip((trang - 1) * SoDongMoiTrang)
                .Take(SoDongMoiTrang).ToListAsync(),
            DanhMuc = await TaoDanhMucLuaChonAsync(danhMucVatTuId),
            TimKiem = timKiem,
            DanhMucVatTuId = danhMucVatTuId,
            Trang = trang,
            TongSoTrang = (int)Math.Ceiling(tongSoDong / (double)SoDongMoiTrang)
        };
        return View(moHinh);
    }

    [HttpGet]
    public async Task<IActionResult> ThemMoi()
    {
        var moHinh = new VatTuFormViewModel { DanhMuc = await TaoDanhMucLuaChonAsync() };
        return View(moHinh);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemMoi(VatTuFormViewModel moHinh)
    {
        await KiemTraVatTuAsync(moHinh);
        if (!ModelState.IsValid)
        {
            moHinh.DanhMuc = await TaoDanhMucLuaChonAsync(moHinh.DanhMucVatTuId);
            return View(moHinh);
        }

        _coSoDuLieu.VatTu.Add(new VatTu
        {
            MaVatTu = (moHinh.MaVatTu ?? string.Empty).Trim(),
            TenVatTu = (moHinh.TenVatTu ?? string.Empty).Trim(),
            DonViTinh = (moHinh.DonViTinh ?? string.Empty).Trim(),
            MoTa = moHinh.MoTa?.Trim(),
            DanhMucVatTuId = moHinh.DanhMucVatTuId
        });
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã thêm vật tư.";
        return RedirectToAction(nameof(DanhSach));
    }

    [HttpGet]
    public async Task<IActionResult> ChinhSua(int id)
    {
        var vatTu = await _coSoDuLieu.VatTu.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.DangHoatDong);
        if (vatTu is null)
        {
            return NotFound();
        }

        return View(new VatTuFormViewModel
        {
            Id = vatTu.Id,
            MaVatTu = vatTu.MaVatTu,
            TenVatTu = vatTu.TenVatTu,
            DonViTinh = vatTu.DonViTinh,
            MoTa = vatTu.MoTa,
            DanhMucVatTuId = vatTu.DanhMucVatTuId,
            DanhMuc = await TaoDanhMucLuaChonAsync(vatTu.DanhMucVatTuId)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChinhSua(int id, VatTuFormViewModel moHinh)
    {
        if (id != moHinh.Id)
        {
            return BadRequest();
        }

        var vatTu = await _coSoDuLieu.VatTu
            .SingleOrDefaultAsync(x => x.Id == id && x.DangHoatDong);
        if (vatTu is null)
        {
            return NotFound();
        }

        await KiemTraVatTuAsync(moHinh, id);
        if (!ModelState.IsValid)
        {
            moHinh.DanhMuc = await TaoDanhMucLuaChonAsync(moHinh.DanhMucVatTuId);
            return View(moHinh);
        }

        vatTu.MaVatTu = (moHinh.MaVatTu ?? string.Empty).Trim();
        vatTu.TenVatTu = (moHinh.TenVatTu ?? string.Empty).Trim();
        vatTu.DonViTinh = (moHinh.DonViTinh ?? string.Empty).Trim();
        vatTu.MoTa = moHinh.MoTa?.Trim();
        vatTu.DanhMucVatTuId = moHinh.DanhMucVatTuId;
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã cập nhật vật tư.";
        return RedirectToAction(nameof(DanhSach));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NgungHoatDong(int id)
    {
        var vatTu = await _coSoDuLieu.VatTu.SingleOrDefaultAsync(x => x.Id == id && x.DangHoatDong);
        if (vatTu is null)
        {
            return NotFound();
        }

        vatTu.DangHoatDong = false;
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã ngừng sử dụng vật tư; lịch sử chứng từ được giữ nguyên.";
        return RedirectToAction(nameof(DanhSach));
    }

    private async Task KiemTraVatTuAsync(VatTuFormViewModel moHinh, int? boQuaId = null)
    {
        var maVatTu = (moHinh.MaVatTu ?? string.Empty).Trim();
        var biTrungMa = await _coSoDuLieu.VatTu.AnyAsync(x =>
            x.MaVatTu == maVatTu && (!boQuaId.HasValue || x.Id != boQuaId.Value));
        if (biTrungMa)
        {
            ModelState.AddModelError(nameof(moHinh.MaVatTu), "Mã vật tư đã tồn tại.");
        }

        var danhMucHopLe = await _coSoDuLieu.DanhMucVatTu
            .AnyAsync(x => x.Id == moHinh.DanhMucVatTuId && x.DangHoatDong);
        if (!danhMucHopLe)
        {
            ModelState.AddModelError(nameof(moHinh.DanhMucVatTuId), "Danh mục không tồn tại hoặc đã ngừng hoạt động.");
        }
    }

    private async Task<List<SelectListItem>> TaoDanhMucLuaChonAsync(int? daChon = null)
    {
        var danhMuc = await _coSoDuLieu.DanhMucVatTu.AsNoTracking()
            .Where(x => x.DangHoatDong).OrderBy(x => x.TenDanhMuc).ToListAsync();
        return danhMuc.Select(x => new SelectListItem(x.TenDanhMuc, x.Id.ToString(), x.Id == daChon)).ToList();
    }
}
