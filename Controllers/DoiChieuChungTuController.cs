using System.Data;
using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,KeToan")]
public class DoiChieuChungTuController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public DoiChieuChungTuController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        var hoaDon = await _coSoDuLieu.HoaDonMuaHang.AsNoTracking()
            .Include(x => x.DonDatHang).Include(x => x.NhaCungCap)
            .Where(x => x.TrangThai != "HopLe")
            .OrderBy(x => x.NgayHoaDon).ToListAsync();
        return View(new DanhSachHoaDonViewModel { HoaDon = hoaDon });
    }

    [Authorize(Roles = VaiTroHeThong.KeToan)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiChieu(int id)
    {
        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var hoaDon = await _coSoDuLieu.HoaDonMuaHang
            .Include(x => x.DonDatHang).Include(x => x.ChiTiet)
            .SingleOrDefaultAsync(x => x.Id == id);
        if (hoaDon is null)
        {
            return NotFound();
        }

        if (hoaDon.TrangThai == "HopLe")
        {
            return Conflict("Hóa đơn đã được đối chiếu hợp lệ.");
        }

        var dongDonIds = hoaDon.ChiTiet.Select(x => x.ChiTietDonDatHangId).Distinct().ToList();
        var donHang = hoaDon.DonDatHang;
        var dongDon = donHang is null
            ? []
            : await _coSoDuLieu.ChiTietDonDatHang.AsNoTracking()
                .Where(x => x.DonDatHangId == donHang.Id && dongDonIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id);
        var soLuongNhan = await _coSoDuLieu.ChiTietPhieuNhap.AsNoTracking()
            .Where(x => dongDonIds.Contains(x.ChiTietDonDatHangId))
            .GroupBy(x => x.ChiTietDonDatHangId)
            .Select(x => new { Id = x.Key, SoLuong = x.Sum(y => y.SoLuongThucNhan - y.SoLuongHong) })
            .ToDictionaryAsync(x => x.Id, x => x.SoLuong);
        var soLuongDaLapHoaDon = await _coSoDuLieu.ChiTietHoaDonMuaHang.AsNoTracking()
            .Where(x => dongDonIds.Contains(x.ChiTietDonDatHangId) &&
                        x.HoaDonMuaHangId != hoaDon.Id &&
                        x.HoaDonMuaHang!.TrangThai == "HopLe")
            .GroupBy(x => x.ChiTietDonDatHangId)
            .Select(x => new { Id = x.Key, SoLuong = x.Sum(y => y.SoLuong) })
            .ToDictionaryAsync(x => x.Id, x => x.SoLuong);

        decimal chenhLechSoLuong = 0;
        decimal chenhLechDonGia = 0;
        var donGiaHopLe = true;
        var dongHopLe = true;
        foreach (var dong in hoaDon.ChiTiet)
        {
            if (!dongDon.TryGetValue(dong.ChiTietDonDatHangId, out var dongDatHang))
            {
                dongHopLe = false;
                chenhLechSoLuong += dong.SoLuong;
                continue;
            }

            var soLuongConDuocLapHoaDon = Math.Max(0,
                soLuongNhan.GetValueOrDefault(dong.ChiTietDonDatHangId) -
                soLuongDaLapHoaDon.GetValueOrDefault(dong.ChiTietDonDatHangId));
            chenhLechSoLuong += Math.Max(0, dong.SoLuong - soLuongConDuocLapHoaDon);
            var chenhLechDong = (dong.DonGia - dongDatHang.DonGia) * dong.SoLuong;
            chenhLechDonGia += chenhLechDong;
            if (dong.DonGia != dongDatHang.DonGia)
            {
                donGiaHopLe = false;
            }
        }

        var tongTienChiTiet = hoaDon.ChiTiet.Sum(x => x.SoLuong * x.DonGia);
        var tongTienHopLe = tongTienChiTiet == hoaDon.TongTien;
        var nhaCungCapHopLe = donHang is not null && hoaDon.NhaCungCapId == donHang.NhaCungCapId;
        var hopLe = chenhLechSoLuong == 0 && donGiaHopLe && tongTienHopLe && nhaCungCapHopLe && dongHopLe;
        var ghiChu = hopLe
            ? "Đơn đặt hàng, số lượng đã nhận và hóa đơn khớp."
            : $"Không khớp: số lượng vượt khả dụng {chenhLechSoLuong:N3}; chênh lệch đơn giá {chenhLechDonGia:N2}; nhà cung cấp khớp: {nhaCungCapHopLe}.";

        _coSoDuLieu.KetQuaDoiChieu.Add(new KetQuaDoiChieu
        {
            HoaDonMuaHangId = hoaDon.Id,
            ThoiDiem = DateTime.UtcNow,
            HopLe = hopLe,
            ChenhLechSoLuong = chenhLechSoLuong,
            ChenhLechDonGia = chenhLechDonGia,
            GhiChu = ghiChu,
            NguoiPheDuyetNgoaiLeId = null
        });
        hoaDon.TrangThai = hopLe ? "HopLe" : "KhongHopLe";
        if (hopLe)
        {
            var daCoCongNo = await _coSoDuLieu.CongNoPhaiTra.AnyAsync(x => x.HoaDonMuaHangId == hoaDon.Id);
            if (daCoCongNo)
            {
                return Conflict("Hóa đơn đã có công nợ; không thể tạo trùng khoản phải trả.");
            }

            _coSoDuLieu.CongNoPhaiTra.Add(new CongNoPhaiTra
            {
                HoaDonMuaHangId = hoaDon.Id,
                NhaCungCapId = hoaDon.NhaCungCapId,
                TongTienPhaiTra = hoaDon.TongTien,
                HanThanhToan = hoaDon.HanThanhToan
            });
        }

        _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac
        {
            NguoiDungId = nguoiDungId,
            NghiepVu = "DoiChieu",
            HanhDong = hopLe ? "DoiChieuHopLe" : "DoiChieuKhongHopLe",
            MaChungTu = hoaDon.SoHoaDon,
            ChiTiet = ghiChu,
            ThoiDiem = DateTime.UtcNow
        });
        try
        {
            await _coSoDuLieu.SaveChangesAsync();
            await giaoDich.CommitAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            await giaoDich.RollbackAsync();
            return Conflict("Hóa đơn vừa được xử lý bởi người khác. Hãy tải lại danh sách.");
        }

        TempData[hopLe ? "ThongBao" : "Loi"] = hopLe
            ? "Đối chiếu thành công; công nợ phải trả đã được tạo."
            : "Đối chiếu chưa đạt; hóa đơn chưa được xác nhận và không phát sinh công nợ.";
        return RedirectToAction("ChiTiet", "HoaDonMuaHang", new { id = hoaDon.Id });
    }
}
