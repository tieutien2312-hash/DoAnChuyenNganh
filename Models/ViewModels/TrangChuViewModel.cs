namespace DAChuyenNganh.Models.ViewModels;

public class TrangChuViewModel
{
    public List<(string Nhan, int SoLuong)> ChiSo { get; } = [];
    public DanhSachYeuCauMuaViewModel? YeuCauGanDay { get; set; }
}
