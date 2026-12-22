using DAChuyenNganh.Services;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace ThuMua.Tests;

public class DongHoKiemThu : TimeProvider
{
    private DateTimeOffset _now=DateTimeOffset.UtcNow;
    public override DateTimeOffset GetUtcNow()=>_now;
    public void Tien(TimeSpan delta)=>_now+=delta;
}

public class PhienXacThucTests
{
    private readonly DongHoKiemThu _clock=new();
    private readonly PhienXacThucStore _store;
    private readonly NguCanhXacThuc _ctx=new("u1","session1","stamp1","YeuCau-1-v1");
    public PhienXacThucTests()=>_store=new(new MemoryCache(new MemoryCacheOptions()),_clock);

    [Fact] public void FR08_OTP_dung_chi_duoc_dung_mot_lan()
    {
        var p=_store.Tao(_ctx,"Email","","123456");
        Assert.Null(_store.DungMotLan(p.Id,_ctx));
        Assert.True(_store.KiemTraOtp(p.Id,_ctx,"123456"));
        Assert.Equal("Email",_store.DungMotLan(p.Id,_ctx));
        Assert.Null(_store.DungMotLan(p.Id,_ctx));
    }
    [Fact] public void FR08_OTP_khoa_sau_nam_lan_sai()
    {
        var p=_store.Tao(_ctx,"Email","","123456");
        for(var i=0;i<5;i++)Assert.False(_store.KiemTraOtp(p.Id,_ctx,"999999"));
        Assert.False(_store.KiemTraOtp(p.Id,_ctx,"123456"));
    }
    [Fact] public void FR08_OTP_het_han_sau_nam_phut()
    {
        var p=_store.Tao(_ctx,"Email","","123456");_clock.Tien(TimeSpan.FromMinutes(5));
        Assert.False(_store.KiemTraOtp(p.Id,_ctx,"123456"));
    }
    [Theory]
    [InlineData("u2","session1","stamp1","YeuCau-1-v1")]
    [InlineData("u1","session2","stamp1","YeuCau-1-v1")]
    [InlineData("u1","session1","stamp2","YeuCau-1-v1")]
    [InlineData("u1","session1","stamp1","DonHang-1-v1")]
    [InlineData("u1","session1","stamp1","YeuCau-1-v2")]
    public void FR08_ma_khong_dung_cho_tai_khoan_phien_hay_chung_tu_khac(string u,string s,string stamp,string hash)
    {
        var p=_store.Tao(_ctx,"Email","","123456");
        Assert.False(_store.KiemTraOtp(p.Id,new(u,s,stamp,hash),"123456"));
    }
    [Fact] public void FR08_ma_cu_mat_hieu_luc_khi_gui_ma_moi()
    {
        var p=_store.Tao(_ctx,"Email","","123456");var next=_store.Tao(_ctx,"Email","","654321");
        Assert.False(_store.KiemTraOtp(p.Id,_ctx,"123456"));Assert.True(_store.KiemTraOtp(next.Id,_ctx,"654321"));
    }
    [Fact] public void FR08_bang_chung_da_xac_thuc_het_han_sau_hai_phut()
    {
        var p=_store.Tao(_ctx,"Email","","123456");_store.KiemTraOtp(p.Id,_ctx,"123456");
        _clock.Tien(TimeSpan.FromMinutes(2));Assert.Null(_store.DungMotLan(p.Id,_ctx));
    }
    [Fact] public async Task FR08_duyet_dong_thoi_chi_mot_yeu_cau_duoc_nhan_bang_chung()
    {
        var p=_store.Tao(_ctx,"Email","","123456");_store.KiemTraOtp(p.Id,_ctx,"123456");
        var results=await Task.WhenAll(Enumerable.Range(0,10).Select(_=>Task.Run(()=>_store.DungMotLan(p.Id,_ctx))));
        Assert.Single(results,x=>x is not null);
    }
    [Fact] public void FR08_gioi_han_gui_email_va_khoi_phuc_sau_nam_phut()
    {
        Assert.True(_store.ChoPhepGuiEmail("u1"));Assert.False(_store.ChoPhepGuiEmail("u1"));
        _clock.Tien(TimeSpan.FromSeconds(30));Assert.True(_store.ChoPhepGuiEmail("u1"));
        _clock.Tien(TimeSpan.FromSeconds(30));Assert.True(_store.ChoPhepGuiEmail("u1"));
        _clock.Tien(TimeSpan.FromSeconds(30));Assert.False(_store.ChoPhepGuiEmail("u1"));
        _clock.Tien(TimeSpan.FromMinutes(5));Assert.True(_store.ChoPhepGuiEmail("u1"));
    }
    [Fact] public void FR08_thach_thuc_passkey_chi_duoc_kiem_tra_mot_lan()
    {
        var p=_store.Tao(_ctx,"Passkey","{}");Assert.NotNull(_store.BatDauKiemTra(p.Id,_ctx,"Passkey"));
        Assert.Null(_store.BatDauKiemTra(p.Id,_ctx,"Passkey"));Assert.Null(_store.DungMotLan(p.Id,_ctx));
    }
    [Fact] public void FR08_dang_ky_thiet_bi_khong_phai_bang_chung_phe_duyet()
    {
        var p=_store.Tao(_ctx,"DangKy","{}");_store.XacNhanPasskey(p);Assert.Null(_store.DungMotLan(p.Id,_ctx));
    }
    [Fact] public void FR08_passkey_khong_hoi_sinh_phien_het_han_trong_luc_kiem_tra()
    {
        var p=_store.Tao(_ctx,"Passkey","{}");_store.BatDauKiemTra(p.Id,_ctx,"Passkey");
        _clock.Tien(TimeSpan.FromMinutes(5));Assert.False(_store.XacNhanPasskey(p));Assert.Null(_store.DungMotLan(p.Id,_ctx));
    }
    [Fact] public void FR08_ma_xac_minh_sat_han_van_duoc_hai_phut_de_duyet()
    {
        var p=_store.Tao(_ctx,"Email","","123456");_clock.Tien(TimeSpan.FromMinutes(4.9));
        Assert.True(_store.KiemTraOtp(p.Id,_ctx,"123456"));_clock.Tien(TimeSpan.FromMinutes(1.9));
        Assert.Equal("Email",_store.DungMotLan(p.Id,_ctx));
    }

