using System.ComponentModel.DataAnnotations;

namespace DAChuyenNganh.Models.Entities;

public class BienBanGiaoBu
{
    public int Id { get; set; }
    [Required,StringLength(30)] public string SoBienBan { get; set; } = "";
    public int ChiTietPhieuNhapGocId { get; set; }
    public ChiTietPhieuNhap? ChiTietPhieuNhapGoc { get; set; }
    public decimal SoLuongDuocBu { get; set; }
    [Required,StringLength(500)] public string LyDo { get; set; } = "";
    [Required,StringLength(450)] public string NguoiLapId { get; set; } = "";
    public DateTime ThoiDiem { get; set; } = DateTime.UtcNow;
    [Required,StringLength(30)] public string TrangThai { get; set; } = "DaXacNhan";
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}
