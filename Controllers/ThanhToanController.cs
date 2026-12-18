using System.Data;
using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAChuyenNganh.Services;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,KeToan,QuanLyKhachSan")]
public class ThanhToanController : Controller
{
    private static readonly HashSet<string> PhuongThucHopLe =
        ["ChuyenKhoan", "TienMat", "The"];

    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public ThanhToanController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(string? tuKhoa=null,DateTime? tuNgay=null,DateTime? denNgay=null)
    {
        var q = _coSoDuLieu.GiaoDichThanhToan.AsNoTracking()
            .Include(x => x.CongNoPhaiTra).ThenInclude(x => x!.HoaDonMuaHang)
            .Include(x => x.CongNoPhaiTra).ThenInclude(x => x!.NhaCungCap).AsQueryable();
        if(!string.IsNullOrWhiteSpace(tuKhoa))q=q.Where(x=>(x.MaGiaoDich!=null&&x.MaGiaoDich.Contains(tuKhoa))||x.CongNoPhaiTra!.HoaDonMuaHang!.SoHoaDon.Contains(tuKhoa)||x.CongNoPhaiTra.NhaCungCap!.TenNhaCungCap.Contains(tuKhoa));
        if(tuNgay.HasValue)q=q.Where(x=>x.NgayThanhToan>=tuNgay.Value.Date);if(denNgay.HasValue&&denNgay.Value.Date<DateTime.MaxValue.Date){var end=denNgay.Value.Date.AddDays(1);q=q.Where(x=>x.NgayThanhToan<end);}
        var giaoDich=await q.OrderByDescending(x => x.NgayThanhToan).ThenByDescending(x=>x.Id).TrangAsync(this);
        return View(giaoDich);
    }

    [Authorize(Roles = VaiTroHeThong.KeToan)]
    [HttpGet]
    public async Task<IActionResult> GhiNhan(int congNoPhaiTraId)
    {
        var moHinh = await NapThongTinCongNoAsync(new GhiNhanThanhToanViewModel
        {
            CongNoPhaiTraId = congNoPhaiTraId
        });
        if (moHinh is null)
        {
            return NotFound();
        }

        if (moHinh.ConNo <= 0)
        {
            return Conflict("Khoản công nợ này đã được thanh toán đủ.");
        }

        return View(moHinh);
    }

