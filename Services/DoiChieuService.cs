using System.Text.Json;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.Services;

public class DoiChieuService(QuanLyThuMuaDbContext db,DiemKiemThu suCo)
{
    public async Task<DoiChieuViewModel?> XemAsync(int id)
    {
        var hd=await db.HoaDonMuaHang.AsNoTracking().Include(x=>x.NhaCungCap).Include(x=>x.DonDatHang).ThenInclude(x=>x!.ChiTiet).ThenInclude(x=>x.VatTu).Include(x=>x.ChiTiet).SingleOrDefaultAsync(x=>x.Id==id);
        if(hd is null)return null;
        var don=hd.DonDatHang!;
        var received=await db.ChiTietPhieuNhap.AsNoTracking().Where(x=>x.ChiTietDonDatHang!.DonDatHangId==don.Id).GroupBy(x=>x.ChiTietDonDatHangId).Select(g=>new{Id=g.Key,Tot=g.Sum(x=>x.SoLuongThucNhan-x.SoLuongHong)}).ToDictionaryAsync(x=>x.Id,x=>x.Tot);
        var used=await db.ChiTietHoaDonMuaHang.AsNoTracking().Where(x=>x.HoaDonMuaHangId!=id && x.HoaDonMuaHang!.TrangThai=="HopLe" && x.ChiTietDonDatHang!.DonDatHangId==don.Id).GroupBy(x=>x.ChiTietDonDatHangId).Select(g=>new{Id=g.Key,Luong=g.Sum(x=>x.SoLuong)}).ToDictionaryAsync(x=>x.Id,x=>x.Luong);
        return new DoiChieuViewModel {HoaDon=hd,NguonHopLe=hd.NhaCungCapId==don.NhaCungCapId && don.TrangThai is "DaPheDuyet" or "DaGiaoMotPhan" or "DaGiaoDu",
            Dong=hd.ChiTiet.Select(x=>{var d=don.ChiTiet.SingleOrDefault(y=>y.Id==x.ChiTietDonDatHangId);return new DongDoiChieu(x.ChiTietDonDatHangId,d?.VatTu?.TenVatTu??"Dòng không thuộc đơn",d?.VatTu?.DonViTinh??"",d?.SoLuong??0,received.GetValueOrDefault(x.ChiTietDonDatHangId),used.GetValueOrDefault(x.ChiTietDonDatHangId),x.SoLuong,d?.DonGia??-1,x.DonGia);}).ToList(),
            PhieuNhan=await db.PhieuNhapHang.AsNoTracking().Where(x=>x.DonDatHangId==don.Id).OrderBy(x=>x.Id).ToListAsync(),
            LichSu=await db.KetQuaDoiChieu.AsNoTracking().Where(x=>x.HoaDonMuaHangId==id).OrderByDescending(x=>x.ThoiDiem).ThenByDescending(x=>x.Id).ToListAsync()};
    }
    public async Task<bool> XacNhanAsync(int id,string user)
    {
        var order=await db.HoaDonMuaHang.Where(x=>x.Id==id).Select(x=>(int?)x.DonDatHangId).SingleOrDefaultAsync()??throw new LoiNghiepVu("Không tìm thấy hóa đơn.");
        await using var tx=await db.Database.BeginTransactionAsync();await QuyUoc.KhoaDon(db,order);
        var hd=await db.HoaDonMuaHang.SingleAsync(x=>x.Id==id);
        if(hd.TrangThai is "HopLe" or "Huy" || await db.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==id)) throw new LoiNghiepVu("Hóa đơn đã chốt hoặc hủy, không đối chiếu lại.");
        var m=(await XemAsync(id))!;
        var notes=m.HopLe?"Đơn đặt hàng, hàng tốt và hóa đơn khớp.":string.Join(" ",m.Dong.Where(x=>!x.HopLe).Select(x=>$"{x.Ten}: còn {x.KhaDung:N3} {x.DonVi} đủ điều kiện; hóa đơn {x.HoaDon:N3}, vượt {x.Vuot:N3}; giá {(x.GiaDat==x.GiaHoaDon?"khớp":"không khớp")}."));
        if(m.TongTinh!=hd.TongTien)notes+=" Tổng kê khai khác tổng các dòng đã làm tròn.";
        if(!m.NguonHopLe)notes+=" Nguồn đơn hoặc nhà cung cấp không hợp lệ.";
        db.KetQuaDoiChieu.Add(new KetQuaDoiChieu {HoaDonMuaHangId=id,HopLe=m.HopLe,NguoiThucHienId=user,ThoiDiem=DateTime.UtcNow,ChenhLechSoLuong=m.Dong.Sum(x=>x.Vuot),ChenhLechDonGia=m.Dong.Sum(x=>(x.GiaHoaDon-x.GiaDat)*x.HoaDon),GhiChu=notes[..Math.Min(1000,notes.Length)],ChiTietJson=JsonSerializer.Serialize(new {m.Dong,m.TongTinh,KeKhai=hd.TongTien,PhienBan=Convert.ToBase64String(hd.RowVersion)})});
        hd.TrangThai=m.HopLe?"HopLe":"KhongHopLe";
        if(m.HopLe)db.CongNoPhaiTra.Add(new CongNoPhaiTra {HoaDonMuaHangId=id,NhaCungCapId=hd.NhaCungCapId,TongTienPhaiTra=hd.TongTien,HanThanhToan=hd.HanThanhToan});
        await db.SaveChangesAsync();suCo.SauKhiLuu("SauTaoCongNo");
        db.LichSuThaoTac.Add(QuyUoc.NhatKy(user,"DoiChieu",m.HopLe?"DoiChieuHopLe":"DoiChieuKhongHopLe",hd.SoHoaDon,notes[..Math.Min(1000,notes.Length)]));
        await db.SaveChangesAsync();await tx.CommitAsync();return m.HopLe;
    }
}
