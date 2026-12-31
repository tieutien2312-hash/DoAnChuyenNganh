using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Goc.Models.Entities;

namespace DAChuyenNganh.Goc.Models.ViewModels;

public class TaoTaiKhoanViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên."), StringLength(120)]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu."), DataType(DataType.Password)]
    public string MatKhau { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
    public string VaiTro { get; set; } = string.Empty;

    public IReadOnlyDictionary<string, string> DanhSachVaiTro { get; set; } =
        new Dictionary<string, string>();
}

public class QuanLyTaiKhoanViewModel
{
    public string? TaiKhoanHienTaiId { get; set; }
    public List<NguoiDungVaiTroViewModel> NguoiDung { get; set; } = [];
}

public class TrangThaiTaiKhoanViewModel
{
    public string Id { get; set; } = string.Empty;
    public string? HoTen { get; set; }
    public string? Email { get; set; }
    [Required]
    public string PhienBan { get; set; } = string.Empty;
    [Required]
    public bool? KichHoat { get; set; }
}

public class NguoiDungVaiTroViewModel
{
    public NguoiDung NguoiDung { get; set; } = new();
    public List<string> VaiTro { get; set; } = [];
}
