using DAChuyenNganh.Data;
using DAChuyenNganh.Models.ViewModels;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.Controllers;

[Authorize(Roles="QuanTriVien,NhanVienKho,KeToan,QuanLyKhachSan,NhanVienThuMua")]
public class NhapHangController(QuanLyThuMuaDbContext db,NhapHangService service) : Controller
{
    [HttpGet] public async Task<IActionResult> DanhSach(string? tuKhoa=null,DateTime? tuNgay=null,DateTime? denNgay=null) {
        var q=db.PhieuNhapHang.AsNoTracking().Include(x=>x.DonDatHang).AsQueryable();if(!string.IsNullOrWhiteSpace(tuKhoa))q=q.Where(x=>x.SoPhieuNhap.Contains(tuKhoa)||x.DonDatHang!.SoDonDatHang.Contains(tuKhoa));if(tuNgay.HasValue)q=q.Where(x=>x.NgayNhap>=tuNgay.Value.Date);if(denNgay.HasValue&&denNgay.Value.Date<DateTime.MaxValue.Date){var end=denNgay.Value.Date.AddDays(1);q=q.Where(x=>x.NgayNhap<end);}
        return View(new DanhSachPhieuNhapViewModel {PhieuNhap=await q.OrderByDescending(x=>x.NgayNhap).ThenByDescending(x=>x.Id).TrangAsync(this)});
    }
    [HttpGet,Authorize(Roles=VaiTroHeThong.NhanVienKho)]
    public async Task<IActionResult> ThemMoi(int donDatHangId,int? bienBanGiaoBuId=null) {
        var m=await NapAsync(new(){DonDatHangId=donDatHangId,BienBanGiaoBuId=bienBanGiaoBuId});return m is null?NotFound():View(m);
    }
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles=VaiTroHeThong.NhanVienKho)]
    public async Task<IActionResult> ThemMoi(PhieuNhapFormViewModel m) {
        if(ModelState.IsValid) try {
            var id=await service.NhanAsync(m,QuyUoc.Nguoi(User));TempData["ThongBao"]="Đã ghi nhận phiếu nhận và cập nhật tiến độ hàng tốt.";return RedirectToAction(nameof(ChiTiet),new{id});
        } catch(LoiNghiepVu e) {ModelState.AddModelError("",e.Message);}
        var filled=await NapAsync(m);return filled is null?NotFound():View(filled);
    }
    [HttpGet] public async Task<IActionResult> ChiTiet(int id) {
        var p=await db.PhieuNhapHang.AsNoTracking().Include(x=>x.BienBanGiaoBu).Include(x=>x.DonDatHang).Include(x=>x.ChiTiet).ThenInclude(x=>x.ChiTietDonDatHang).ThenInclude(x=>x!.VatTu).SingleOrDefaultAsync(x=>x.Id==id);
        if(p is null)return NotFound();
        ViewBag.BienBan=await db.BienBanGiaoBu.AsNoTracking().Where(x=>x.ChiTietPhieuNhapGoc!.PhieuNhapHangId==id).OrderBy(x=>x.Id).ToListAsync();
        return View(new ChiTietPhieuNhapViewModel {PhieuNhap=p});
    }
    private async Task<PhieuNhapFormViewModel?> NapAsync(PhieuNhapFormViewModel m) {
        var order=await db.DonDatHang.AsNoTracking().Include(x=>x.ChiTiet).ThenInclude(x=>x.VatTu).SingleOrDefaultAsync(x=>x.Id==m.DonDatHangId && (x.TrangThai=="DaPheDuyet" || x.TrangThai=="DaGiaoMotPhan"));
        if(order is null)return null;
        var received=await db.ChiTietPhieuNhap.AsNoTracking().Where(x=>x.ChiTietDonDatHang!.DonDatHangId==order.Id).Select(x=>new{x.ChiTietDonDatHangId,x.SoLuongThucNhan,x.SoLuongHong,x.PhieuNhapHang!.BienBanGiaoBuId}).ToListAsync();
        int? source=null;decimal cap=decimal.MaxValue;
        if(m.BienBanGiaoBuId.HasValue) {
            var bb=await db.BienBanGiaoBu.AsNoTracking().Include(x=>x.ChiTietPhieuNhapGoc).SingleOrDefaultAsync(x=>x.Id==m.BienBanGiaoBuId);
            if(bb is null)return null;source=bb.ChiTietPhieuNhapGoc!.ChiTietDonDatHangId;cap=bb.SoLuongDuocBu-received.Where(x=>x.BienBanGiaoBuId==bb.Id).Sum(x=>x.SoLuongThucNhan);
        }
        m.SoDonDatHang=order.SoDonDatHang;var input=m.ChiTiet;
        m.ChiTiet=order.ChiTiet.Where(x=>source==null || x.Id==source).Select(x=>{
            var prev=received.Where(y=>y.ChiTietDonDatHangId==x.Id).ToList();var good=prev.Sum(y=>y.SoLuongThucNhan-y.SoLuongHong);var old=input.FirstOrDefault(y=>y.ChiTietDonDatHangId==x.Id);
            return new ChiTietPhieuNhapInputViewModel {ChiTietDonDatHangId=x.Id,TenVatTu=$"{x.VatTu!.MaVatTu} · {x.VatTu.TenVatTu} ({x.VatTu.DonViTinh})",SoLuongDat=x.SoLuong,SoLuongDaNhan=prev.Where(y=>y.BienBanGiaoBuId==null).Sum(y=>y.SoLuongThucNhan),SoLuongTot=good,SoLuongConThieu=source==null?Math.Max(0,x.SoLuong-good):Math.Min(cap,x.SoLuong-good),SoLuongThucNhan=old?.SoLuongThucNhan??0,SoLuongHong=old?.SoLuongHong??0,TinhTrang=old?.TinhTrang};
        }).ToList();return m;
    }
}
