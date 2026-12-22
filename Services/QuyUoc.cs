using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Services;

public static class QuyUoc
{
    private static readonly TimeZoneInfo MuiGio = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
    public static DateTime HomNay => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,MuiGio).Date;
    public static DateTime DauNgayUtc(DateTime ngay) => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(ngay.Date, DateTimeKind.Unspecified), MuiGio);
    public static DateTime GioVietNam(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc,DateTimeKind.Utc),MuiGio);
    public static decimal ThanhTien(decimal luong,decimal gia) => decimal.Round(luong*gia,2,MidpointRounding.AwayFromZero);
    public static bool LuongHopLe(decimal luong,string? donVi) => luong>0 && (!new[]{"cái","chiếc","bộ","hộp","bóng"}.Contains(donVi?.Trim().ToLowerInvariant()) || luong==decimal.Truncate(luong));
    public static string So(string loai) => $"{loai}-{HomNay:yyMMdd}-{Guid.NewGuid():N}"[..25];
    public static string Nguoi(ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();
    public static Task KhoaDon(QuanLyThuMuaDbContext db,int id) => db.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM dbo.DonDatHang WITH (UPDLOCK,HOLDLOCK) WHERE Id={id}");
    public static Task KhoaYeuCau(QuanLyThuMuaDbContext db,int id) => db.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM dbo.YeuCauMua WITH (UPDLOCK,HOLDLOCK) WHERE Id={id}");
    public static Task KhoaNo(QuanLyThuMuaDbContext db,int id) => db.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM dbo.CongNoPhaiTra WITH (UPDLOCK,HOLDLOCK) WHERE Id={id}");
    public static LichSuThaoTac NhatKy(string user,string nhom,string hanhDong,string so,string? text=null) => new(){NguoiDungId=user,NghiepVu=nhom,HanhDong=hanhDong,MaChungTu=so,ChiTiet=text,ThoiDiem=DateTime.UtcNow};
}

public sealed class LoiNghiepVu(string message) : Exception(message);

// Chỉ thay thế qua DI trong test; không có công tắc lỗi từ request hoặc cấu hình web.
public class DiemKiemThu
{
    public virtual void SauKhiLuu(string diem) { }
}
