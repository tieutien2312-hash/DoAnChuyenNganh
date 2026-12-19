using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DAChuyenNganh.Data;
using DAChuyenNganh.Goc.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;
using UserGoc=DAChuyenNganh.Goc.Models.Entities.NguoiDung;
using EntityGoc=DAChuyenNganh.Goc.Models.Entities;
using VaiTroGoc=DAChuyenNganh.Goc.Data.VaiTroHeThong;

namespace ThuMua.Tests;

public sealed class AppDatabaseGoc:WebApplicationFactory<Program>
{
    public readonly string DatabaseName="ThuMuaVatTuKhachSan_Test_KiemThu_Goc_"+Guid.NewGuid().ToString("N");
    public string Connection=>$"Server=localhost;Database={DatabaseName};Integrated Security=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=False";
    public HopThuKiemThu Mail{get;}=new();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("TestingGoc");
        builder.ConfigureAppConfiguration((_,config)=>config.AddInMemoryCollection(new Dictionary<string,string?>
        {{"CoSoDuLieu:CheDo","Goc"},{"ConnectionStrings:KetNoiMacDinh",Connection},{"Logging:LogLevel:Default","Warning"}}));
        builder.ConfigureServices(services=>{services.RemoveAll<DAChuyenNganh.Services.IGuiMaXacThuc>();services.AddSingleton<DAChuyenNganh.Services.IGuiMaXacThuc>(Mail);});
    }
}

public sealed class FixtureDatabaseGoc:IAsyncLifetime
{
    public AppDatabaseGoc App{get;}=new();
    public string Password{get;}=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20))+"aA1!";
    public async Task InitializeAsync()
    {
        ChoPhepSqlTests.KiemTra();
        Assert.StartsWith("ThuMuaVatTuKhachSan_Test_KiemThu_Goc_",App.DatabaseName);
        await using(var setup=new QuanLyThuMuaDbContext(new DbContextOptionsBuilder<QuanLyThuMuaDbContext>().UseSqlServer(App.Connection).Options))
            await setup.GetService<IMigrator>().MigrateAsync("20261105144605_ThemChiMucThanhToan");
        using var scope=App.Services.CreateScope();var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();var users=scope.ServiceProvider.GetRequiredService<UserManager<UserGoc>>();
        var assignments=new[]{("admin",VaiTroGoc.QuanTriVien),("nhanvien",VaiTroGoc.NhanVienBoPhan),("pheduyet",VaiTroGoc.NguoiPheDuyet),("thumua",VaiTroGoc.NhanVienThuMua),("kho",VaiTroGoc.NhanVienKho),("ketoan",VaiTroGoc.KeToan),("quanly",VaiTroGoc.QuanLyKhachSan)};
        foreach(var (name,role) in assignments)
        {
            Assert.True((await roles.CreateAsync(new IdentityRole(role))).Succeeded);
            var user=new UserGoc{Id="goc-"+name,UserName=name+"@khachsan.test",Email=name+"@khachsan.test",EmailConfirmed=true,HoTen="Người kiểm thử "+name,DangHoatDong=true};
            Assert.True((await users.CreateAsync(user,Password)).Succeeded);Assert.True((await users.AddToRoleAsync(user,role)).Succeeded);
        }
        var db=scope.ServiceProvider.GetRequiredService<CoSoDuLieuGoc>();
        var group=new EntityGoc.DanhMucVatTu{MaDanhMuc="GOC-DV",TenDanhMuc="Đồ vải"};
        db.AddRange(new EntityGoc.BoPhan{MaBoPhan="GOC-BP",TenBoPhan="Buồng phòng"},group,new EntityGoc.NhaCungCap{MaNhaCungCap="GOC-NCC",TenNhaCungCap="Nhà cung cấp kiểm thử"});await db.SaveChangesAsync();
        db.Add(new EntityGoc.VatTu{MaVatTu="GOC-KHAN",TenVatTu="Khăn tắm",DonViTinh="Cái",DanhMucVatTuId=group.Id});await db.SaveChangesAsync();
    }
    public async Task DisposeAsync()=>await App.DisposeAsync(); // Giữ DB GUID để đối soát, không xóa.
    public async Task<T> Db<T>(Func<CoSoDuLieuGoc,Task<T>> action){using var scope=App.Services.CreateScope();return await action(scope.ServiceProvider.GetRequiredService<CoSoDuLieuGoc>());}
    public async Task<PhienHttp> Login(string role)
    {
        var client=App.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("http://localhost:5188"),AllowAutoRedirect=false});
        var token=WebFixture.Token(await client.GetStringAsync("/TaiKhoan/DangNhap"));
        var response=await client.PostAsync("/TaiKhoan/DangNhap",new FormUrlEncodedContent(new Dictionary<string,string>{{"Email",role+"@khachsan.test"},{"MatKhau",Password},{"__RequestVerificationToken",token}}));
        Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);return new(client,WebFixture.Token(await client.GetStringAsync("/TrangChu/DanhSach")));
    }
    public async Task<string> Schema()
    {
        await using var c=new SqlConnection(App.Connection);await c.OpenAsync();var cmd=c.CreateCommand();
        cmd.CommandText="SELECT STRING_AGG(CAST(t.name+'.'+c.name+':'+CONVERT(varchar,c.system_type_id)+':'+CONVERT(varchar,c.max_length) AS nvarchar(max)),',') WITHIN GROUP(ORDER BY t.name,c.column_id) FROM sys.tables t JOIN sys.columns c ON c.object_id=t.object_id";
        return (string)(await cmd.ExecuteScalarAsync())!;
    }
}

