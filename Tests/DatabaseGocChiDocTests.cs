using System.Data.Common;
using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using DAChuyenNganh.Goc.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;
namespace ThuMua.Tests;

public sealed class ChiDocDatabaseGocFactAttribute:FactAttribute
{public ChiDocDatabaseGocFactAttribute(){if(Environment.GetEnvironmentVariable("THUMUA_KIEM_TRA_DOC_DB_GOC")!="1")Skip="Chỉ bật phép kiểm SELECT database gốc khi chủ máy yêu cầu.";}}

public sealed class ChanLenhGhi:DbCommandInterceptor
{
    public int SoLenhDoc;
    private void Kiem(DbCommand command)
    {
        if(!command.CommandText.TrimStart().StartsWith("SELECT",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Phép kiểm database gốc chỉ cho phép SELECT.");
        Interlocked.Increment(ref SoLenhDoc);
    }
    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command,CommandEventData data,InterceptionResult<DbDataReader> result){Kiem(command);return result;}
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,CommandEventData data,InterceptionResult<DbDataReader> result,CancellationToken token=default){Kiem(command);return ValueTask.FromResult(result);}
    public override InterceptionResult<int> NonQueryExecuting(DbCommand command,CommandEventData data,InterceptionResult<int> result)=>throw new InvalidOperationException("Cấm lệnh ghi khi kiểm tra DB gốc.");
    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command,CommandEventData data,InterceptionResult<int> result,CancellationToken token=default)=>throw new InvalidOperationException("Cấm lệnh ghi khi kiểm tra DB gốc.");
    public override InterceptionResult<object> ScalarExecuting(DbCommand command,CommandEventData data,InterceptionResult<object> result){Kiem(command);return result;}
    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(DbCommand command,CommandEventData data,InterceptionResult<object> result,CancellationToken token=default){Kiem(command);return ValueTask.FromResult(result);}
}

// Chỉ có trong test assembly bị loại khỏi ứng dụng. Không thay đổi đăng nhập thật.
public sealed class XacThucDocGoc(IOptionsMonitor<AuthenticationSchemeOptions> options,ILoggerFactory logger,UrlEncoder encoder):AuthenticationHandler<AuthenticationSchemeOptions>(options,logger,encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var role=Request.Headers["X-Read-Only-Role"].ToString();
        var identity=new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,"chi-doc-khong-co-user"),new Claim(ClaimTypes.Name,"kiểm tra chỉ đọc"),new Claim(ClaimTypes.Role,role)},Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity),Scheme.Name)));
    }
}
public sealed class AppDocDatabaseGoc:WebApplicationFactory<Program>
{
    public const string Connection="Server=localhost;Database=ThuMuaVatTuKhachSan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;ApplicationIntent=ReadOnly";
    public ChanLenhGhi Guard{get;}=new();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("TestingGoc");
        builder.ConfigureAppConfiguration((_,config)=>config.AddInMemoryCollection(new Dictionary<string,string?>{{"CoSoDuLieu:CheDo","Goc"},{"ConnectionStrings:KetNoiMacDinh",Connection},{"Logging:LogLevel:Default","Warning"}}));
        builder.ConfigureServices(services=>
        {
            services.AddDataProtection().UseEphemeralDataProtectionProvider(); // Chỉ TestServer; không ghi khóa vào hồ sơ Windows.
            services.RemoveAll<DbContextOptions<CoSoDuLieuGoc>>();
            services.AddDbContext<CoSoDuLieuGoc>(options=>options.UseSqlServer(Connection).AddInterceptors(Guard));
            services.AddAuthentication(options=>{options.DefaultAuthenticateScheme="ChiDoc";options.DefaultChallengeScheme="ChiDoc";}).AddScheme<AuthenticationSchemeOptions,XacThucDocGoc>("ChiDoc",_=>{});
        });
    }
}

