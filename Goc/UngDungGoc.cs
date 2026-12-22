using DAChuyenNganh.Data;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Fido2NetLib;
using System.Threading.RateLimiting;
using BaoCaoService=DAChuyenNganh.Goc.Services.BaoCaoService;
using ChungTuXacThucService=DAChuyenNganh.Goc.Services.ChungTuXacThucService;
namespace DAChuyenNganh.Goc;

public static class UngDungGoc
{
    public static async Task ChayAsync(WebApplicationBuilder builder,KetQuaKetNoi connection)
    {
        builder.Services.AddSingleton(connection);
        builder.Services.AddControllersWithViews(options=>options.Filters.Add<BoLocLoi>()).AddRazorOptions(options=>
        {
            options.ViewLocationFormats.Clear();options.ViewLocationFormats.Add("/Views/Goc/{1}/{0}.cshtml");
            options.ViewLocationFormats.Add("/Views/Goc/Shared/{0}.cshtml");options.ViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
        }).ConfigureApplicationPartManager(manager=>manager.FeatureProviders.Add(new LocControllerGoc()));
        builder.Services.AddDbContext<CoSoDuLieuGoc>(options=>options.UseSqlServer(builder.Configuration.GetConnectionString("KetNoiMacDinh")));
        builder.Services.AddScoped<BaoCaoService>();builder.Services.AddScoped<DAChuyenNganh.Goc.Services.XuatBaoCaoService>();builder.Services.AddHttpContextAccessor();builder.Services.AddMemoryCache();builder.Services.AddDistributedMemoryCache();
        builder.Services.AddSession(options=>{options.Cookie.HttpOnly=true;options.Cookie.IsEssential=true;options.Cookie.SameSite=SameSiteMode.Lax;options.IdleTimeout=TimeSpan.FromMinutes(20);});
        builder.Services.AddSingleton(TimeProvider.System);builder.Services.AddSingleton<PhienXacThucStore>();builder.Services.AddScoped<ChungTuXacThucService>();builder.Services.AddScoped<IGuiMaXacThuc,GuiMaXacThuc>();
        builder.Services.AddSingleton<DiemKiemThu>();
        builder.Services.AddScoped<DAChuyenNganh.Goc.Services.PasskeyGocStore>();
        builder.Services.AddFido2(options =>
        {
            options.ServerDomain = builder.Configuration["Passkey:Domain"] ?? "localhost";
            options.ServerName = "Tiên Quý · Thu mua vật tư";
            options.Origins = builder.Configuration.GetSection("Passkey:Origins").Get<HashSet<string>>()
                ?? ["http://localhost:5188", "https://localhost:7171"];
        });
        builder.Services.AddAntiforgery(options=>options.HeaderName="X-CSRF-TOKEN");
        builder.Services.AddRateLimiter(options=>{options.RejectionStatusCode=429;options.AddPolicy("xac-thuc",context=>RateLimitPartition.GetFixedWindowLimiter(context.User.Identity?.Name??"anonymous",_=>new FixedWindowRateLimiterOptions{PermitLimit=60,Window=TimeSpan.FromMinutes(1),QueueLimit=0}));});
        builder.Services.AddIdentity<NguoiDung,IdentityRole>(options=>
        {
            options.User.RequireUniqueEmail=true;options.Password.RequiredLength=10;options.Password.RequireDigit=true;options.Password.RequireUppercase=true;options.Password.RequireLowercase=true;options.Password.RequireNonAlphanumeric=true;
            options.Lockout.MaxFailedAccessAttempts=5;options.Lockout.DefaultLockoutTimeSpan=TimeSpan.FromMinutes(15);
        }).AddEntityFrameworkStores<CoSoDuLieuGoc>().AddDefaultTokenProviders();
        builder.Services.ConfigureApplicationCookie(options=>
        {
            options.LoginPath="/TaiKhoan/DangNhap";options.AccessDeniedPath="/TaiKhoan/TuChoi";options.Cookie.HttpOnly=true;options.Cookie.SameSite=SameSiteMode.Lax;
            options.Events.OnValidatePrincipal=async context=>
            {
                var signIn=context.HttpContext.RequestServices.GetRequiredService<SignInManager<NguoiDung>>();var user=await signIn.ValidateSecurityStampAsync(context.Principal);
                if(user is not {DangHoatDong:true} || await signIn.UserManager.IsLockedOutAsync(user)){context.RejectPrincipal();await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);return;}
                await SecurityStampValidator.ValidatePrincipalAsync(context);
            };
        });
        var app=builder.Build();
        app.UseMiddleware<LoiKetNoiDuLieuMiddleware>();
        if (builder.Configuration.GetValue<bool>("them-du-lieu-mau-goc"))
        {
            if (!app.Environment.IsDevelopment()) throw new InvalidOperationException("Chỉ thêm dữ liệu mẫu theo lệnh chủ động trong Development.");
            await using var scope = app.Services.CreateAsyncScope();
            Console.WriteLine(await DuLieuMauGoc.TaoAsync(scope.ServiceProvider.GetRequiredService<CoSoDuLieuGoc>()));
            return;
        }
        // Không seed, không tạo vai trò/admin và không áp dụng migration khi khởi động.
        var testing=app.Environment.EnvironmentName.StartsWith("Testing",StringComparison.Ordinal);
        if(!app.Environment.IsDevelopment()&&!testing){app.UseExceptionHandler("/Home/Error");app.UseHsts();app.UseHttpsRedirection();}
        app.UseStaticFiles();app.UseRouting();app.UseSession();app.UseAuthentication();app.UseRateLimiter();app.UseAuthorization();
        if(app.Environment.IsDevelopment()||testing)app.MapGet("/HeThong/KetNoi",()=>new{connection.MayChu,connection.Database,connection.CheDo,connection.SoMigration,MoHinh="ASP.NET Core MVC",TuDongSuaDatabase=false});
        app.MapControllerRoute("default","{controller=TrangChu}/{action=DanhSach}/{id?}");await app.RunAsync();
    }
}
public sealed class LocControllerGoc:IApplicationFeatureProvider<ControllerFeature>
{
    public void PopulateFeature(IEnumerable<ApplicationPart> parts,ControllerFeature feature)
    {foreach(var controller in feature.Controllers.Where(x=>x.Namespace!="DAChuyenNganh.Goc.Controllers").ToArray())feature.Controllers.Remove(controller);}
}
public sealed class LocControllerMoRong:IApplicationFeatureProvider<ControllerFeature>
{
    public void PopulateFeature(IEnumerable<ApplicationPart> parts,ControllerFeature feature)
    {foreach(var controller in feature.Controllers.Where(x=>x.Namespace=="DAChuyenNganh.Goc.Controllers").ToArray())feature.Controllers.Remove(controller);}
}
