using System.Net;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
namespace ThuMua.Tests;
public partial class Tuan8Tests
{
    [SqlTheory][InlineData("-1","0")][InlineData("1","2")][InlineData("21","0")][InlineData("0","0")][InlineData("0","1")][InlineData("1.5","0")][InlineData("20","1.5")]
    public async Task T05_nhan_hang_sai_mien_khong_ghi_phieu(string qty,string damaged)
    {
        var d=await Don();await Assert.ThrowsAsync<LoiNghiepVu>(()=>Nhan(d,decimal.Parse(qty,System.Globalization.CultureInfo.InvariantCulture),decimal.Parse(damaged,System.Globalization.CultureInfo.InvariantCulture)));
        Assert.False(await f.Db(db=>db.PhieuNhapHang.AnyAsync(x=>x.DonDatHangId==d.Id)));
    }
    [SqlFact] public async Task T02_hang_bu_hong_tieu_hao_bien_ban_va_can_can_cu_moi()
    {
        var d=await Don();var pn=await Nhan(d,20,2);var goc=await f.Db(db=>db.ChiTietPhieuNhap.Where(x=>x.PhieuNhapHangId==pn).Select(x=>x.Id).SingleAsync());var nonce=Guid.NewGuid().ToString("N");
        var bb=await f.Db(db=>new NhapHangService(db).LapBienBanAsync(goc,2,"Trả hỏng và bù 2","kt-kho",nonce));
        Assert.Equal(bb,await f.Db(db=>new NhapHangService(db).LapBienBanAsync(goc,2,"Trả hỏng và bù 2","kt-kho",nonce)));
        var bu=await Nhan(d,2,1,bb);await Assert.ThrowsAsync<LoiNghiepVu>(()=>Nhan(d,1,bb:bb));
        var dongBu=await f.Db(db=>db.ChiTietPhieuNhap.Where(x=>x.PhieuNhapHangId==bu).Select(x=>x.Id).SingleAsync());
        var bbMoi=await f.Db(db=>new NhapHangService(db).LapBienBanAsync(dongBu,1,"Một hàng bù vẫn hỏng, đổi theo phiếu bù","kt-kho"));await Nhan(d,1,bb:bbMoi);
        Assert.Equal("DaGiaoDu",await f.Db(db=>db.DonDatHang.Where(x=>x.Id==d.Id).Select(x=>x.TrangThai).SingleAsync()));
        Assert.Equal(20m,await f.Db(db=>db.ChiTietPhieuNhap.Where(x=>x.ChiTietDonDatHang!.DonDatHangId==d.Id).SumAsync(x=>x.SoLuongThucNhan-x.SoLuongHong)));
    }
    [SqlFact] public async Task T07_hai_phien_lap_don_cung_yeu_cau_chi_tao_mot_don()
    {
        var yc=await f.PendingRequest("DaPheDuyet");var bg=await f.Db(async db=>{var line=await db.ChiTietYeuCauMua.SingleAsync(x=>x.YeuCauMuaId==yc);var q=new BaoGia{SoBaoGia=QuyUoc.So("T8BG"),YeuCauMuaId=yc,NhaCungCapId=await db.NhaCungCap.Select(x=>x.Id).FirstAsync(),NgayBaoGia=QuyUoc.HomNay,NgayHetHan=QuyUoc.HomNay.AddDays(5),DuocChon=true,LyDoLuaChon="Đủ hàng",ChiTiet=[new(){VatTuId=line.VatTuId,SoLuong=line.SoLuong,DonGia=100000}]};db.Add(q);await db.SaveChangesAsync();return q.Id;});
        var a=await f.Login("thumua");var b=await f.Login("thumua");Dictionary<string,string> Form()=>new(){["YeuCauMuaId"]=yc.ToString(),["BaoGiaId"]=bg.ToString()};
        var rr=await Task.WhenAll(a.Form("/DonDatHang/ThemMoi",Form()),b.Form("/DonDatHang/ThemMoi",Form()));Assert.Single(rr,x=>x.StatusCode==HttpStatusCode.Redirect);Assert.Single(rr,x=>x.StatusCode==HttpStatusCode.Conflict);Assert.Equal(1,await f.Db(db=>db.DonDatHang.CountAsync(x=>x.YeuCauMuaId==yc)));
    }
    [SqlFact] public async Task T07_duyet_cung_bang_chung_dong_thoi_chi_ghi_mot_quyet_dinh()
    {
        var id=await f.PendingRequest();var p=await f.Login("pheduyet");var proof=await f.EmailProof(p,"YeuCau",id);var rr=await Task.WhenAll(p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof}),p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof}));Assert.Single(rr,x=>x.StatusCode==HttpStatusCode.Redirect);Assert.Equal(1,await f.Db(db=>db.LichSuPheDuyetYeuCau.CountAsync(x=>x.YeuCauMuaId==id&&x.HanhDong=="PheDuyet")));
    }
    [SqlFact] public async Task T09_khoa_tai_khoan_lam_mat_quyen_phien_dang_mo()
    {
        var prefix="t8locked"+Guid.NewGuid().ToString("N")[..8];string id;
        using(var scope=f.App.Services.CreateScope()){var users=scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();var u=new NguoiDung{UserName=prefix+"@khachsan.test",Email=prefix+"@khachsan.test",HoTen="Thử khóa phiên",EmailConfirmed=true};Assert.True((await users.CreateAsync(u,DuLieuKiemThu.MatKhau)).Succeeded);Assert.True((await users.AddToRoleAsync(u,VaiTroHeThong.NhanVienBoPhan)).Succeeded);id=u.Id;}
        var employee=await f.Login(prefix);var admin=await f.Login("admin");var stamp=await f.Db(db=>db.Users.Where(x=>x.Id==id).Select(x=>x.ConcurrencyStamp).SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await admin.Form("/TaiKhoan/CapNhat/"+id,new(){["HoTen"]="Thử khóa phiên",["Email"]=prefix+"@khachsan.test",["PhienBan"]=stamp!,["VaiTro[0]"]=VaiTroHeThong.NhanVienKho,["DangHoatDong"]="true"})).StatusCode);
        var response=await employee.Client.GetAsync("/YeuCauMua/DanhSach");Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);Assert.Contains("DangNhap",response.Headers.Location!.ToString());
        var warehouse=await f.Login(prefix);stamp=await f.Db(db=>db.Users.Where(x=>x.Id==id).Select(x=>x.ConcurrencyStamp).SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await admin.Form("/TaiKhoan/CapNhat/"+id,new(){["HoTen"]="Thử khóa phiên",["Email"]=prefix+"@khachsan.test",["PhienBan"]=stamp!,["VaiTro[0]"]=VaiTroHeThong.NhanVienKho,["DangHoatDong"]="false"})).StatusCode);
        response=await warehouse.Client.GetAsync("/NhapHang/DanhSach");Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);Assert.Contains("DangNhap",response.Headers.Location!.ToString());
    }
}
