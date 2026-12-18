using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.ViewComponents;
public class ChuoiChungTuViewComponent(QuanLyThuMuaDbContext db):ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(int? yeuCauId=null,int? donId=null)
    {
        var user=HttpContext.User;var me=user.FindFirstValue(ClaimTypes.NameIdentifier);bool Role(string r)=>user.IsInRole(r);
        var admin=Role(VaiTroHeThong.QuanTriVien);var buyer=Role(VaiTroHeThong.NhanVienThuMua);var approver=Role(VaiTroHeThong.NguoiPheDuyet);var kho=Role(VaiTroHeThong.NhanVienKho);var finance=Role(VaiTroHeThong.KeToan)||Role(VaiTroHeThong.QuanLyKhachSan)||admin;
        if(donId.HasValue)yeuCauId=await db.DonDatHang.Where(x=>x.Id==donId).Select(x=>(int?)x.YeuCauMuaId).SingleOrDefaultAsync();
        var yc=await db.YeuCauMua.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==yeuCauId);
        if(yc is null || !(admin||buyer||approver||finance||kho||yc.NguoiTaoId==me))return Content("");
        var m=new List<MatXich>{new("Yêu cầu",yc.SoYeuCau,"/YeuCauMua/ChiTiet/"+yc.Id)};
        if(yc.TrangThai=="DaPheDuyet")m.Add(new("Duyệt yêu cầu","Đã phê duyệt",null));
        if(buyer||finance){var quotes=await db.BaoGia.AsNoTracking().Where(x=>x.YeuCauMuaId==yc.Id).CountAsync();if(quotes>0)m.Add(new("Báo giá",quotes+" báo giá","/BaoGia/DanhSach?yeuCauMuaId="+yc.Id));}
        var d=await db.DonDatHang.AsNoTracking().SingleOrDefaultAsync(x=>x.YeuCauMuaId==yc.Id);
        if(d is not null){
            m.Add(new("Đặt hàng",d.SoDonDatHang,admin||buyer||approver||finance||kho?"/DonDatHang/ChiTiet/"+d.Id:null));
            if(admin||buyer||finance||kho){foreach(var p in await db.PhieuNhapHang.AsNoTracking().Where(x=>x.DonDatHangId==d.Id).OrderBy(x=>x.Id).Select(x=>new{x.Id,x.SoPhieuNhap}).ToListAsync())m.Add(new("Nhận hàng",p.SoPhieuNhap,"/NhapHang/ChiTiet/"+p.Id));}
            if(finance){
                foreach(var h in await db.HoaDonMuaHang.AsNoTracking().Where(x=>x.DonDatHangId==d.Id).OrderBy(x=>x.Id).Select(x=>new{x.Id,x.SoHoaDon,x.TrangThai}).ToListAsync())m.Add(new("Hóa đơn · "+DAChuyenNganh.Models.HienThi.TrangThai(h.TrangThai),h.SoHoaDon,"/HoaDonMuaHang/ChiTiet/"+h.Id));
                foreach(var n in await db.CongNoPhaiTra.AsNoTracking().Where(x=>x.HoaDonMuaHang!.DonDatHangId==d.Id).Select(x=>new{x.Id,So=x.HoaDonMuaHang!.SoHoaDon,Lan=x.GiaoDich.Count}).ToListAsync())m.Add(new("Công nợ · "+n.Lan+" lần trả",n.So,"/CongNo/ChiTiet/"+n.Id));
            }
        }
        return View(m);
    }
}
