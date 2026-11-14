using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,NguoiPheDuyet")]
public class PheDuyetDonHangController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public PheDuyetDonHangController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        var donDatHang = await _coSoDuLieu.DonDatHang.AsNoTracking()
            .Include(x => x.YeuCauMua).Include(x => x.NhaCungCap)
            .Where(x => x.TrangThai == "ChoPheDuyet")
            .OrderBy(x => x.NgayLap).ToListAsync();
        return View(new DanhSachDonDatHangViewModel { DonDatHang = donDatHang });
    }

    [Authorize(Roles = VaiTroHeThong.NguoiPheDuyet)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PheDuyet(int id)
    {
        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        var donDatHang = await _coSoDuLieu.DonDatHang.SingleOrDefaultAsync(x => x.Id == id);
        if (donDatHang is null)
        {
            return NotFound();
        }

        if (donDatHang.TrangThai != "ChoPheDuyet")
        {
            return Conflict("Chỉ đơn đang chờ duyệt mới có thể được phê duyệt.");
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        donDatHang.TrangThai = "DaPheDuyet";
        _coSoDuLieu.LichSuPheDuyetDonHang.Add(new LichSuPheDuyetDonHang
        {
            DonDatHangId = donDatHang.Id,
            NguoiThucHienId = nguoiDungId,
            HanhDong = "PheDuyet",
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
            return Conflict("Đơn vừa được cập nhật bởi người khác. Hãy tải lại danh sách.");
        }

        TempData["ThongBao"] = $"Đã phê duyệt đơn {donDatHang.SoDonDatHang}.";
        return RedirectToAction(nameof(DanhSach));
    }

    [Authorize(Roles = VaiTroHeThong.NguoiPheDuyet)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TuChoi(TuChoiDonDatHangViewModel moHinh)
    {
        if (!ModelState.IsValid)
        {
            TempData["Loi"] = "Lý do từ chối là bắt buộc.";
            return RedirectToAction(nameof(DanhSach));
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        var donDatHang = await _coSoDuLieu.DonDatHang.SingleOrDefaultAsync(x => x.Id == moHinh.Id);
        if (donDatHang is null)
        {
            return NotFound();
        }

        if (donDatHang.TrangThai != "ChoPheDuyet")
        {
            return Conflict("Chỉ đơn đang chờ duyệt mới có thể bị từ chối.");
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        donDatHang.TrangThai = "TuChoi";
        _coSoDuLieu.LichSuPheDuyetDonHang.Add(new LichSuPheDuyetDonHang
        {
            DonDatHangId = donDatHang.Id,
            NguoiThucHienId = nguoiDungId,
            HanhDong = "TuChoi",
            LyDo = moHinh.LyDo.Trim(),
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
            return Conflict("Đơn vừa được xử lý bởi người khác. Hãy tải lại danh sách.");
        }

        TempData["ThongBao"] = $"Đã từ chối đơn {donDatHang.SoDonDatHang}.";
        return RedirectToAction(nameof(DanhSach));
    }
}
