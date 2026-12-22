using System.Data;
using System.Security.Claims;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize(Roles = "QuanTriVien,NhanVienThuMua,NguoiPheDuyet,NhanVienKho,KeToan")]
public class DonDatHangController : Controller
{
    private readonly CoSoDuLieuGoc _coSoDuLieu;
    private readonly ILogger<DonDatHangController> _logger;

    public DonDatHangController(CoSoDuLieuGoc coSoDuLieu, ILogger<DonDatHangController> logger)
    {
        _coSoDuLieu = coSoDuLieu;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        var donDatHang = await _coSoDuLieu.DonDatHang.AsNoTracking()
            .Include(x => x.NhaCungCap).Include(x => x.YeuCauMua)
            .OrderByDescending(x => x.NgayLap).ToListAsync();
        return View(new DanhSachDonDatHangViewModel { DonDatHang = donDatHang });
    }

    [Authorize(Roles = "QuanTriVien,NhanVienThuMua")]
    [HttpGet]
    public async Task<IActionResult> ThemMoi(int yeuCauMuaId)
    {
        var yeuCau = await _coSoDuLieu.YeuCauMua.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == yeuCauMuaId && x.TrangThai == "DaPheDuyet");
        if (yeuCau is null)
        {
            return NotFound();
        }

        if (await _coSoDuLieu.DonDatHang.AnyAsync(x => x.YeuCauMuaId == yeuCauMuaId))
        {
            return Conflict("Yêu cầu này đã có đơn đặt hàng.");
        }

