using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,KeToan")]
public class HoaDonMuaHangController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public HoaDonMuaHangController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        var hoaDon = await _coSoDuLieu.HoaDonMuaHang.AsNoTracking()
            .Include(x => x.DonDatHang).Include(x => x.NhaCungCap)
            .OrderByDescending(x => x.NgayHoaDon).ToListAsync();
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
            .Include(x => x.NhaCungCap).Include(x => x.ChiTiet)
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
            TongTien = moHinh.ChiTiet.Sum(x => x.SoLuong * x.DonGia),
            TrangThai = "ChoDoiChieu",
            ChiTiet = moHinh.ChiTiet.Select(x => new ChiTietHoaDonMuaHang
            {
                ChiTietDonDatHangId = x.ChiTietDonDatHangId,
                SoLuong = x.SoLuong,
                DonGia = x.DonGia
            }).ToList()
        };
        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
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
            .Where(x => x.HoaDonMuaHangId == id).OrderByDescending(x => x.ThoiDiem).ToListAsync();
        return View(new ChiTietHoaDonViewModel { HoaDon = hoaDon, KetQuaDoiChieu = ketQua });
    }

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
            ChiTiet = donDatHang.ChiTiet.Where(x => soLuongDaNhan.GetValueOrDefault(x.Id) > 0)
                .Select(x =>
                {
                    var giaTri = giaTriNhap?.SingleOrDefault(y => y.ChiTietDonDatHangId == x.Id);
                    return new ChiTietHoaDonInputViewModel
                    {
                        ChiTietDonDatHangId = x.Id,
                        TenVatTu = $"{x.VatTu?.MaVatTu} - {x.VatTu?.TenVatTu}",
                        SoLuongDaNhan = soLuongDaNhan.GetValueOrDefault(x.Id),
                        SoLuong = giaTri?.SoLuong ?? soLuongDaNhan.GetValueOrDefault(x.Id),
                        DonGia = giaTri?.DonGia ?? x.DonGia
                    };
                }).ToList()
        };
    }
}
