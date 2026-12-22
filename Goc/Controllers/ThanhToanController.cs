using System.Data;
using System.Security.Claims;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize(Roles = "QuanTriVien,KeToan")]
public class ThanhToanController : Controller
{
    private static readonly HashSet<string> PhuongThucHopLe =
        ["ChuyenKhoan", "TienMat", "The"];

    private readonly CoSoDuLieuGoc _coSoDuLieu;

    public ThanhToanController(CoSoDuLieuGoc coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        var giaoDich = await _coSoDuLieu.GiaoDichThanhToan.AsNoTracking()
            .Include(x => x.CongNoPhaiTra).ThenInclude(x => x!.HoaDonMuaHang)
            .Include(x => x.CongNoPhaiTra).ThenInclude(x => x!.NhaCungCap)
            .OrderByDescending(x => x.NgayThanhToan).ToListAsync();
        return View(giaoDich);
    }

    [HttpGet]
    public async Task<IActionResult> GhiNhan(int congNoPhaiTraId)
    {
        var moHinh = await NapThongTinCongNoAsync(new GhiNhanThanhToanViewModel
        {
            CongNoPhaiTraId = congNoPhaiTraId,
            MaYeuCau = Guid.NewGuid().ToString("N")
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GhiNhan(GhiNhanThanhToanViewModel moHinh)
    {
        if (!Guid.TryParseExact(moHinh.MaYeuCau, "N", out _))
            ModelState.AddModelError(nameof(moHinh.MaYeuCau), "Mã biểu mẫu không hợp lệ. Hãy mở lại trang thanh toán.");
        if (!PhuongThucHopLe.Contains(moHinh.PhuongThuc))
        {
            ModelState.AddModelError(nameof(moHinh.PhuongThuc), "Phương thức thanh toán không hợp lệ.");
        }

        if (moHinh.NgayThanhToan.Date > DAChuyenNganh.Services.QuyUoc.HomNay)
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

        var donId = await _coSoDuLieu.CongNoPhaiTra.AsNoTracking().Where(x => x.Id == moHinh.CongNoPhaiTraId)
            .Select(x => (int?)x.HoaDonMuaHang!.DonDatHangId).SingleOrDefaultAsync();
        if (donId is null) return NotFound();
        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        await DAChuyenNganh.Goc.Services.GiaoDichNghiepVu.KhoaDonAsync(_coSoDuLieu, donId.Value);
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

        // Cùng mã biểu mẫu luôn trả kết quả đã lưu, kể cả mã ngân hàng bỏ trống.
        // Nhật ký và thanh toán được ghi nguyên tử trong cùng transaction.
        var maBienNhan = $"TT-{congNo.Id}-{moHinh.MaYeuCau}";
        var bienNhan = await _coSoDuLieu.LichSuThaoTac.SingleOrDefaultAsync(x =>
            x.NghiepVu == "ThanhToan" && x.HanhDong == "GhiNhanThanhToan" && x.MaChungTu == maBienNhan);
        if (bienNhan is not null)
        {
            if (bienNhan.NguoiDungId != nguoiDungId || !bienNhan.ChiTiet!.StartsWith($"Công nợ {congNo.Id};", StringComparison.Ordinal))
                return Conflict("Mã biểu mẫu đã được sử dụng cho giao dịch khác.");
            TempData["ThongBao"] = "Giao dịch này đã được ghi nhận trước đó; không tạo thanh toán lặp.";
            return RedirectToAction("ChiTiet", "CongNo", new { id = congNo.Id });
        }

        if (moHinh.NgayThanhToan.Date < congNo.HoaDonMuaHang.NgayHoaDon.Date)
            ModelState.AddModelError(nameof(moHinh.NgayThanhToan), "Ngày thanh toán không được trước ngày hóa đơn.");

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

        var maGiaoDich = string.IsNullOrWhiteSpace(moHinh.MaGiaoDich) ? maBienNhan : moHinh.MaGiaoDich.Trim();
        if (await _coSoDuLieu.GiaoDichThanhToan.AnyAsync(x => x.MaGiaoDich == maGiaoDich))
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
            CongNoPhaiTraId = congNo.Id,
            SoTien = moHinh.SoTien,
            NgayThanhToan = DateTime.SpecifyKind(moHinh.NgayThanhToan.Date, DateTimeKind.Utc),
            PhuongThuc = moHinh.PhuongThuc,
            MaGiaoDich = maGiaoDich,
            NguoiGhiNhanId = nguoiDungId,
            GhiChu = moHinh.GhiChu?.Trim()
        };
        _coSoDuLieu.GiaoDichThanhToan.Add(thanhToan);
        _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac
        {
            NguoiDungId = nguoiDungId,
            NghiepVu = "ThanhToan",
            HanhDong = "GhiNhanThanhToan",
            MaChungTu = maBienNhan,
            ChiTiet = $"Công nợ {congNo.Id}; số tiền {moHinh.SoTien:N2}; phương thức {moHinh.PhuongThuc}; mã giao dịch {maGiaoDich}.",
            ThoiDiem = DateTime.UtcNow
        });
        await _coSoDuLieu.SaveChangesAsync();
        HttpContext.RequestServices.GetRequiredService<DAChuyenNganh.Services.DiemKiemThu>().SauKhiLuu("Goc.SauThanhToan");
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
