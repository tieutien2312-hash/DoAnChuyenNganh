using DAChuyenNganh.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace DAChuyenNganh.Data;

public static class KhoiTaoDuLieu
{
    public static async Task TaoVaiTroAsync(RoleManager<IdentityRole> quanLyVaiTro)
    {
        foreach (var vaiTro in VaiTroHeThong.TenHienThi.Keys)
        {
            if (await quanLyVaiTro.RoleExistsAsync(vaiTro))
            {
                continue;
            }

            var ketQua = await quanLyVaiTro.CreateAsync(new IdentityRole(vaiTro));
            if (!ketQua.Succeeded)
            {
                var loi = string.Join("; ", ketQua.Errors.Select(x => x.Description));
                throw new InvalidOperationException($"Không thể khởi tạo vai trò {vaiTro}: {loi}");
            }
        }
    }

    public static async Task TaoQuanTriNeuCauHinhAsync(
        UserManager<NguoiDung> quanLyNguoiDung,
        IConfiguration cauHinh)
    {
        var email = cauHinh["KhoiTaoQuanTri:Email"];
        var matKhau = cauHinh["KhoiTaoQuanTri:MatKhau"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(matKhau))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
        {
            throw new InvalidOperationException("Phải cấu hình đồng thời email và mật khẩu quản trị.");
        }

        var nguoiDung = await quanLyNguoiDung.FindByEmailAsync(email);
        if (nguoiDung is not null)
        {
            if (!await quanLyNguoiDung.IsInRoleAsync(nguoiDung, VaiTroHeThong.QuanTriVien))
            {
                throw new InvalidOperationException(
                    "Email khởi tạo đã thuộc tài khoản không phải quản trị viên; không tự động nâng quyền.");
            }

            return;
        }

        nguoiDung = new NguoiDung
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            HoTen = "Quản trị viên"
        };
        var taoNguoiDung = await quanLyNguoiDung.CreateAsync(nguoiDung, matKhau);
        if (!taoNguoiDung.Succeeded)
        {
            var loi = string.Join("; ", taoNguoiDung.Errors.Select(x => x.Description));
            throw new InvalidOperationException($"Không thể tạo tài khoản quản trị: {loi}");
        }

        var ganVaiTro = await quanLyNguoiDung.AddToRoleAsync(nguoiDung, VaiTroHeThong.QuanTriVien);
        if (!ganVaiTro.Succeeded)
        {
            var loi = string.Join("; ", ganVaiTro.Errors.Select(x => x.Description));
            throw new InvalidOperationException($"Đã tạo tài khoản nhưng không gán được vai trò quản trị: {loi}");
        }
    }
}
