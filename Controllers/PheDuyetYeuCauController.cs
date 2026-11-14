using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,NguoiPheDuyet")]
public class PheDuyetYeuCauController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public PheDuyetYeuCauController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        var yeuCau = await _coSoDuLieu.YeuCauMua.AsNoTracking().Include(x => x.BoPhan)
            .Where(x => x.TrangThai == "ChoPheDuyet")
            .OrderBy(x => x.NgayTao).ToListAsync();
        return View(new DanhSachYeuCauMuaViewModel { YeuCauMua = yeuCau });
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

        var yeuCau = await _coSoDuLieu.YeuCauMua.SingleOrDefaultAsync(x => x.Id == id);
        if (yeuCau is null)
        {
            return NotFound();
        }

        if (yeuCau.TrangThai != "ChoPheDuyet")
        {
            return Conflict("Chỉ yêu cầu đang chờ duyệt mới có thể được phê duyệt.");
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        yeuCau.TrangThai = "DaPheDuyet";
        _coSoDuLieu.LichSuPheDuyetYeuCau.Add(new LichSuPheDuyetYeuCau
        {
            YeuCauMuaId = yeuCau.Id,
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
            return Conflict("Yêu cầu vừa được xử lý bởi người khác. Hãy tải lại danh sách.");
        }

        TempData["ThongBao"] = $"Đã phê duyệt yêu cầu {yeuCau.SoYeuCau}.";
        return RedirectToAction(nameof(DanhSach));
    }

    [Authorize(Roles = VaiTroHeThong.NguoiPheDuyet)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TuChoi(TuChoiYeuCauViewModel moHinh)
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

        var yeuCau = await _coSoDuLieu.YeuCauMua.SingleOrDefaultAsync(x => x.Id == moHinh.Id);
        if (yeuCau is null)
        {
            return NotFound();
        }

        if (yeuCau.TrangThai != "ChoPheDuyet")
        {
            return Conflict("Chỉ yêu cầu đang chờ duyệt mới có thể bị từ chối.");
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        yeuCau.TrangThai = "TuChoi";
        _coSoDuLieu.LichSuPheDuyetYeuCau.Add(new LichSuPheDuyetYeuCau
        {
            YeuCauMuaId = yeuCau.Id,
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
            return Conflict("Yêu cầu vừa được xử lý bởi người khác. Hãy tải lại danh sách.");
        }

        TempData["ThongBao"] = $"Đã từ chối yêu cầu {yeuCau.SoYeuCau}.";
        return RedirectToAction(nameof(DanhSach));
    }
}
