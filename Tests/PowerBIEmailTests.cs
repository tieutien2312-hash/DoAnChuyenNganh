using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Net;
using DAChuyenNganh.Goc.Services;
using DAChuyenNganh.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Xunit;

namespace ThuMua.Tests;

public class PowerBIEmailTests
{
    private sealed class EnvironmentTest : IWebHostEnvironment
    {
        public string ApplicationName {get;set;}="ThuMua.Tests";
        public string EnvironmentName {get;set;}="Testing";
        public string ContentRootPath {get;set;}=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../"));
        public string WebRootPath {get;set;}=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../wwwroot"));
        public IFileProvider ContentRootFileProvider {get;set;}=new NullFileProvider();
        public IFileProvider WebRootFileProvider {get;set;}=new NullFileProvider();
    }
    private static IConfiguration Config(params (string Key,string Value)[] pairs)=>new ConfigurationBuilder().AddInMemoryCollection(pairs.ToDictionary(x=>x.Key,x=>(string?)x.Value)).Build();
    [Theory]
    [InlineData("pheduyet1@gmail.com")][InlineData("admin1@gmail.com")][InlineData("demo@example.test")]
    public void SMTP_khong_gui_den_tai_khoan_mau(string email)=>Assert.Throws<InvalidOperationException>(()=>EmailPheDuyet.NguoiNhan(email,Config(("Email:Mode","Smtp")),true));
    [Fact]
    public void Nhan_thu_chi_cho_dung_tai_khoan_trong_Development()
    {
        var c=Config(("Email:Mode","Smtp"),("Email:TaiKhoanThu","pheduyet1@gmail.com"),("Email:NguoiNhanThu","nguoidung@example.org"));
        Assert.Equal("nguoidung@example.org",EmailPheDuyet.NguoiNhan("pheduyet1@gmail.com",c,true));
        Assert.Throws<InvalidOperationException>(()=>EmailPheDuyet.NguoiNhan("pheduyet1@gmail.com",c,false));
        Assert.Throws<InvalidOperationException>(()=>EmailPheDuyet.NguoiNhan("admin1@gmail.com",c,true));
    }
    [Fact]
    public void Dia_chi_sai_bi_chan_va_email_hien_thi_duoc_che()
    {
        Assert.Throws<InvalidOperationException>(()=>EmailPheDuyet.NguoiNhan("khong-hop-le",Config(("Email:Mode","PickupDirectory")),true));
        Assert.Equal("ng***@example.org",EmailPheDuyet.CheDiaChi("nguoidung@example.org"));
        Assert.Equal("pheduyet1@gmail.com",EmailPheDuyet.NguoiNhan("pheduyet1@gmail.com",Config(("Email:Mode","PickupDirectory")),true));
    }
    [Fact]
    public async Task Gui_thu_cuc_bo_kiem_tra_duong_gui_ma_khong_can_SMTP()
    {
        var folder=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../TestResults/Mail",Guid.NewGuid().ToString("N")));
        var c=Config(("Email:Mode","PickupDirectory"),("Email:From","thumua@example.test"),("Email:PickupDirectory",folder));
        var env=new EnvironmentTest{EnvironmentName="Development"};
        await new GuiMaXacThuc(c,env).GuiAsync("nguoinhan@example.test","YC-KIEM-THU","123456");
        var file=Assert.Single(Directory.GetFiles(folder,"*.eml"));
        var text=await File.ReadAllTextAsync(file);Assert.Contains("nguoinhan@example.test",text);Assert.Contains("Subject:",text);
    }
    [Theory]
    [InlineData("Production","PickupDirectory")][InlineData("Development","KhongHopLe")]
    public async Task Khong_am_tham_dung_hop_thu_cuc_bo_ngoai_Development(string environment,string mode)
    {
        var env=new EnvironmentTest{EnvironmentName=environment};
        await Assert.ThrowsAsync<InvalidOperationException>(()=>new GuiMaXacThuc(Config(("Email:Mode",mode),("Email:From","thumua@example.test")),env).GuiAsync("demo@example.test","YC","123456"));
    }
    [Fact]
    public void Ket_noi_PowerBI_khong_xuat_mat_khau_SQL()
    {
        var bytes=PowerBIService.KetNoi("Server=localhost;Database=ThuMuaVatTuKhachSan;User Id=sql-demo;Password=khong-xuat-mat-khau");
        var text=Encoding.UTF8.GetString(bytes);Assert.DoesNotContain("khong-xuat-mat-khau",text);Assert.DoesNotContain("sql-demo",text);
        using var json=JsonDocument.Parse(bytes);Assert.Equal("tds",json.RootElement.GetProperty("connections")[0].GetProperty("details").GetProperty("protocol").GetString());
    }
    [Fact]
    public void Embed_chi_dung_GUID_va_may_chu_Microsoft()
    {
        Assert.Null(PowerBIService.EmbedUrl(Config(("PowerBI:ReportId","https://khong-hop-le/"))));
        Assert.Null(PowerBIService.EmbedUrl(Config(("PowerBI:ReportId",Guid.Empty.ToString()),("PowerBI:WorkspaceId",Guid.NewGuid().ToString()))));
        Assert.Null(PowerBIService.EmbedUrl(Config(("PowerBI:ReportId",Guid.NewGuid().ToString()),("PowerBI:WorkspaceId",Guid.Empty.ToString()))));
        var url=PowerBIService.EmbedUrl(Config(("PowerBI:ReportId",Guid.NewGuid().ToString()),("PowerBI:WorkspaceId",Guid.NewGuid().ToString())));
        Assert.StartsWith("https://app.powerbi.com/reportEmbed?",url);Assert.DoesNotContain("/view?r=",url);
    }
    [Fact]
    public void Goi_PowerBI_co_ba_trang_muoi_hai_visual_va_tham_chieu_truong_dung()
    {
        using var zip=new ZipArchive(new MemoryStream(PowerBIService.DuAn()));
        Assert.NotNull(zip.GetEntry("TienQuy.pbip"));
        using(var report=JsonDocument.Parse(Assert.IsType<ZipArchiveEntry>(zip.GetEntry("TienQuy.Report/definition/report.json")).Open()))
            Assert.Equal(JsonValueKind.Object,report.RootElement.GetProperty("themeCollection").ValueKind);
        var modelEntry=Assert.IsType<ZipArchiveEntry>(zip.GetEntry("TienQuy.SemanticModel/model.bim"));
        using var model=JsonDocument.Parse(modelEntry.Open());
        var fields=model.RootElement.GetProperty("model").GetProperty("tables").EnumerateArray().ToDictionary(t=>t.GetProperty("name").GetString()!,t=>t.GetProperty("columns").EnumerateArray().Select(c=>c.GetProperty("name").GetString()!).Concat(t.GetProperty("measures").EnumerateArray().Select(c=>c.GetProperty("name").GetString()!)).ToHashSet());
        Assert.Equal(6,fields.Count);
        Assert.Equal(3,zip.Entries.Count(e=>e.FullName.EndsWith("/page.json")));
        var visuals=zip.Entries.Where(e=>e.FullName.EndsWith("/visual.json")).ToList();Assert.Equal(12,visuals.Count);
        foreach(var entry in visuals)
        {
            using var json=JsonDocument.Parse(entry.Open());
            foreach(var role in json.RootElement.GetProperty("visual").GetProperty("query").GetProperty("queryState").EnumerateObject())
            foreach(var projection in role.Value.GetProperty("projections").EnumerateArray())
            {
                var field=projection.GetProperty("field").EnumerateObject().Single().Value;
                var table=field.GetProperty("Expression").GetProperty("SourceRef").GetProperty("Entity").GetString()!;
                Assert.Contains(field.GetProperty("Property").GetString()!,fields[table]);
            }
        }
        using var queries=JsonDocument.Parse(Assert.IsType<ZipArchiveEntry>(zip.GetEntry("KiemTraTruyVan.json")).Open());
        foreach(var query in queries.RootElement.EnumerateObject())Assert.StartsWith("SELECT ",query.Value.GetString());
    }
    [Theory]
    [InlineData("QuanTriVien",true)][InlineData("KeToan",true)][InlineData("QuanLyKhachSan",true)]
    [InlineData("NhanVienBoPhan",false)][InlineData("NguoiPheDuyet",false)][InlineData("NhanVienThuMua",false)][InlineData("NhanVienKho",false)]
    public async Task PowerBI_phan_quyen_HTTP_cho_dung_ba_vai_tro(string role,bool allowed)
    {
        using var app=new AppDocDatabaseGoc();
        using var client=app.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions{AllowAutoRedirect=false});
        client.DefaultRequestHeaders.Add("X-Read-Only-Role",role);
        foreach(var route in new[]{"/BaoCao/PowerBI","/BaoCao/KetNoiPowerBI","/BaoCao/DuAnPowerBI"})
        {
            var response=await client.GetAsync(route);
            // Fake-role TestServer dùng kết quả 403; cookie thật sẽ chuyển tới màn hình từ chối.
            Assert.Equal(allowed?HttpStatusCode.OK:HttpStatusCode.Forbidden,response.StatusCode);
        }
        Assert.Equal(0,app.Guard.SoLenhDoc); // Các trang kết nối không phải mở SQL hoặc ghi DB.
    }
    [Theory]
    [InlineData("tuNgay=loi&denNgay=2026-12-31")]
    [InlineData("tuNgay=2026-12-31&denNgay=2026-01-01")]
    [InlineData("tuNgay=2020-01-01&denNgay=2026-12-31")]
    [InlineData("tuNgay=2026-01-01&denNgay=2026-12-31&dinhDang=exe")]
    [InlineData("tuNgay=2026-01-01&denNgay=2026-12-31&dinhDang=")]
    [InlineData("")]
    public async Task Xuat_bao_cao_chan_tham_so_sai_truoc_khi_truy_van(string query)
    {
        using var app=new AppDocDatabaseGoc();
        using var client=app.CreateClient();client.DefaultRequestHeaders.Add("X-Read-Only-Role","QuanTriVien");
        Assert.Equal(HttpStatusCode.BadRequest,(await client.GetAsync("/BaoCao/Xuat?"+query)).StatusCode);
        Assert.Equal(0,app.Guard.SoLenhDoc);
    }
}
