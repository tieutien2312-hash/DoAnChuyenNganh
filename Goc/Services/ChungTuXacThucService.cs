using DAChuyenNganh.Services;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Services;

public sealed class ChungTuXacThucService(CoSoDuLieuGoc db,
    UserManager<NguoiDung> users, IHttpContextAccessor accessor, PhienXacThucStore store)
{
    public static string MoTaPhuongThuc(string phuongThuc) => phuongThuc switch
    {
        "Passkey" => "Windows Hello/passkey.",
        "Email" => "mã email.",
        "MatKhau" => "mật khẩu tài khoản web (xác nhận lại).",
        _ => throw new InvalidOperationException("Phương thức xác thực không được hỗ trợ.")
    };
    public async Task<XacNhanPheDuyetViewModel?> LayAsync(string loai, int id)
    {
        var vm = new XacNhanPheDuyetViewModel { Loai = loai, Id = id };
        object source;
        if (loai == "YeuCau")
        {
            var d = await db.YeuCauMua.AsNoTracking().Include(x=>x.BoPhan)
                .Include(x=>x.ChiTiet).ThenInclude(x=>x.VatTu)
                .SingleOrDefaultAsync(x=>x.Id==id && x.TrangThai=="ChoPheDuyet");
            if (d is null || d.NguoiTaoId==users.GetUserId(accessor.HttpContext!.User)) return null;
            vm.SoChungTu=d.SoYeuCau; vm.DoiTuong=d.BoPhan!.TenBoPhan; vm.GhiChu=d.GhiChu;
            vm.ChiTiet=d.ChiTiet.OrderBy(x=>x.Id).Select(x=>new DongXacNhan(x.VatTu!.TenVatTu,x.SoLuong,x.VatTu.DonViTinh,null)).ToList();
            source = new { loai,id,d.SoYeuCau,d.BoPhanId,d.NguoiTaoId,d.NgayCanHang,d.GhiChu,d.RowVersion,vm.ChiTiet };
        }
        else if (loai == "DonHang")
        {
            var d=await db.DonDatHang.AsNoTracking().Include(x=>x.NhaCungCap)
                .Include(x=>x.ChiTiet).ThenInclude(x=>x.VatTu)
                .SingleOrDefaultAsync(x=>x.Id==id && x.TrangThai=="ChoPheDuyet");
            if (d is null || d.NguoiTaoId==users.GetUserId(accessor.HttpContext!.User)) return null;
            vm.SoChungTu=d.SoDonDatHang; vm.DoiTuong=d.NhaCungCap!.TenNhaCungCap; vm.TongTien=d.TongTien;
            vm.ChiTiet=d.ChiTiet.OrderBy(x=>x.Id).Select(x=>new DongXacNhan(x.VatTu!.TenVatTu,x.SoLuong,x.VatTu.DonViTinh,x.DonGia)).ToList();
            source = new { loai,id,d.SoDonDatHang,d.YeuCauMuaId,d.NhaCungCapId,d.BaoGiaId,d.TongTien,d.RowVersion,vm.ChiTiet };
        }
        else return null;
        vm.DauVanTay=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(source))));
        return vm;
    }

    public async Task<NguCanhXacThuc?> NguCanhAsync(string fingerprint)
    {
        var http=accessor.HttpContext!;
        var user=await users.GetUserAsync(http.User);
        if (user is not { DangHoatDong:true } || await users.IsLockedOutAsync(user)) return null;
        var session=http.Session.GetString("XacThucPhien");
        if (session is null) { session=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)); http.Session.SetString("XacThucPhien",session); }
        return new NguCanhXacThuc(user.Id,session,user.SecurityStamp??"",fingerprint);
    }

    public async Task<string?> DungBangChungAsync(string phienId,string loai,int id)
    {
        var doc=await LayAsync(loai,id);
        if(doc is null)return null;
        var ctx=await NguCanhAsync(doc.DauVanTay);
        return ctx is null ? null : store.DungMotLan(phienId,ctx);
    }
}
