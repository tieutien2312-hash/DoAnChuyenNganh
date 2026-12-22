using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace ThuMua.Tests;

public sealed class MauGocFactAttribute : FactAttribute
{ public MauGocFactAttribute() { if (Environment.GetEnvironmentVariable("THUMUA_KIEM_THU_TREN_MAU") != "1") Skip = "Chỉ chạy chủ động trên bộ mẫu của database gốc, không tự tạo DB."; } }
public sealed class MauGocTheoryAttribute : TheoryAttribute
{ public MauGocTheoryAttribute() { if (Environment.GetEnvironmentVariable("THUMUA_KIEM_THU_TREN_MAU") != "1") Skip = "Chỉ chạy chủ động trên bộ mẫu của database gốc, không tự tạo DB."; } }

public sealed class AppHeThongGoc : WebApplicationFactory<Program>
{
    public HopThuKiemThu Mail { get; } = new();
    public DongHoKiemThu Clock { get; } = new();
    public SuCoKiemThu Fault { get; } = new();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("TestingGoc");
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:KetNoiMacDinh"]="Server=localhost;Database=ThuMuaVatTuKhachSan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True",
            ["Logging:LogLevel:Default"]="Warning"
            ,["Email:Mode"]="PickupDirectory"
            ,["Passkey:Domain"]="localhost",["Passkey:Origins:0"]="http://localhost:5188"
        }));
        builder.ConfigureServices(s => { s.RemoveAll<IGuiMaXacThuc>(); s.AddSingleton<IGuiMaXacThuc>(Mail); s.RemoveAll<TimeProvider>(); s.AddSingleton<TimeProvider>(Clock); s.RemoveAll<DiemKiemThu>(); s.AddSingleton<DiemKiemThu>(Fault); });
    }
    public async Task<T> Db<T>(Func<CoSoDuLieuGoc, Task<T>> action)
    { using var scope=Services.CreateScope(); return await action(scope.ServiceProvider.GetRequiredService<CoSoDuLieuGoc>()); }
    public HttpClient Client() => CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect=false, BaseAddress=new Uri("http://localhost:5188") });
    public async Task<PhienHttp> Login(string email, string? matKhau = null)
    {
        var c=Client(); var token=WebFixture.Token(await c.GetStringAsync("/TaiKhoan/DangNhap"));
        var response=await c.PostAsync("/TaiKhoan/DangNhap",new FormUrlEncodedContent(new Dictionary<string,string>{{"Email",email},{"MatKhau",matKhau??Environment.GetEnvironmentVariable("THUMUA_MATKHAU_TEST")??throw new InvalidOperationException("Thiếu mật khẩu test trong biến môi trường.")},{"__RequestVerificationToken",token}}));
        Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);
        return new(c,WebFixture.Token(await c.GetStringAsync("/TrangChu/DanhSach")));
    }
}

[CollectionDefinition("DatabaseGocSerial",DisableParallelization=true)]
public class DatabaseGocSerialCollection { }

