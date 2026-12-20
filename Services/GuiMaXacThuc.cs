using System.Net;
using System.Net.Mail;

namespace DAChuyenNganh.Services;

public interface IGuiMaXacThuc
{
    Task GuiAsync(string email, string soChungTu, string ma, CancellationToken cancellationToken = default);
}

public sealed class GuiMaXacThuc(IConfiguration config, IWebHostEnvironment env) : IGuiMaXacThuc
{
    public async Task GuiAsync(string email, string soChungTu, string ma, CancellationToken cancellationToken = default)
    {
        var section = config.GetSection("Email");
        var mode = section["Mode"] ?? "Smtp";
        if (mode is not ("Smtp" or "PickupDirectory")) throw new InvalidOperationException("Chế độ gửi email không hợp lệ.");
        if (mode == "PickupDirectory" && !env.IsDevelopment()) throw new InvalidOperationException("Hộp thư cục bộ chỉ dùng trong Development.");
        var from = section["From"];
        if (string.IsNullOrWhiteSpace(from)) throw new InvalidOperationException("Chưa cấu hình địa chỉ email gửi mã xác thực.");
        using var message = new MailMessage(from, email)
        {
            Subject = "Xác thực phê duyệt " + soChungTu,
            Body = $"Mã xác thực phê duyệt chứng từ {soChungTu}: {ma}\nMã có hiệu lực 5 phút. Không chia sẻ mã với người khác.",
            BodyEncoding = System.Text.Encoding.UTF8,
            SubjectEncoding = System.Text.Encoding.UTF8
        };
        using var smtp = new SmtpClient();
        if (mode == "PickupDirectory")
        {
            // Explicit local development delivery. Never served by the web application.
            var folder = Path.GetFullPath(section["PickupDirectory"] ?? Path.Combine(env.ContentRootPath, ".local", "mail"));
            if (folder.StartsWith(Path.GetFullPath(env.WebRootPath), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Không được lưu email trong thư mục công khai.");
            Directory.CreateDirectory(folder);
            smtp.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
            smtp.PickupDirectoryLocation = folder;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(section["Host"]) || string.IsNullOrWhiteSpace(section["Password"]))
                throw new InvalidOperationException("Chưa cấu hình SMTP. Vui lòng liên hệ người quản trị.");
            smtp.Host = section["Host"]!;
            smtp.Port = section.GetValue("Port", 587);
            smtp.EnableSsl = true;
            smtp.Credentials = new NetworkCredential(section["Username"], section["Password"]);
            smtp.Timeout = 15000;
        }
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        await smtp.SendMailAsync(message, timeout.Token);
    }
}
