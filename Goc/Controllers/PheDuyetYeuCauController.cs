using System.Security.Claims;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAChuyenNganh.Goc.Services;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize(Roles = "QuanTriVien,NguoiPheDuyet")]
public class PheDuyetYeuCauController : Controller
{
    private readonly CoSoDuLieuGoc _coSoDuLieu;
    private readonly ChungTuXacThucService _xacThuc;

    public PheDuyetYeuCauController(CoSoDuLieuGoc coSoDuLieu, ChungTuXacThucService xacThuc)
    {
        _coSoDuLieu = coSoDuLieu;
        _xacThuc = xacThuc;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        var yeuCau = await _coSoDuLieu.YeuCauMua.AsNoTracking().Include(x => x.BoPhan)
            .Where(x => x.TrangThai == "ChoPheDuyet")
            .OrderBy(x => x.NgayCanHang).ThenBy(x=>x.Id).TrangAsync(this);
        return View(new DanhSachYeuCauMuaViewModel { YeuCauMua = yeuCau });
    }

    [Authorize(Roles = VaiTroHeThong.NguoiPheDuyet)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PheDuyet(int id, string? xacThucId)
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
        if(yeuCau.NguoiTaoId==nguoiDungId)return Forbid();

        if (string.IsNullOrWhiteSpace(xacThucId))
            return RedirectToAction("XacNhan", "XacThucPheDuyet", new { loai="YeuCau", id });
        var phuongThuc = await _xacThuc.DungBangChungAsync(xacThucId,"YeuCau",id);
        if (phuongThuc is null) return BadRequest("Xác thực không hợp lệ hoặc đã hết hạn. Vui lòng xác thực lại.");

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        yeuCau.TrangThai = "DaPheDuyet";
        _coSoDuLieu.LichSuPheDuyetYeuCau.Add(new LichSuPheDuyetYeuCau
        {
            YeuCauMuaId = yeuCau.Id,
            NguoiThucHienId = nguoiDungId,
            HanhDong = "PheDuyet",
            LyDo = "Đã xác thực bằng " + (phuongThuc == "Passkey" ? "Windows Hello/passkey." : "mã email."),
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
        if(yeuCau.NguoiTaoId==nguoiDungId)return Forbid();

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
