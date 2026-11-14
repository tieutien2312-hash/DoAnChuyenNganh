using System.Data;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Controllers;

public class TaiKhoanController : Controller
{
    private readonly SignInManager<NguoiDung> _quanLyDangNhap;
    private readonly UserManager<NguoiDung> _quanLyNguoiDung;
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public TaiKhoanController(
        SignInManager<NguoiDung> quanLyDangNhap,
        UserManager<NguoiDung> quanLyNguoiDung,
        QuanLyThuMuaDbContext coSoDuLieu)
    {
        _quanLyDangNhap = quanLyDangNhap;
        _quanLyNguoiDung = quanLyNguoiDung;
        _coSoDuLieu = coSoDuLieu;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult DangNhap(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("DanhSach", "TrangChu");
        }

        return View(new DangNhapViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(DangNhapViewModel moHinh)
    {
        if (!ModelState.IsValid)
        {
            return View(moHinh);
        }

        var nguoiDung = await _quanLyNguoiDung.FindByEmailAsync(moHinh.Email);
        if (nguoiDung is null || !nguoiDung.DangHoatDong)
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác.");
            return View(moHinh);
        }

        var ketQua = await _quanLyDangNhap.PasswordSignInAsync(
            nguoiDung,
            moHinh.MatKhau,
            moHinh.GhiNhoDangNhap,
            lockoutOnFailure: true);

        if (ketQua.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(moHinh.ReturnUrl) && Url.IsLocalUrl(moHinh.ReturnUrl))
            {
                return LocalRedirect(moHinh.ReturnUrl);
            }

            return RedirectToAction("DanhSach", "TrangChu");
        }

        ModelState.AddModelError(string.Empty,
            ketQua.IsLockedOut
                ? "Tài khoản tạm thời bị khóa do đăng nhập sai nhiều lần."
                : "Email hoặc mật khẩu không chính xác.");
        return View(moHinh);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangXuat()
    {
        await _quanLyDangNhap.SignOutAsync();
        return RedirectToAction(nameof(DangNhap));
    }

    [Authorize(Roles = VaiTroHeThong.QuanTriVien)]
    [HttpGet]
    public async Task<IActionResult> QuanLy()
    {
        var danhSach = await _quanLyNguoiDung.Users.AsNoTracking().OrderBy(x => x.Email).ToListAsync();
        var moHinh = new QuanLyTaiKhoanViewModel();
        foreach (var nguoiDung in danhSach)
        {
            moHinh.NguoiDung.Add(new NguoiDungVaiTroViewModel
            {
                NguoiDung = nguoiDung,
                VaiTro = (await _quanLyNguoiDung.GetRolesAsync(nguoiDung))
                    .Select(x => VaiTroHeThong.TenHienThi.GetValueOrDefault(x, x)).ToList()
            });
        }

        return View(moHinh);
    }

    [Authorize(Roles = VaiTroHeThong.QuanTriVien)]
    [HttpGet]
    public IActionResult TaoTaiKhoan()
    {
        return View(new TaoTaiKhoanViewModel { DanhSachVaiTro = VaiTroHeThong.TenHienThi });
    }

    [Authorize(Roles = VaiTroHeThong.QuanTriVien)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TaoTaiKhoan(TaoTaiKhoanViewModel moHinh)
    {
        if (!string.IsNullOrWhiteSpace(moHinh.VaiTro) &&
            !VaiTroHeThong.TenHienThi.ContainsKey(moHinh.VaiTro))
        {
            ModelState.AddModelError(nameof(moHinh.VaiTro), "Vai trò không hợp lệ.");
        }

        var email = moHinh.Email?.Trim();
        if (!string.IsNullOrWhiteSpace(email) && await _quanLyNguoiDung.FindByEmailAsync(email) is not null)
        {
            ModelState.AddModelError(nameof(moHinh.Email), "Email đã được sử dụng.");
        }

        if (!ModelState.IsValid)
        {
            moHinh.DanhSachVaiTro = VaiTroHeThong.TenHienThi;
            return View(moHinh);
        }

        var nguoiDung = new NguoiDung
        {
            HoTen = moHinh.HoTen.Trim(),
            Email = email,
            UserName = email,
            EmailConfirmed = true
        };
        var ketQuaTao = await _quanLyNguoiDung.CreateAsync(nguoiDung, moHinh.MatKhau);
        if (!ketQuaTao.Succeeded)
        {
            foreach (var loi in ketQuaTao.Errors)
            {
                ModelState.AddModelError(string.Empty, loi.Description);
            }

            moHinh.DanhSachVaiTro = VaiTroHeThong.TenHienThi;
            return View(moHinh);
        }

        var ketQuaGanVaiTro = await _quanLyNguoiDung.AddToRoleAsync(nguoiDung, moHinh.VaiTro);
        if (!ketQuaGanVaiTro.Succeeded)
        {
            var ketQuaXoa = await _quanLyNguoiDung.DeleteAsync(nguoiDung);
            var loi = string.Join("; ", ketQuaGanVaiTro.Errors.Select(x => x.Description));
            if (!ketQuaXoa.Succeeded)
            {
                loi += "; Không thể xóa tài khoản chưa gán vai trò: " +
                       string.Join("; ", ketQuaXoa.Errors.Select(x => x.Description));
            }

            throw new InvalidOperationException($"Không thể gán vai trò cho tài khoản: {loi}");
        }

        TempData["ThongBao"] = "Đã tạo tài khoản và gán vai trò.";
        return RedirectToAction(nameof(QuanLy));
    }

    [Authorize(Roles = VaiTroHeThong.QuanTriVien)]
    [HttpGet]
    public async Task<IActionResult> CapNhat(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var nguoiDung = await _quanLyNguoiDung.FindByIdAsync(id);
        if (nguoiDung is null)
        {
            return NotFound();
        }

        return View(new CapNhatTaiKhoanViewModel
        {
            HoTen = nguoiDung.HoTen,
            Email = nguoiDung.Email ?? string.Empty,
            VaiTro = (await _quanLyNguoiDung.GetRolesAsync(nguoiDung)).ToArray(),
            DangHoatDong = nguoiDung.DangHoatDong,
            PhienBan = nguoiDung.ConcurrencyStamp ?? string.Empty
        });
    }

    [Authorize(Roles = VaiTroHeThong.QuanTriVien)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhat(string? id, CapNhatTaiKhoanViewModel moHinh)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        if (moHinh.VaiTro.Any(vaiTro => string.IsNullOrEmpty(vaiTro) ||
                                        !VaiTroHeThong.TenHienThi.ContainsKey(vaiTro)))
        {
            ModelState.AddModelError(nameof(moHinh.VaiTro), "Vai trò không hợp lệ.");
        }

        if (!ModelState.IsValid)
        {
            return View(moHinh);
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var nguoiDung = await _quanLyNguoiDung.FindByIdAsync(id);
        if (nguoiDung is null)
        {
            return NotFound();
        }

        if (nguoiDung.ConcurrencyStamp != moHinh.PhienBan)
        {
            ModelState.AddModelError(string.Empty, "Tài khoản vừa được cập nhật. Hãy mở lại biểu mẫu.");
            return View(moHinh);
        }

        var vaiTroCu = await _quanLyNguoiDung.GetRolesAsync(nguoiDung);
        var vaiTroMoi = moHinh.VaiTro.ToHashSet(StringComparer.Ordinal);
        if (!moHinh.DangHoatDong || !vaiTroMoi.Contains(VaiTroHeThong.QuanTriVien))
        {
            if (id == _quanLyNguoiDung.GetUserId(User))
            {
                ModelState.AddModelError(string.Empty, "Bạn không thể khóa hoặc bỏ quyền quản trị của chính mình.");
                return View(moHinh);
            }

            if (nguoiDung.DangHoatDong && vaiTroCu.Contains(VaiTroHeThong.QuanTriVien) &&
                !(await _quanLyNguoiDung.GetUsersInRoleAsync(VaiTroHeThong.QuanTriVien))
                    .Any(taiKhoan => taiKhoan.Id != id && taiKhoan.DangHoatDong))
            {
                ModelState.AddModelError(string.Empty, "Hệ thống cần ít nhất một quản trị viên đang hoạt động.");
                return View(moHinh);
            }
        }

        var email = moHinh.Email.Trim();
        var taiKhoanTrungEmail = await _quanLyNguoiDung.FindByEmailAsync(email);
        if (taiKhoanTrungEmail is not null && taiKhoanTrungEmail.Id != id)
        {
            ModelState.AddModelError(nameof(moHinh.Email), "Email đã được sử dụng.");
            return View(moHinh);
        }

        var canKetThucPhien = nguoiDung.DangHoatDong != moHinh.DangHoatDong ||
                              nguoiDung.Email != email || !vaiTroMoi.SetEquals(vaiTroCu);
        nguoiDung.HoTen = moHinh.HoTen.Trim();
        if (nguoiDung.UserName == nguoiDung.Email)
        {
            nguoiDung.UserName = email;
        }
        nguoiDung.Email = email;
        nguoiDung.DangHoatDong = moHinh.DangHoatDong;

        var ketQua = canKetThucPhien
            ? await _quanLyNguoiDung.UpdateSecurityStampAsync(nguoiDung)
            : await _quanLyNguoiDung.UpdateAsync(nguoiDung);

        var vaiTroBo = vaiTroCu.Except(vaiTroMoi).ToArray();
        if (ketQua.Succeeded && vaiTroBo.Length > 0)
        {
            ketQua = await _quanLyNguoiDung.RemoveFromRolesAsync(nguoiDung, vaiTroBo);
        }

        var vaiTroThem = vaiTroMoi.Except(vaiTroCu).ToArray();
        if (ketQua.Succeeded && vaiTroThem.Length > 0)
        {
            ketQua = await _quanLyNguoiDung.AddToRolesAsync(nguoiDung, vaiTroThem);
        }

        if (!ketQua.Succeeded)
        {
            foreach (var loi in ketQua.Errors)
            {
                ModelState.AddModelError(string.Empty, loi.Description);
            }
            return View(moHinh);
        }

        await giaoDich.CommitAsync();
        if (canKetThucPhien && id == _quanLyNguoiDung.GetUserId(User))
        {
            await _quanLyDangNhap.RefreshSignInAsync(nguoiDung);
        }
        TempData["ThongBao"] = "Đã cập nhật tài khoản.";
        return RedirectToAction(nameof(QuanLy));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult TuChoi()
    {
        return View();
    }
}
