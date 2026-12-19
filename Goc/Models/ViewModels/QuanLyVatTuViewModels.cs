using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Goc.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DAChuyenNganh.Goc.Models.ViewModels;

public class VatTuFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã vật tư."), StringLength(30)]
    public string MaVatTu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên vật tư."), StringLength(160)]
    public string TenVatTu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập đơn vị tính."), StringLength(30)]
    public string DonViTinh { get; set; } = string.Empty;

    [StringLength(500)]
    public string? MoTa { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    public int DanhMucVatTuId { get; set; }

    public List<SelectListItem> DanhMuc { get; set; } = [];
}

public class DanhSachVatTuViewModel
{
    public List<VatTu> VatTu { get; set; } = [];
    public List<SelectListItem> DanhMuc { get; set; } = [];
    public string? TimKiem { get; set; }
    public int? DanhMucVatTuId { get; set; }
    public int Trang { get; set; }
    public int TongSoTrang { get; set; }
}

public class NhaCungCapFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã nhà cung cấp."), StringLength(30)]
    public string MaNhaCungCap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên nhà cung cấp."), StringLength(180)]
    public string TenNhaCungCap { get; set; } = string.Empty;

    [StringLength(300)]
    public string? DiaChi { get; set; }

    [Phone(ErrorMessage = "Số điện thoại không hợp lệ."), StringLength(30)]
    public string? SoDienThoai { get; set; }

    [EmailAddress(ErrorMessage = "Email không hợp lệ."), StringLength(160)]
    public string? Email { get; set; }

    [StringLength(30)]
    public string? MaSoThue { get; set; }

    [StringLength(120)]
    public string? NguoiLienHe { get; set; }
}

public class DanhSachNhaCungCapViewModel
{
    public List<NhaCungCap> NhaCungCap { get; set; } = [];
    public string? TimKiem { get; set; }
    public int Trang { get; set; }
    public int TongSoTrang { get; set; }
}

public class ChiTietNhaCungCapViewModel
{
    public NhaCungCap NhaCungCap { get; set; } = new();
    public int SoDonDatHang { get; set; }
    public int SoHoaDon { get; set; }
    public decimal TongCongNo { get; set; }
}

public class DanhMucVatTuViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã danh mục."), StringLength(30)]
    public string MaDanhMuc { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục."), StringLength(120)]
    public string TenDanhMuc { get; set; } = string.Empty;

    public List<DanhMucVatTu> DanhMuc { get; set; } = [];
}

public class BoPhanViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã bộ phận."), StringLength(30)]
    public string MaBoPhan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên bộ phận."), StringLength(120)]
    public string TenBoPhan { get; set; } = string.Empty;

    public List<BoPhan> BoPhan { get; set; } = [];
}
