using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DAChuyenNganh.Goc.Models.Entities;

public class NguoiDung : IdentityUser
{
    [StringLength(120)]
    public string HoTen { get; set; } = string.Empty;

    public bool DangHoatDong { get; set; } = true;
}

public class BoPhan
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string MaBoPhan { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string TenBoPhan { get; set; } = string.Empty;

    public bool DangHoatDong { get; set; } = true;
}

public class DanhMucVatTu
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string MaDanhMuc { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string TenDanhMuc { get; set; } = string.Empty;

    public bool DangHoatDong { get; set; } = true;

    public ICollection<VatTu> VatTu { get; set; } = new List<VatTu>();
}

public class VatTu
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string MaVatTu { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string TenVatTu { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string DonViTinh { get; set; } = string.Empty;

    [StringLength(500)]
    public string? MoTa { get; set; }

    public int DanhMucVatTuId { get; set; }

    public bool DangHoatDong { get; set; } = true;

    public DanhMucVatTu? DanhMucVatTu { get; set; }
}

public class NhaCungCap
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string MaNhaCungCap { get; set; } = string.Empty;

    [Required, StringLength(180)]
    public string TenNhaCungCap { get; set; } = string.Empty;

    [StringLength(300)]
    public string? DiaChi { get; set; }

    [StringLength(30)]
    public string? SoDienThoai { get; set; }

    [EmailAddress, StringLength(160)]
    public string? Email { get; set; }

    [StringLength(30)]
    public string? MaSoThue { get; set; }

    [StringLength(120)]
    public string? NguoiLienHe { get; set; }

    public bool DangHoatDong { get; set; } = true;
}

public class YeuCauMua
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string SoYeuCau { get; set; } = string.Empty;

    public DateTime NgayTao { get; set; } = DateTime.UtcNow;

    public DateTime NgayCanHang { get; set; }

    public int BoPhanId { get; set; }

    [Required, StringLength(450)]
    public string NguoiTaoId { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string TrangThai { get; set; } = "Nhap";

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public BoPhan? BoPhan { get; set; }
    public ICollection<ChiTietYeuCauMua> ChiTiet { get; set; } = new List<ChiTietYeuCauMua>();
}

public class ChiTietYeuCauMua
{
    public int Id { get; set; }

    public int YeuCauMuaId { get; set; }

    public int VatTuId { get; set; }

    public decimal SoLuong { get; set; }

    [StringLength(300)]
    public string? GhiChu { get; set; }

    public YeuCauMua? YeuCauMua { get; set; }
    public VatTu? VatTu { get; set; }
}

public class LichSuPheDuyetYeuCau
{
    public int Id { get; set; }

    public int YeuCauMuaId { get; set; }

    [Required, StringLength(450)]
    public string NguoiThucHienId { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string HanhDong { get; set; } = string.Empty;

    [StringLength(500)]
    public string? LyDo { get; set; }

    public DateTime ThoiDiem { get; set; } = DateTime.UtcNow;

    public YeuCauMua? YeuCauMua { get; set; }
}

public class BaoGia
{
    public int Id { get; set; }

    [Required, StringLength(40)]
    public string SoBaoGia { get; set; } = string.Empty;

    public int YeuCauMuaId { get; set; }

    public int NhaCungCapId { get; set; }

    public DateTime NgayBaoGia { get; set; }

    public DateTime? NgayHetHan { get; set; }

    public int? ThoiGianGiaoHangNgay { get; set; }

    [StringLength(500)]
    public string? LyDoLuaChon { get; set; }

    public bool DuocChon { get; set; }

    public YeuCauMua? YeuCauMua { get; set; }
    public NhaCungCap? NhaCungCap { get; set; }
    public ICollection<ChiTietBaoGia> ChiTiet { get; set; } = new List<ChiTietBaoGia>();
}

public class ChiTietBaoGia
{
    public int Id { get; set; }

    public int BaoGiaId { get; set; }

    public int VatTuId { get; set; }

    public decimal SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public BaoGia? BaoGia { get; set; }
    public VatTu? VatTu { get; set; }
}

public class DonDatHang
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string SoDonDatHang { get; set; } = string.Empty;

    public int YeuCauMuaId { get; set; }

    public int NhaCungCapId { get; set; }

    public int? BaoGiaId { get; set; }

    public DateTime NgayLap { get; set; } = DateTime.UtcNow;

    [Required, StringLength(30)]
    public string TrangThai { get; set; } = "Nhap";

    public decimal TongTien { get; set; }

    [Required, StringLength(450)]
    public string NguoiTaoId { get; set; } = string.Empty;

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public YeuCauMua? YeuCauMua { get; set; }
    public NhaCungCap? NhaCungCap { get; set; }
    public BaoGia? BaoGia { get; set; }
    public ICollection<ChiTietDonDatHang> ChiTiet { get; set; } = new List<ChiTietDonDatHang>();
}

public class ChiTietDonDatHang
{
    public int Id { get; set; }

