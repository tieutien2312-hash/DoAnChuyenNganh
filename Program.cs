using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<BaoCaoService>();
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
        if (nguoiDung is not { DangHoatDong: true })
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return;
        }

        await SecurityStampValidator.ValidatePrincipalAsync(context);
    };
});

var app = builder.Build();

await using (var phamVi = app.Services.CreateAsyncScope())
{
    var quanLyVaiTro = phamVi.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var quanLyNguoiDung = phamVi.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();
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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=DanhSach}/{id?}");

app.Run();

public partial class Program;