        var moHinh = new DonDatHangFormViewModel { YeuCauMuaId = yeuCau.Id, SoYeuCau = yeuCau.SoYeuCau };
        return View(await NapBaoGiaDaChonAsync(moHinh));
    }

    [Authorize(Roles = "QuanTriVien,NhanVienThuMua")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemMoi(DonDatHangFormViewModel moHinh)
    {
        var yeuCau = await _coSoDuLieu.YeuCauMua.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == moHinh.YeuCauMuaId && x.TrangThai == "DaPheDuyet");
        if (yeuCau is null)
        {
            return Conflict("Chỉ yêu cầu đã được phê duyệt mới có thể lập đơn.");
        }

        var baoGia = await _coSoDuLieu.BaoGia.AsNoTracking().Include(x => x.ChiTiet)
            .Include(x => x.NhaCungCap)
            .SingleOrDefaultAsync(x => x.Id == moHinh.BaoGiaId &&
                                       x.YeuCauMuaId == yeuCau.Id && x.DuocChon);
        if (baoGia is null)
        {
            ModelState.AddModelError(nameof(moHinh.BaoGiaId), "Báo giá đã chọn không hợp lệ.");
        }
        else if (baoGia.NgayBaoGia.Date > DAChuyenNganh.Services.QuyUoc.HomNay ||
                 (baoGia.NgayHetHan.HasValue && baoGia.NgayHetHan.Value.Date < DAChuyenNganh.Services.QuyUoc.HomNay))
        {
            ModelState.AddModelError(nameof(moHinh.BaoGiaId), "Báo giá chưa có hiệu lực hoặc đã hết hạn.");
        }
        else if (baoGia.NhaCungCap is not { DangHoatDong: true })
            ModelState.AddModelError(nameof(moHinh.BaoGiaId), "Nhà cung cấp đã ngừng hoạt động; cần chọn báo giá phù hợp khác.");
        if (baoGia is not null && baoGia.ChiTiet.Sum(x => DAChuyenNganh.Goc.Models.TienTe.ThanhTien(x.SoLuong, x.DonGia)) > DAChuyenNganh.Goc.Models.TienTe.GioiHanSoTien)
            ModelState.AddModelError(nameof(moHinh.BaoGiaId), "Giá trị báo giá vượt giới hạn lưu trữ của đơn hàng.");

        if (await _coSoDuLieu.DonDatHang.AnyAsync(x => x.YeuCauMuaId == yeuCau.Id))
        {
            return Conflict("Yêu cầu này đã có đơn đặt hàng.");
        }

        if (!ModelState.IsValid)
        {
            moHinh.SoYeuCau = yeuCau.SoYeuCau;
            return View(await NapBaoGiaDaChonAsync(moHinh));
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId) || baoGia is null)
        {
            return Forbid();
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        await DAChuyenNganh.Goc.Services.GiaoDichNghiepVu.KhoaYeuCauAsync(_coSoDuLieu, yeuCau.Id);
        // Đọc lại dưới khóa để lựa chọn báo giá và lập đơn không thể chen ngang nhau.
        baoGia = await _coSoDuLieu.BaoGia.AsNoTracking().Include(x => x.ChiTiet).Include(x => x.NhaCungCap)
            .SingleOrDefaultAsync(x => x.Id == moHinh.BaoGiaId && x.YeuCauMuaId == yeuCau.Id && x.DuocChon);
        if (baoGia is null || baoGia.NgayBaoGia.Date > DAChuyenNganh.Services.QuyUoc.HomNay ||
            baoGia.NgayHetHan?.Date < DAChuyenNganh.Services.QuyUoc.HomNay || baoGia.NhaCungCap is not { DangHoatDong: true })
            return Conflict("Báo giá nguồn vừa thay đổi hoặc không còn phù hợp. Hãy tải lại trang.");
        if (await _coSoDuLieu.DonDatHang.AnyAsync(x => x.YeuCauMuaId == yeuCau.Id))
        {
            return Conflict("Yêu cầu này đã có đơn đặt hàng.");
        }

        var donDatHang = new DonDatHang
        {
            SoDonDatHang = $"DDH-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..25],
            YeuCauMuaId = yeuCau.Id,
            NhaCungCapId = baoGia.NhaCungCapId,
            BaoGiaId = baoGia.Id,
            NgayLap = DateTime.UtcNow,
            TrangThai = "ChoPheDuyet",
            TongTien = baoGia.ChiTiet.Sum(x => DAChuyenNganh.Goc.Models.TienTe.ThanhTien(x.SoLuong, x.DonGia)),
            NguoiTaoId = nguoiDungId,
            ChiTiet = baoGia.ChiTiet.Select(x => new ChiTietDonDatHang
            {
                VatTuId = x.VatTuId,
                SoLuong = x.SoLuong,
                DonGia = x.DonGia
            }).ToList()
        };
        _coSoDuLieu.DonDatHang.Add(donDatHang);
        _coSoDuLieu.LichSuPheDuyetDonHang.Add(new LichSuPheDuyetDonHang
        {
            DonDatHang = donDatHang,
            NguoiThucHienId = nguoiDungId,
            HanhDong = "GuiDuyet",
            ThoiDiem = DateTime.UtcNow
        });
        _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac
        {
            NguoiDungId = nguoiDungId,
            NghiepVu = "DonDatHang",
            HanhDong = "TaoDon",
            MaChungTu = donDatHang.SoDonDatHang,
            ChiTiet = $"Báo giá {baoGia.SoBaoGia}; tổng tiền {donDatHang.TongTien}",
            ThoiDiem = DateTime.UtcNow
        });
        try
        {
            await _coSoDuLieu.SaveChangesAsync();
            HttpContext.RequestServices.GetRequiredService<DAChuyenNganh.Services.DiemKiemThu>().SauKhiLuu("Goc.SauTaoDon");
            await giaoDich.CommitAsync();
        }
        catch (DbUpdateException loi)
        {
            _logger.LogError(loi, "Không thể lưu đơn đặt hàng cho yêu cầu {YeuCauMuaId}.", yeuCau.Id);
            await giaoDich.RollbackAsync();
            return Conflict("Yêu cầu vừa được chuyển thành đơn hàng hoặc không còn hợp lệ. Hãy tải lại trang.");
        }
        TempData["ThongBao"] = $"Đã lập đơn {donDatHang.SoDonDatHang} và gửi phê duyệt.";
        return RedirectToAction(nameof(ChiTiet), new { id = donDatHang.Id });
    }

    [Authorize(Roles = "QuanTriVien,NhanVienThuMua")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuiDuyet(int id)
    {
        var actor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var order = await _coSoDuLieu.DonDatHang.Include(x => x.BaoGia).Include(x => x.NhaCungCap).SingleOrDefaultAsync(x => x.Id == id);
        if (order is null) return NotFound();
        if (string.IsNullOrWhiteSpace(actor) || (order.NguoiTaoId != actor && !User.IsInRole(VaiTroHeThong.QuanTriVien))) return Forbid();
        if (order.TrangThai != "Nhap") return Conflict("Chỉ đơn nháp mới có thể gửi duyệt.");
        if (order.BaoGia is null || !order.BaoGia.DuocChon || order.BaoGia.NgayBaoGia.Date > DAChuyenNganh.Services.QuyUoc.HomNay || order.BaoGia.NgayHetHan?.Date < DAChuyenNganh.Services.QuyUoc.HomNay || order.NhaCungCap is not { DangHoatDong: true })
            return Conflict("Cần báo giá đã chọn còn hiệu lực trước khi gửi duyệt.");
        order.TrangThai = "ChoPheDuyet";
        _coSoDuLieu.LichSuPheDuyetDonHang.Add(new LichSuPheDuyetDonHang { DonDatHangId = id, NguoiThucHienId = actor, HanhDong = "GuiDuyet", ThoiDiem = DateTime.UtcNow });
        try { await _coSoDuLieu.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict("Đơn vừa được xử lý. Hãy mở lại để xem trạng thái mới."); }
        TempData["ThongBao"] = "Đã gửi đơn đặt hàng để phê duyệt.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var donDatHang = await _coSoDuLieu.DonDatHang.AsNoTracking()
            .Include(x => x.NhaCungCap).Include(x => x.YeuCauMua)
            .Include(x => x.ChiTiet).ThenInclude(x => x.VatTu)
            .SingleOrDefaultAsync(x => x.Id == id);
        if (donDatHang is null)
        {
            return NotFound();
        }

        var soLuongDaNhanTheoDong = await _coSoDuLieu.ChiTietPhieuNhap.AsNoTracking()
            .Where(x => x.ChiTietDonDatHang!.DonDatHangId == id)
            .GroupBy(x => x.ChiTietDonDatHangId)
            .Select(x => new { ChiTietDonDatHangId = x.Key, SoLuong = x.Sum(y => y.SoLuongThucNhan - y.SoLuongHong) })
            .ToDictionaryAsync(x => x.ChiTietDonDatHangId, x => x.SoLuong);
        return View(new ChiTietDonDatHangViewModel
        {
            DonDatHang = donDatHang,
            SoLuongDaNhan = soLuongDaNhanTheoDong.Values.Sum(),
            SoLuongDaNhanTheoDong = soLuongDaNhanTheoDong
        });
    }

    private async Task<DonDatHangFormViewModel> NapBaoGiaDaChonAsync(DonDatHangFormViewModel moHinh)
    {
        moHinh.BaoGia = await _coSoDuLieu.BaoGia.AsNoTracking()
            .Include(x => x.NhaCungCap)
            .Where(x => x.YeuCauMuaId == moHinh.YeuCauMuaId && x.DuocChon)
            .Select(x => new SelectListItem(
                $"{x.SoBaoGia} - {x.NhaCungCap!.TenNhaCungCap} ({x.ChiTiet.Sum(y => y.SoLuong * y.DonGia):N0} ₫)",
                x.Id.ToString(), x.Id == moHinh.BaoGiaId))
            .ToListAsync();
        return moHinh;
    }
}
