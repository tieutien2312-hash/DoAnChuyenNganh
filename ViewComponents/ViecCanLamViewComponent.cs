using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.ViewComponents;
public record ViecHienTai(string Ten,int So,string Url);
public class ViecCanLamViewComponent(QuanLyThuMuaDbContext db):ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(bool chiTiet=false)
    {
        var user=HttpContext.User;if(user.Identity?.IsAuthenticated!=true)return Content("");
        if(HttpContext.Items["ViecCanLam"] is not List<ViecHienTai> rows){
            rows=[];var me=user.FindFirstValue(ClaimTypes.NameIdentifier);bool R(string x)=>user.IsInRole(x);
            if(R(VaiTroHeThong.NguoiPheDuyet)){rows.Add(new("Yêu cầu chờ duyệt",await db.YeuCauMua.CountAsync(x=>x.TrangThai=="ChoPheDuyet"),"/PheDuyetYeuCau"));rows.Add(new("Đơn hàng chờ duyệt",await db.DonDatHang.CountAsync(x=>x.TrangThai=="ChoPheDuyet"),"/PheDuyetDonHang"));}
            if(R(VaiTroHeThong.NhanVienBoPhan))rows.Add(new("Yêu cầu nháp của tôi",await db.YeuCauMua.CountAsync(x=>x.NguoiTaoId==me&&x.TrangThai=="Nhap"),"/YeuCauMua?trangThai=Nhap"));
            if(R(VaiTroHeThong.NhanVienThuMua)){rows.Add(new("Yêu cầu đã duyệt chưa lập đơn",await db.YeuCauMua.CountAsync(x=>x.TrangThai=="DaPheDuyet"&&!db.DonDatHang.Any(d=>d.YeuCauMuaId==x.Id)),"/YeuCauMua?trangThai=DaPheDuyet"));rows.Add(new("Đơn trễ hẹn",await db.DonDatHang.CountAsync(x=>(x.TrangThai=="DaPheDuyet"||x.TrangThai=="DaGiaoMotPhan")&&x.NgayDuKienGiao<QuyUoc.HomNay),"/DonDatHang?treHan=true"));}
            if(R(VaiTroHeThong.NhanVienKho)){rows.Add(new("Đơn chờ nhận",await db.DonDatHang.CountAsync(x=>x.TrangThai=="DaPheDuyet"),"/DonDatHang?trangThai=DaPheDuyet"));rows.Add(new("Đơn nhận một phần",await db.DonDatHang.CountAsync(x=>x.TrangThai=="DaGiaoMotPhan"),"/DonDatHang?trangThai=DaGiaoMotPhan"));}
            if(R(VaiTroHeThong.KeToan)||R(VaiTroHeThong.QuanLyKhachSan)){rows.Add(new("Hóa đơn cần đối chiếu",await db.HoaDonMuaHang.CountAsync(x=>x.TrangThai=="ChoDoiChieu"||x.TrangThai=="KhongHopLe"),"/DoiChieuChungTu"));rows.Add(new("Khoản nợ quá hạn",await db.CongNoPhaiTra.CountAsync(x=>x.HanThanhToan<QuyUoc.HomNay&&x.TongTienPhaiTra>(x.GiaoDich.Sum(g=>(decimal?)g.SoTien)??0)),"/CongNo?quaHan=true"));}
            if(R(VaiTroHeThong.QuanTriVien))rows.Add(new("Tài khoản đang khóa",await db.Users.CountAsync(x=>!x.DangHoatDong),"/TaiKhoan/QuanLy?hoatDong=false"));
            HttpContext.Items["ViecCanLam"]=rows;
        }
        ViewBag.ChiTiet=chiTiet;return View(rows);
    }
}
