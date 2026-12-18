using DAChuyenNganh.Data;
using DAChuyenNganh.Models.ViewModels;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.Controllers;

[Authorize(Roles="QuanTriVien,KeToan,QuanLyKhachSan")]
public class DoiChieuChungTuController(QuanLyThuMuaDbContext db,DoiChieuService service) : Controller
{
    [HttpGet] public async Task<IActionResult> DanhSach() => View(new DanhSachHoaDonViewModel {HoaDon=await db.HoaDonMuaHang.AsNoTracking().Include(x=>x.DonDatHang).Include(x=>x.NhaCungCap).Where(x=>x.TrangThai=="ChoDoiChieu" || x.TrangThai=="KhongHopLe").OrderBy(x=>x.NgayHoaDon).ThenBy(x=>x.Id).TrangAsync(this)});
    [HttpGet] public async Task<IActionResult> XemTruoc(int id) {var m=await service.XemAsync(id);return m is null?NotFound():View(m);}
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles=VaiTroHeThong.KeToan)]
    public async Task<IActionResult> DoiChieu(int id) {
        try {
            var ok=await service.XacNhanAsync(id,QuyUoc.Nguoi(User));
            TempData[ok?"ThongBao":"Loi"]=ok?"Đối chiếu hợp lệ. Đã ghi nhận đúng một khoản phải trả.":"Hóa đơn có sai lệch. Đã lưu kết quả không hợp lệ và chưa ghi nhận công nợ.";
            return RedirectToAction("ChiTiet","HoaDonMuaHang",new{id});
        } catch(LoiNghiepVu e) {return Conflict(e.Message);}
    }
}
