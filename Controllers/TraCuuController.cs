using DAChuyenNganh.Data;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.Controllers;
public record KetQuaTraCuu(string Loai,string Ma,string MoTa,string Url);
[Authorize]
public class TraCuuController(QuanLyThuMuaDbContext db) : Controller
{
    [HttpGet] public async Task<IActionResult> DanhSach(string? tuKhoa) {
        var result=new List<KetQuaTraCuu>();var q=tuKhoa?.Trim()??"";ViewBag.TuKhoa=q;
        if(q.Length<2 || q.Length>100)return View(result);
        var admin=User.IsInRole(VaiTroHeThong.QuanTriVien);var nv=User.IsInRole(VaiTroHeThong.NhanVienBoPhan);var pd=User.IsInRole(VaiTroHeThong.NguoiPheDuyet);var tm=User.IsInRole(VaiTroHeThong.NhanVienThuMua);var kho=User.IsInRole(VaiTroHeThong.NhanVienKho);var kt=User.IsInRole(VaiTroHeThong.KeToan);var ql=User.IsInRole(VaiTroHeThong.QuanLyKhachSan);var me=QuyUoc.Nguoi(User);
        if(admin||nv||pd||tm||ql) {
            var query=db.YeuCauMua.AsNoTracking().Where(x=>x.SoYeuCau.Contains(q));
            if(!admin)query=query.Where(x=>(nv&&x.NguoiTaoId==me)||(pd&&(x.TrangThai=="ChoPheDuyet"||x.TrangThai=="TuChoi"))||((pd||tm||ql)&&x.TrangThai=="DaPheDuyet"));
            foreach(var x in await query.OrderByDescending(x=>x.Id).Take(15).Select(x=>new{x.Id,x.SoYeuCau,x.BoPhan!.TenBoPhan}).ToListAsync())result.Add(new("Yêu cầu mua",x.SoYeuCau,x.TenBoPhan,"/YeuCauMua/ChiTiet/"+x.Id));
        }
        if(admin||pd||tm||kho||kt||ql) {
            var query=db.DonDatHang.AsNoTracking().Where(x=>x.SoDonDatHang.Contains(q)||x.NhaCungCap!.TenNhaCungCap.Contains(q)||x.NhaCungCap.MaNhaCungCap.Contains(q));
            if(!admin&&!tm&&!pd)query=query.Where(x=>x.TrangThai=="DaPheDuyet"||x.TrangThai=="DaGiaoMotPhan"||x.TrangThai=="DaGiaoDu");
            foreach(var x in await query.OrderByDescending(x=>x.Id).Take(15).Select(x=>new{x.Id,x.SoDonDatHang,x.NhaCungCap!.TenNhaCungCap}).ToListAsync())result.Add(new("Đơn đặt hàng",x.SoDonDatHang,x.TenNhaCungCap,"/DonDatHang/ChiTiet/"+x.Id));
        }
        if(admin||kt||ql)foreach(var x in await db.HoaDonMuaHang.AsNoTracking().Where(x=>x.SoHoaDon.Contains(q)||x.NhaCungCap!.TenNhaCungCap.Contains(q)).OrderByDescending(x=>x.Id).Take(15).Select(x=>new{x.Id,x.SoHoaDon,x.NhaCungCap!.TenNhaCungCap}).ToListAsync())result.Add(new("Hóa đơn",x.SoHoaDon,x.TenNhaCungCap,"/HoaDonMuaHang/ChiTiet/"+x.Id));
        return View(result);
    }
}
