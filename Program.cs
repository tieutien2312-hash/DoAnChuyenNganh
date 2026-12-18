using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Fido2NetLib;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options=>options.Filters.Add<BoLocLoi>());
builder.Services.AddScoped<BaoCaoService>();
builder.Services.AddScoped<DieuHanhService>();
builder.Services.AddScoped<NhapHangService>();
builder.Services.AddScoped<DoiChieuService>();
builder.Services.AddSingleton<DiemKiemThu>();
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.IdleTimeout = TimeSpan.FromMinutes(20);
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<PhienXacThucStore>();
builder.Services.AddScoped<ChungTuXacThucService>();
builder.Services.AddScoped<IGuiMaXacThuc, GuiMaXacThuc>();
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddFido2(options =>
{
    options.ServerDomain = builder.Configuration["Passkey:Domain"] ?? "localhost";
    options.ServerName = "Quản lý thu mua khách sạn";
    options.Origins = builder.Configuration.GetSection("Passkey:Origins").Get<HashSet<string>>()
        ?? ["http://localhost:5176", "https://localhost:7171"];
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("xac-thuc", context => RateLimitPartition.GetFixedWindowLimiter(
        context.User.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit=builder.Configuration.GetValue("XacThuc:RequestsPerMinute",60),
            Window=TimeSpan.FromMinutes(1),QueueLimit=0
        }));
});
builder.Services.AddDbContext<QuanLyThuMuaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("KetNoiMacDinh")));
builder.Services
    .AddIdentity<NguoiDung, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 10;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<QuanLyThuMuaDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/TaiKhoan/DangNhap";
    options.AccessDeniedPath = "/TaiKhoan/TuChoi";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Events.OnValidatePrincipal = async context =>
    {
        var quanLyDangNhap = context.HttpContext.RequestServices.GetRequiredService<SignInManager<NguoiDung>>();
        var nguoiDung = await quanLyDangNhap.ValidateSecurityStampAsync(context.Principal);
        if (nguoiDung is not { DangHoatDong: true } || await quanLyDangNhap.UserManager.IsLockedOutAsync(nguoiDung))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return;
        }

        await SecurityStampValidator.ValidatePrincipalAsync(context);
    };
});

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    await using var phamVi = app.Services.CreateAsyncScope();
    var quanLyVaiTro = phamVi.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var quanLyNguoiDung = phamVi.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
    if (builder.Configuration.GetValue<bool>("tao-du-lieu-kiem-thu"))
    {
        if (!app.Environment.IsDevelopment()) throw new InvalidOperationException("Chỉ tạo dữ liệu kiểm thử trong Development.");
        var db = phamVi.ServiceProvider.GetRequiredService<QuanLyThuMuaDbContext>();
        DuLieuKiemThu.KiemTraCoSoDuLieu(db);
        await db.Database.MigrateAsync();
        var matKhauDemo=app.Configuration["Demo:MatKhau"];
        if(string.IsNullOrWhiteSpace(matKhauDemo)) throw new InvalidOperationException("Hãy đặt Demo:MatKhau trong User Secrets hoặc biến môi trường trước khi tạo dữ liệu demo.");
        await DuLieuKiemThu.TaoAsync(db,quanLyNguoiDung,quanLyVaiTro,matKhauDemo);
        if(builder.Configuration.GetValue<bool>("demo-tien-quy"))await DuLieuTienQuy.TaoAsync(db);
        Console.WriteLine("Đã tạo dữ liệu kiểm thử. Xem hướng dẫn và kịch bản tại README.md và docs/Demo.md.");
        return;
    }
    await KhoiTaoDuLieu.TaoVaiTroAsync(quanLyVaiTro);
    await KhoiTaoDuLieu.TaoQuanTriNeuCauHinhAsync(quanLyNguoiDung, app.Configuration);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=DanhSach}/{id?}");

app.Run();

public partial class Program;
