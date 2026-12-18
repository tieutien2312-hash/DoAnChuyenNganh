using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Models.Entities;

namespace DAChuyenNganh.Models.ViewModels;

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
    public List<NguoiDungVaiTroViewModel> NguoiDung { get; set; } = [];
}

public class CapNhatTaiKhoanViewModel
{
    public int? BoPhanId {get;set;}
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> BoPhan {get;set;}=[];
    [Required]
    public string PhienBan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ tên."), StringLength(120)]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn ít nhất một vai trò.")]
    [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất một vai trò.")]
    public string[] VaiTro { get; set; } = [];

    public bool DangHoatDong { get; set; }
}

public class NguoiDungVaiTroViewModel
{
    public NguoiDung NguoiDung { get; set; } = new();
    public List<string> VaiTro { get; set; } = [];
}
