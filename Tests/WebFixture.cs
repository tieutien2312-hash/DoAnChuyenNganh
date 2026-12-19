using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
namespace ThuMua.Tests;

public sealed class HopThuKiemThu : IGuiMaXacThuc
{
    public readonly Dictionary<string,string> Ma=new();
    public Task GuiAsync(string email,string soChungTu,string ma,CancellationToken cancellationToken=default)
    { Ma[email]=ma;return Task.CompletedTask; }
}
public sealed class UngDungKiemThu : WebApplicationFactory<Program>
{
    public SuCoKiemThu Fault {get;}=new();
    public readonly string DatabaseName="ThuMuaVatTuKhachSan_Test_KiemThu_"+Guid.NewGuid().ToString("N");
    public DongHoKiemThu Clock {get;}=new();
    public HopThuKiemThu Mail {get;}=new();
    public string? PasskeyDomain {get;init;}
    public string? PasskeyOrigin {get;init;}
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_,config)=>config.AddInMemoryCollection(new Dictionary<string,string?>
        {
            ["ConnectionStrings:KetNoiMacDinh"]=$"Server=localhost;Database={DatabaseName};Trusted_Connection=True;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True",
            ["XacThuc:RequestsPerMinute"]="10000",
            ["Passkey:Domain"]=PasskeyDomain??"localhost",
            ["Passkey:Origins:0"]=PasskeyOrigin??"http://localhost:5176",
            ["Passkey:Origins:1"]=PasskeyOrigin??"https://localhost:7171",
            ["Logging:LogLevel:Default"]="Warning"
        }));
        builder.ConfigureServices(services=>
        {
            services.RemoveAll<TimeProvider>();services.AddSingleton<TimeProvider>(Clock);
            services.RemoveAll<IGuiMaXacThuc>();services.AddSingleton<IGuiMaXacThuc>(Mail);
            services.RemoveAll<DiemKiemThu>();services.AddSingleton<DiemKiemThu>(Fault);
        });
    }
}

public sealed class SuCoKiemThu : DiemKiemThu
{
    public string? Diem {get;set;}
    public override void SauKhiLuu(string diem) {if(Diem==diem)throw new InvalidOperationException("Sự cố có chủ đích trong kiểm thử rollback.");}
}

public class WebFixture : IAsyncLifetime
{
    public virtual UngDungKiemThu App {get;}=new();
    public async Task InitializeAsync()
    {
        ChoPhepSqlTests.KiemTra();
        using var scope=App.Services.CreateScope();
        var db=scope.ServiceProvider.GetRequiredService<QuanLyThuMuaDbContext>();
        if(db.Database.GetDbConnection().Database!=App.DatabaseName || !App.DatabaseName.StartsWith("ThuMuaVatTuKhachSan_Test_KiemThu_")) throw new InvalidOperationException("Sai CSDL thử, không chạy migration.");
        await db.Database.MigrateAsync();
        await DuLieuKiemThu.TaoAsync(db,scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>(),scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>());
    }
    public async Task DisposeAsync()
    {
        // Giữ CSDL thử để đối soát sau test; không xóa CSDL qua fixture.
        await App.DisposeAsync();
    }
    public async Task<T> Db<T>(Func<QuanLyThuMuaDbContext,Task<T>> query)
    {using var scope=App.Services.CreateScope();return await query(scope.ServiceProvider.GetRequiredService<QuanLyThuMuaDbContext>());}
    public async Task<int> PendingRequest(string state="ChoPheDuyet",string owner="kt-nhanvien") => await Db(async db=>
    {
        var row=new YeuCauMua {SoYeuCau="TST-"+Guid.NewGuid().ToString("N")[..12],TrangThai=state,NguoiTaoId=owner,BoPhanId=await db.BoPhan.Select(x=>x.Id).FirstAsync(),NgayCanHang=DateTime.Today.AddDays(7),ChiTiet=[new ChiTietYeuCauMua {VatTuId=await db.VatTu.Select(x=>x.Id).FirstAsync(),SoLuong=2}]};
        db.Add(row);await db.SaveChangesAsync();return row.Id;
    });
    public HttpClient Client(string? address=null)=>App.CreateClient(new WebApplicationFactoryClientOptions {BaseAddress=new Uri(address??"http://localhost:5176"),AllowAutoRedirect=false});
    public async Task<PhienHttp> Login(string role,string? address=null)
    {
        var c=Client(address);var token=Token(await c.GetStringAsync("/TaiKhoan/DangNhap"));
        var response=await c.PostAsync("/TaiKhoan/DangNhap",new FormUrlEncodedContent(new Dictionary<string,string>
        { ["Email"]=role+"@khachsan.test",["MatKhau"]=DuLieuKiemThu.MatKhau,["__RequestVerificationToken"]=token }));
        Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);
        var html=await c.GetStringAsync("/TrangChu/DanhSach");return new PhienHttp(c,Token(html));
    }
    public static string Token(string html)
    {
        var tag=Regex.Matches(html,"<input[^>]+>").Select(x=>x.Value).First(x=>x.Contains("name=\"__RequestVerificationToken\""));
        return WebUtility.HtmlDecode(Regex.Match(tag,"value=\"([^\"]+)\"").Groups[1].Value);
    }
    public async Task<string> EmailProof(PhienHttp p,string kind,int id)
    {
        App.Clock.Tien(TimeSpan.FromMinutes(6));
        var sent=await p.Json("GuiEmail",new {loai=kind,id});
        Assert.Equal(HttpStatusCode.OK,sent.StatusCode);
        var body=await sent.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var proof=body.GetProperty("phienId").GetString()!;
        var verified=await p.Json("KiemTraEmail",new {loai=kind,id,phienId=proof,ma=App.Mail.Ma["pheduyet@khachsan.test"]});
        Assert.Equal(HttpStatusCode.OK,verified.StatusCode);return proof;
    }
}

public record PhienHttp(HttpClient Client,string Token)
{
    public Task<HttpResponseMessage> Form(string path,Dictionary<string,string>? fields=null)
    {fields??=new();fields["__RequestVerificationToken"]=Token;return Client.PostAsync(path,new FormUrlEncodedContent(fields));}
    public Task<HttpResponseMessage> Json(string action,object data)
    {
        var request=new HttpRequestMessage(HttpMethod.Post,"/XacThucPheDuyet/"+action){Content=JsonContent.Create(data)};
        request.Headers.Add("X-CSRF-TOKEN",Token);return Client.SendAsync(request);
    }
}
