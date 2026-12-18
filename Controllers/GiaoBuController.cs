using DAChuyenNganh.Data;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.Controllers;

[Authorize(Roles="NhanVienKho,KeToan,NhanVienThuMua,QuanLyKhachSan,QuanTriVien")]
public class GiaoBuController(QuanLyThuMuaDbContext db,NhapHangService service) : Controller
{
    [HttpGet] public async Task<IActionResult> DanhSach() {
        ViewBag.DongHong=await db.ChiTietPhieuNhap.AsNoTracking().Include(x=>x.PhieuNhapHang).ThenInclude(x=>x!.DonDatHang).Include(x=>x.ChiTietDonDatHang).ThenInclude(x=>x!.VatTu).Where(x=>x.SoLuongHong>0).OrderByDescending(x=>x.Id).ToListAsync();
        return View(await db.BienBanGiaoBu.AsNoTracking().Include(x=>x.ChiTietPhieuNhapGoc).ThenInclude(x=>x!.PhieuNhapHang).OrderByDescending(x=>x.Id).ToListAsync());
    }
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles=VaiTroHeThong.NhanVienKho)]
    public async Task<IActionResult> XacNhan(int chiTietPhieuNhapId,decimal soLuong,string? lyDo,string? khoaYeuCau) {
        if(string.IsNullOrWhiteSpace(khoaYeuCau))return BadRequest("Mở lại biểu mẫu biên bản để tạo mã chống gửi lặp.");
        try {var id=await service.LapBienBanAsync(chiTietPhieuNhapId,soLuong,lyDo,QuyUoc.Nguoi(User),khoaYeuCau);return RedirectToAction(nameof(ChiTiet),new{id});}
        catch(LoiNghiepVu e) {TempData["Loi"]=e.Message;return RedirectToAction(nameof(DanhSach));}
    }
    [HttpGet] public async Task<IActionResult> ChiTiet(int id) {
        var bb=await db.BienBanGiaoBu.AsNoTracking().Include(x=>x.ChiTietPhieuNhapGoc).ThenInclude(x=>x!.PhieuNhapHang).ThenInclude(x=>x!.DonDatHang).Include(x=>x.ChiTietPhieuNhapGoc).ThenInclude(x=>x!.ChiTietDonDatHang).ThenInclude(x=>x!.VatTu).SingleOrDefaultAsync(x=>x.Id==id);
        if(bb is null)return NotFound();ViewBag.DaNhan=await db.ChiTietPhieuNhap.Where(x=>x.PhieuNhapHang!.BienBanGiaoBuId==id).SumAsync(x=>(decimal?)x.SoLuongThucNhan)??0;
        return View(bb);
    }
}
