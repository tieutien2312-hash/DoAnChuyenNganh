using System.Net;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace ThuMua.Tests;
public partial class Tuan8Tests
{
    [SqlTheory][InlineData("lydo")][InlineData("ngay")][InlineData("trungdong")][InlineData("vattungung")][InlineData("nhomngung")][InlineData("leChiec")]
    public async Task T04_yeu_cau_sai_khong_duoc_tao(string kind)
    {
        var item=await f.Db(async db=>{var nh=new DanhMucVatTu{MaDanhMuc=QuyUoc.So("T4NH"),TenDanhMuc="Nhóm ca ngoại lệ",DangHoatDong=kind!="nhomngung"};db.Add(nh);await db.SaveChangesAsync();var vt=new VatTu{MaVatTu=QuyUoc.So("T4VT"),TenVatTu="Vật tư ca ngoại lệ",DonViTinh="Cái",DanhMucVatTuId=nh.Id,DangHoatDong=kind!="vattungung"};db.Add(vt);await db.SaveChangesAsync();return vt.Id;});
        var before=await f.Db(db=>db.YeuCauMua.CountAsync());var p=await f.Login("nhanvien");var bp=await f.Db(db=>db.Users.Where(x=>x.Id=="kt-nhanvien").Select(x=>x.BoPhanId).SingleAsync());
        var fields=new Dictionary<string,string>{["BoPhanId"]=bp.ToString()!,["NgayCanHang"]=QuyUoc.HomNay.AddDays(kind=="ngay"?-1:7).ToString("yyyy-MM-dd"),["GhiChu"]=kind=="lydo"?"":"Ca ngoại lệ "+Guid.NewGuid(),["ChiTiet[0].VatTuId"]=item.ToString(),["ChiTiet[0].SoLuong"]=kind=="leChiec"?"1.5":"2"};
        if(kind=="trungdong"){fields["ChiTiet[1].VatTuId"]=item.ToString();fields["ChiTiet[1].SoLuong"]="2";}
        Assert.Equal(HttpStatusCode.OK,(await p.Form("/YeuCauMua/ThemMoi",fields)).StatusCode);Assert.Equal(before,await f.Db(db=>db.YeuCauMua.CountAsync()));
    }
    [SqlFact] public async Task T04_khong_tu_duyet_yeu_cau_hoac_don_do_minh_lap()
    {
        var yc=await f.PendingRequest(owner:"kt-pheduyet");var p=await f.Login("pheduyet");
        var r=await p.Form("/PheDuyetYeuCau/PheDuyet/"+yc);Assert.Equal(HttpStatusCode.Redirect,r.StatusCode);Assert.Contains("TuChoi",r.Headers.Location!.ToString());
        Assert.False(await f.Db(db=>db.LichSuPheDuyetYeuCau.AnyAsync(x=>x.YeuCauMuaId==yc&&x.HanhDong=="PheDuyet")));
        var d=await Don();await f.Db(async db=>{var row=await db.DonDatHang.SingleAsync(x=>x.Id==d.Id);row.NguoiTaoId="kt-pheduyet";row.TrangThai="ChoPheDuyet";return await db.SaveChangesAsync();});
        r=await p.Form("/PheDuyetDonHang/PheDuyet/"+d.Id);Assert.Equal(HttpStatusCode.Redirect,r.StatusCode);Assert.Contains("TuChoi",r.Headers.Location!.ToString());Assert.Equal("ChoPheDuyet",await f.Db(db=>db.DonDatHang.Where(x=>x.Id==d.Id).Select(x=>x.TrangThai).SingleAsync()));
    }
    private async Task<(int Request,int Quote)> BaoGiaNguon(string kind="dung")
    {
        var yc=await f.PendingRequest("DaPheDuyet");var quote=await f.Db(async db=>{var ncc=new NhaCungCap{MaNhaCungCap=QuyUoc.So("T5NCC"),TenNhaCungCap="NCC kiểm tra nguồn",DangHoatDong=kind!="nccNgung"};db.Add(ncc);await db.SaveChangesAsync();var line=await db.ChiTietYeuCauMua.SingleAsync(x=>x.YeuCauMuaId==yc);var bg=new BaoGia{SoBaoGia=QuyUoc.So("T5BG"),YeuCauMuaId=yc,NhaCungCapId=ncc.Id,NgayBaoGia=QuyUoc.HomNay.AddDays(kind=="tuonglai"?1:0),NgayHetHan=QuyUoc.HomNay.AddDays(7),DuocChon=kind=="dung",LyDoLuaChon=kind=="dung"?"Đủ hàng và đúng hạn":null,ChiTiet=kind=="thieuDong"?[]:[new(){VatTuId=line.VatTuId,SoLuong=kind=="vuotLuong"?line.SoLuong+1:line.SoLuong,DonGia=100000}]};db.Add(bg);await db.SaveChangesAsync();return bg.Id;});return(yc,quote);
    }
    [SqlTheory][InlineData("tuonglai")][InlineData("nccNgung")][InlineData("thieuDong")][InlineData("vuotLuong")]
    public async Task T05_chon_bao_gia_sai_nguon_hieu_luc_bi_chan(string kind)
    {
        var x=await BaoGiaNguon(kind);var p=await f.Login("thumua");var r=await p.Form("/BaoGia/LuaChon",new(){["BaoGiaId"]=x.Quote.ToString(),["LyDoLuaChon"]="Thử kiểm tra lựa chọn nguồn"});Assert.Equal(HttpStatusCode.Conflict,r.StatusCode);Assert.False(await f.Db(db=>db.BaoGia.Where(q=>q.Id==x.Quote).Select(q=>q.DuocChon).SingleAsync()));
    }
    [SqlFact] public async Task T05_gia_gui_len_tu_client_khong_thay_gia_nguon()
    {
        var x=await BaoGiaNguon();var p=await f.Login("thumua");var r=await p.Form("/DonDatHang/ThemMoi",new(){["YeuCauMuaId"]=x.Request.ToString(),["BaoGiaId"]=x.Quote.ToString(),["TongTien"]="1",["ChiTiet[0].DonGia"]="1"});Assert.Equal(HttpStatusCode.Redirect,r.StatusCode);var d=await f.Db(db=>db.DonDatHang.Include(q=>q.ChiTiet).SingleAsync(q=>q.YeuCauMuaId==x.Request));Assert.Equal(200000m,d.TongTien);Assert.Equal(100000m,d.ChiTiet.Single().DonGia);
    }
    private static Dictionary<string,string> HoaDonFields(DonDatHang d,string so,decimal tong=2000000)=>new(){["DonDatHangId"]=d.Id.ToString(),["SoHoaDon"]=so,["NgayHoaDon"]=QuyUoc.HomNay.ToString("yyyy-MM-dd"),["HanThanhToan"]=QuyUoc.HomNay.AddDays(30).ToString("yyyy-MM-dd"),["TongTienKeKhai"]=tong.ToString(System.Globalization.CultureInfo.InvariantCulture),["ChiTiet[0].ChiTietDonDatHangId"]=d.ChiTiet.First().Id.ToString(),["ChiTiet[0].SoLuong"]="20",["ChiTiet[0].DonGia"]="100000"};
    [SqlFact] public async Task T06_so_hoa_don_trung_cung_NCC_bi_chan_khac_NCC_duoc_luu()
    {
        var a=await Don();var b=await Don();var p=await f.Login("ketoan");var so=QuyUoc.So("T6SO");
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/HoaDonMuaHang/ThemMoi",HoaDonFields(a,so))).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await p.Form("/HoaDonMuaHang/ThemMoi",HoaDonFields(b,so))).StatusCode);
        await f.Db(async db=>{var n=new NhaCungCap{MaNhaCungCap=QuyUoc.So("T6NCC"),TenNhaCungCap="NCC khác cho cùng số hóa đơn"};db.Add(n);await db.SaveChangesAsync();var order=await db.DonDatHang.SingleAsync(x=>x.Id==b.Id);var q=await db.BaoGia.SingleAsync(x=>x.Id==order.BaoGiaId);q.NhaCungCapId=n.Id;order.NhaCungCapId=n.Id;b.NhaCungCapId=n.Id;return await db.SaveChangesAsync();});
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/HoaDonMuaHang/ThemMoi",HoaDonFields(b,so))).StatusCode);Assert.Equal(2,await f.Db(db=>db.HoaDonMuaHang.CountAsync(x=>x.SoHoaDon==so)));
    }
    [SqlFact] public async Task T06_giu_tong_ke_khai_sai_va_khong_tao_no()
    {
        var d=await Don();await Nhan(d,20);var so=QuyUoc.So("T6TONG");var p=await f.Login("ketoan");Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/HoaDonMuaHang/ThemMoi",HoaDonFields(d,so,1500000))).StatusCode);
        var hd=await f.Db(db=>db.HoaDonMuaHang.SingleAsync(x=>x.SoHoaDon==so));Assert.Equal(1500000m,hd.TongTien);Assert.False(await DoiChieu(hd.Id));Assert.False(await f.Db(db=>db.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==hd.Id)));
        var version=await f.Db(db=>db.HoaDonMuaHang.Where(x=>x.Id==hd.Id).Select(x=>x.RowVersion).SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/HoaDonMuaHang/Huy/"+hd.Id,new(){["lyDo"]="NCC xác nhận hóa đơn kê khai sai, hủy trước ghi nợ",["phienBan"]=Convert.ToBase64String(version)})).StatusCode);
        Assert.Equal("Huy",await f.Db(db=>db.HoaDonMuaHang.Where(x=>x.Id==hd.Id).Select(x=>x.TrangThai).SingleAsync()));await Assert.ThrowsAsync<LoiNghiepVu>(()=>DoiChieu(hd.Id));
    }
    [SqlTheory][InlineData("0")][InlineData("-1")][InlineData("vuot")][InlineData("ngaycu")][InlineData("tuonglai")][InlineData("trungma")]
    public async Task T07_tien_ngay_va_ma_giao_dich_sai_khong_ghi(string kind)
    {
        var no=await No(await Don());var p=await f.Login("ketoan");var data=Tien(no,kind=="0"?0:kind=="-1"?-1:kind=="vuot"?2000001:100000);
        if(kind=="ngaycu"||kind=="tuonglai")data["NgayThanhToan"]=QuyUoc.HomNay.AddDays(kind=="ngaycu"?-1:1).ToString("yyyy-MM-dd");
        if(kind=="trungma"){Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/ThanhToan/GhiNhan",new(data))).StatusCode);data["KhoaYeuCau"]=Guid.NewGuid().ToString("N");}
        Assert.Equal(HttpStatusCode.OK,(await p.Form("/ThanhToan/GhiNhan",data)).StatusCode);Assert.Equal(kind=="trungma"?1:0,await f.Db(db=>db.GiaoDichThanhToan.CountAsync(x=>x.CongNoPhaiTraId==no)));
    }
    [SqlFact] public async Task T07_tra_sau_tat_toan_bi_chan()
    {
        var no=await No(await Don());var p=await f.Login("ketoan");Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/ThanhToan/GhiNhan",Tien(no,2000000))).StatusCode);Assert.Equal(HttpStatusCode.Conflict,(await p.Form("/ThanhToan/GhiNhan",Tien(no,1))).StatusCode);Assert.Equal(1,await f.Db(db=>db.GiaoDichThanhToan.CountAsync(x=>x.CongNoPhaiTraId==no)));
    }
}
