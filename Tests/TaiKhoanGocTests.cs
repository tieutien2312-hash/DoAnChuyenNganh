using System.Net;
using System.Text.RegularExpressions;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ThuMua.Tests;

[Collection("DatabaseGocSerial")]
public class TaiKhoanGocTests
{
    [MauGocFact]
    public async Task Vo_hieu_hoa_ket_thuc_phien_chan_dang_nhap_va_kich_hoat_khong_hoi_sinh_cookie_cu()
    {
        using var app = new AppHeThongGoc();
        var email = "kt-trangthai-" + Guid.NewGuid().ToString("N")[..10] + "@example.test";
        var password = "KT-" + Guid.NewGuid().ToString("N") + "@2026!";
        string id;
        using (var scope = app.Services.CreateScope())
        {
            var manager = scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
            var user = new NguoiDung { Email = email, UserName = email, HoTen = "KT · trạng thái tài khoản", EmailConfirmed = true };
            Assert.True((await manager.CreateAsync(user, password)).Succeeded);
            Assert.True((await manager.AddToRoleAsync(user, VaiTroHeThong.NhanVienThuMua)).Succeeded);
            id = user.Id;
        }
        try
        {
            var admin = await app.Login("admin1@gmail.com");
            var oldSession = await app.Login(email, password);
            var untouchedOldSession = await app.Login(email, password);
            var path = "/TaiKhoan/ThayDoiTrangThai/" + id;
            var initial = await app.Db(db => db.Users.AsNoTracking().SingleAsync(x => x.Id == id));
            var page = await admin.Client.GetStringAsync(path);
            var version = System.Net.WebUtility.HtmlDecode(Regex.Match(page, "name=\"PhienBan\"[^>]*value=\"([^\"]+)\"").Groups[1].Value);
            Assert.Equal(initial.ConcurrencyStamp, version);
            Assert.True(await app.Db(db => db.Users.Where(x => x.Id == id).Select(x => x.DangHoatDong).SingleAsync()));
            Assert.Equal(HttpStatusCode.BadRequest, (await admin.Client.PostAsync(path,
                new FormUrlEncodedContent(new Dictionary<string,string> { ["KichHoat"]="false",["PhienBan"]=version }))).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await admin.Form(path, new() { ["KichHoat"]="false",["PhienBan"]="phien-cu" })).StatusCode);
            Assert.Equal(HttpStatusCode.Redirect, (await admin.Form(path, new() { ["KichHoat"]="false",["PhienBan"]=version })).StatusCode);
            var disabled = await app.Db(db => db.Users.AsNoTracking().SingleAsync(x => x.Id == id));
            Assert.False(disabled.DangHoatDong);
            Assert.NotEqual(initial.SecurityStamp, disabled.SecurityStamp);
            Assert.Equal(initial.PasswordHash, disabled.PasswordHash);
            Assert.Equal(initial.Email, disabled.Email);
            Assert.Equal(HttpStatusCode.Conflict, (await admin.Form(path, new() { ["KichHoat"]="false",["PhienBan"]=version })).StatusCode);
            var denied = await oldSession.Client.GetAsync("/TrangChu/DanhSach");
            Assert.Equal(HttpStatusCode.Redirect, denied.StatusCode);
            Assert.Contains("/TaiKhoan/DangNhap", denied.Headers.Location!.ToString());
            var anonymous = app.Client();
            var token = WebFixture.Token(await anonymous.GetStringAsync("/TaiKhoan/DangNhap"));
            Assert.Equal(HttpStatusCode.OK, (await anonymous.PostAsync("/TaiKhoan/DangNhap",new FormUrlEncodedContent(new Dictionary<string,string>
                { ["Email"]=email,["MatKhau"]=password,["__RequestVerificationToken"]=token }))).StatusCode);
            Assert.Equal(HttpStatusCode.Redirect, (await anonymous.GetAsync("/TrangChu/DanhSach")).StatusCode);

            Assert.Equal(HttpStatusCode.Redirect, (await admin.Form(path, new() { ["KichHoat"]="true",["PhienBan"]=disabled.ConcurrencyStamp! })).StatusCode);
            var enabled = await app.Db(db => db.Users.AsNoTracking().SingleAsync(x => x.Id == id));
            Assert.True(enabled.DangHoatDong);
            Assert.Equal(initial.PasswordHash, enabled.PasswordHash);
            Assert.NotEqual(disabled.SecurityStamp, enabled.SecurityStamp);
            Assert.Equal(HttpStatusCode.Redirect, (await untouchedOldSession.Client.GetAsync("/TrangChu/DanhSach")).StatusCode);
            var newSession = await app.Login(email, password);
            Assert.Equal(HttpStatusCode.OK, (await newSession.Client.GetAsync("/TrangChu/DanhSach")).StatusCode);
            using var checkScope = app.Services.CreateScope();
            var checkManager = checkScope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
            Assert.Equal(new[] { VaiTroHeThong.NhanVienThuMua }, await checkManager.GetRolesAsync((await checkManager.FindByIdAsync(id))!));
            var audit = await app.Db(db => db.LichSuThaoTac.Where(x => x.NghiepVu=="TaiKhoan" && x.MaChungTu==id).ToListAsync());
            Assert.Equal(2, audit.Count);
            Assert.Contains(audit, x => x.HanhDong=="VoHieuHoaTaiKhoan");
            Assert.Contains(audit, x => x.HanhDong=="KichHoatTaiKhoan");
            Assert.DoesNotContain(audit, x => x.ChiTiet!.Contains(password));
        }
        finally
        {
            using var scope = app.Services.CreateScope();
            var manager = scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
            var user = await manager.FindByIdAsync(id);
            if (user is not null) Assert.True((await manager.DeleteAsync(user)).Succeeded);
        }
    }

    [MauGocFact]
    public async Task Chi_admin_duoc_doi_trang_thai_va_khong_tu_vo_hieu_hoa()
    {
        using var app = new AppHeThongGoc();
        var admin = await app.Login("admin1@gmail.com");
        var own = await app.Db(db => db.Users.AsNoTracking().SingleAsync(x => x.Email=="admin1@gmail.com"));
        var path = "/TaiKhoan/ThayDoiTrangThai/" + own.Id;
        Assert.Equal(HttpStatusCode.BadRequest,(await admin.Client.GetAsync(path)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await admin.Form(path,new() { ["KichHoat"]="false",["PhienBan"]=own.ConcurrencyStamp! })).StatusCode);
        foreach (var email in new[] { "nhanvien1@gmail.com","pheduyet1@gmail.com","thumua1@gmail.com","kho1@gmail.com","ketoan1@gmail.com","quanly1@gmail.com" })
        {
            var person = await app.Login(email);
            foreach(var response in new[] { await person.Client.GetAsync(path), await person.Form(path,new() { ["KichHoat"]="false",["PhienBan"]=own.ConcurrencyStamp! }) })
            {
                Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);
                Assert.Contains("/TaiKhoan/TuChoi",response.Headers.Location!.ToString());
            }
        }
        Assert.True(await app.Db(db => db.Users.Where(x => x.Id==own.Id).Select(x => x.DangHoatDong).SingleAsync()));
        Assert.Equal(HttpStatusCode.NotFound,(await admin.Client.GetAsync("/TaiKhoan/ThayDoiTrangThai/khong-ton-tai")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await admin.Client.GetAsync("/TaiKhoan/ThayDoiTrangThai")).StatusCode);
    }
}
