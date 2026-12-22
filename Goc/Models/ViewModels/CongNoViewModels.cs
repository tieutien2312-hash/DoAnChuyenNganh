using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Goc.Models.Entities;

namespace DAChuyenNganh.Goc.Models.ViewModels;

public class DanhSachCongNoViewModel
{
    public List<CongNoItemViewModel> CongNo { get; set; } = [];
    public decimal TongPhaiTra { get; set; }
    public decimal TongDaThanhToan { get; set; }
    public decimal TongConNo { get; set; }
    public int SoKhoanQuaHan { get; set; }
    public bool ChiXemQuaHan { get; set; }
}

public class CongNoItemViewModel
{
    public CongNoPhaiTra CongNo { get; set; } = new();
    public decimal DaThanhToan { get; set; }
    public decimal ConNo { get; set; }
}

public class ChiTietCongNoViewModel
{
    public CongNoPhaiTra CongNo { get; set; } = new();
    public decimal DaThanhToan { get; set; }
    public decimal ConNo { get; set; }
}

public class GhiNhanThanhToanViewModel
{
    [Required(ErrorMessage = "Phiên ghi nhận đã hết. Hãy mở lại biểu mẫu thanh toán.")]
    public string MaYeuCau { get; set; } = string.Empty;
    public int CongNoPhaiTraId { get; set; }
    public string? SoHoaDon { get; set; }
    public string? TenNhaCungCap { get; set; }
    public decimal ConNo { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999.99", ErrorMessage = "Số tiền phải lớn hơn 0.")]
    [DAChuyenNganh.Goc.Models.DoChinhXacThapPhan(2)]
    public decimal SoTien { get; set; }

    [DataType(DataType.Date)]
    public DateTime NgayThanhToan { get; set; } = DAChuyenNganh.Services.QuyUoc.HomNay;

    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán."), StringLength(30)]
    public string PhuongThuc { get; set; } = string.Empty;

    [StringLength(80)]
    public string? MaGiaoDich { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }
}
