using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Models.Entities;

namespace DAChuyenNganh.Models.ViewModels;

public class HoaDonFormViewModel
{
    public int? Id { get; set; }
    public string? PhienBan { get; set; }
    public int? HoaDonGocId { get; set; }
    [Required(ErrorMessage="Vui lòng nhập tổng tiền NCC kê khai."),Range(typeof(decimal),"0.01","999999999999.99")]
    public decimal? TongTienKeKhai { get; set; }
    public int DonDatHangId { get; set; }
    public string? SoDonDatHang { get; set; }

    [Required, StringLength(40, ErrorMessage = "Số hóa đơn tối đa 40 ký tự.")]
    public string SoHoaDon { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime NgayHoaDon { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime HanThanhToan { get; set; } = DateTime.Today.AddDays(30);

    [MinLength(1, ErrorMessage = "Hóa đơn phải có ít nhất một dòng.")]
    public List<ChiTietHoaDonInputViewModel> ChiTiet { get; set; } = [];
}

public class ChiTietHoaDonInputViewModel
{
    public int ChiTietDonDatHangId { get; set; }
    public string TenVatTu { get; set; } = string.Empty;
    public decimal SoLuongDaNhan { get; set; }

    [Range(typeof(decimal), "0.001", "999999999", ErrorMessage = "Số lượng hóa đơn phải lớn hơn 0.")]
    public decimal SoLuong { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99", ErrorMessage = "Đơn giá không được âm.")]
    public decimal DonGia { get; set; }
}

public class DanhSachHoaDonViewModel
{
    public List<HoaDonMuaHang> HoaDon { get; set; } = [];
}

public class ChiTietHoaDonViewModel
{
    public HoaDonMuaHang HoaDon { get; set; } = new();
    public List<KetQuaDoiChieu> KetQuaDoiChieu { get; set; } = [];
}