    public int DonDatHangId { get; set; }

    public int VatTuId { get; set; }

    public decimal SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public DonDatHang? DonDatHang { get; set; }
    public VatTu? VatTu { get; set; }
}

public class LichSuPheDuyetDonHang
{
    public int Id { get; set; }

    public int DonDatHangId { get; set; }

    [Required, StringLength(450)]
    public string NguoiThucHienId { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string HanhDong { get; set; } = string.Empty;

    [StringLength(500)]
    public string? LyDo { get; set; }

    public DateTime ThoiDiem { get; set; } = DateTime.UtcNow;

    public DonDatHang? DonDatHang { get; set; }
}

public class PhieuNhapHang
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string SoPhieuNhap { get; set; } = string.Empty;

    public int DonDatHangId { get; set; }

    public DateTime NgayNhap { get; set; } = DateTime.UtcNow;

    [Required, StringLength(450)]
    public string NguoiNhanId { get; set; } = string.Empty;

    [StringLength(500)]
    public string? GhiChu { get; set; }

    public DonDatHang? DonDatHang { get; set; }
    public ICollection<ChiTietPhieuNhap> ChiTiet { get; set; } = new List<ChiTietPhieuNhap>();
}

public class ChiTietPhieuNhap
{
    public int Id { get; set; }

    public int PhieuNhapHangId { get; set; }

    public int ChiTietDonDatHangId { get; set; }

    public decimal SoLuongThucNhan { get; set; }

    public decimal SoLuongHong { get; set; }

    [StringLength(300)]
    public string? TinhTrang { get; set; }

    public PhieuNhapHang? PhieuNhapHang { get; set; }
    public ChiTietDonDatHang? ChiTietDonDatHang { get; set; }
}

public class HoaDonMuaHang
{
    public int Id { get; set; }

    [Required, StringLength(40)]
    public string SoHoaDon { get; set; } = string.Empty;

    public int DonDatHangId { get; set; }

    public int NhaCungCapId { get; set; }

    public DateTime NgayHoaDon { get; set; }

    public DateTime HanThanhToan { get; set; }

    public decimal TongTien { get; set; }

    [Required, StringLength(30)]
    public string TrangThai { get; set; } = "ChoDoiChieu";

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public DonDatHang? DonDatHang { get; set; }
    public NhaCungCap? NhaCungCap { get; set; }
    public ICollection<ChiTietHoaDonMuaHang> ChiTiet { get; set; } = new List<ChiTietHoaDonMuaHang>();
}

public class ChiTietHoaDonMuaHang
{
    public int Id { get; set; }

    public int HoaDonMuaHangId { get; set; }

    public int ChiTietDonDatHangId { get; set; }

    public decimal SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public HoaDonMuaHang? HoaDonMuaHang { get; set; }
    public ChiTietDonDatHang? ChiTietDonDatHang { get; set; }
}

public class KetQuaDoiChieu
{
    public int Id { get; set; }

    public int HoaDonMuaHangId { get; set; }

    public DateTime ThoiDiem { get; set; } = DateTime.UtcNow;

    public bool HopLe { get; set; }

    public decimal ChenhLechSoLuong { get; set; }

    public decimal ChenhLechDonGia { get; set; }

    [StringLength(1000)]
    public string? GhiChu { get; set; }

    [StringLength(450)]
    public string? NguoiPheDuyetNgoaiLeId { get; set; }
}

public class CongNoPhaiTra
{
    public int Id { get; set; }

    public int HoaDonMuaHangId { get; set; }

    public int NhaCungCapId { get; set; }

    public decimal TongTienPhaiTra { get; set; }

    public DateTime HanThanhToan { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public HoaDonMuaHang? HoaDonMuaHang { get; set; }
    public NhaCungCap? NhaCungCap { get; set; }
    public ICollection<GiaoDichThanhToan> GiaoDich { get; set; } = new List<GiaoDichThanhToan>();
}

public class GiaoDichThanhToan
{
    public int Id { get; set; }

    public int CongNoPhaiTraId { get; set; }

    public decimal SoTien { get; set; }

    public DateTime NgayThanhToan { get; set; }

    [Required, StringLength(30)]
    public string PhuongThuc { get; set; } = string.Empty;

    [StringLength(80)]
    public string? MaGiaoDich { get; set; }

    [Required, StringLength(450)]
    public string NguoiGhiNhanId { get; set; } = string.Empty;

    [StringLength(500)]
    public string? GhiChu { get; set; }

    public CongNoPhaiTra? CongNoPhaiTra { get; set; }
}

public class LichSuThaoTac
{
    public long Id { get; set; }

    [Required, StringLength(450)]
    public string NguoiDungId { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string NghiepVu { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string HanhDong { get; set; } = string.Empty;

    [StringLength(100)]
    public string? MaChungTu { get; set; }

    [StringLength(1000)]
    public string? ChiTiet { get; set; }

    public DateTime ThoiDiem { get; set; } = DateTime.UtcNow;
}
