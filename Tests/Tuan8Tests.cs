using System.Net;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using DAChuyenNganh.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ThuMua.Tests;

public partial class Tuan8Tests(WebFixture f):IClassFixture<WebFixture>
{
    private Task<DonDatHang> Don(int soDong=1)=>f.Db(async db=>{
        var vatTu=await db.VatTu.OrderBy(x=>x.Id).Take(soDong).ToListAsync();
        var ncc=await db.NhaCungCap.Select(x=>x.Id).FirstAsync();
        var yc=new YeuCauMua {SoYeuCau=QuyUoc.So("T8YC"),BoPhanId=await db.BoPhan.Select(x=>x.Id).FirstAsync(),NguoiTaoId="kt-nhanvien",NgayCanHang=QuyUoc.HomNay.AddDays(3),TrangThai="DaPheDuyet",GhiChu="Ca kiểm thử độc lập",ChiTiet=vatTu.Select(x=>new ChiTietYeuCauMua{VatTuId=x.Id,SoLuong=20}).ToList()};
        db.Add(yc);await db.SaveChangesAsync();
        var bg=new BaoGia{SoBaoGia=QuyUoc.So("T8BG"),YeuCauMuaId=yc.Id,NhaCungCapId=ncc,NgayBaoGia=QuyUoc.HomNay,NgayHetHan=QuyUoc.HomNay.AddDays(7),DuocChon=true,LyDoLuaChon="Đủ hàng và giao đúng hạn",ChiTiet=vatTu.Select(x=>new ChiTietBaoGia{VatTuId=x.Id,SoLuong=20,DonGia=100000}).ToList()};
        db.Add(bg);await db.SaveChangesAsync();
        var d=new DonDatHang{SoDonDatHang=QuyUoc.So("T8DH"),YeuCauMuaId=yc.Id,BaoGiaId=bg.Id,NhaCungCapId=ncc,NguoiTaoId="kt-thumua",NgayLap=DateTime.UtcNow.AddDays(-1),TrangThai="DaPheDuyet",TongTien=2000000*soDong,ChiTiet=vatTu.Select(x=>new ChiTietDonDatHang{VatTuId=x.Id,SoLuong=20,DonGia=100000}).ToList()};
        db.Add(d);await db.SaveChangesAsync();return d;
    });
    private Task<int> Nhan(DonDatHang d,decimal so,decimal hong=0,int? bb=null,string? nonce=null,int dong=0)=>f.Db(db=>new NhapHangService(db).NhanAsync(new PhieuNhapFormViewModel{DonDatHangId=d.Id,NgayNhap=QuyUoc.HomNay,BienBanGiaoBuId=bb,KhoaYeuCau=nonce??Guid.NewGuid().ToString("N"),ChiTiet=[new(){ChiTietDonDatHangId=d.ChiTiet.ElementAt(dong).Id,SoLuongThucNhan=so,SoLuongHong=hong,TinhTrang=hong>0?"Rách đường may, trả và nhận bù":"Đạt"}]},"kt-kho"));
    private Task<int> HoaDon(DonDatHang d,decimal so,decimal gia=100000,decimal? tong=null)=>f.Db(async db=>{
        var h=new HoaDonMuaHang{SoHoaDon=QuyUoc.So("T8HD"),DonDatHangId=d.Id,NhaCungCapId=d.NhaCungCapId,NgayHoaDon=QuyUoc.HomNay,HanThanhToan=QuyUoc.HomNay.AddDays(30),TongTien=tong??so*gia,TrangThai="ChoDoiChieu",ChiTiet=[new(){ChiTietDonDatHangId=d.ChiTiet.First().Id,SoLuong=so,DonGia=gia}]};db.Add(h);await db.SaveChangesAsync();return h.Id;
    });
    private Task<bool> DoiChieu(int id,DiemKiemThu? fault=null)=>f.Db(db=>new DoiChieuService(db,fault??new()).XacNhanAsync(id,"kt-ketoan"));
    private async Task<int> No(DonDatHang d){await Nhan(d,20);var h=await HoaDon(d,20);Assert.True(await DoiChieu(h));return await f.Db(db=>db.CongNoPhaiTra.Where(x=>x.HoaDonMuaHangId==h).Select(x=>x.Id).SingleAsync());}
    private static Dictionary<string,string> Tien(int no,decimal tien,string? nonce=null)=>new(){["CongNoPhaiTraId"]=no.ToString(),["SoTien"]=tien.ToString(System.Globalization.CultureInfo.InvariantCulture),["NgayThanhToan"]=QuyUoc.HomNay.ToString("yyyy-MM-dd"),["PhuongThuc"]="ChuyenKhoan",["MaGiaoDich"]=QuyUoc.So("T8TT"),["KhoaYeuCau"]=nonce??Guid.NewGuid().ToString("N")};

