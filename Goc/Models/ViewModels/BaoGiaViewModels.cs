using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Goc.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DAChuyenNganh.Goc.Models.ViewModels;

public class BaoGiaFormViewModel
{
    public int YeuCauMuaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhà cung cấp.")]
    public int NhaCungCapId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số báo giá."), StringLength(40)]
    public string SoBaoGia { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime NgayBaoGia { get; set; } = DAChuyenNganh.Services.QuyUoc.HomNay;

    [DataType(DataType.Date)]
    public DateTime? NgayHetHan { get; set; }

    [Range(0, 3650, ErrorMessage = "Thời gian giao không hợp lệ.")]
    public int? ThoiGianGiaoHangNgay { get; set; }

    public List<ChiTietBaoGiaInputViewModel> ChiTiet { get; set; } = [];
    public List<SelectListItem> NhaCungCap { get; set; } = [];
    public string? SoYeuCau { get; set; }
}

public class ChiTietBaoGiaInputViewModel
{
    public int VatTuId { get; set; }
    public string TenVatTu { get; set; } = string.Empty;
    [DAChuyenNganh.Goc.Models.DoChinhXacThapPhan(3)]
    public decimal SoLuong { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99", ErrorMessage = "Đơn giá không được âm.")]
    [DAChuyenNganh.Goc.Models.DoChinhXacThapPhan(2)]
    public decimal DonGia { get; set; }
}

public class SoSanhBaoGiaViewModel
{
    public YeuCauMua YeuCauMua { get; set; } = new();
    public List<BaoGiaSoSanhViewModel> BaoGia { get; set; } = [];
    public bool DaCoDonDatHang { get; set; }
}

public class BaoGiaSoSanhViewModel
{
    public BaoGia BaoGia { get; set; } = new();
    public decimal TongTien { get; set; }
}

public class LuaChonBaoGiaViewModel
{
    public int BaoGiaId { get; set; }

    [Required(ErrorMessage = "Vui lòng ghi rõ lý do lựa chọn.")]
    [StringLength(500)]
    public string LyDoLuaChon { get; set; } = string.Empty;
}
