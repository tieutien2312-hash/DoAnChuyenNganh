using System.Net;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ThuMua.Tests;

public partial class ChucNangTests
{
    [SqlTheory]
    [InlineData("admin","BoPhan","MaBoPhan")]
    [InlineData("admin","DanhMucVatTu","MaDanhMuc")]
    [InlineData("admin","VatTu","MaVatTu")]
    [InlineData("thumua","NhaCungCap","MaNhaCungCap")]
    public async Task FR04_FR05_bo_trong_ma_tra_loi_nhap_lieu_khong_loi_may_chu(string role,string controller,string field)
    {
        var p=await f.Login(role);
        var response=await p.Form("/"+controller+"/ThemMoi",new(){[field]=""});
        await Status(response,HttpStatusCode.OK);
        Assert.Contains("Vui lòng nhập mã",WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
    }

    [SqlFact] public async Task FR04_tao_sua_ngung_vat_tu_va_chan_trung_ma()
    {
        var p=await f.Login("admin");var code="VT-"+Guid.NewGuid().ToString("N")[..10];
        var group="NH-"+Guid.NewGuid().ToString("N")[..10];
        await Status(await p.Form("/DanhMucVatTu/ThemMoi",new(){["MaDanhMuc"]=group,["TenDanhMuc"]="Nhóm kiểm thử"}),HttpStatusCode.Redirect);
        var groupId=await f.Db(db=>db.DanhMucVatTu.Where(x=>x.MaDanhMuc==group).Select(x=>x.Id).SingleAsync());
        Dictionary<string,string> fields=new(){["MaVatTu"]=code,["TenVatTu"]="Vật tư kiểm thử",["DonViTinh"]="Cái",["DanhMucVatTuId"]=groupId.ToString()};
        await Status(await p.Form("/VatTu/ThemMoi",fields),HttpStatusCode.Redirect);
        await Status(await p.Form("/VatTu/ThemMoi",fields),HttpStatusCode.OK);
        Assert.Equal(1,await f.Db(db=>db.VatTu.CountAsync(x=>x.MaVatTu==code)));
        var id=await f.Db(db=>db.VatTu.Where(x=>x.MaVatTu==code).Select(x=>x.Id).SingleAsync());
        fields["Id"]=id.ToString();fields["TenVatTu"]="Tên đã cập nhật";
        await Status(await p.Form("/VatTu/ChinhSua/"+id,fields),HttpStatusCode.Redirect);
        Assert.Equal("Tên đã cập nhật",await f.Db(db=>db.VatTu.Where(x=>x.Id==id).Select(x=>x.TenVatTu).SingleAsync()));
        await Status(await p.Form("/VatTu/NgungHoatDong/"+id),HttpStatusCode.Redirect);
        Assert.False(await f.Db(db=>db.VatTu.Where(x=>x.Id==id).Select(x=>x.DangHoatDong).SingleAsync()));
        await Status(await p.Form("/DanhMucVatTu/NgungHoatDong/"+groupId),HttpStatusCode.Redirect);
    }

    [SqlFact] public async Task FR05_tao_sua_ngung_nha_cung_cap_va_chan_trung_ma()
    {
        var p=await f.Login("thumua");var code="NCC-"+Guid.NewGuid().ToString("N")[..10];
        Dictionary<string,string> fields=new(){["MaNhaCungCap"]=code,["TenNhaCungCap"]="Nhà cung cấp kiểm thử",["Email"]="ncc@nhacungcap.test"};
        await Status(await p.Form("/NhaCungCap/ThemMoi",fields),HttpStatusCode.Redirect);
        await Status(await p.Form("/NhaCungCap/ThemMoi",fields),HttpStatusCode.OK);
        Assert.Equal(1,await f.Db(db=>db.NhaCungCap.CountAsync(x=>x.MaNhaCungCap==code)));
        var id=await f.Db(db=>db.NhaCungCap.Where(x=>x.MaNhaCungCap==code).Select(x=>x.Id).SingleAsync());
        fields["Id"]=id.ToString();fields["TenNhaCungCap"]="Tên nhà cung cấp mới";
        await Status(await p.Form("/NhaCungCap/ChinhSua/"+id,fields),HttpStatusCode.Redirect);
        Assert.Equal("Tên nhà cung cấp mới",await f.Db(db=>db.NhaCungCap.Where(x=>x.Id==id).Select(x=>x.TenNhaCungCap).SingleAsync()));
        await Status(await p.Form("/NhaCungCap/NgungHoatDong/"+id),HttpStatusCode.Redirect);
        Assert.False(await f.Db(db=>db.NhaCungCap.Where(x=>x.Id==id).Select(x=>x.DangHoatDong).SingleAsync()));
    }

    [SqlTheory][InlineData("BaoGia")][InlineData("HoaDonMuaHang")]
    public async Task FR09_FR14_bo_trong_so_chung_tu_khong_loi_may_chu(string controller)
    {
        var quote=controller=="BaoGia";var p=await f.Login(quote?"thumua":"ketoan");
        var id=quote?await f.Db(db=>db.YeuCauMua.Where(x=>x.SoYeuCau=="KT-YC-04").Select(x=>x.Id).SingleAsync()):await f.Db(db=>db.DonDatHang.Where(x=>x.SoDonDatHang=="KT-DDH-02").Select(x=>x.Id).SingleAsync());
        await Status(await p.Form("/"+controller+"/ThemMoi",new(){[quote?"YeuCauMuaId":"DonDatHangId"]=id.ToString(),[quote?"SoBaoGia":"SoHoaDon"]=""}),HttpStatusCode.OK);
    }

    [SqlFact] public async Task FR06_FR07_huy_yeu_cau_nhap_giu_lich_su_va_khong_gui_lai()
    {
        var id=await f.PendingRequest("Nhap");var p=await f.Login("nhanvien");
        await Status(await p.Form("/YeuCauMua/Huy/"+id),HttpStatusCode.Redirect);
        Assert.Equal("DaHuy",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==id).Select(x=>x.TrangThai).SingleAsync()));
        await Status(await p.Form("/YeuCauMua/GuiDuyet/"+id),HttpStatusCode.Conflict);
        Assert.True(await f.Db(db=>db.LichSuPheDuyetYeuCau.AnyAsync(x=>x.YeuCauMuaId==id && x.HanhDong=="Huy")));
    }
    [SqlFact] public async Task FR10_so_sanh_hien_gia_cua_cac_nha_cung_cap()
    {
        var p=await f.Login("thumua");var id=await f.Db(db=>db.YeuCauMua.Where(x=>x.SoYeuCau=="KT-YC-04").Select(x=>x.Id).SingleAsync());
        var html=WebUtility.HtmlDecode(await p.Client.GetStringAsync("/BaoGia/DanhSach?yeuCauMuaId="+id));
        Assert.Contains("1.500.000",html);Assert.Contains("1.600.000",html);Assert.Contains("1.700.000",html);
    }
    [SqlFact] public async Task FR13_FR15_hang_hong_khong_duoc_tinh_vao_so_luong_doi_chieu()
    {
        var id=await f.Db(db=>db.HoaDonMuaHang.Where(x=>x.SoHoaDon=="KT-HD-08").Select(x=>x.Id).SingleAsync());var p=await f.Login("ketoan");
        await Status(await p.Form("/DoiChieuChungTu/DoiChieu/"+id),HttpStatusCode.Redirect);
        Assert.False(await f.Db(db=>db.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==id)));
        Assert.Equal(2m,await f.Db(db=>db.KetQuaDoiChieu.Where(x=>x.HoaDonMuaHangId==id).Select(x=>x.ChenhLechSoLuong).SingleAsync()));
    }
}
