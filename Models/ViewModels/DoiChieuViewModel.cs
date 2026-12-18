using DAChuyenNganh.Models.Entities;
namespace DAChuyenNganh.Models.ViewModels;
public record DongDoiChieu(int Id,string Ten,string DonVi,decimal Dat,decimal Tot,decimal DaDung,decimal HoaDon,decimal GiaDat,decimal GiaHoaDon)
{
    public decimal KhaDung=>Math.Max(0,Math.Min(Dat,Tot)-DaDung);
    public decimal Vuot=>Math.Max(0,HoaDon-KhaDung);
    public bool HopLe=>DAChuyenNganh.Services.QuyUoc.LuongHopLe(HoaDon,DonVi) && Vuot==0 && GiaDat==GiaHoaDon;
}
public class DoiChieuViewModel
{
    public HoaDonMuaHang HoaDon {get;set;}=new();
    public List<DongDoiChieu> Dong {get;set;}=[];
    public List<PhieuNhapHang> PhieuNhan {get;set;}=[];
    public List<KetQuaDoiChieu> LichSu {get;set;}=[];
    public bool NguonHopLe {get;set;}
    public decimal TongTinh=>Dong.Sum(x=>DAChuyenNganh.Services.QuyUoc.ThanhTien(x.HoaDon,x.GiaHoaDon));
    public bool HopLe=>NguonHopLe && Dong.Count>0 && Dong.All(x=>x.HopLe) && TongTinh==HoaDon.TongTien;
}