[Collection("DatabaseGocSerial")]
public class HeThongGocThucTeTests
{
    [MauGocFact]
    public async Task Danh_muc_them_sua_tim_kiem_chan_trung_va_ngung_hoat_dong()
    {
        using var app=new AppHeThongGoc(); var buyer=await app.Login("thumua1@gmail.com");
        var tag="KT26-"+Guid.NewGuid().ToString("N")[..8];
        var supplierForm=new Dictionary<string,string>{{"MaNhaCungCap",tag+"-NCC"},{"TenNhaCungCap","NCC kiểm thử có thể chỉnh sửa"},{"Email","demo@example.test"}};
        Assert.Equal(HttpStatusCode.Redirect,(await buyer.Form("/NhaCungCap/ThemMoi",supplierForm)).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await buyer.Form("/NhaCungCap/ThemMoi",supplierForm)).StatusCode);
        Assert.Equal(1,await app.Db(d=>d.NhaCungCap.CountAsync(x=>x.MaNhaCungCap==tag+"-NCC")));
        var supplierId=await app.Db(d=>d.NhaCungCap.Where(x=>x.MaNhaCungCap==tag+"-NCC").Select(x=>x.Id).SingleAsync());
        supplierForm["Id"]=supplierId.ToString();supplierForm["TenNhaCungCap"]="NCC kiểm thử đã cập nhật";
        Assert.Equal(HttpStatusCode.Redirect,(await buyer.Form("/NhaCungCap/ChinhSua/"+supplierId,supplierForm)).StatusCode);
        Assert.Contains(tag,await buyer.Client.GetStringAsync("/NhaCungCap?timKiem="+tag));
        var group=await app.Db(d=>d.DanhMucVatTu.MinAsync(x=>x.Id));
        var materialForm=new Dictionary<string,string>{{"MaVatTu",tag+"-VT"},{"TenVatTu","Khăn kiểm thử"},{"DonViTinh","Chiếc"},{"DanhMucVatTuId",group.ToString()}};
        Assert.Equal(HttpStatusCode.Redirect,(await buyer.Form("/VatTu/ThemMoi",materialForm)).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await buyer.Form("/VatTu/ThemMoi",materialForm)).StatusCode);
        var materialId=await app.Db(d=>d.VatTu.Where(x=>x.MaVatTu==tag+"-VT").Select(x=>x.Id).SingleAsync());
        materialForm["Id"]=materialId.ToString();materialForm["TenVatTu"]="Khăn kiểm thử đã cập nhật";
        Assert.Equal(HttpStatusCode.Redirect,(await buyer.Form("/VatTu/ChinhSua/"+materialId,materialForm)).StatusCode);
        Assert.Contains(tag,await buyer.Client.GetStringAsync("/VatTu?timKiem="+tag));
        Assert.Equal(HttpStatusCode.Redirect,(await buyer.Form("/VatTu/NgungHoatDong/"+materialId)).StatusCode);
        Assert.False(await app.Db(d=>d.VatTu.Where(x=>x.Id==materialId).Select(x=>x.DangHoatDong).SingleAsync()));
        Assert.Equal(HttpStatusCode.Redirect,(await buyer.Form("/NhaCungCap/NgungHoatDong/"+supplierId)).StatusCode);
        Assert.False(await app.Db(d=>d.NhaCungCap.Where(x=>x.Id==supplierId).Select(x=>x.DangHoatDong).SingleAsync()));
    }

    [MauGocFact]
    public async Task Phan_quyen_va_CSRF_chan_thao_tac_sai_vai_tro()
    {
        using var app=new AppHeThongGoc();
        foreach(var (email,path) in new[]{("nhanvien1@gmail.com","/TaiKhoan/QuanLy"),("kho1@gmail.com","/NhaCungCap"),("ketoan1@gmail.com","/BaoGia/ThemMoi"),("quanly1@gmail.com","/ThanhToan/GhiNhan")})
        {
            var person=await app.Login(email);var response=await person.Client.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);Assert.Contains("/TaiKhoan/TuChoi",response.Headers.Location?.ToString());
        }
        var employee=await app.Login("nhanvien1@gmail.com");
        var before=await app.Db(d=>d.YeuCauMua.CountAsync());
        Assert.Equal(HttpStatusCode.BadRequest,(await employee.Client.PostAsync("/YeuCauMua/ThemMoi",new FormUrlEncodedContent(new Dictionary<string,string>()))).StatusCode);
        Assert.Equal(before,await app.Db(d=>d.YeuCauMua.CountAsync()));
    }

    [MauGocFact]
    public async Task So_luong_qua_ba_so_thap_phan_bi_chan_truoc_khi_luu()
    {
        using var app=new AppHeThongGoc(); var employee=await app.Login("nhanvien1@gmail.com");
        var department=await app.Db(d=>d.BoPhan.MinAsync(x=>x.Id));
        var material=await app.Db(d=>d.VatTu.MinAsync(x=>x.Id));
        var before=await app.Db(d=>d.YeuCauMua.CountAsync());
        var response=await employee.Form("/YeuCauMua/ThemMoi",new(){["BoPhanId"]=department.ToString(),["NgayCanHang"]=DateTime.Today.AddDays(5).ToString("yyyy-MM-dd"),["ChiTiet[0].VatTuId"]=material.ToString(),["ChiTiet[0].SoLuong"]="1.0001"});
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        Assert.Contains("3 chữ số thập phân",WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
        Assert.Equal(before,await app.Db(d=>d.YeuCauMua.CountAsync()));
    }
    [MauGocTheory]
    [InlineData("admin1@gmail.com",true)] [InlineData("nhanvien1@gmail.com",true)] [InlineData("pheduyet1@gmail.com",true)]
    [InlineData("thumua1@gmail.com",true)] [InlineData("kho1@gmail.com",true)] [InlineData("ketoan1@gmail.com",true)] [InlineData("quanly1@gmail.com",true)]
    public async Task Dang_nhap_that_ton_trong_trang_thai_tai_khoan_goc(string email,bool active)
    {
        using var app=new AppHeThongGoc(); using var c=app.Client();
        var token=WebFixture.Token(await c.GetStringAsync("/TaiKhoan/DangNhap"));
        var response=await c.PostAsync("/TaiKhoan/DangNhap",new FormUrlEncodedContent(new Dictionary<string,string>{{"Email",email},{"MatKhau",Environment.GetEnvironmentVariable("THUMUA_MATKHAU_TEST")??""},{"__RequestVerificationToken",token}}));
        Assert.Equal(active?HttpStatusCode.Redirect:HttpStatusCode.OK,response.StatusCode);
        if(!active)Assert.Contains("không chính xác",WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
    }

    [MauGocFact]
    public async Task Yeu_cau_den_thanh_toan_qua_HTTP_thuc_su_tren_schema_goc()
    {
        using var app=new AppHeThongGoc();
        var tag="KT26-"+Guid.NewGuid().ToString("N")[..8];
        var employee=await app.Login("nhanvien1@gmail.com");
        var approver=await app.Login("pheduyet1@gmail.com");
        var admin=await app.Login("admin1@gmail.com");
        var buyer=await app.Login("thumua1@gmail.com");
        var warehouse=await app.Login("kho1@gmail.com");
        var accountant=await app.Login("ketoan1@gmail.com");
        var manager=await app.Login("quanly1@gmail.com");
        var department=await app.Db(d=>d.BoPhan.Where(x=>x.MaBoPhan.StartsWith("MAU26-")).MinAsync(x=>x.Id));
        var material=await app.Db(d=>d.VatTu.Where(x=>x.MaVatTu.StartsWith("MAU26-")).MinAsync(x=>x.Id));
        var supplier=await app.Db(d=>d.NhaCungCap.Where(x=>x.MaNhaCungCap.StartsWith("MAU26-")).MinAsync(x=>x.Id));
        var requestForm=new Dictionary<string,string>{{"BoPhanId",department.ToString()},{"NgayCanHang",DateTime.Today.AddDays(7).ToString("yyyy-MM-dd")},{"GhiChu",tag+" · Hồ sơ kiểm thử toàn quy trình"},{"ChiTiet[0].VatTuId",material.ToString()},{"ChiTiet[0].SoLuong","20"}};
        Assert.Equal(HttpStatusCode.Redirect,(await employee.Form("/YeuCauMua/ThemMoi",requestForm)).StatusCode);
        var requestId=await app.Db(d=>d.YeuCauMua.Where(x=>x.GhiChu!=null&&x.GhiChu.StartsWith(tag)).Select(x=>x.Id).SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await employee.Form("/YeuCauMua/GuiDuyet/"+requestId)).StatusCode);
        var denied=await employee.Form("/PheDuyetYeuCau/PheDuyet/"+requestId);
        Assert.Equal(HttpStatusCode.Redirect,denied.StatusCode);
        Assert.Contains("/TaiKhoan/TuChoi",denied.Headers.Location?.ToString());

        async Task Approve(string kind,int id,string endpoint)
        {
            app.Clock.Tien(TimeSpan.FromSeconds(31)); // Qua thời gian chờ giữa hai lần gửi, không tắt chốt chống spam của web thật.
            await approver.Client.GetStringAsync($"/XacThucPheDuyet/XacNhan/{id}?loai={kind}");
            var sent=await approver.Json("GuiEmail",new{loai=kind,id}); Assert.Equal(HttpStatusCode.OK,sent.StatusCode);
            var proof=(await sent.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("phienId").GetString()!;
            var code=app.Mail.Ma["pheduyet1@gmail.com"];
            var wrong=(code[0]=='0'?"1":"0")+code[1..];
            Assert.Equal(HttpStatusCode.BadRequest,(await approver.Json("KiemTraEmail",new{loai=kind,id,phienId=proof,ma=wrong})).StatusCode);
            Assert.Equal(HttpStatusCode.OK,(await approver.Json("KiemTraEmail",new{loai=kind,id,phienId=proof,ma=code})).StatusCode);
            Assert.Equal(HttpStatusCode.Redirect,(await approver.Form(endpoint+id,new(){["xacThucId"]=proof})).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict,(await approver.Form(endpoint+id,new(){["xacThucId"]=proof})).StatusCode);
        }
        await Approve("YeuCau",requestId,"/PheDuyetYeuCau/PheDuyet/");
        Assert.Equal("DaPheDuyet",await app.Db(d=>d.YeuCauMua.Where(x=>x.Id==requestId).Select(x=>x.TrangThai).SingleAsync()));

        var quoteForm=new Dictionary<string,string>{{"YeuCauMuaId",requestId.ToString()},{"NhaCungCapId",supplier.ToString()},{"SoBaoGia",tag+"-BG"},{"NgayBaoGia",DateTime.Today.ToString("yyyy-MM-dd")},{"NgayHetHan",DateTime.Today.AddDays(15).ToString("yyyy-MM-dd")},{"ThoiGianGiaoHangNgay","2"},{"ChiTiet[0].VatTuId",material.ToString()},{"ChiTiet[0].TenVatTu","Vật tư kiểm thử"},{"ChiTiet[0].SoLuong","20"},{"ChiTiet[0].DonGia","100000"}};
        Assert.Equal(HttpStatusCode.Redirect,(await buyer.Form("/BaoGia/ThemMoi",quoteForm)).StatusCode);
        var quoteId=await app.Db(d=>d.BaoGia.Where(x=>x.SoBaoGia==tag+"-BG").Select(x=>x.Id).SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await buyer.Form("/BaoGia/LuaChon",new(){["BaoGiaId"]=quoteId.ToString(),["LyDoLuaChon"]="Đáp ứng đúng quy cách và thời hạn giao."})).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await buyer.Form("/DonDatHang/ThemMoi",new(){["YeuCauMuaId"]=requestId.ToString(),["BaoGiaId"]=quoteId.ToString()})).StatusCode);
        var orderId=await app.Db(d=>d.DonDatHang.Where(x=>x.YeuCauMuaId==requestId).Select(x=>x.Id).SingleAsync());
        Assert.Equal(HttpStatusCode.Conflict,(await buyer.Form("/DonDatHang/ThemMoi",new(){["YeuCauMuaId"]=requestId.ToString(),["BaoGiaId"]=quoteId.ToString()})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await buyer.Form("/BaoGia/LuaChon",new(){["BaoGiaId"]=quoteId.ToString(),["LyDoLuaChon"]="Không được thay nguồn sau khi lập đơn"})).StatusCode);
        await Approve("DonHang",orderId,"/PheDuyetDonHang/PheDuyet/");
        var lineId=await app.Db(d=>d.ChiTietDonDatHang.Where(x=>x.DonDatHangId==orderId).Select(x=>x.Id).SingleAsync());

        int? damagedLineId = null;
        Dictionary<string,string> Receipt(string quantity,string bad,string note="")=>new(){["MaYeuCau"]=Guid.NewGuid().ToString("N"),["DonDatHangId"]=orderId.ToString(),["NgayNhap"]=DateTime.Today.ToString("yyyy-MM-dd"),["GhiChu"]=note,["ChiTiet[0].ChiTietDonDatHangId"]=lineId.ToString(),["ChiTiet[0].TenVatTu"]="Vật tư kiểm thử",["ChiTiet[0].SoLuongThucNhan"]=quantity,["ChiTiet[0].SoLuongHong"]=bad,["ChiTiet[0].ChiTietPhieuNhapGocId"]=damagedLineId?.ToString()??"",["XacNhanNhaCungCap"]=string.IsNullOrEmpty(note)?"":"KIỂM THỬ · NCC xác nhận thay hai khăn hỏng"};
        Assert.Equal(HttpStatusCode.OK,(await warehouse.Form("/NhapHang/ThemMoi",Receipt("2","3"))).StatusCode);
        Assert.Equal(0,await app.Db(d=>d.PhieuNhapHang.CountAsync(x=>x.DonDatHangId==orderId)));
        Assert.Equal(HttpStatusCode.Redirect,(await warehouse.Form("/NhapHang/ThemMoi",Receipt("20","2"))).StatusCode);
        damagedLineId = await app.Db(d=>d.ChiTietPhieuNhap.Where(x=>x.PhieuNhapHang!.DonDatHangId==orderId).Select(x=>x.Id).SingleAsync());
        Assert.Equal("DaGiaoMotPhan",await app.Db(d=>d.DonDatHang.Where(x=>x.Id==orderId).Select(x=>x.TrangThai).SingleAsync()));
        var invoiceForm=new Dictionary<string,string>{{"DonDatHangId",orderId.ToString()},{"SoHoaDon",tag+"-HD"},{"NgayHoaDon",DateTime.Today.ToString("yyyy-MM-dd")},{"HanThanhToan",DateTime.Today.AddDays(30).ToString("yyyy-MM-dd")},{"ChiTiet[0].ChiTietDonDatHangId",lineId.ToString()},{"ChiTiet[0].TenVatTu","Vật tư kiểm thử"},{"ChiTiet[0].SoLuong","20"},{"ChiTiet[0].DonGia","100000"}};
        invoiceForm["SoHoaDon"]=tag+"-HD-SAI";
        Assert.Equal(HttpStatusCode.Redirect,(await accountant.Form("/HoaDonMuaHang/ThemMoi",invoiceForm)).StatusCode);
        var badInvoiceId=await app.Db(d=>d.HoaDonMuaHang.Where(x=>x.SoHoaDon==tag+"-HD-SAI").Select(x=>x.Id).SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await accountant.Form("/DoiChieuChungTu/DoiChieu/"+badInvoiceId)).StatusCode);
        Assert.Equal("KhongHopLe",await app.Db(d=>d.HoaDonMuaHang.Where(x=>x.Id==badInvoiceId).Select(x=>x.TrangThai).SingleAsync()));
        Assert.False(await app.Db(d=>d.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==badInvoiceId)));
        invoiceForm["SoHoaDon"]=tag+"-HD";

        Assert.Equal(HttpStatusCode.OK,(await warehouse.Form("/NhapHang/ThemMoi",Receipt("2","0"))).StatusCode); // thiếu lý do giao bù
        Assert.Equal(1,await app.Db(d=>d.PhieuNhapHang.CountAsync(x=>x.DonDatHangId==orderId)));
        Assert.Equal(HttpStatusCode.Redirect,(await warehouse.Form("/NhapHang/ThemMoi",Receipt("2","0",tag+": NCC xác nhận giao bù hai khăn hỏng, không phát sinh khoản phải trả bổ sung."))).StatusCode);
        Assert.Equal("DaGiaoDu",await app.Db(d=>d.DonDatHang.Where(x=>x.Id==orderId).Select(x=>x.TrangThai).SingleAsync()));
        Assert.Equal(20m,await app.Db(d=>d.ChiTietPhieuNhap.Where(x=>x.PhieuNhapHang!.DonDatHangId==orderId).SumAsync(x=>x.SoLuongThucNhan-x.SoLuongHong)));


        Assert.Equal(HttpStatusCode.Redirect,(await accountant.Form("/HoaDonMuaHang/ThemMoi",invoiceForm)).StatusCode);
        var invoiceId=await app.Db(d=>d.HoaDonMuaHang.Where(x=>x.SoHoaDon==tag+"-HD").Select(x=>x.Id).SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await accountant.Form("/DoiChieuChungTu/DoiChieu/"+invoiceId)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await accountant.Form("/DoiChieuChungTu/DoiChieu/"+invoiceId)).StatusCode);
        var debtId=await app.Db(d=>d.CongNoPhaiTra.Where(x=>x.HoaDonMuaHangId==invoiceId).Select(x=>x.Id).SingleAsync());
        Dictionary<string,string> Pay(string amount,string reference)=>new(){["MaYeuCau"]=Guid.NewGuid().ToString("N"),["CongNoPhaiTraId"]=debtId.ToString(),["NgayThanhToan"]=DateTime.Today.ToString("yyyy-MM-dd"),["SoTien"]=amount,["PhuongThuc"]="ChuyenKhoan",["MaGiaoDich"]=tag+reference,["GhiChu"]="KIỂM THỬ · không phát sinh chuyển tiền thực tế"};
        Assert.Equal(HttpStatusCode.OK,(await accountant.Form("/ThanhToan/GhiNhan",Pay("2000001","-VUOT"))).StatusCode);
        Assert.Equal(0,await app.Db(d=>d.GiaoDichThanhToan.CountAsync(x=>x.CongNoPhaiTraId==debtId)));
        Assert.Equal(HttpStatusCode.Redirect,(await accountant.Form("/ThanhToan/GhiNhan",Pay("1200000","-TT1"))).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await accountant.Form("/ThanhToan/GhiNhan",Pay("800000","-TT2"))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await accountant.Form("/ThanhToan/GhiNhan",Pay("1","-TT3"))).StatusCode);
        Assert.Equal(2000000m,await app.Db(d=>d.GiaoDichThanhToan.Where(x=>x.CongNoPhaiTraId==debtId).SumAsync(x=>x.SoTien)));
        foreach(var format in new[]{"xlsx","pdf","csv"})
        {
            var response=await manager.Client.GetAsync($"/BaoCao/Xuat?tuNgay={DateTime.Today:yyyy-MM-dd}&denNgay={DateTime.Today:yyyy-MM-dd}&dinhDang={format}");
            Assert.Equal(HttpStatusCode.OK,response.StatusCode);Assert.True((await response.Content.ReadAsByteArrayAsync()).Length>100);
            var folder=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../TestResults/BaoCaoTuDuLieuThat"));Directory.CreateDirectory(folder);
            await File.WriteAllBytesAsync(Path.Combine(folder,"TienQuy-BaoCao."+format),await response.Content.ReadAsByteArrayAsync());
        }
        var result=new{Tag=tag,RequestId=requestId,OrderId=orderId,InvoiceId=invoiceId,DebtId=debtId,GoodReceived=20,InvoiceValue=2000000,Payment=2000000,Email="Hộp thư giả lập chỉ trong TestServer",Database="ThuMuaVatTuKhachSan",SchemaChanged=false};
        var output=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../TestResults"));Directory.CreateDirectory(output);await File.WriteAllTextAsync(Path.Combine(output,"LuongGocThucTe.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
    }
}
