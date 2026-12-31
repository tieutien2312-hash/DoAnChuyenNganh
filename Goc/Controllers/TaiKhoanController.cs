using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DAChuyenNganh.Goc.Controllers;

public class TaiKhoanController : Controller
{
    private readonly SignInManager<NguoiDung> _quanLyDangNhap;
    private readonly UserManager<NguoiDung> _quanLyNguoiDung;
    private readonly CoSoDuLieuGoc _coSoDuLieu;

    public TaiKhoanController(
        SignInManager<NguoiDung> quanLyDangNhap,
        UserManager<NguoiDung> quanLyNguoiDung,
        CoSoDuLieuGoc coSoDuLieu)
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
        var moHinh = new QuanLyTaiKhoanViewModel { TaiKhoanHienTaiId = _quanLyNguoiDung.GetUserId(User) };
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
    public async Task<IActionResult> ThayDoiTrangThai(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return NotFound();
        var nguoiDung = await _quanLyNguoiDung.FindByIdAsync(id);
        if (nguoiDung is null) return NotFound();
        if (id == _quanLyNguoiDung.GetUserId(User))
            return BadRequest("Bạn không thể vô hiệu hóa tài khoản đang đăng nhập của chính mình.");
        return View(new TrangThaiTaiKhoanViewModel
        {
            Id = id, HoTen = nguoiDung.HoTen, Email = nguoiDung.Email,
            PhienBan = nguoiDung.ConcurrencyStamp!, KichHoat = !nguoiDung.DangHoatDong
        });
    }

    [Authorize(Roles = VaiTroHeThong.QuanTriVien)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThayDoiTrangThai(string id, TrangThaiTaiKhoanViewModel moHinh)
    {
        if (string.IsNullOrWhiteSpace(id)) return NotFound();
        if (id == _quanLyNguoiDung.GetUserId(User))
            return BadRequest("Bạn không thể vô hiệu hóa tài khoản đang đăng nhập của chính mình.");
        if (!ModelState.IsValid) return BadRequest("Thiếu trạng thái hoặc phiên bản tài khoản. Hãy mở lại biểu mẫu.");

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        // Các thao tác đổi trạng thái cùng khóa hàng vai trò quản trị, tránh hai
        // quản trị viên đồng thời vô hiệu hóa người quản trị cuối cùng.
        await _coSoDuLieu.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT Id FROM dbo.AspNetRoles WITH (UPDLOCK,HOLDLOCK) WHERE Name={VaiTroHeThong.QuanTriVien}");
        var nguoiDung = await _quanLyNguoiDung.FindByIdAsync(id);
        if (nguoiDung is null) return NotFound();
        if (nguoiDung.ConcurrencyStamp != moHinh.PhienBan)
            return Conflict("Tài khoản vừa được cập nhật. Hãy mở lại biểu mẫu để kiểm tra trạng thái hiện tại.");
        var kichHoat = moHinh.KichHoat!.Value;
        if (nguoiDung.DangHoatDong == kichHoat)
        {
            TempData["ThongBao"] = "Trạng thái tài khoản không thay đổi.";
            return RedirectToAction(nameof(QuanLy));
        }
        if (!kichHoat && await _quanLyNguoiDung.IsInRoleAsync(nguoiDung, VaiTroHeThong.QuanTriVien) &&
            !(await _quanLyNguoiDung.GetUsersInRoleAsync(VaiTroHeThong.QuanTriVien))
                .Any(x => x.Id != id && x.DangHoatDong))
            return Conflict("Hệ thống cần ít nhất một quản trị viên đang hoạt động.");

        nguoiDung.DangHoatDong = kichHoat;
        var ketQua = await _quanLyNguoiDung.UpdateSecurityStampAsync(nguoiDung);
        if (!ketQua.Succeeded)
            return Conflict("Không thể cập nhật tài khoản. Hãy tải lại danh sách rồi thử lại.");
        _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac
        {
            NguoiDungId = _quanLyNguoiDung.GetUserId(User)!, NghiepVu = "TaiKhoan",
            HanhDong = kichHoat ? "KichHoatTaiKhoan" : "VoHieuHoaTaiKhoan", MaChungTu = id,
            ChiTiet = kichHoat
                ? "Kích hoạt lại tài khoản; giữ nguyên mật khẩu và vai trò, yêu cầu đăng nhập lại."
                : "Vô hiệu hóa tài khoản; kết thúc phiên ở yêu cầu tiếp theo, giữ nguyên chứng từ đã tạo."
        });
        await _coSoDuLieu.SaveChangesAsync();
        await giaoDich.CommitAsync();
        TempData["ThongBao"] = kichHoat ? "Đã kích hoạt lại tài khoản. Người dùng cần đăng nhập lại."
            : "Đã vô hiệu hóa tài khoản. Phiên đăng nhập cũ sẽ kết thúc ở yêu cầu tiếp theo.";
        return RedirectToAction(nameof(QuanLy));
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
        if (!VaiTroHeThong.TenHienThi.ContainsKey(moHinh.VaiTro))
        {
            ModelState.AddModelError(nameof(moHinh.VaiTro), "Vai trò không hợp lệ.");
        }

        if (await _quanLyNguoiDung.FindByEmailAsync(moHinh.Email) is not null)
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
            Email = moHinh.Email.Trim(),
            UserName = moHinh.Email.Trim(),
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

    [AllowAnonymous]
    [HttpGet]
    public IActionResult TuChoi()
    {
        return View();
    }
}
