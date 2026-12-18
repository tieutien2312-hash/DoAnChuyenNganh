using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Models.Entities;

namespace DAChuyenNganh.Models.ViewModels;

public class PhieuNhapFormViewModel
{
    public int? BienBanGiaoBuId { get; set; }
    [Required,StringLength(64)] public string KhoaYeuCau { get; set; } = Guid.NewGuid().ToString("N");
    [StringLength(80)] public string? SoPhieuGiaoNcc { get; set; }
    public int DonDatHangId { get; set; }
    public string? SoDonDatHang { get; set; }

    [DataType(DataType.Date)]
    public DateTime NgayNhap { get; set; } = DateTime.Today;

    [MinLength(1, ErrorMessage = "Phiếu nhập phải có ít nhất một dòng.")]
    public List<ChiTietPhieuNhapInputViewModel> ChiTiet { get; set; } = [];
}

public class ChiTietPhieuNhapInputViewModel
{
    public int ChiTietDonDatHangId { get; set; }
    public string TenVatTu { get; set; } = string.Empty;
    public decimal SoLuongDat { get; set; }
    public decimal SoLuongDaNhan { get; set; }
    public decimal SoLuongTot { get; set; }
    public decimal SoLuongConThieu { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Số lượng nhận không hợp lệ.")]
    public decimal SoLuongThucNhan { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Số lượng hỏng không hợp lệ.")]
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
}
