using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ThuMua.Tests;

public partial class NhanXetThayGocTests
{
    private static string MatKhauThu => Environment.GetEnvironmentVariable("THUMUA_MATKHAU_TEST")
        ?? throw new InvalidOperationException("Thiếu mật khẩu kiểm thử trong phiên terminal.");

    private static Task ChoDuyetAsync(AppHeThongGoc app, HoSo record, string kind = "YeuCau") => app.Db(async db =>
    {
        if (kind == "YeuCau") (await db.YeuCauMua.FindAsync(record.Request))!.TrangThai = "ChoPheDuyet";
        else (await db.DonDatHang.FindAsync(record.Order))!.TrangThai = "ChoPheDuyet";
        return await db.SaveChangesAsync();
    });

    private static async Task<string> BangChungMatKhauAsync(PhienHttp person, string kind, int id)
    {
        var result = await JsonOkAsync(await person.Json("XacNhanMatKhau", new { loai = kind, id, matKhau = MatKhauThu }));
        Assert.Equal("MatKhau",result.GetProperty("phuongThuc").GetString());
        return result.GetProperty("phienId").GetString()!;
    }

    [MauGocTheory]
    [InlineData("YeuCau")]
    [InlineData("DonHang")]
    public async Task Mat_khau_web_duyet_duoc_khong_can_thiet_bi_va_lich_su_ghi_dung_phuong_thuc(string kind)
    {
        using var app = new AppHeThongGoc(); var record = await TaoAsync(app); await ChoDuyetAsync(app,record,kind);
        var person = await app.Login("pheduyet1@gmail.com"); var id = kind == "YeuCau" ? record.Request : record.Order;
        var view = await person.Client.GetStringAsync($"/XacThucPheDuyet/XacNhan/{id}?loai={kind}");
        Assert.Contains("id=\"password-verification\"",view);
        var proof = await BangChungMatKhauAsync(person,kind,id);
        var route = kind == "YeuCau" ? "/PheDuyetYeuCau/PheDuyet/" : "/PheDuyetDonHang/PheDuyet/";
        Assert.Equal(HttpStatusCode.Redirect,(await person.Form(route+id,new(){["xacThucId"]=proof})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await person.Form(route+id,new(){["xacThucId"]=proof})).StatusCode);
        var reasons = await app.Db(db => kind == "YeuCau"
            ? db.LichSuPheDuyetYeuCau.Where(x=>x.YeuCauMuaId==id && x.HanhDong=="PheDuyet").Select(x=>x.LyDo!).ToListAsync()
            : db.LichSuPheDuyetDonHang.Where(x=>x.DonDatHangId==id && x.HanhDong=="PheDuyet").Select(x=>x.LyDo!).ToListAsync());
        Assert.Single(reasons); Assert.Contains("mật khẩu tài khoản web",reasons[0]); Assert.DoesNotContain("mã email",reasons[0]);
    }

