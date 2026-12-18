using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAChuyenNganh.Services;
using System.Text.Json;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,KeToan,QuanLyKhachSan")]
public class HoaDonMuaHangController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public HoaDonMuaHangController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(string? trangThai=null,string? tuKhoa=null,DateTime? tuNgay=null,DateTime? denNgay=null)
    {
        var q = _coSoDuLieu.HoaDonMuaHang.AsNoTracking().Include(x => x.DonDatHang).Include(x => x.NhaCungCap).AsQueryable();
        if(!string.IsNullOrWhiteSpace(trangThai))q=q.Where(x=>x.TrangThai==trangThai);
        if(!string.IsNullOrWhiteSpace(tuKhoa)){tuKhoa=tuKhoa.Trim();q=q.Where(x=>x.SoHoaDon.Contains(tuKhoa)||x.NhaCungCap!.TenNhaCungCap.Contains(tuKhoa)||x.NhaCungCap.MaNhaCungCap.Contains(tuKhoa));}
        if(tuNgay.HasValue)q=q.Where(x=>x.NgayHoaDon>=tuNgay.Value.Date);
        if(denNgay.HasValue && denNgay.Value.Date<DateTime.MaxValue.Date){var end=denNgay.Value.Date.AddDays(1);q=q.Where(x=>x.NgayHoaDon<end);}
        var hoaDon = await q.OrderByDescending(x => x.NgayHoaDon).ThenByDescending(x=>x.Id).TrangAsync(this);
        return View(new DanhSachHoaDonViewModel { HoaDon = hoaDon });
    }

    [Authorize(Roles = VaiTroHeThong.KeToan)]
    [HttpGet]
    public async Task<IActionResult> ThemMoi(int donDatHangId)
    {
        var moHinh = await TaoMoHinhHoaDonAsync(donDatHangId);
        return moHinh is null ? NotFound() : View(moHinh);
    }

    [Authorize(Roles = VaiTroHeThong.KeToan)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemMoi(HoaDonFormViewModel moHinh)
    {
        var donDatHang = await _coSoDuLieu.DonDatHang.AsNoTracking()
            .Include(x => x.NhaCungCap).Include(x => x.ChiTiet).ThenInclude(x=>x.VatTu)
            .SingleOrDefaultAsync(x => x.Id == moHinh.DonDatHangId &&
                (x.TrangThai == "DaPheDuyet" || x.TrangThai == "DaGiaoMotPhan" || x.TrangThai == "DaGiaoDu"));
        if (donDatHang is null)
        {
            return Conflict("Chỉ đơn đặt hàng đã được duyệt mới có thể nhận hóa đơn.");
        }

        if (moHinh.NgayHoaDon.Date > DateTime.Today || moHinh.HanThanhToan.Date < moHinh.NgayHoaDon.Date)
        {
            ModelState.AddModelError(nameof(moHinh.NgayHoaDon), "Ngày hóa đơn hoặc hạn thanh toán không hợp lệ.");
        }

        if (moHinh.ChiTiet.Select(x => x.ChiTietDonDatHangId).Distinct().Count() != moHinh.ChiTiet.Count)
        {
            ModelState.AddModelError(nameof(moHinh.ChiTiet), "Dòng đơn hàng bị lặp trong hóa đơn.");
        }

        var chiTietDonIds = donDatHang.ChiTiet.Select(x => x.Id).ToHashSet();
        if(moHinh.ChiTiet.Any(x=>donDatHang.ChiTiet.Any(d=>d.Id==x.ChiTietDonDatHangId&&!QuyUoc.LuongHopLe(x.SoLuong,d.VatTu?.DonViTinh))))ModelState.AddModelError(nameof(moHinh.ChiTiet),"Lượng hóa đơn phải đúng đơn vị; chiếc/cái/bộ cần số nguyên.");
        if (moHinh.ChiTiet.Any(x => !chiTietDonIds.Contains(x.ChiTietDonDatHangId)))
        {
            ModelState.AddModelError(nameof(moHinh.ChiTiet), "Hóa đơn có dòng không thuộc đơn đặt hàng.");
        }

        var soHoaDon = (moHinh.SoHoaDon ?? "").Trim();
        if (await _coSoDuLieu.HoaDonMuaHang.AnyAsync(x =>
                x.NhaCungCapId == donDatHang.NhaCungCapId && x.SoHoaDon == soHoaDon))
        {
            ModelState.AddModelError(nameof(moHinh.SoHoaDon), "Số hóa đơn đã tồn tại cho nhà cung cấp này.");
        }

        if (!ModelState.IsValid)
        {
            var moHinhMoi = await TaoMoHinhHoaDonAsync(moHinh.DonDatHangId, moHinh.ChiTiet);
            if (moHinhMoi is null)
            {
                return NotFound();
            }

            moHinhMoi.SoHoaDon = soHoaDon;
            moHinhMoi.NgayHoaDon = moHinh.NgayHoaDon;
            moHinhMoi.HanThanhToan = moHinh.HanThanhToan;
            moHinhMoi.TongTienKeKhai=moHinh.TongTienKeKhai;moHinhMoi.HoaDonGocId=moHinh.HoaDonGocId;
            return View(moHinhMoi);
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        var hoaDon = new HoaDonMuaHang
        {
            SoHoaDon = soHoaDon,
            DonDatHangId = donDatHang.Id,
            NhaCungCapId = donDatHang.NhaCungCapId,
            NgayHoaDon = moHinh.NgayHoaDon.Date,
            HanThanhToan = moHinh.HanThanhToan.Date,
            TongTien = moHinh.TongTienKeKhai!.Value,
            HoaDonGocId=moHinh.HoaDonGocId,
            TrangThai = "ChoDoiChieu",
            ChiTiet = moHinh.ChiTiet.Select(x => new ChiTietHoaDonMuaHang
            {
                ChiTietDonDatHangId = x.ChiTietDonDatHangId,
                SoLuong = x.SoLuong,
                DonGia = x.DonGia
            }).ToList()
        };
        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        await QuyUoc.KhoaDon(_coSoDuLieu,donDatHang.Id);
        if(moHinh.HoaDonGocId is int goc) {
            var cu=await _coSoDuLieu.HoaDonMuaHang.Include(x=>x.ChiTiet).SingleOrDefaultAsync(x=>x.Id==goc);
            if(cu is null || cu.DonDatHangId!=donDatHang.Id || cu.TrangThai is not ("ChoDoiChieu" or "KhongHopLe") || await _coSoDuLieu.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==goc) || await _coSoDuLieu.HoaDonMuaHang.AnyAsync(x=>x.HoaDonGocId==goc)) return Conflict("Hóa đơn gốc không thể thay thế hoặc đã có bản thay thế.");
            var thayThe=QuyUoc.NhatKy(nguoiDungId,"HoaDon","ThayTheHoaDon",cu.SoHoaDon,"Thay bằng "+soHoaDon);thayThe.DuLieuTruoc=AnhHoaDon(cu);
            cu.TrangThai="Huy";cu.LyDoHuy="Được thay thế bởi hóa đơn "+soHoaDon;
            thayThe.DuLieuSau=AnhHoaDon(cu);_coSoDuLieu.Add(thayThe);
        }
        _coSoDuLieu.HoaDonMuaHang.Add(hoaDon);
        _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac
        {
            NguoiDungId = nguoiDungId,
            NghiepVu = "HoaDon",
            HanhDong = "TaoHoaDon",
            MaChungTu = hoaDon.SoHoaDon,
            ThoiDiem = DateTime.UtcNow
        });
        await _coSoDuLieu.SaveChangesAsync();
        await giaoDich.CommitAsync();
        TempData["ThongBao"] = "Đã ghi nhận hóa đơn, chờ đối chiếu.";
        return RedirectToAction(nameof(ChiTiet), new { id = hoaDon.Id });
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var hoaDon = await _coSoDuLieu.HoaDonMuaHang.AsNoTracking()
            .Include(x => x.DonDatHang).Include(x => x.NhaCungCap)
            .Include(x => x.ChiTiet).ThenInclude(x => x.ChiTietDonDatHang).ThenInclude(x => x!.VatTu)
            .SingleOrDefaultAsync(x => x.Id == id);
        if (hoaDon is null)
        {
            return NotFound();
        }

        var ketQua = await _coSoDuLieu.KetQuaDoiChieu.AsNoTracking()
            .Where(x => x.HoaDonMuaHangId == id).OrderByDescending(x => x.ThoiDiem).ThenByDescending(x=>x.Id).ToListAsync();
        return View(new ChiTietHoaDonViewModel { HoaDon = hoaDon, KetQuaDoiChieu = ketQua });
    }

    [HttpGet,Authorize(Roles=VaiTroHeThong.KeToan)]
    public async Task<IActionResult> ChinhSua(int id,bool thayThe=false) {
        var hd=await _coSoDuLieu.HoaDonMuaHang.AsNoTracking().Include(x=>x.ChiTiet).SingleOrDefaultAsync(x=>x.Id==id);
        if(hd is null)return NotFound();
        if(hd.TrangThai is "HopLe" or "Huy" || await _coSoDuLieu.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==id))return Conflict("Hóa đơn đã chốt hoặc hủy, không thể sửa.");
        var m=await TaoMoHinhHoaDonAsync(hd.DonDatHangId,hd.ChiTiet.Select(x=>new ChiTietHoaDonInputViewModel {ChiTietDonDatHangId=x.ChiTietDonDatHangId,SoLuong=x.SoLuong,DonGia=x.DonGia}).ToList());
        if(m is null)return NotFound();m.Id=thayThe?null:id;m.PhienBan=Convert.ToBase64String(hd.RowVersion);m.SoHoaDon=thayThe?"":hd.SoHoaDon;m.HoaDonGocId=thayThe?id:null;m.NgayHoaDon=hd.NgayHoaDon;m.HanThanhToan=hd.HanThanhToan;m.TongTienKeKhai=hd.TongTien;
        return View("ThemMoi",m);
    }

    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles=VaiTroHeThong.KeToan)]
    public async Task<IActionResult> ChinhSua(int id,HoaDonFormViewModel m) {
        var order=await _coSoDuLieu.HoaDonMuaHang.Where(x=>x.Id==id).Select(x=>(int?)x.DonDatHangId).SingleOrDefaultAsync();
        if(order is null)return NotFound();
        await using var tx=await _coSoDuLieu.Database.BeginTransactionAsync();await QuyUoc.KhoaDon(_coSoDuLieu,order.Value);
        var hd=await _coSoDuLieu.HoaDonMuaHang.Include(x=>x.ChiTiet).SingleAsync(x=>x.Id==id);
        if(hd.TrangThai is "HopLe" or "Huy" || await _coSoDuLieu.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==id))return Conflict("Hóa đơn đã chốt hoặc hủy, không được sửa.");
        if(m.PhienBan!=Convert.ToBase64String(hd.RowVersion))return Conflict("Hóa đơn đã thay đổi. Hãy mở lại biểu mẫu.");
        var lines=await _coSoDuLieu.ChiTietDonDatHang.Where(x=>x.DonDatHangId==order).Select(x=>x.Id).ToListAsync();
        var units=await _coSoDuLieu.ChiTietDonDatHang.Where(x=>x.DonDatHangId==order).Select(x=>new{x.Id,DonVi=x.VatTu!.DonViTinh}).ToDictionaryAsync(x=>x.Id,x=>x.DonVi);
        if(m.ChiTiet.Any(x=>!QuyUoc.LuongHopLe(x.SoLuong,units.GetValueOrDefault(x.ChiTietDonDatHangId))))ModelState.AddModelError("","Lượng hóa đơn phải dương và đúng đơn vị nguyên cho chiếc/cái/bộ.");
        var so=(m.SoHoaDon??"").Trim();
        if(m.ChiTiet.Count==0 || m.ChiTiet.Select(x=>x.ChiTietDonDatHangId).Distinct().Count()!=m.ChiTiet.Count || m.ChiTiet.Any(x=>!lines.Contains(x.ChiTietDonDatHangId)))ModelState.AddModelError("","Dòng hóa đơn phải thuộc đúng đơn và không được lặp.");
        if(m.NgayHoaDon.Date>QuyUoc.HomNay || m.HanThanhToan.Date<m.NgayHoaDon.Date)ModelState.AddModelError("","Ngày hóa đơn hoặc hạn trả không hợp lệ.");
        if(await _coSoDuLieu.HoaDonMuaHang.AnyAsync(x=>x.Id!=id && x.NhaCungCapId==hd.NhaCungCapId && x.SoHoaDon==so))ModelState.AddModelError("SoHoaDon","Số hóa đơn đã có ở nhà cung cấp này.");
        if(!ModelState.IsValid) {
            await tx.RollbackAsync();var filled=await TaoMoHinhHoaDonAsync(order.Value,m.ChiTiet);m.ChiTiet=filled!.ChiTiet;m.SoDonDatHang=filled.SoDonDatHang;return View("ThemMoi",m);
        }
        var before=AnhHoaDon(hd);
        _coSoDuLieu.ChiTietHoaDonMuaHang.RemoveRange(hd.ChiTiet);
        hd.SoHoaDon=so;hd.NgayHoaDon=m.NgayHoaDon.Date;hd.HanThanhToan=m.HanThanhToan.Date;hd.TongTien=m.TongTienKeKhai!.Value;hd.TrangThai="ChoDoiChieu";
        hd.ChiTiet=m.ChiTiet.Select(x=>new ChiTietHoaDonMuaHang {ChiTietDonDatHangId=x.ChiTietDonDatHangId,SoLuong=x.SoLuong,DonGia=x.DonGia}).ToList();
        var log=QuyUoc.NhatKy(QuyUoc.Nguoi(User),"HoaDon","SuaHoaDon",hd.SoHoaDon,"Sửa bản nhập, cần đối chiếu lại.");log.DuLieuTruoc=before;log.DuLieuSau=AnhHoaDon(hd);_coSoDuLieu.LichSuThaoTac.Add(log);
        await _coSoDuLieu.SaveChangesAsync();await tx.CommitAsync();TempData["ThongBao"]="Đã lưu phiên bản sửa và giữ lịch sử cũ. Hóa đơn quay về chờ đối chiếu.";return RedirectToAction(nameof(ChiTiet),new{id});
    }

    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles=VaiTroHeThong.KeToan)]
    public async Task<IActionResult> Huy(int id,string? lyDo,string? phienBan) {
        var order=await _coSoDuLieu.HoaDonMuaHang.Where(x=>x.Id==id).Select(x=>(int?)x.DonDatHangId).SingleOrDefaultAsync();if(order is null)return NotFound();
        await using var tx=await _coSoDuLieu.Database.BeginTransactionAsync();await QuyUoc.KhoaDon(_coSoDuLieu,order.Value);
        var hd=await _coSoDuLieu.HoaDonMuaHang.Include(x=>x.ChiTiet).SingleAsync(x=>x.Id==id);
        if(hd.TrangThai is "HopLe" or "Huy" || await _coSoDuLieu.CongNoPhaiTra.AnyAsync(x=>x.HoaDonMuaHangId==id))return Conflict("Hóa đơn đã chốt hoặc hủy, không thể hủy tiếp.");
        if(phienBan!=Convert.ToBase64String(hd.RowVersion))return Conflict("Hóa đơn đã thay đổi, hãy tải lại.");
        if(string.IsNullOrWhiteSpace(lyDo) || lyDo.Length>500)return BadRequest("Cần lý do hủy có nội dung, tối đa 500 ký tự.");
        var log=QuyUoc.NhatKy(QuyUoc.Nguoi(User),"HoaDon","HuyHoaDon",hd.SoHoaDon,lyDo.Trim());log.DuLieuTruoc=AnhHoaDon(hd);hd.TrangThai="Huy";hd.LyDoHuy=lyDo.Trim();log.DuLieuSau=AnhHoaDon(hd);_coSoDuLieu.LichSuThaoTac.Add(log);
        await _coSoDuLieu.SaveChangesAsync();await tx.CommitAsync();return RedirectToAction(nameof(ChiTiet),new{id});
    }

    private static string AnhHoaDon(HoaDonMuaHang h)=>JsonSerializer.Serialize(new{h.Id,h.SoHoaDon,h.DonDatHangId,h.NgayHoaDon,h.HanThanhToan,h.TongTien,h.TrangThai,Dong=h.ChiTiet.Select(x=>new{x.ChiTietDonDatHangId,x.SoLuong,x.DonGia})});

    private async Task<HoaDonFormViewModel?> TaoMoHinhHoaDonAsync(
        int donDatHangId,
        List<ChiTietHoaDonInputViewModel>? giaTriNhap = null)
    {
        var donDatHang = await _coSoDuLieu.DonDatHang.AsNoTracking().Include(x => x.ChiTiet)
            .ThenInclude(x => x.VatTu)
            .SingleOrDefaultAsync(x => x.Id == donDatHangId &&
                (x.TrangThai == "DaPheDuyet" || x.TrangThai == "DaGiaoMotPhan" || x.TrangThai == "DaGiaoDu"));
        if (donDatHang is null)
        {
            return null;
        }

        var chiTietDonIds = donDatHang.ChiTiet.Select(x => x.Id).ToList();
        var soLuongDaNhan = await _coSoDuLieu.ChiTietPhieuNhap.AsNoTracking()
            .Where(x => chiTietDonIds.Contains(x.ChiTietDonDatHangId))
            .GroupBy(x => x.ChiTietDonDatHangId)
            .Select(x => new { Id = x.Key, SoLuong = x.Sum(y => y.SoLuongThucNhan - y.SoLuongHong) })
            .ToDictionaryAsync(x => x.Id, x => x.SoLuong);
        return new HoaDonFormViewModel
        {
            DonDatHangId = donDatHang.Id,
            SoDonDatHang = donDatHang.SoDonDatHang,
            ChiTiet = donDatHang.ChiTiet
                .Select(x =>
                {
                    var giaTri = giaTriNhap?.SingleOrDefault(y => y.ChiTietDonDatHangId == x.Id);
                    return new ChiTietHoaDonInputViewModel
                    {
                        ChiTietDonDatHangId = x.Id,
                        TenVatTu = $"{x.VatTu?.MaVatTu} - {x.VatTu?.TenVatTu}",
                        SoLuongDaNhan = soLuongDaNhan.GetValueOrDefault(x.Id),
                        SoLuong = giaTri?.SoLuong ?? x.SoLuong,
                        DonGia = giaTri?.DonGia ?? x.DonGia
                    };
                }).ToList()
        };
    }
}
