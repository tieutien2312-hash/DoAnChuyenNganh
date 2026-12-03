using System.Data;
using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,NhanVienThuMua,NguoiPheDuyet,NhanVienKho,KeToan")]
public class DonDatHangController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;
    private readonly ILogger<DonDatHangController> _logger;

    public DonDatHangController(QuanLyThuMuaDbContext coSoDuLieu, ILogger<DonDatHangController> logger)
    {
        _coSoDuLieu = coSoDuLieu;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(string? tuKhoa, string? trangThai)
    {
        var query=DonDatHangDuocXem().AsNoTracking().Include(x=>x.NhaCungCap).Include(x=>x.YeuCauMua).AsQueryable();
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa=tuKhoa.Trim();
            query=query.Where(x=>x.SoDonDatHang.Contains(tuKhoa) || x.NhaCungCap!.TenNhaCungCap.Contains(tuKhoa));
        }
        if (!string.IsNullOrWhiteSpace(trangThai)) query=query.Where(x=>x.TrangThai==trangThai);
        var donDatHang=await query.OrderByDescending(x=>x.NgayLap).ToListAsync();
        return View(new DanhSachDonDatHangViewModel { DonDatHang = donDatHang });
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienThuMua)]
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

    [Authorize(Roles = VaiTroHeThong.NhanVienThuMua)]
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
        else if (baoGia.NgayHetHan.HasValue && baoGia.NgayHetHan.Value.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(moHinh.BaoGiaId), "Báo giá đã hết hạn.");
        }
        else if (baoGia.NhaCungCap is not { DangHoatDong:true })
            ModelState.AddModelError(nameof(moHinh.BaoGiaId), "Nhà cung cấp đã ngừng giao dịch.");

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
            TongTien = baoGia.ChiTiet.Sum(x => x.SoLuong * x.DonGia),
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

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var donDatHang = await DonDatHangDuocXem().AsNoTracking()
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
            .Select(x => new { ChiTietDonDatHangId = x.Key, SoLuong = x.Sum(y => y.SoLuongThucNhan) })
            .ToDictionaryAsync(x => x.ChiTietDonDatHangId, x => x.SoLuong);
        return View(new ChiTietDonDatHangViewModel
        {
            DonDatHang = donDatHang,
            SoLuongDaNhan = soLuongDaNhanTheoDong.Values.Sum(),
            SoLuongDaNhanTheoDong = soLuongDaNhanTheoDong,
            LichSu = await _coSoDuLieu.LichSuPheDuyetDonHang.AsNoTracking()
                .Where(x=>x.DonDatHangId==id).OrderBy(x=>x.ThoiDiem).ThenBy(x=>x.Id)
                .Select(x=>new LichSuXuLyViewModel(x.HanhDong,x.ThoiDiem,
                    _coSoDuLieu.Users.Where(u=>u.Id==x.NguoiThucHienId).Select(u=>u.HoTen).FirstOrDefault()??x.NguoiThucHienId,x.LyDo)).ToListAsync()
        });
    }

    private IQueryable<DonDatHang> DonDatHangDuocXem()
    {
        if (User.IsInRole(VaiTroHeThong.QuanTriVien) ||
            User.IsInRole(VaiTroHeThong.NhanVienThuMua) ||
            User.IsInRole(VaiTroHeThong.NguoiPheDuyet))
        {
            return _coSoDuLieu.DonDatHang;
        }

        return _coSoDuLieu.DonDatHang.Where(don => don.TrangThai == "DaPheDuyet" ||
            don.TrangThai == "DaGiaoMotPhan" || don.TrangThai == "DaGiaoDu");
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
