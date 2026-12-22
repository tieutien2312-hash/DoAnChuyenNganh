using System.ComponentModel.DataAnnotations;
using DAChuyenNganh.Goc.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DAChuyenNganh.Goc.Models.ViewModels;

public class YeuCauMuaFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bộ phận.")]
    public int BoPhanId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày cần hàng.")]
    [DataType(DataType.Date)]
    public DateTime NgayCanHang { get; set; } = DAChuyenNganh.Services.QuyUoc.HomNay.AddDays(7);

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [MinLength(1, ErrorMessage = "Yêu cầu cần có ít nhất một vật tư.")]
    public List<ChiTietYeuCauMuaInputViewModel> ChiTiet { get; set; } = [new()];

    public List<SelectListItem> BoPhan { get; set; } = [];
    public List<SelectListItem> VatTu { get; set; } = [];
}

public class ChiTietYeuCauMuaInputViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn vật tư.")]
    public int VatTuId { get; set; }

    [Range(typeof(decimal), "0.001", "999999999", ErrorMessage = "Số lượng phải lớn hơn 0.")]
    [DAChuyenNganh.Goc.Models.DoChinhXacThapPhan(3)]
    public decimal SoLuong { get; set; }
}

public class DanhSachYeuCauMuaViewModel
{
    public List<YeuCauMua> YeuCauMua { get; set; } = [];
}

public class ChiTietYeuCauMuaViewModel
{
    public YeuCauMua YeuCauMua { get; set; } = new();
    public List<LichSuPheDuyetYeuCau> LichSu { get; set; } = [];
    public bool DuocGuiDuyet { get; set; }
    public bool DuocHuy { get; set; }
}

public class TuChoiYeuCauViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lý do từ chối.")]
    [StringLength(500)]
    public string LyDo { get; set; } = string.Empty;
}
