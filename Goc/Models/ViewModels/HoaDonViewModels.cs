using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Goc.Models.Entities;

namespace DAChuyenNganh.Goc.Models.ViewModels;

public class HoaDonFormViewModel
{
    public int? HoaDonGocId { get; set; }
    public bool LaThayThe { get; set; }
    public string? RowVersion { get; set; }
    [StringLength(300)]
    public string? LyDo { get; set; }
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    [DAChuyenNganh.Goc.Models.DoChinhXacThapPhan(2)]
    public decimal? TongTienKeKhai { get; set; }
    public int DonDatHangId { get; set; }
    public string? SoDonDatHang { get; set; }

    [Required, StringLength(40, ErrorMessage = "Số hóa đơn tối đa 40 ký tự.")]
    public string SoHoaDon { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime NgayHoaDon { get; set; } = DAChuyenNganh.Services.QuyUoc.HomNay;

    [DataType(DataType.Date)]
    public DateTime HanThanhToan { get; set; } = DAChuyenNganh.Services.QuyUoc.HomNay.AddDays(30);

    [MinLength(1, ErrorMessage = "Hóa đơn phải có ít nhất một dòng.")]
    public List<ChiTietHoaDonInputViewModel> ChiTiet { get; set; } = [];
}

public class ChiTietHoaDonInputViewModel
{
    public int ChiTietDonDatHangId { get; set; }
    public string TenVatTu { get; set; } = string.Empty;
    public decimal SoLuongDaNhan { get; set; }

    [Range(typeof(decimal), "0.001", "999999999", ErrorMessage = "Số lượng hóa đơn phải lớn hơn 0.")]
    [DAChuyenNganh.Goc.Models.DoChinhXacThapPhan(3)]
    public decimal SoLuong { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99", ErrorMessage = "Đơn giá không được âm.")]
    [DAChuyenNganh.Goc.Models.DoChinhXacThapPhan(2)]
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
    public bool ChoPhepDieuChinh { get; set; }
    public List<LichSuThaoTac> LichSu { get; set; } = [];
    public Dictionary<string, string> TenNguoiDung { get; set; } = [];
}

public class HuyHoaDonViewModel
{
    [Required, StringLength(300)]
    public string LyDo { get; set; } = string.Empty;
    [Required]
    public string RowVersion { get; set; } = string.Empty;
}
