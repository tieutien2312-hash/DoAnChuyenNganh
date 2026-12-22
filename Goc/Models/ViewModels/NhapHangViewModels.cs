using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Goc.Models.Entities;

namespace DAChuyenNganh.Goc.Models.ViewModels;

public class PhieuNhapFormViewModel
{
    [Required(ErrorMessage = "Hãy mở lại biểu mẫu tiếp nhận vật tư.")]
    public string MaYeuCau { get; set; } = string.Empty;
    public int DonDatHangId { get; set; }
    public string? SoDonDatHang { get; set; }

    [DataType(DataType.Date)]
    public DateTime NgayNhap { get; set; } = DAChuyenNganh.Services.QuyUoc.HomNay;

    [StringLength(500)]
    public string? GhiChu { get; set; }
    [StringLength(150)]
    public string? XacNhanNhaCungCap { get; set; }

    [MinLength(1, ErrorMessage = "Phiếu nhập phải có ít nhất một dòng.")]
    public List<ChiTietPhieuNhapInputViewModel> ChiTiet { get; set; } = [];
}

public class ChiTietPhieuNhapInputViewModel
{
    public int? ChiTietPhieuNhapGocId { get; set; }
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> PhieuHong { get; set; } = [];
    public int ChiTietDonDatHangId { get; set; }
    public string TenVatTu { get; set; } = string.Empty;
    public decimal SoLuongDat { get; set; }
    public decimal SoLuongDaNhan { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Số lượng nhận không hợp lệ.")]
    [DAChuyenNganh.Goc.Models.DoChinhXacThapPhan(3)]
    public decimal SoLuongThucNhan { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Số lượng hỏng không hợp lệ.")]
    [DAChuyenNganh.Goc.Models.DoChinhXacThapPhan(3)]
    public decimal SoLuongHong { get; set; }

    [StringLength(300)]
    public string? TinhTrang { get; set; }
}

public class DanhSachPhieuNhapViewModel
{
    public List<PhieuNhapHang> PhieuNhap { get; set; } = [];
}

public class ChiTietPhieuNhapViewModel
{
    public PhieuNhapHang PhieuNhap { get; set; } = new();
    public List<DAChuyenNganh.Goc.Services.HoSoGiaoBu> HoSoGiaoBu { get; set; } = [];
}