    [Fact] public void Mat_khau_chua_duoc_kiem_tra_khong_tao_bang_chung_duyet()
    {
        var raw = _store.Tao(_ctx,"MatKhau","");
        Assert.Null(_store.DungMotLan(raw.Id,_ctx));
    }

    [Theory]
    [InlineData("u2","session1","stamp1","YeuCau-1-v1")]
    [InlineData("u1","session2","stamp1","YeuCau-1-v1")]
    [InlineData("u1","session1","stamp2","YeuCau-1-v1")]
    [InlineData("u1","session1","stamp1","DonHang-1-v1")]
    [InlineData("u1","session1","stamp1","YeuCau-1-v2")]
    public void Mat_khau_da_kiem_tra_chi_dung_dung_nguoi_phien_va_phien_ban(string user,string session,string stamp,string document)
    {
        var proof = _store.TaoSauKhiKiemTraMatKhau(_ctx);
        Assert.Null(_store.DungMotLan(proof.Id,new(user,session,stamp,document)));
        Assert.Equal("MatKhau",_store.DungMotLan(proof.Id,_ctx));
        Assert.Null(_store.DungMotLan(proof.Id,_ctx));
    }

    [Fact] public void Mat_khau_da_kiem_tra_het_han_sau_hai_phut_va_khong_khoi_phuc_bang_ma_cu()
    {
        var old = _store.TaoSauKhiKiemTraMatKhau(_ctx);
        var latest = _store.TaoSauKhiKiemTraMatKhau(_ctx);
        Assert.Null(_store.DungMotLan(old.Id,_ctx));
        _clock.Tien(TimeSpan.FromMinutes(2));
        Assert.Null(_store.DungMotLan(latest.Id,_ctx));
    }

    [Fact] public async Task Mat_khau_da_kiem_tra_duyet_dong_thoi_chi_dung_mot_lan()
    {
        var proof = _store.TaoSauKhiKiemTraMatKhau(_ctx);
        var results = await Task.WhenAll(Enumerable.Range(0,10).Select(_=>Task.Run(()=>_store.DungMotLan(proof.Id,_ctx))));
        Assert.Single(results,x=>x=="MatKhau");
    }
}
