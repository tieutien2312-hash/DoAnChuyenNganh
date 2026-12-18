using DAChuyenNganh.Data;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.Services;
public class DieuHanhService(QuanLyThuMuaDbContext db,BaoCaoService baoCao)
{
    public async Task<DieuHanhViewModel> LayAsync(DateTime from,DateTime to) {
        var today=QuyUoc.HomNay;
        var orders=await db.DonDatHang.AsNoTracking().Include(x=>x.NhaCungCap).Include(x=>x.ChiTiet).ThenInclude(x=>x.VatTu).Where(x=>x.TrangThai=="DaPheDuyet" || x.TrangThai=="DaGiaoMotPhan").OrderBy(x=>x.NgayDuKienGiao).ThenBy(x=>x.Id).Take(50).ToListAsync();
        var ids=orders.Select(x=>x.Id).ToList();
        var goods=await db.ChiTietPhieuNhap.AsNoTracking().Where(x=>ids.Contains(x.ChiTietDonDatHang!.DonDatHangId)).GroupBy(x=>x.ChiTietDonDatHangId).Select(g=>new{Id=g.Key,Luong=g.Sum(x=>x.SoLuongThucNhan-x.SoLuongHong)}).ToDictionaryAsync(x=>x.Id,x=>x.Luong);
        var rows=orders.Select(x=>{
            var enough=x.ChiTiet.Count(l=>goods.GetValueOrDefault(l.Id)>=l.SoLuong);var one=x.ChiTiet.Select(l=>l.VatTu!.DonViTinh).Distinct().Count()==1;
            var good=x.ChiTiet.Sum(l=>Math.Min(l.SoLuong,goods.GetValueOrDefault(l.Id)));var total=x.ChiTiet.Sum(l=>l.SoLuong);
            var progress=one?$"{good:#,0.###}/{total:#,0.###} {x.ChiTiet.First().VatTu!.DonViTinh}":$"{enough}/{x.ChiTiet.Count} dòng đủ";
            return new DonTheoDoi(x.Id,x.SoDonDatHang,$"{x.NhaCungCap!.MaNhaCungCap} · {x.NhaCungCap.TenNhaCungCap}",x.NgayDuKienGiao,progress,one && total>0?good/total:x.ChiTiet.Count>0?(decimal)enough/x.ChiTiet.Count:0,x.NgayDuKienGiao<today?"Trễ hẹn": "Chờ đủ hàng tốt");
        }).ToList();
        var no= db.CongNoPhaiTra.Where(x=>x.TongTienPhaiTra>(x.GiaoDich.Sum(y=>(decimal?)y.SoTien)??0));
        return new DieuHanhViewModel {BaoCao=await baoCao.LayBaoCaoAsync(from,to),Don=rows,
            DonTre=await db.DonDatHang.CountAsync(x=>(x.TrangThai=="DaPheDuyet" || x.TrangThai=="DaGiaoMotPhan") && x.NgayDuKienGiao<today),
            Viec=[new("Hóa đơn sai lệch",await db.HoaDonMuaHang.CountAsync(x=>x.TrangThai=="KhongHopLe"),"/HoaDonMuaHang?trangThai=KhongHopLe",true),new("Khoản nợ quá hạn",await no.CountAsync(x=>x.HanThanhToan<today),"/CongNo?quaHan=true",true),new("Đơn còn thiếu hàng tốt",await db.DonDatHang.CountAsync(x=>x.TrangThai=="DaGiaoMotPhan"),"/DonDatHang?trangThai=DaGiaoMotPhan"),new("Nợ đến hạn trong 7 ngày",await no.CountAsync(x=>x.HanThanhToan>=today && x.HanThanhToan<=today.AddDays(7)),"/CongNo?sapHan=true")]
        };
    }
}