    [MauGocFact]
    public async Task Mat_khau_web_van_chan_sai_quyen_CSRF_thieu_mat_khau_va_tu_duyet()
    {
        using var app = new AppHeThongGoc(); var record = await TaoAsync(app); await ChoDuyetAsync(app,record);
        var person = await app.Login("pheduyet1@gmail.com");
        foreach (var email in new[]{"admin1@gmail.com","nhanvien1@gmail.com","kho1@gmail.com"})
        {
            var wrong = await app.Login(email);
            var response = await wrong.Json("XacNhanMatKhau",new{loai="YeuCau",id=record.Request,matKhau=MatKhauThu});
            Assert.Equal(HttpStatusCode.Redirect,response.StatusCode); Assert.Contains("/TaiKhoan/TuChoi",response.Headers.Location!.ToString());
        }
        Assert.Equal(HttpStatusCode.BadRequest,(await person.Client.PostAsJsonAsync("/XacThucPheDuyet/XacNhanMatKhau",new{loai="YeuCau",id=record.Request,matKhau=MatKhauThu})).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await person.Json("XacNhanMatKhau",new{loai="YeuCau",id=record.Request,matKhau=""})).StatusCode);
        await app.Db(async db=>{(await db.YeuCauMua.FindAsync(record.Request))!.NguoiTaoId=await db.Users.Where(x=>x.Email=="pheduyet1@gmail.com").Select(x=>x.Id).SingleAsync();return await db.SaveChangesAsync();});
        Assert.Equal(HttpStatusCode.Conflict,(await person.Json("XacNhanMatKhau",new{loai="YeuCau",id=record.Request,matKhau=MatKhauThu})).StatusCode);
        Assert.False(await app.Db(db=>db.LichSuPheDuyetYeuCau.AnyAsync(x=>x.YeuCauMuaId==record.Request && x.HanhDong=="PheDuyet")));
    }

    [MauGocFact]
    public async Task Mat_khau_web_khong_chuyen_bang_chung_sang_phien_chung_tu_moi_hoac_sau_het_han()
    {
        using var app = new AppHeThongGoc(); var record = await TaoAsync(app); var other = await TaoAsync(app);
        await ChoDuyetAsync(app,record); await ChoDuyetAsync(app,other);
        var person = await app.Login("pheduyet1@gmail.com"); var second = await app.Login("pheduyet1@gmail.com");
        var proof = await BangChungMatKhauAsync(person,"YeuCau",record.Request);
        Assert.Equal(HttpStatusCode.BadRequest,(await second.Form("/PheDuyetYeuCau/PheDuyet/"+record.Request,new(){["xacThucId"]=proof})).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await person.Form("/PheDuyetYeuCau/PheDuyet/"+other.Request,new(){["xacThucId"]=proof})).StatusCode);
        await app.Db(async db=>{(await db.YeuCauMua.FindAsync(record.Request))!.GhiChu="KT · Nội dung thay đổi sau xác nhận mật khẩu";return await db.SaveChangesAsync();});
        Assert.Equal(HttpStatusCode.BadRequest,(await person.Form("/PheDuyetYeuCau/PheDuyet/"+record.Request,new(){["xacThucId"]=proof})).StatusCode);
        proof=await BangChungMatKhauAsync(person,"YeuCau",record.Request);
        app.Clock.Tien(TimeSpan.FromMinutes(2));
        Assert.Equal(HttpStatusCode.BadRequest,(await person.Form("/PheDuyetYeuCau/PheDuyet/"+record.Request,new(){["xacThucId"]=proof})).StatusCode);
        Assert.False(await app.Db(db=>db.LichSuPheDuyetYeuCau.AnyAsync(x=>(x.YeuCauMuaId==record.Request || x.YeuCauMuaId==other.Request) && x.HanhDong=="PheDuyet")));
    }

    [MauGocFact]
    public async Task Mat_khau_web_chan_tai_khoan_tat_va_khoa_sau_nam_lan_sai_khong_duyet_chung_tu()
    {
        using var app = new AppHeThongGoc(); var record = await TaoAsync(app); await ChoDuyetAsync(app,record);
        var email="kt-password-"+Guid.NewGuid().ToString("N")[..10]+"@example.test";
        var password="KT-XacNhan-"+Guid.NewGuid().ToString("N")+"@2026!";
        string userId;
        using(var scope=app.Services.CreateScope())
        {
            var manager=scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
            var user=new NguoiDung{Email=email,UserName=email,EmailConfirmed=true,HoTen="KT · tài khoản kiểm thử khóa xác nhận mật khẩu"};
            Assert.True((await manager.CreateAsync(user,password)).Succeeded);
            Assert.True((await manager.AddToRoleAsync(user,VaiTroHeThong.NguoiPheDuyet)).Succeeded);
            userId=user.Id;
        }
        try
        {
            var person=await app.Login(email,password);
            await app.Db(async db=>{(await db.Users.FindAsync(userId))!.DangHoatDong=false;return await db.SaveChangesAsync();});
            var disabled=await person.Json("XacNhanMatKhau",new{loai="YeuCau",id=record.Request,matKhau=password});
            Assert.Equal(HttpStatusCode.Redirect,disabled.StatusCode); Assert.Contains("/TaiKhoan/DangNhap",disabled.Headers.Location!.ToString());
            await app.Db(async db=>{(await db.Users.FindAsync(userId))!.DangHoatDong=true;return await db.SaveChangesAsync();});
            person=await app.Login(email,password);
            for(var attempt=1;attempt<=5;attempt++)
            {
                var response=await person.Json("XacNhanMatKhau",new{loai="YeuCau",id=record.Request,matKhau="Sai-MatKhau!"});
                Assert.Equal(attempt<5?HttpStatusCode.BadRequest:(HttpStatusCode)423,response.StatusCode);
            }
            Assert.True(await app.Db(db=>db.Users.Where(x=>x.Id==userId).Select(x=>x.LockoutEnd>DateTimeOffset.UtcNow).SingleAsync()));
            Assert.False(await app.Db(db=>db.LichSuPheDuyetYeuCau.AnyAsync(x=>x.YeuCauMuaId==record.Request && x.HanhDong=="PheDuyet")));
        }
        finally
        {
            using var scope=app.Services.CreateScope(); var manager=scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
            var user=await manager.FindByIdAsync(userId); if(user is not null) Assert.True((await manager.DeleteAsync(user)).Succeeded);
        }
    }
}
