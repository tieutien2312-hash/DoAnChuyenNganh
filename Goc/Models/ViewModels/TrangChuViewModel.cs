namespace DAChuyenNganh.Goc.Models.ViewModels;

public class TrangChuViewModel
{
    public int SoVatTu { get; set; }
    public int SoNhaCungCap { get; set; }
    public int SoYeuCauChoDuyet { get; set; }
    public int SoHoaDonChoDoiChieu { get; set; }
    public int SoDonChoDuyet { get; set; }
    public int SoDonChoNhan { get; set; }
    public BaoCaoViewModel? TaiChinh { get; set; }
    public List<DAChuyenNganh.Goc.Models.Entities.YeuCauMua> YeuCauGanDay { get; set; } = [];
    public List<DAChuyenNganh.Goc.Models.Entities.DonDatHang> DonGanDay { get; set; } = [];
}
