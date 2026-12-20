using System.Net.Mail;

namespace DAChuyenNganh.Services;

public static class EmailPheDuyet
{
    private static readonly HashSet<string> TaiKhoanMau = new(StringComparer.OrdinalIgnoreCase)
    { "admin1@gmail.com", "nhanvien1@gmail.com", "pheduyet1@gmail.com", "thumua1@gmail.com", "kho1@gmail.com", "ketoan1@gmail.com", "quanly1@gmail.com" };

    public static string NguoiNhan(string emailTaiKhoan, IConfiguration config, bool development)
    {
        var email = emailTaiKhoan;
        var taiKhoanThu = config["Email:TaiKhoanThu"];
        var nguoiNhanThu = config["Email:NguoiNhanThu"];
        if (!string.IsNullOrWhiteSpace(nguoiNhanThu))
        {
            if (!development) throw new InvalidOperationException("Địa chỉ nhận thử chỉ được dùng trong Development.");
            if (string.Equals(taiKhoanThu, emailTaiKhoan, StringComparison.OrdinalIgnoreCase)) email = nguoiNhanThu;
        }
        if (!MailAddress.TryCreate(email, out var address) || address.Address != email)
            throw new InvalidOperationException("Địa chỉ nhận email không hợp lệ.");
        if (config["Email:Mode"] != "PickupDirectory" && address.Host.EndsWith(".test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Cần cấu hình địa chỉ nhận email thực tế.");
        if (config["Email:Mode"] != "PickupDirectory" && TaiKhoanMau.Contains(email))
            throw new InvalidOperationException("Chưa cấu hình email nhận thực tế; không gửi tới địa chỉ tài khoản mẫu.");
        return email;
    }

    public static string CheDiaChi(string email)
    {
        var parts = email.Split('@');
        return parts.Length == 2 ? parts[0][..Math.Min(2, parts[0].Length)] + "***@" + parts[1] : "email đã cấu hình";
    }
}
