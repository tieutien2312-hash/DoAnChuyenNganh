namespace DAChuyenNganh.Goc.Models.ViewModels;

public class BaoCaoViewModel
{
    public int? BoPhanId {get;set;}
    public int? NhaCungCapId {get;set;}
    public int? NhomId {get;set;}
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> BoPhan {get;set;}=[];
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> NhaCungCap {get;set;}=[];
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Nhom {get;set;}=[];
    public List<ChiPhiPhanTich> TheoBoPhan {get;set;}=[];
    public List<ChiPhiPhanTich> TheoNhom {get;set;}=[];
    public DateTime TuNgay { get; set; }
    public DateTime DenNgay { get; set; }
    public int SoYeuCau { get; set; }
    public int SoDonDatHang { get; set; }
    public int SoPhieuNhap { get; set; }
    public int SoHoaDonChuaDoiChieu { get; set; }
    public decimal TongCongNo { get; set; }
    public decimal TongDaThanhToan { get; set; }
    public decimal TongConNo { get; set; }
    public decimal CongNoQuaHan { get; set; }
    public decimal TongChiPhi { get; set; }
    public decimal TongThanhToanTrongKy { get; set; }
    public List<BaoCaoTheoThangViewModel> ChiPhiTheoThang { get; set; } = [];
    public List<BaoCaoTheoThangViewModel> ThanhToanTheoThang { get; set; } = [];
    public List<BaoCaoTheoNhaCungCapViewModel> MuaHangTheoNhaCungCap { get; set; } = [];
}

public class BaoCaoTheoThangViewModel
{
    public int Nam { get; set; }
    public int Thang { get; set; }
    public decimal TongTien { get; set; }
}
public record ChiPhiPhanTich(int Id,string Ma,string Ten,decimal SoTien);

public class BaoCaoTheoNhaCungCapViewModel
{
    public int NhaCungCapId { get; set; }
    public string MaNhaCungCap { get; set; } = string.Empty;
    public string TenNhaCungCap { get; set; } = string.Empty;
    public decimal TongTien { get; set; }
}
