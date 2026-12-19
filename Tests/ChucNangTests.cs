using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ThuMua.Tests;

public partial class ChucNangTests(WebFixture f) : IClassFixture<WebFixture>
{
    private static string Date(int days=0)=>DateTime.Today.AddDays(days).ToString("yyyy-MM-dd");
    private static async Task Status(HttpResponseMessage r,HttpStatusCode expected)
    {
        if(r.StatusCode==expected)return;
        var html=await r.Content.ReadAsStringAsync();var main=System.Text.RegularExpressions.Regex.Match(html,"<main[^>]*>([\\s\\S]*?)</main>").Groups[1].Value;
        var message=WebUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Replace(main,"<[^>]*>"," ")).Trim();
        Assert.Fail($"Expected {expected}; received {r.StatusCode}. {message[..Math.Min(500,message.Length)]}");
    }

    [SqlTheory]
    [InlineData("admin")][InlineData("nhanvien")][InlineData("pheduyet")][InlineData("thumua")]
    [InlineData("kho")][InlineData("ketoan")][InlineData("quanly")]
    public async Task FR01_bay_vai_tro_dang_nhap_va_mo_tong_quan(string role)
    {var p=await f.Login(role);await Status(await p.Client.GetAsync("/TrangChu/DanhSach"),HttpStatusCode.OK);}

    [SqlFact] public async Task FR01_mat_khau_sai_khong_dang_nhap()
    {
        var c=f.Client();var token=WebFixture.Token(await c.GetStringAsync("/TaiKhoan/DangNhap"));
        var r=await c.PostAsync("/TaiKhoan/DangNhap",new FormUrlEncodedContent(new Dictionary<string,string> { ["Email"]="nhanvien@khachsan.test",["MatKhau"]="SaiMatKhau!",["__RequestVerificationToken"]=token }));
        Assert.Equal(HttpStatusCode.OK,r.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await c.GetAsync("/YeuCauMua/DanhSach")).StatusCode);
    }
    [SqlFact] public async Task FR02_dang_xuat_thu_hoi_phien()
    {
        var p=await f.Login("nhanvien");await Status(await p.Form("/TaiKhoan/DangXuat"),HttpStatusCode.Redirect);
        Assert.Contains("DangNhap",(await p.Client.GetAsync("/YeuCauMua/DanhSach")).Headers.Location!.ToString());
    }
    [SqlTheory]
    [InlineData("/TaiKhoan/QuanLy")][InlineData("/TaiKhoan/TaoTaiKhoan")]
    [InlineData("/PheDuyetYeuCau/DanhSach")][InlineData("/NhapHang/DanhSach")]
    public async Task FR03_nhan_vien_khong_mo_chuc_nang_ngoai_quyen(string route)
    {
        var p=await f.Login("nhanvien");var r=await p.Client.GetAsync(route);
        Assert.Equal(HttpStatusCode.Redirect,r.StatusCode);Assert.Contains("TuChoi",r.Headers.Location!.ToString());
    }
    [SqlFact] public async Task FR03_tao_va_khoa_tai_khoan()
    {
        var p=await f.Login("admin");var email="test-"+Guid.NewGuid().ToString("N")[..8]+"@khachsan.test";
        await Status(await p.Form("/TaiKhoan/TaoTaiKhoan",new(){["HoTen"]="Tài khoản kiểm thử",["Email"]=email,["MatKhau"]=DuLieuKiemThu.MatKhau,["VaiTro"]=VaiTroHeThong.NhanVienBoPhan}),HttpStatusCode.Redirect);
        using var scope=f.App.Services.CreateScope();var users=scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
        var user=(await users.FindByEmailAsync(email))!;Assert.True(await users.IsInRoleAsync(user,VaiTroHeThong.NhanVienBoPhan));
        var edit=await p.Client.GetStringAsync("/TaiKhoan/CapNhat/"+user.Id);
        var version=System.Text.RegularExpressions.Regex.Match(edit,"name=\"PhienBan\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
        if(version=="")version=user.ConcurrencyStamp!;
        await Status(await p.Form("/TaiKhoan/CapNhat/"+user.Id,new(){["HoTen"]=user.HoTen,["Email"]=email,["PhienBan"]=version,["VaiTro"]=VaiTroHeThong.NhanVienBoPhan,["DangHoatDong"]="false"}),HttpStatusCode.Redirect);
        Assert.False(await f.Db(db=>db.Users.Where(x=>x.Id==user.Id).Select(x=>x.DangHoatDong).SingleAsync()));
    }
    [SqlTheory]
    [InlineData("admin","/BoPhan/DanhSach")][InlineData("admin","/TaiKhoan/QuanLy")]
    [InlineData("thumua","/VatTu/DanhSach")][InlineData("thumua","/DanhMucVatTu/DanhSach")]
    [InlineData("thumua","/NhaCungCap/DanhSach")][InlineData("thumua","/YeuCauMua/DanhSach")]
    [InlineData("thumua","/DonDatHang/DanhSach")][InlineData("pheduyet","/PheDuyetYeuCau/DanhSach")]
    [InlineData("pheduyet","/PheDuyetDonHang/DanhSach")][InlineData("kho","/NhapHang/DanhSach")]
    [InlineData("ketoan","/HoaDonMuaHang/DanhSach")][InlineData("ketoan","/DoiChieuChungTu/DanhSach")]
    [InlineData("ketoan","/CongNo/DanhSach")][InlineData("ketoan","/ThanhToan/DanhSach")]
    [InlineData("quanly","/BaoCao/DanhSach")]
    public async Task FR04_FR19_cac_man_hinh_mo_duoc_voi_vai_tro_phu_hop(string role,string route)
    {var p=await f.Login(role);await Status(await p.Client.GetAsync(route),HttpStatusCode.OK);}

    [SqlTheory][InlineData("0")][InlineData("-1")]
    public async Task FR06_chan_so_luong_khong_duong(string qty)
    {
        var p=await f.Login("nhanvien");var marker="invalid-"+Guid.NewGuid().ToString("N");
        var ids=await f.Db(async db=>(await db.BoPhan.Select(x=>x.Id).FirstAsync(),await db.VatTu.Select(x=>x.Id).FirstAsync()));
        await Status(await p.Form("/YeuCauMua/ThemMoi",new(){["BoPhanId"]=ids.Item1.ToString(),["NgayCanHang"]=DateTime.Today.AddDays(7).ToString("yyyy-MM-dd"),["GhiChu"]=marker,["ChiTiet[0].VatTuId"]=ids.Item2.ToString(),["ChiTiet[0].SoLuong"]=qty}),HttpStatusCode.OK);
        Assert.False(await f.Db(db=>db.YeuCauMua.AnyAsync(x=>x.GhiChu==marker)));
    }
    [SqlFact] public async Task FR07_nhan_vien_chi_xem_yeu_cau_cua_minh()
    {
        var id=await f.PendingRequest(owner:"kt-thumua");var p=await f.Login("nhanvien");
        await Status(await p.Client.GetAsync("/YeuCauMua/ChiTiet/"+id),HttpStatusCode.NotFound);
    }
    [SqlFact] public async Task FR08_goi_truc_tiep_khong_the_bo_qua_xac_thuc()
    {
        var id=await f.PendingRequest();var p=await f.Login("pheduyet");
        var r=await p.Form("/PheDuyetYeuCau/PheDuyet/"+id);Assert.Contains("XacThucPheDuyet",r.Headers.Location!.ToString());
        Assert.Equal("ChoPheDuyet",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==id).Select(x=>x.TrangThai).SingleAsync()));
        await Status(await p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]="forged"}),HttpStatusCode.BadRequest);
    }
    [SqlFact] public async Task FR08_admin_khong_thay_nguoi_phe_duyet()
    {
        var id=await f.PendingRequest();var p=await f.Login("admin");var r=await p.Form("/PheDuyetYeuCau/PheDuyet/"+id);
        Assert.Contains("TuChoi",r.Headers.Location!.ToString());
        Assert.Equal("ChoPheDuyet",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==id).Select(x=>x.TrangThai).SingleAsync()));
    }
    [SqlFact] public async Task FR08_OTP_dung_cap_nhat_trang_thai_va_lich_su()
    {
        var id=await f.PendingRequest();var p=await f.Login("pheduyet");var proof=await f.EmailProof(p,"YeuCau",id);
        await Status(await p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof}),HttpStatusCode.Redirect);
        Assert.Equal("DaPheDuyet",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==id).Select(x=>x.TrangThai).SingleAsync()));
        Assert.Contains("email",await f.Db(db=>db.LichSuPheDuyetYeuCau.Where(x=>x.YeuCauMuaId==id && x.HanhDong=="PheDuyet").Select(x=>x.LyDo!).SingleAsync()));
    }
    [SqlFact] public async Task FR08_khong_dung_bang_chung_cua_chung_tu_khac()
    {
        var id=await f.PendingRequest();var other=await f.PendingRequest();var p=await f.Login("pheduyet");var proof=await f.EmailProof(p,"YeuCau",id);
        await Status(await p.Form("/PheDuyetYeuCau/PheDuyet/"+other,new(){["xacThucId"]=proof}),HttpStatusCode.BadRequest);
        Assert.Equal("ChoPheDuyet",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==other).Select(x=>x.TrangThai).SingleAsync()));
    }
    [SqlFact] public async Task FR08_OTP_khong_hop_le_khong_tao_bang_chung()
    {
        var id=await f.PendingRequest();var p=await f.Login("pheduyet");f.App.Clock.Tien(TimeSpan.FromMinutes(6));
        var sent=await p.Json("GuiEmail",new {loai="YeuCau",id});var body=await sent.Content.ReadFromJsonAsync<JsonElement>();var proof=body.GetProperty("phienId").GetString();
        await Status(await p.Json("KiemTraEmail",new {loai="YeuCau",id,phienId=proof,ma="not-otp"}),HttpStatusCode.BadRequest);
        await Status(await p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof!}),HttpStatusCode.BadRequest);
    }
    [SqlFact] public async Task FR08_chung_tu_thay_doi_phai_xac_thuc_lai()
    {
        var id=await f.PendingRequest();var p=await f.Login("pheduyet");var proof=await f.EmailProof(p,"YeuCau",id);
        await f.Db(async db=>{var row=await db.YeuCauMua.FindAsync(id);row!.GhiChu="Nội dung mới";return await db.SaveChangesAsync();});
        await Status(await p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof}),HttpStatusCode.BadRequest);
    }
    [SqlFact] public async Task FR08_thieu_antiforgery_bi_tu_choi()
    {
        var id=await f.PendingRequest();var p=await f.Login("pheduyet");
        await Status(await p.Client.PostAsJsonAsync("/XacThucPheDuyet/GuiEmail",new {loai="YeuCau",id}),HttpStatusCode.BadRequest);
    }
    [SqlFact] public async Task FR08_tu_choi_can_ly_do_va_khong_duyet_lai()
    {
        var id=await f.PendingRequest();var p=await f.Login("pheduyet");
        await p.Form("/PheDuyetYeuCau/TuChoi",new(){["Id"]=id.ToString(),["LyDo"]=""});
        Assert.Equal("ChoPheDuyet",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==id).Select(x=>x.TrangThai).SingleAsync()));
        await Status(await p.Form("/PheDuyetYeuCau/TuChoi",new(){["Id"]=id.ToString(),["LyDo"]="Không đủ căn cứ"}),HttpStatusCode.Redirect);
        await Status(await p.Form("/PheDuyetYeuCau/PheDuyet/"+id),HttpStatusCode.Conflict);
    }
    [SqlFact] public async Task FR09_bao_gia_het_han_khong_duoc_chon()
    {
        var id=await f.Db(db=>db.BaoGia.Where(x=>x.SoBaoGia=="KT-BG-SS-3").Select(x=>x.Id).SingleAsync());var p=await f.Login("thumua");
        await Status(await p.Form("/BaoGia/LuaChon",new(){["BaoGiaId"]=id.ToString(),["LyDoLuaChon"]="Giá phù hợp"}),HttpStatusCode.Conflict);
        Assert.False(await f.Db(db=>db.BaoGia.Where(x=>x.Id==id).Select(x=>x.DuocChon).SingleAsync()));
    }
    [SqlFact] public async Task FR11_yeu_cau_chua_duyet_khong_lap_don()
    {
        var id=await f.PendingRequest();var p=await f.Login("thumua");
        await Status(await p.Form("/DonDatHang/ThemMoi",new(){["YeuCauMuaId"]=id.ToString(),["BaoGiaId"]="1"}),HttpStatusCode.Conflict);
    }
    [SqlFact] public async Task FR13_chan_nhan_vuot_so_luong_dat()
    {
        var order=await f.Db(db=>db.DonDatHang.Include(x=>x.ChiTiet).SingleAsync(x=>x.SoDonDatHang=="KT-DDH-02"));var p=await f.Login("kho");
        await Status(await p.Form("/NhapHang/ThemMoi",new(){["DonDatHangId"]=order.Id.ToString(),["NgayNhap"]=Date(),["ChiTiet[0].ChiTietDonDatHangId"]=order.ChiTiet.Single().Id.ToString(),["ChiTiet[0].SoLuongThucNhan"]="21",["ChiTiet[0].SoLuongHong"]="0"}),HttpStatusCode.OK);
        Assert.False(await f.Db(db=>db.PhieuNhapHang.AnyAsync(x=>x.DonDatHangId==order.Id)));
    }
    [SqlFact] public async Task FR15_hoa_don_lech_gia_khong_phat_sinh_cong_no()
    {
        var id=await f.Db(db=>db.HoaDonMuaHang.Where(x=>x.SoHoaDon=="KT-HD-06").Select(x=>x.Id).SingleAsync());var p=await f.Login("ketoan");
        await Status(await p.Form("/DoiChieuChungTu/DoiChieu/"+id),HttpStatusCode.Redirect);
        Assert.False(await f.Db(db=>db.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==id)));
        Assert.Equal("KhongHopLe",await f.Db(db=>db.HoaDonMuaHang.Where(x=>x.Id==id).Select(x=>x.TrangThai).SingleAsync()));
    }
    [SqlFact] public async Task FR17_thanh_toan_vuot_so_du_khong_duoc_ghi_nhan()
    {
        var debt=await f.Db(db=>db.CongNoPhaiTra.Include(x=>x.HoaDonMuaHang).SingleAsync(x=>x.HoaDonMuaHang!.SoHoaDon=="KT-HD-04"));var p=await f.Login("ketoan");
        var before=await f.Db(db=>db.GiaoDichThanhToan.CountAsync());
        await Status(await p.Form("/ThanhToan/GhiNhan",new(){["CongNoPhaiTraId"]=debt.Id.ToString(),["SoTien"]="900001",["NgayThanhToan"]=Date(),["PhuongThuc"]="ChuyenKhoan"}),HttpStatusCode.OK);
        Assert.Equal(before,await f.Db(db=>db.GiaoDichThanhToan.CountAsync()));
    }
    [SqlFact] public async Task FR19_chan_khoang_bao_cao_nguoc()
    {
        var p=await f.Login("quanly");var html=await p.Client.GetStringAsync("/BaoCao/DanhSach?tuNgay=2026-12-31&denNgay=2026-01-01");
        Assert.Contains("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.",WebUtility.HtmlDecode(html));
    }
    [SqlFact] public async Task FR20_loc_yeu_cau_theo_ma_va_trang_thai()
    {
        var p=await f.Login("admin");var html=await p.Client.GetStringAsync("/YeuCauMua/DanhSach?tuKhoa=KT-YC-02&trangThai=ChoPheDuyet");
        Assert.Contains("KT-YC-02",html);Assert.DoesNotContain("KT-YC-01",html);Assert.DoesNotContain("KT-YC-03",html);
    }
    [SqlFact] public async Task Du_lieu_kiem_thu_chay_lai_khong_nhan_doi()
    {
        var count=await f.Db(db=>db.YeuCauMua.CountAsync());using var scope=f.App.Services.CreateScope();
        await DuLieuKiemThu.TaoAsync(scope.ServiceProvider.GetRequiredService<QuanLyThuMuaDbContext>(),scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>(),scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>());
        Assert.Equal(count,await f.Db(db=>db.YeuCauMua.CountAsync()));
    }
}
