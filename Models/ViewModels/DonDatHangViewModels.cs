using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DAChuyenNganh.Models.ViewModels;

public class DonDatHangFormViewModel
{
    public bool GuiNgay {get;set;}
    public int YeuCauMuaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn báo giá đã được lựa chọn.")]
    public int BaoGiaId { get; set; }

    public string? SoYeuCau { get; set; }
    public List<SelectListItem> BaoGia { get; set; } = [];
}

public class SuaDonViewModel
{
    public int Id {get;set;}
    public string SoDon {get;set;}="";
    [Required] public string PhienBan {get;set;}="";
    [DataType(DataType.Date)] public DateTime NgayDuKienGiao {get;set;}
    [Required(ErrorMessage="Ghi lý do sửa nội dung và lý do đặt thiếu nếu có."),StringLength(500)] public string LyDo {get;set;}="";
    public List<SuaDongDon> Dong {get;set;}=[];
}
public class SuaDongDon
{
    public int Id {get;set;}
    public string Ten {get;set;}="";
    public decimal ToiDa {get;set;}
    public decimal DonGia {get;set;}
    [Range(typeof(decimal),"0.001","999999999")] public decimal SoLuong {get;set;}
}

public class DanhSachDonDatHangViewModel
{
    public List<DonDatHang> DonDatHang { get; set; } = [];
}

public class ChiTietDonDatHangViewModel
{
    public DonDatHang DonDatHang { get; set; } = new();
    public decimal SoLuongDaNhan { get; set; }
    public Dictionary<int, decimal> SoLuongDaNhanTheoDong { get; set; } = [];
    public List<LichSuXuLyViewModel> LichSu { get; set; } = [];
}

public class TuChoiDonDatHangViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lý do từ chối.")]
    [StringLength(500)]
    public string LyDo { get; set; } = string.Empty;
}
