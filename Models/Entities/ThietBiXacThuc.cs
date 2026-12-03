using System.ComponentModel.DataAnnotations;

namespace DAChuyenNganh.Models.Entities;

// WebAuthn stores public credentials only. Biometric samples never reach the server.
public class ThietBiXacThuc
{
    public int Id { get; set; }
    [Required, StringLength(450)] public string NguoiDungId { get; set; } = "";
    [Required, StringLength(1400)] public string MaKhoa { get; set; } = "";
    [Required] public byte[] KhoaCongKhai { get; set; } = [];
    public long BoDem { get; set; }
    public DateTime NgayDangKy { get; set; } = DateTime.UtcNow;
    [Timestamp] public byte[] RowVersion { get; set; } = [];
    public NguoiDung? NguoiDung { get; set; }
}