[Collection("DatabaseGocSerial")]
public class DatabaseGocChiDocTests
{
    private static async Task<string> TrangThaiGoc()
    {
        await using var connection=new SqlConnection(AppDocDatabaseGoc.Connection);await connection.OpenAsync();var c=connection.CreateCommand();
        c.CommandText="SELECT CONCAT((SELECT COUNT(*) FROM sys.tables),':',(SELECT COUNT(*) FROM dbo.__EFMigrationsHistory),':',(SELECT COUNT(*) FROM dbo.YeuCauMua),':',(SELECT COUNT(*) FROM dbo.DonDatHang),':',(SELECT COUNT(*) FROM dbo.HoaDonMuaHang))";
        return (string)(await c.ExecuteScalarAsync())!;
    }
    [ChiDocDatabaseGocFact]
    public async Task GOC_doc_cac_trang_MVC_va_anh_xa_cot_khong_ghi_khong_tao_DB()
    {
        var before=await TrangThaiGoc();await using var app=new AppDocDatabaseGoc();
        var routes=new[]{("QuanTriVien","/TrangChu/DanhSach"),("NhanVienBoPhan","/TrangChu/DanhSach"),("NguoiPheDuyet","/TrangChu/DanhSach"),("NhanVienThuMua","/TrangChu/DanhSach"),("NhanVienKho","/TrangChu/DanhSach"),("KeToan","/TrangChu/DanhSach"),("QuanLyKhachSan","/TrangChu/DanhSach"),("QuanTriVien","/TaiKhoan/QuanLy"),("QuanTriVien","/BoPhan"),("NhanVienThuMua","/VatTu"),("NhanVienThuMua","/DanhMucVatTu"),("NhanVienThuMua","/NhaCungCap"),("NhanVienBoPhan","/YeuCauMua"),("NhanVienBoPhan","/YeuCauMua/ThemMoi"),("NhanVienThuMua","/DonDatHang"),("NguoiPheDuyet","/PheDuyetYeuCau"),("NguoiPheDuyet","/PheDuyetDonHang"),("NhanVienKho","/NhapHang"),("KeToan","/HoaDonMuaHang"),("KeToan","/DoiChieuChungTu"),("KeToan","/CongNo"),("KeToan","/ThanhToan"),("QuanLyKhachSan","/BaoCao")};
        var checkedRoutes=new List<object>();
        foreach(var (role,route) in routes)
        {
            using var client=app.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("http://localhost:5188"),AllowAutoRedirect=false});client.DefaultRequestHeaders.Add("X-Read-Only-Role",role);
            var response=await client.GetAsync(route);Assert.True(response.StatusCode==HttpStatusCode.OK,$"{role} {route}: {(int)response.StatusCode}");checkedRoutes.Add(new{Role=role,Route=route,Status=200});
        }
        using(var scope=app.Services.CreateScope())
        {
            var model=scope.ServiceProvider.GetRequiredService<CoSoDuLieuGoc>().Model;
            await using var connection=new SqlConnection(AppDocDatabaseGoc.Connection);await connection.OpenAsync();var c=connection.CreateCommand();c.CommandText="SELECT s.name+'.'+t.name+'.'+c.name FROM sys.columns c JOIN sys.tables t ON t.object_id=c.object_id JOIN sys.schemas s ON s.schema_id=t.schema_id";
            var columns=new HashSet<string>();await using var reader=await c.ExecuteReaderAsync();while(await reader.ReadAsync())columns.Add(reader.GetString(0));
            foreach(var e in model.GetEntityTypes())
            {
                var table=e.GetTableName();if(table is null)continue;var schema=e.GetSchema()??"dbo";var store=StoreObjectIdentifier.Table(table,e.GetSchema());
                foreach(var property in e.GetProperties()){var column=property.GetColumnName(store);if(column is not null)Assert.Contains(schema+"."+table+"."+column,columns);}
            }
        }
        var after=await TrangThaiGoc();Assert.Equal(before,after);Assert.True(app.Guard.SoLenhDoc>0);
        var output=Path.Combine(BaoCaoFixture.Root,"docs","MinhChungHoanThienGoc");Directory.CreateDirectory(output);
        await File.WriteAllTextAsync(Path.Combine(output,"KiemTraMVC_ChiDoc.json"),JsonSerializer.Serialize(new{Database="ThuMuaVatTuKhachSan",Before=before,After=after,SoTrang=checkedRoutes.Count,SoLenhSELECT=app.Guard.SoLenhDoc,CoChanLenhGhi=true,AnhXaCotKhop=true,Routes=checkedRoutes,LuuY="Chỉ GET với tác nhân giả lập trong TestServer; không kiểm đăng nhập mật khẩu hay thao tác ghi thật."},new JsonSerializerOptions{WriteIndented=true}));
    }
}
