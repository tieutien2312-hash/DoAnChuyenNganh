using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Models.Entities;

namespace DAChuyenNganh.Models.ViewModels;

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
    [Required,StringLength(64)] public string KhoaYeuCau { get; set; } = Guid.NewGuid().ToString("N");
    public int CongNoPhaiTraId { get; set; }
    public string? SoHoaDon { get; set; }
    public string? TenNhaCungCap { get; set; }
    public decimal ConNo { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999.99", ErrorMessage = "Số tiền phải lớn hơn 0.")]
    public decimal SoTien { get; set; }

    [DataType(DataType.Date)]
    public DateTime NgayThanhToan { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán."), StringLength(30)]
    public string PhuongThuc { get; set; } = string.Empty;

    [StringLength(80)]
    public string? MaGiaoDich { get; set; }

    [StringLength(500)]
    public string? GhiChu { get; set; }
}
