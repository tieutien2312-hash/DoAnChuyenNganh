using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;

namespace DAChuyenNganh.Services;

public record NguCanhXacThuc(string NguoiDungId, string Phien, string SecurityStamp, string DauVanTayChungTu);

public sealed class PhienXacThuc
{
    internal object Sync { get; } = new();
    public required string Id { get; init; }
    public required NguCanhXacThuc NguCanh { get; init; }
    public required string Loai { get; init; }
    public required DateTimeOffset HetHan { get; set; }
    public required string DuLieu { get; init; }
    internal byte[]? MaBamOtp { get; init; }
    internal int SoLanSai { get; set; }
    internal bool DangKiemTra { get; set; }
    internal bool DaXacThuc { get; set; }
    internal bool DaDung { get; set; }
}

public sealed class PhienXacThucStore(IMemoryCache cache, TimeProvider clock)
{
    private readonly ConcurrentDictionary<string,GioiHanEmail> _gioiHan = new();
    public PhienXacThuc Tao(NguCanhXacThuc nguCanh, string loai, string duLieu, string? otp = null)
    {
        var id = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var phien = new PhienXacThuc
        {
            Id = id, NguCanh = nguCanh, Loai = loai, DuLieu = duLieu,
            HetHan = clock.GetUtcNow().AddMinutes(5),
            MaBamOtp = otp is null ? null : SHA256.HashData(Encoding.UTF8.GetBytes(id + ":" + otp))
        };
        cache.Set("xac-thuc:" + id, phien, TimeSpan.FromMinutes(8));
        cache.Set(KhoaMoiNhat(nguCanh), id, TimeSpan.FromMinutes(8));
        return phien;
    }

    public bool ChoPhepGuiEmail(string userId)
    {
        // One user can request at most three emails per five-minute window.
        var gate = _gioiHan.GetOrAdd(userId, _ => new GioiHanEmail());
        lock (gate)
        {
            var now = clock.GetUtcNow();
            if (now - gate.BatDau >= TimeSpan.FromMinutes(5)) { gate.BatDau = now; gate.SoLan = 0; }
            if (gate.SoLan >= 3 || now - gate.LanCuoi < TimeSpan.FromSeconds(30)) return false;
            gate.SoLan++; gate.LanCuoi = now;
            return true;
        }
    }

    // Chỉ gọi sau khi Identity kiểm tra đúng mật khẩu của tài khoản đang đăng nhập.
    // Giữ cùng ràng buộc người dùng, phiên, security stamp và phiên bản chứng từ.
    public PhienXacThuc TaoSauKhiKiemTraMatKhau(NguCanhXacThuc context)
    {
        var phien = Tao(context, "MatKhau", "");
        lock (phien.Sync)
        {
            phien.DaXacThuc = true;
            phien.HetHan = clock.GetUtcNow().AddMinutes(2);
        }
        return phien;
    }

    public bool KiemTraOtp(string id, NguCanhXacThuc context, string otp)
    {
        var p = Lay(id);
        if (p is null) return false;
        lock (p.Sync)
        {
            if (!HopLe(p, context) || p.Loai != "Email" || p.SoLanSai >= 5 || p.DaXacThuc) return false;
            p.SoLanSai++;
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(id + ":" + otp));
            if (p.MaBamOtp is null || !CryptographicOperations.FixedTimeEquals(hash, p.MaBamOtp)) return false;
            p.DaXacThuc = true;
            p.HetHan = clock.GetUtcNow().AddMinutes(2);
            return true;
        }
    }

    public PhienXacThuc? BatDauKiemTra(string id, NguCanhXacThuc context, string loai)
    {
        var p = Lay(id);
        if (p is null) return null;
        lock (p.Sync)
        {
            if (!HopLe(p, context) || p.Loai != loai || p.DangKiemTra || p.DaXacThuc) return null;
            p.DangKiemTra = true; // Prevent concurrent assertion/re-registration replay.
            return p;
        }
    }

    public bool XacNhanPasskey(PhienXacThuc p)
    {
        lock (p.Sync)
        {
            if (!HopLe(p, p.NguCanh) || !p.DangKiemTra || p.DaXacThuc || p.Loai != "Passkey") return false;
            p.DaXacThuc = true;
            p.HetHan = clock.GetUtcNow().AddMinutes(2);
            return true;
        }
    }

    public string? DungMotLan(string id, NguCanhXacThuc context)
    {
        var p = Lay(id);
        if (p is null) return null;
        lock (p.Sync)
        {
            if (!HopLe(p, context) || !p.DaXacThuc || p.Loai is not ("Email" or "Passkey" or "MatKhau")) return null;
            p.DaDung = true;
            return p.Loai;
        }
    }

    private PhienXacThuc? Lay(string? id) => string.IsNullOrEmpty(id) ? null : cache.Get<PhienXacThuc>("xac-thuc:" + id);
    private bool HopLe(PhienXacThuc p, NguCanhXacThuc context) =>
        !p.DaDung && p.HetHan > clock.GetUtcNow() && p.NguCanh == context
        && cache.Get<string>(KhoaMoiNhat(context)) == p.Id;
    private static string KhoaMoiNhat(NguCanhXacThuc ctx) => "xac-thuc-moi:" +
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(System.Text.Json.JsonSerializer.Serialize(ctx))));

    private sealed class GioiHanEmail
    {
        public DateTimeOffset BatDau = DateTimeOffset.MinValue;
        public DateTimeOffset LanCuoi = DateTimeOffset.MinValue;
        public int SoLan;
    }
}