    [Authorize(Roles = VaiTroHeThong.KeToan)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GhiNhan(GhiNhanThanhToanViewModel moHinh)
    {
        if (!PhuongThucHopLe.Contains(moHinh.PhuongThuc))
        {
            ModelState.AddModelError(nameof(moHinh.PhuongThuc), "Phương thức thanh toán không hợp lệ.");
        }

        if (moHinh.NgayThanhToan.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(moHinh.NgayThanhToan), "Ngày thanh toán không được ở tương lai.");
        }

        if (!ModelState.IsValid)
        {
            var moHinhNapLai = await NapThongTinCongNoAsync(moHinh);
            return moHinhNapLai is null ? NotFound() : View(moHinhNapLai);
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        await QuyUoc.KhoaNo(_coSoDuLieu,moHinh.CongNoPhaiTraId);
        var daGhi=await _coSoDuLieu.GiaoDichThanhToan.SingleOrDefaultAsync(x=>x.KhoaYeuCau==moHinh.KhoaYeuCau);
        if(daGhi is not null) {
            if(daGhi.CongNoPhaiTraId!=moHinh.CongNoPhaiTraId || daGhi.NguoiGhiNhanId!=nguoiDungId)return Conflict("Mã thao tác không thuộc khoản nợ hiện tại.");
            return RedirectToAction("ChiTiet","CongNo",new{id=daGhi.CongNoPhaiTraId});
        }
        var congNo = await _coSoDuLieu.CongNoPhaiTra
            .Include(x => x.HoaDonMuaHang)
            .SingleOrDefaultAsync(x => x.Id == moHinh.CongNoPhaiTraId);
        if (congNo is null)
        {
            return NotFound();
        }

        if (congNo.HoaDonMuaHang?.TrangThai != "HopLe")
        {
            return Conflict("Chỉ hóa đơn đã đối chiếu hợp lệ mới được thanh toán.");
        }

        var daThanhToan = await _coSoDuLieu.GiaoDichThanhToan
            .Where(x => x.CongNoPhaiTraId == congNo.Id)
            .Select(x => (decimal?)x.SoTien).SumAsync() ?? 0;
        var conNo = congNo.TongTienPhaiTra - daThanhToan;
        if (conNo <= 0)
        {
            return Conflict("Khoản công nợ đã được thanh toán đủ.");
        }

        if (moHinh.SoTien > conNo)
        {
            ModelState.AddModelError(nameof(moHinh.SoTien), $"Số tiền vượt số dư còn lại {conNo:N2} ₫.");
        }
        if(moHinh.NgayThanhToan.Date<congNo.HoaDonMuaHang.NgayHoaDon.Date)
            ModelState.AddModelError(nameof(moHinh.NgayThanhToan),"Ngày thanh toán không được trước ngày hóa đơn.");

        var maGiaoDich = string.IsNullOrWhiteSpace(moHinh.MaGiaoDich) ? null : moHinh.MaGiaoDich.Trim();
        if (maGiaoDich is not null &&
            await _coSoDuLieu.GiaoDichThanhToan.AnyAsync(x => x.MaGiaoDich == maGiaoDich))
        {
            ModelState.AddModelError(nameof(moHinh.MaGiaoDich), "Mã giao dịch đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            await giaoDich.RollbackAsync();
            moHinh.ConNo = conNo;
            moHinh.SoHoaDon = congNo.HoaDonMuaHang.SoHoaDon;
            moHinh.TenNhaCungCap = await _coSoDuLieu.NhaCungCap
                .Where(x => x.Id == congNo.NhaCungCapId).Select(x => x.TenNhaCungCap).SingleAsync();
            return View(moHinh);
        }

        var thanhToan = new GiaoDichThanhToan
        {
            KhoaYeuCau=moHinh.KhoaYeuCau,
            CongNoPhaiTraId = congNo.Id,
            SoTien = moHinh.SoTien,
            NgayThanhToan = DateTime.SpecifyKind(moHinh.NgayThanhToan.Date, DateTimeKind.Utc),
            PhuongThuc = moHinh.PhuongThuc,
            MaGiaoDich = maGiaoDich,
            NguoiGhiNhanId = nguoiDungId,
            GhiChu = moHinh.GhiChu?.Trim()
        };
        _coSoDuLieu.GiaoDichThanhToan.Add(thanhToan);
        await _coSoDuLieu.SaveChangesAsync();
        HttpContext.RequestServices.GetRequiredService<DiemKiemThu>().SauKhiLuu("SauThanhToan");
        _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac
        {
            NguoiDungId = nguoiDungId,
            NghiepVu = "ThanhToan",
            HanhDong = "GhiNhanThanhToan",
            MaChungTu = maGiaoDich ?? congNo.HoaDonMuaHang.SoHoaDon,
            ChiTiet = $"Công nợ {congNo.Id}; số tiền {moHinh.SoTien:N2}; phương thức {moHinh.PhuongThuc}.",
            ThoiDiem = DateTime.UtcNow
        });
        await _coSoDuLieu.SaveChangesAsync();
        await giaoDich.CommitAsync();
        TempData["ThongBao"] = $"Đã ghi nhận thanh toán {moHinh.SoTien:N0} ₫.";
        return RedirectToAction("ChiTiet", "CongNo", new { id = congNo.Id });
    }

    private async Task<GhiNhanThanhToanViewModel?> NapThongTinCongNoAsync(GhiNhanThanhToanViewModel moHinh)
    {
        var thongTin = await _coSoDuLieu.CongNoPhaiTra.AsNoTracking()
            .Where(x => x.Id == moHinh.CongNoPhaiTraId)
            .Select(x => new
            {
                x.Id,
                x.TongTienPhaiTra,
                x.NhaCungCap!.TenNhaCungCap,
                x.HoaDonMuaHang!.SoHoaDon,
                DaThanhToan = x.GiaoDich.Sum(y => (decimal?)y.SoTien) ?? 0
            }).SingleOrDefaultAsync();
        if (thongTin is null)
        {
            return null;
        }

        moHinh.ConNo = thongTin.TongTienPhaiTra - thongTin.DaThanhToan;
        moHinh.TenNhaCungCap = thongTin.TenNhaCungCap;
        moHinh.SoHoaDon = thongTin.SoHoaDon;
        return moHinh;
    }
}