    [SqlFact] public async Task T02_R32_nhan20_hong2_giao_bu_doi_chieu_lai_giu_lich_su()
    {
        var d=await Don();var pn=await Nhan(d,20,2);
        Assert.Equal("DaGiaoMotPhan",await f.Db(db=>db.DonDatHang.Where(x=>x.Id==d.Id).Select(x=>x.TrangThai).SingleAsync()));
        var hd=await HoaDon(d,20);Assert.False(await DoiChieu(hd));
        Assert.False(await f.Db(db=>db.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==hd)));
        await Assert.ThrowsAsync<LoiNghiepVu>(()=>Nhan(d,2));
        var goc=await f.Db(db=>db.ChiTietPhieuNhap.Where(x=>x.PhieuNhapHangId==pn).Select(x=>x.Id).SingleAsync());
        await Assert.ThrowsAsync<LoiNghiepVu>(()=>f.Db(db=>new NhapHangService(db).LapBienBanAsync(goc,3,"Trả hàng rách","kt-kho")));
        var bb=await f.Db(db=>new NhapHangService(db).LapBienBanAsync(goc,2,"NCC đồng ý nhận lại 2 khăn rách và giao bù","kt-kho"));
        await Assert.ThrowsAsync<LoiNghiepVu>(()=>Nhan(d,3,bb:bb));
        await Nhan(d,2,bb:bb);
        await Assert.ThrowsAsync<LoiNghiepVu>(()=>Nhan(d,1,bb:bb));
        Assert.Equal("DaGiaoDu",await f.Db(db=>db.DonDatHang.Where(x=>x.Id==d.Id).Select(x=>x.TrangThai).SingleAsync()));
        Assert.True(await DoiChieu(hd));
        Assert.Equal(new[]{false,true},await f.Db(db=>db.KetQuaDoiChieu.Where(x=>x.HoaDonMuaHangId==hd).OrderBy(x=>x.Id).Select(x=>x.HopLe).ToArrayAsync()));
        Assert.Equal(1,await f.Db(db=>db.CongNoPhaiTra.CountAsync(x=>x.HoaDonMuaHangId==hd)));
    }
    [SqlFact] public async Task T03_luong_tot_khong_duoc_dung_lai_va_kiem_tra_tung_dong()
    {
        var d=await Don(2);await Nhan(d,18);
        Assert.Equal("DaGiaoMotPhan",await f.Db(db=>db.DonDatHang.Where(x=>x.Id==d.Id).Select(x=>x.TrangThai).SingleAsync()));
        Assert.True(await DoiChieu(await HoaDon(d,10)));
        Assert.False(await DoiChieu(await HoaDon(d,9)));
        Assert.True(await DoiChieu(await HoaDon(d,8)));
        await Nhan(d,2);await Nhan(d,20,dong:1);
        var hd=await f.Db(async db=>{var h=new HoaDonMuaHang{SoHoaDon=QuyUoc.So("T8HD"),DonDatHangId=d.Id,NhaCungCapId=d.NhaCungCapId,NgayHoaDon=QuyUoc.HomNay,HanThanhToan=QuyUoc.HomNay.AddDays(10),TongTien=400000,TrangThai="ChoDoiChieu",ChiTiet=[new(){ChiTietDonDatHangId=d.ChiTiet.First().Id,SoLuong=2,DonGia=90000},new(){ChiTietDonDatHangId=d.ChiTiet.Last().Id,SoLuong=2,DonGia=110000}]};db.Add(h);await db.SaveChangesAsync();return h.Id;});
        Assert.False(await DoiChieu(hd));
    }
    [SqlFact] public async Task T07_hai_phien_tra600k_khi_con800k_chi_mot_lan_duoc_ghi()
    {
        var d=await Don();var no=await No(d);var a=await f.Login("ketoan");var b=await f.Login("ketoan");
        Assert.Equal(HttpStatusCode.Redirect,(await a.Form("/ThanhToan/GhiNhan",Tien(no,1200000))).StatusCode);
        var results=await Task.WhenAll(a.Form("/ThanhToan/GhiNhan",Tien(no,600000)),b.Form("/ThanhToan/GhiNhan",Tien(no,600000)));
        Assert.Single(results,x=>x.StatusCode==HttpStatusCode.Redirect);
        Assert.Equal(1800000m,await f.Db(db=>db.GiaoDichThanhToan.Where(x=>x.CongNoPhaiTraId==no).SumAsync(x=>x.SoTien)));
    }
    [SqlFact] public async Task T07_nhan_hang_dong_thoi_va_gui_lai_cung_nonce()
    {
        var d=await Don();var nonce=Guid.NewGuid().ToString("N");
        var one=await Nhan(d,8,nonce:nonce);Assert.Equal(one,await Nhan(d,8,nonce:nonce));
        async Task<bool> Try(){try{await Nhan(d,10);return true;}catch(LoiNghiepVu){return false;}}
        Assert.Single(await Task.WhenAll(Try(),Try()),x=>x);
        Assert.Equal(18m,await f.Db(db=>db.ChiTietPhieuNhap.Where(x=>x.ChiTietDonDatHang!.DonDatHangId==d.Id).SumAsync(x=>x.SoLuongThucNhan)));
    }
    [SqlFact] public async Task T07_hai_hoa_don_dong_thoi_khong_dung_chung_hang_tot()
    {
        var d=await Don();await Nhan(d,20);var h1=await HoaDon(d,12);var h2=await HoaDon(d,12);
        Assert.Single(await Task.WhenAll(DoiChieu(h1),DoiChieu(h2)),x=>x);
        Assert.Equal(1,await f.Db(db=>db.CongNoPhaiTra.CountAsync(x=>x.HoaDonMuaHangId==h1||x.HoaDonMuaHangId==h2)));
    }
    [SqlFact] public async Task T10_loi_sau_tao_no_rollback_toan_bo_va_thu_lai_mot_lan()
    {
        var d=await Don();await Nhan(d,20);var h=await HoaDon(d,20);
        await Assert.ThrowsAsync<InvalidOperationException>(()=>DoiChieu(h,new SuCoKiemThu{Diem="SauTaoCongNo"}));
        Assert.False(await f.Db(db=>db.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==h)));
        Assert.False(await f.Db(db=>db.KetQuaDoiChieu.AnyAsync(x=>x.HoaDonMuaHangId==h)));
        Assert.Equal("ChoDoiChieu",await f.Db(db=>db.HoaDonMuaHang.Where(x=>x.Id==h).Select(x=>x.TrangThai).SingleAsync()));
        Assert.True(await DoiChieu(h));await Assert.ThrowsAsync<LoiNghiepVu>(()=>DoiChieu(h));
    }
    [SqlFact] public async Task T10_loi_sau_thanh_toan_khong_ghi_tien_hoac_nhat_ky_gia()
    {
        var no=await No(await Don());var p=await f.Login("ketoan");var fields=Tien(no,1200000);
        f.App.Fault.Diem="SauThanhToan";
        try{Assert.Equal(HttpStatusCode.ServiceUnavailable,(await p.Form("/ThanhToan/GhiNhan",fields)).StatusCode);}finally{f.App.Fault.Diem=null;}
        Assert.False(await f.Db(db=>db.GiaoDichThanhToan.AnyAsync(x=>x.CongNoPhaiTraId==no)));
        Assert.False(await f.Db(db=>db.LichSuThaoTac.AnyAsync(x=>x.MaChungTu==fields["MaGiaoDich"])));
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/ThanhToan/GhiNhan",fields)).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/ThanhToan/GhiNhan",fields)).StatusCode);
        Assert.Equal(1,await f.Db(db=>db.GiaoDichThanhToan.CountAsync(x=>x.CongNoPhaiTraId==no)));
    }
    [SqlFact] public async Task T06_SQL_chan_dong_phieu_thuoc_don_khac()
    {
        var a=await Don();var b=await Don();
        await Assert.ThrowsAsync<LoiNghiepVu>(()=>Nhan(a,1,bb:int.MaxValue));
        await f.Db(async db=>{
            db.PhieuNhapHang.Add(new(){SoPhieuNhap=QuyUoc.So("T8PN"),DonDatHangId=a.Id,NgayNhap=QuyUoc.HomNay,NguoiNhanId="kt-kho",ChiTiet=[new(){ChiTietDonDatHangId=b.ChiTiet.First().Id,SoLuongThucNhan=1}]});
            var ex=await Assert.ThrowsAsync<DbUpdateException>(()=>db.SaveChangesAsync());Assert.Equal(51001,Assert.IsType<SqlException>(ex.InnerException).Number);return 0;
        });
        await f.Db(async db=>{
            db.HoaDonMuaHang.Add(new(){SoHoaDon=QuyUoc.So("T8HD"),DonDatHangId=a.Id,NhaCungCapId=a.NhaCungCapId,NgayHoaDon=QuyUoc.HomNay,HanThanhToan=QuyUoc.HomNay.AddDays(30),TongTien=100000,TrangThai="ChoDoiChieu",ChiTiet=[new(){ChiTietDonDatHangId=b.ChiTiet.First().Id,SoLuong=1,DonGia=100000}]});
            var ex=await Assert.ThrowsAsync<DbUpdateException>(()=>db.SaveChangesAsync());Assert.Equal(51001,Assert.IsType<SqlException>(ex.InnerException).Number);return 0;
        });
    }
}