public class DatabaseGocTests(FixtureDatabaseGoc f):IClassFixture<FixtureDatabaseGoc>
{
    [SqlTheory][InlineData("admin")][InlineData("nhanvien")][InlineData("pheduyet")][InlineData("thumua")][InlineData("kho")][InlineData("ketoan")][InlineData("quanly")]
    public async Task GOC_bay_vai_tro_dang_nhap_mo_web_khong_can_cot_moi(string role)
    {var session=await f.Login(role);Assert.Equal(HttpStatusCode.OK,(await session.Client.GetAsync("/TrangChu/DanhSach")).StatusCode);}

    [SqlTheory][InlineData("admin","/TaiKhoan/QuanLy")][InlineData("admin","/BoPhan")][InlineData("thumua","/VatTu")][InlineData("thumua","/DanhMucVatTu")][InlineData("thumua","/NhaCungCap")][InlineData("nhanvien","/YeuCauMua")][InlineData("nhanvien","/YeuCauMua/ThemMoi")][InlineData("thumua","/DonDatHang")][InlineData("pheduyet","/PheDuyetYeuCau")][InlineData("pheduyet","/PheDuyetDonHang")][InlineData("kho","/NhapHang")][InlineData("ketoan","/HoaDonMuaHang")][InlineData("ketoan","/DoiChieuChungTu")][InlineData("ketoan","/CongNo")][InlineData("ketoan","/ThanhToan")][InlineData("quanly","/BaoCao")]
    public async Task GOC_cac_man_hinh_doc_duoc_bang_goc(string role,string route)
    {var session=await f.Login(role);Assert.Equal(HttpStatusCode.OK,(await session.Client.GetAsync(route)).StatusCode);}

    [SqlFact]public async Task GOC_nhan_dien_sau_migration_khong_tao_bang_cot_moi()
    {
        var before=await f.Schema();var result=await KiemTraKetNoi.DocAsync(f.App.Connection);Assert.True(result.LaGoc);Assert.Equal(6,result.SoMigration);
        var p=await f.Login("admin");var info=await p.Client.GetFromJsonAsync<JsonElement>("/HeThong/KetNoi");Assert.False(info.GetProperty("tuDongSuaDatabase").GetBoolean());
        Assert.Equal(before,await f.Schema());Assert.DoesNotContain("BienBanGiaoBu",before);Assert.DoesNotContain("SnapshotDuLieu",before);
    }

    [SqlFact]public async Task GOC_tao_gui_yeu_cau_xac_thuc_email_duyet_tren_schema_goc()
    {
        var before=await f.Schema();var employee=await f.Login("nhanvien");
        var response=await employee.Form("/YeuCauMua/ThemMoi",new(){["BoPhanId"]="1",["NgayCanHang"]=DateTime.Today.AddDays(3).ToString("yyyy-MM-dd"),["GhiChu"]="Kiểm thử trên cấu trúc gốc",["ChiTiet[0].VatTuId"]="1",["ChiTiet[0].SoLuong"]="20"});
        Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);
        var id=await f.Db(db=>db.YeuCauMua.MaxAsync(x=>x.Id));Assert.Equal(HttpStatusCode.Redirect,(await employee.Form("/YeuCauMua/GuiDuyet/"+id)).StatusCode);
        var approver=await f.Login("pheduyet");Assert.Equal(HttpStatusCode.Redirect,(await approver.Form("/PheDuyetYeuCau/PheDuyet/"+id)).StatusCode);
        var html=await approver.Client.GetStringAsync($"/XacThucPheDuyet/XacNhan/{id}?loai=YeuCau");Assert.Contains("Xác thực",html);
        var sent=await approver.Json("GuiEmail",new{loai="YeuCau",id});Assert.Equal(HttpStatusCode.OK,sent.StatusCode);
        var proof=(await sent.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("phienId").GetString()!;
        var wrong=await approver.Json("KiemTraEmail",new{loai="YeuCau",id,phienId=proof,ma="bad"});Assert.Equal(HttpStatusCode.BadRequest,wrong.StatusCode);
        var checkedOtp=await approver.Json("KiemTraEmail",new{loai="YeuCau",id,phienId=proof,ma=f.App.Mail.Ma["pheduyet@khachsan.test"]});Assert.Equal(HttpStatusCode.OK,checkedOtp.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await approver.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof})).StatusCode);
        Assert.Equal("DaPheDuyet",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==id).Select(x=>x.TrangThai).SingleAsync()));
        Assert.Equal(HttpStatusCode.Conflict,(await approver.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof})).StatusCode);
        Assert.Equal(before,await f.Schema());
    }
    [SqlFact]public async Task GOC_sai_quyen_CSRF_khong_ghi_va_khong_tu_tao_database()
    {
        var p=await f.Login("nhanvien");Assert.Equal(HttpStatusCode.Redirect,(await p.Client.GetAsync("/TaiKhoan/QuanLy")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await p.Client.PostAsync("/YeuCauMua/ThemMoi",new FormUrlEncodedContent(new Dictionary<string,string>()))).StatusCode);
        Assert.Equal("CanCauHinh",(await KiemTraKetNoi.DocAsync("")).CheDo);
    }
}
