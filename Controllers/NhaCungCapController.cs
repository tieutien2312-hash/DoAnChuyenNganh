using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,NhanVienThuMua")]
public class NhaCungCapController : Controller
{
    private const int SoDongMoiTrang = 20;
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public NhaCungCapController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(string? timKiem, int trang = 1)
    {
        trang = Math.Max(1, trang);
        var truyVan = _coSoDuLieu.NhaCungCap.AsNoTracking().Where(x => x.DangHoatDong);
        if (!string.IsNullOrWhiteSpace(timKiem))
        {
            var tuKhoa = timKiem.Trim();
            truyVan = truyVan.Where(x => x.MaNhaCungCap.Contains(tuKhoa) ||
                                         x.TenNhaCungCap.Contains(tuKhoa) ||
                                         (x.MaSoThue != null && x.MaSoThue.Contains(tuKhoa)));
        }

        var tongSoDong = await truyVan.CountAsync();
        return View(new DanhSachNhaCungCapViewModel
        {
            NhaCungCap = await truyVan.OrderBy(x => x.TenNhaCungCap)
                .Skip((trang - 1) * SoDongMoiTrang).Take(SoDongMoiTrang).ToListAsync(),
            TimKiem = timKiem,
            Trang = trang,
            TongSoTrang = (int)Math.Ceiling(tongSoDong / (double)SoDongMoiTrang)
        });
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienThuMua)]
    [HttpGet]
    public IActionResult ThemMoi() => View(new NhaCungCapFormViewModel());

    [Authorize(Roles = VaiTroHeThong.NhanVienThuMua)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemMoi(NhaCungCapFormViewModel moHinh)
    {
        await KiemTraNhaCungCapAsync(moHinh);
        if (!ModelState.IsValid)
        {
            return View(moHinh);
        }

        _coSoDuLieu.NhaCungCap.Add(new NhaCungCap
        {
            MaNhaCungCap = moHinh.MaNhaCungCap.Trim(),
            TenNhaCungCap = moHinh.TenNhaCungCap.Trim(),
            DiaChi = moHinh.DiaChi?.Trim(),
            SoDienThoai = moHinh.SoDienThoai?.Trim(),
            Email = moHinh.Email?.Trim(),
            MaSoThue = moHinh.MaSoThue?.Trim(),
            NguoiLienHe = moHinh.NguoiLienHe?.Trim()
        });
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã thêm nhà cung cấp.";
        return RedirectToAction(nameof(DanhSach));
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienThuMua)]
    [HttpGet]
    public async Task<IActionResult> ChinhSua(int id)
    {
        var nhaCungCap = await _coSoDuLieu.NhaCungCap.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.DangHoatDong);
        if (nhaCungCap is null)
        {
            return NotFound();
        }

        return View(new NhaCungCapFormViewModel
        {
            Id = nhaCungCap.Id,
            MaNhaCungCap = nhaCungCap.MaNhaCungCap,
            TenNhaCungCap = nhaCungCap.TenNhaCungCap,
            DiaChi = nhaCungCap.DiaChi,
            SoDienThoai = nhaCungCap.SoDienThoai,
            Email = nhaCungCap.Email,
            MaSoThue = nhaCungCap.MaSoThue,
            NguoiLienHe = nhaCungCap.NguoiLienHe
        });
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienThuMua)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChinhSua(int id, NhaCungCapFormViewModel moHinh)
    {
        if (id != moHinh.Id)
        {
            return BadRequest();
        }

        var nhaCungCap = await _coSoDuLieu.NhaCungCap
            .SingleOrDefaultAsync(x => x.Id == id && x.DangHoatDong);
        if (nhaCungCap is null)
        {
            return NotFound();
        }

        await KiemTraNhaCungCapAsync(moHinh, id);
        if (!ModelState.IsValid)
        {
            return View(moHinh);
        }

        nhaCungCap.MaNhaCungCap = moHinh.MaNhaCungCap.Trim();
        nhaCungCap.TenNhaCungCap = moHinh.TenNhaCungCap.Trim();
        nhaCungCap.DiaChi = moHinh.DiaChi?.Trim();
        nhaCungCap.SoDienThoai = moHinh.SoDienThoai?.Trim();
        nhaCungCap.Email = moHinh.Email?.Trim();
        nhaCungCap.MaSoThue = moHinh.MaSoThue?.Trim();
        nhaCungCap.NguoiLienHe = moHinh.NguoiLienHe?.Trim();
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã cập nhật nhà cung cấp.";
        return RedirectToAction(nameof(DanhSach));
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var nhaCungCap = await _coSoDuLieu.NhaCungCap.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id);
        if (nhaCungCap is null)
        {
            return NotFound();
        }

        var moHinh = new ChiTietNhaCungCapViewModel
        {
            NhaCungCap = nhaCungCap,
            SoDonDatHang = await _coSoDuLieu.DonDatHang.CountAsync(x => x.NhaCungCapId == id),
            SoHoaDon = await _coSoDuLieu.HoaDonMuaHang.CountAsync(x => x.NhaCungCapId == id),
            TongCongNo = await _coSoDuLieu.CongNoPhaiTra.Where(x => x.NhaCungCapId == id)
                .Select(x => (decimal?)x.TongTienPhaiTra).SumAsync() ?? 0
        };
        return View(moHinh);
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienThuMua)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NgungHoatDong(int id)
    {
        var nhaCungCap = await _coSoDuLieu.NhaCungCap
            .SingleOrDefaultAsync(x => x.Id == id && x.DangHoatDong);
        if (nhaCungCap is null)
        {
            return NotFound();
        }

        nhaCungCap.DangHoatDong = false;
        await _coSoDuLieu.SaveChangesAsync();
        TempData["ThongBao"] = "Đã ngừng sử dụng nhà cung cấp; lịch sử giao dịch được giữ nguyên.";
        return RedirectToAction(nameof(DanhSach));
    }

    private async Task KiemTraNhaCungCapAsync(NhaCungCapFormViewModel moHinh, int? boQuaId = null)
    {
        var maNhaCungCap = (moHinh.MaNhaCungCap ?? "").Trim();
        if (await _coSoDuLieu.NhaCungCap.AnyAsync(x =>
                x.MaNhaCungCap == maNhaCungCap && (!boQuaId.HasValue || x.Id != boQuaId.Value)))
        {
            ModelState.AddModelError(nameof(moHinh.MaNhaCungCap), "Mã nhà cung cấp đã tồn tại.");
        }

        var maSoThue = moHinh.MaSoThue?.Trim();
        if (!string.IsNullOrWhiteSpace(maSoThue) && await _coSoDuLieu.NhaCungCap.AnyAsync(x =>
                x.MaSoThue == maSoThue && (!boQuaId.HasValue || x.Id != boQuaId.Value)))
        {
            ModelState.AddModelError(nameof(moHinh.MaSoThue), "Mã số thuế đã được sử dụng.");
        }
    }
}
