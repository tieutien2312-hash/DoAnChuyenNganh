using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace ThuMua.Tests;
public partial class Tuan8Tests
{
    [SqlFact] public async Task T06_sua_hoa_don_sai_giu_lich_su_chot_no_thi_khoa_sua_huy()
    {
        var d=await Don();await Nhan(d,18);var h=await HoaDon(d,20);Assert.False(await DoiChieu(h));var p=await f.Login("ketoan");
        var hd=await f.Db(db=>db.HoaDonMuaHang.SingleAsync(x=>x.Id==h));
        var data=new Dictionary<string,string>{["Id"]=h.ToString(),["DonDatHangId"]=d.Id.ToString(),["PhienBan"]=Convert.ToBase64String(hd.RowVersion),["SoHoaDon"]=hd.SoHoaDon,["NgayHoaDon"]=QuyUoc.HomNay.ToString("yyyy-MM-dd"),["HanThanhToan"]=QuyUoc.HomNay.AddDays(30).ToString("yyyy-MM-dd"),["TongTienKeKhai"]="1800000",["ChiTiet[0].ChiTietDonDatHangId"]=d.ChiTiet.First().Id.ToString(),["ChiTiet[0].SoLuong"]="18",["ChiTiet[0].DonGia"]="100000"};
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/HoaDonMuaHang/ChinhSua/"+h,data)).StatusCode);
        Assert.True(await f.Db(db=>db.LichSuThaoTac.AnyAsync(x=>x.MaChungTu==hd.SoHoaDon&&x.HanhDong=="SuaHoaDon"&&x.DuLieuTruoc!=null&&x.DuLieuSau!=null)));
        Assert.True(await DoiChieu(h));
        Assert.Equal(HttpStatusCode.Conflict,(await p.Form("/HoaDonMuaHang/ChinhSua/"+h,data)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await p.Form("/HoaDonMuaHang/Huy/"+h,new(){["lyDo"]="Không được hủy hóa đơn có nợ",["phienBan"]=Convert.ToBase64String(hd.RowVersion)})).StatusCode);
        Assert.Equal(2,await f.Db(db=>db.KetQuaDoiChieu.CountAsync(x=>x.HoaDonMuaHangId==h)));
    }
    [SqlFact] public async Task T06_thay_the_hoa_don_sai_giu_tham_chieu_goc()
    {
        var d=await Don();await Nhan(d,20);var h=await HoaDon(d,20,110000);Assert.False(await DoiChieu(h));var p=await f.Login("ketoan");var so=QuyUoc.So("T8THAY");
        var data=new Dictionary<string,string>{["HoaDonGocId"]=h.ToString(),["DonDatHangId"]=d.Id.ToString(),["SoHoaDon"]=so,["NgayHoaDon"]=QuyUoc.HomNay.ToString("yyyy-MM-dd"),["HanThanhToan"]=QuyUoc.HomNay.AddDays(30).ToString("yyyy-MM-dd"),["TongTienKeKhai"]="2000000",["ChiTiet[0].ChiTietDonDatHangId"]=d.ChiTiet.First().Id.ToString(),["ChiTiet[0].SoLuong"]="20",["ChiTiet[0].DonGia"]="100000"};
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/HoaDonMuaHang/ThemMoi",data)).StatusCode);
        Assert.Equal("Huy",await f.Db(db=>db.HoaDonMuaHang.Where(x=>x.Id==h).Select(x=>x.TrangThai).SingleAsync()));
        var id=await f.Db(db=>db.HoaDonMuaHang.Where(x=>x.SoHoaDon==so&&x.HoaDonGocId==h).Select(x=>x.Id).SingleAsync());Assert.True(await DoiChieu(id));Assert.False(await f.Db(db=>db.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==h)));
    }
    [SqlFact] public async Task T04_don_tu_choi_sua_phien_ban_cung_ID_va_gui_lai_tu_dau()
    {
        var d=await Don();await f.Db(async db=>{var row=await db.DonDatHang.SingleAsync(x=>x.Id==d.Id);row.TrangThai="TuChoi";db.LichSuPheDuyetDonHang.Add(new(){DonDatHangId=d.Id,NguoiThucHienId="kt-pheduyet",HanhDong="TuChoi",LyDo="Cần xem lại ngày giao"});return await db.SaveChangesAsync();});
        var p=await f.Login("thumua");Assert.Equal(HttpStatusCode.Conflict,(await p.Form("/DonDatHang/GuiDuyet/"+d.Id)).StatusCode);
        var ver=await f.Db(db=>db.DonDatHang.Where(x=>x.Id==d.Id).Select(x=>x.RowVersion).SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/DonDatHang/ChinhSua",new(){["Id"]=d.Id.ToString(),["PhienBan"]=Convert.ToBase64String(ver),["NgayDuKienGiao"]=QuyUoc.HomNay.AddDays(2).ToString("yyyy-MM-dd"),["LyDo"]="Điều chỉnh hẹn giao theo ý kiến duyệt",["Dong[0].Id"]=d.ChiTiet.First().Id.ToString(),["Dong[0].SoLuong"]="20"})).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/DonDatHang/GuiDuyet/"+d.Id)).StatusCode);
        Assert.Equal(1,await f.Db(db=>db.DonDatHang.CountAsync(x=>x.YeuCauMuaId==d.YeuCauMuaId)));
        Assert.True(await f.Db(db=>db.DonDatHang.AnyAsync(x=>x.Id==d.Id&&x.PhienBanNoiDung==2&&x.TrangThai=="ChoPheDuyet")));
        Assert.True(await f.Db(db=>db.LichSuPheDuyetDonHang.AnyAsync(x=>x.DonDatHangId==d.Id&&x.HanhDong=="TuChoi")));
    }
    [SqlFact] public async Task T09_quan_ly_chi_doc_khong_tu_ghi_no_thanh_toan()
    {
        var d=await Don();await Nhan(d,20);var h=await HoaDon(d,20);var p=await f.Login("quanly");
        Assert.Equal(HttpStatusCode.OK,(await p.Client.GetAsync("/DoiChieuChungTu/XemTruoc/"+h)).StatusCode);
        foreach(var url in new[]{"/DoiChieuChungTu/DoiChieu/"+h,"/HoaDonMuaHang/Huy/"+h,"/ThanhToan/GhiNhan"}){var r=await p.Form(url);Assert.Equal(HttpStatusCode.Redirect,r.StatusCode);Assert.Contains("TuChoi",r.Headers.Location!.ToString());}
        Assert.False(await f.Db(db=>db.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==h)));
    }
    [SqlFact] public async Task T11_CSV_dung_bo_loc_BOM_va_chan_cong_thuc()
    {
        var d=await Don();await f.Db(async db=>{var ncc=new NhaCungCap{MaNhaCungCap=QuyUoc.So("CSV"),TenNhaCungCap="=1+1"};db.Add(ncc);await db.SaveChangesAsync();var order=await db.DonDatHang.SingleAsync(x=>x.Id==d.Id);order.NhaCungCapId=ncc.Id;var q=await db.BaoGia.SingleAsync(x=>x.Id==order.BaoGiaId);q.NhaCungCapId=ncc.Id;d.NhaCungCapId=ncc.Id;return await db.SaveChangesAsync();});
        await No(d);var p=await f.Login("quanly");var today=QuyUoc.HomNay.ToString("yyyy-MM-dd");var r=await p.Client.GetAsync($"/BaoCao/Xuat?tuNgay={today}&denNgay={today}&nhaCungCapId={d.NhaCungCapId}");Assert.Equal(HttpStatusCode.OK,r.StatusCode);var bytes=await r.Content.ReadAsByteArrayAsync();Assert.Equal(new byte[]{239,187,191},bytes.Take(3));var text=Encoding.UTF8.GetString(bytes);Assert.Contains("\"'=1+1\"",text);Assert.Contains("2000000",text);Assert.Contains("text/csv",r.Content.Headers.ContentType!.ToString());
    }
    [SqlFact] public async Task T11_phan_trang_tim_kiem_va_thoi_gian_HTTP_mau15()
    {
        await f.Db(async db=>{var c=new DAChuyenNganh.Controllers.CongNoController(db){ControllerContext=new Microsoft.AspNetCore.Mvc.ControllerContext{HttpContext=new Microsoft.AspNetCore.Http.DefaultHttpContext()}};var result=await c.DanhSach();Assert.IsType<Microsoft.AspNetCore.Mvc.ViewResult>(result);return 0;});
        var p=await f.Login("quanly");var routes=new[]{"/TrangChu/DanhSach","/DonDatHang/DanhSach?trang=1","/TraCuu/DanhSach?tuKhoa=KT"};var rows=new List<object>();
        foreach(var route in routes){Assert.Equal(HttpStatusCode.OK,(await p.Client.GetAsync(route)).StatusCode);var times=new List<double>();for(var i=0;i<15;i++){var sw=Stopwatch.StartNew();var r=await p.Client.GetAsync(route);await r.Content.ReadAsByteArrayAsync();sw.Stop();Assert.Equal(HttpStatusCode.OK,r.StatusCode);times.Add(sw.Elapsed.TotalMilliseconds);}times.Sort();rows.Add(new{Route=route,SoLan=times.Count,TrungViMs=times[7],P95Ms=times[14],LonNhatMs=times[^1]});Assert.True(times[^1]<3000,"Thao tác vượt mục tiêu 3 giây trên bộ dữ liệu thử.");}
        var root=Path.Combine(BaoCaoFixture.Root,"TestResults");Directory.CreateDirectory(root);var count=await f.Db(db=>db.DonDatHang.CountAsync());await File.WriteAllTextAsync(Path.Combine(root,"T11-thoigian-http.json"),JsonSerializer.Serialize(new{May=Environment.MachineName,Database=f.App.DatabaseName,SoDon=count,Tai="1 người dùng tuần tự; TestServer + SQL Server localhost; không phải trình duyệt hay nghiên cứu người dùng",DuLieu=rows},new JsonSerializerOptions{WriteIndented=true}));
    }
}
