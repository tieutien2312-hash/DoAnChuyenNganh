using System.ComponentModel.DataAnnotations;
using Fido2NetLib;

namespace DAChuyenNganh.Goc.Models.ViewModels;

public record DongXacNhan(string TenVatTu, decimal SoLuong, string DonViTinh, decimal? DonGia);
public class XacNhanPheDuyetViewModel
{
    public string Loai { get; set; } = "";
    public int Id { get; set; }
    public string SoChungTu { get; set; } = "";
    public string DoiTuong { get; set; } = "";
    public string? GhiChu { get; set; }
    public string Email { get; set; } = "";
    public bool CoPasskey { get; set; }
    public bool HopThuCucBo { get; set; }
    public decimal? TongTien { get; set; }
    public string DauVanTay { get; set; } = "";
    public List<DongXacNhan> ChiTiet { get; set; } = [];
}
public class BatDauXacThucInput
{
    [Required] public string Loai { get; set; } = "";
    [Range(1,int.MaxValue)] public int Id { get; set; }
}
public class KiemTraOtpInput : BatDauXacThucInput
{
    [Required] public string PhienId { get; set; } = "";
    [Required, RegularExpression("^[0-9]{6}$")] public string Ma { get; set; } = "";
}
public class XacThucMatKhauInput : BatDauXacThucInput
{
    [Required, StringLength(128), DataType(DataType.Password)]
    public string MatKhau { get; set; } = "";
}
public class DangKyThietBiInput
{
    [Required, DataType(DataType.Password)] public string MatKhau { get; set; } = "";
}
public class DangKyKetQuaInput
{
    [Required] public string PhienId { get; set; } = "";
    [Required] public AuthenticatorAttestationRawResponse Credential { get; set; } = null!;
}
public class XacThucKetQuaInput : BatDauXacThucInput
{
    [Required] public string PhienId { get; set; } = "";
    [Required] public AuthenticatorAssertionRawResponse Credential { get; set; } = null!;
}
