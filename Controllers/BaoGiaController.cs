using System.Data;
using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DAChuyenNganh.Services;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "NhanVienThuMua,QuanLyKhachSan,KeToan,QuanTriVien")]
public class BaoGiaController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public BaoGiaController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(int yeuCauMuaId)
    {
        var yeuCau = await _coSoDuLieu.YeuCauMua.AsNoTracking()
            .Include(x => x.BoPhan).Include(x=>x.ChiTiet).ThenInclude(x=>x.VatTu)
            .SingleOrDefaultAsync(x => x.Id == yeuCauMuaId && x.TrangThai == "DaPheDuyet");
        if (yeuCau is null)
        {
            return NotFound();
        }

        var baoGia = await _coSoDuLieu.BaoGia.AsNoTracking()
            .Include(x => x.NhaCungCap).Include(x => x.ChiTiet).ThenInclude(x => x.VatTu)
            .Where(x => x.YeuCauMuaId == yeuCauMuaId)
            .OrderBy(x => x.NhaCungCap!.TenNhaCungCap).ToListAsync();
        return View(new SoSanhBaoGiaViewModel
        {
            YeuCauMua = yeuCau,
            DaCoDonDatHang = await _coSoDuLieu.DonDatHang.AnyAsync(x => x.YeuCauMuaId == yeuCauMuaId),
            BaoGia = baoGia.Select(x => new BaoGiaSoSanhViewModel
            {
                BaoGia = x,
                TongTien = x.ChiTiet.Sum(y => y.SoLuong * y.DonGia)
            }).ToList()
        });
    }

    [HttpGet]
    [Authorize(Roles=VaiTroHeThong.NhanVienThuMua)]
    public async Task<IActionResult> ThemMoi(int yeuCauMuaId)
    {
        var yeuCau = await _coSoDuLieu.YeuCauMua.AsNoTracking()
            .Include(x => x.ChiTiet).ThenInclude(x => x.VatTu)
            .SingleOrDefaultAsync(x => x.Id == yeuCauMuaId && x.TrangThai == "DaPheDuyet");
        if (yeuCau is null)
        {
            return NotFound();
        }

        var moHinh = new BaoGiaFormViewModel
        {
            YeuCauMuaId = yeuCau.Id,
            SoYeuCau = yeuCau.SoYeuCau,
            ChiTiet = yeuCau.ChiTiet.Select(x => new ChiTietBaoGiaInputViewModel
            {
                VatTuId = x.VatTuId,
                TenVatTu = $"{x.VatTu?.MaVatTu} - {x.VatTu?.TenVatTu}",
                SoLuong = x.SoLuong
            }).ToList()
        };
        return View(await NapNhaCungCapAsync(moHinh));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles=VaiTroHeThong.NhanVienThuMua)]
    public async Task<IActionResult> ThemMoi(BaoGiaFormViewModel moHinh)
    {
        var yeuCau = await _coSoDuLieu.YeuCauMua.AsNoTracking()
            .Include(x => x.ChiTiet)
            .SingleOrDefaultAsync(x => x.Id == moHinh.YeuCauMuaId && x.TrangThai == "DaPheDuyet");
        if (yeuCau is null)
        {
            return Conflict("Chỉ yêu cầu đã được phê duyệt mới có thể nhận báo giá.");
        }

        if (moHinh.NgayHetHan.HasValue && moHinh.NgayHetHan.Value.Date < moHinh.NgayBaoGia.Date)
        {
            ModelState.AddModelError(nameof(moHinh.NgayHetHan), "Ngày hết hạn không được trước ngày báo giá.");
        }

        var chiTietYeuCau = yeuCau.ChiTiet.ToDictionary(x => x.VatTuId, x => x.SoLuong);
        if (moHinh.ChiTiet.Count != chiTietYeuCau.Count ||
            moHinh.ChiTiet.Select(x => x.VatTuId).Distinct().Count() != moHinh.ChiTiet.Count ||
            moHinh.ChiTiet.Any(x => !chiTietYeuCau.TryGetValue(x.VatTuId, out var soLuong) || soLuong != x.SoLuong))
        {
            ModelState.AddModelError(nameof(moHinh.ChiTiet), "Báo giá phải bao gồm đúng các vật tư và số lượng trong yêu cầu.");
        }

        if (!await _coSoDuLieu.NhaCungCap.AnyAsync(x => x.Id == moHinh.NhaCungCapId && x.DangHoatDong))
        {
            ModelState.AddModelError(nameof(moHinh.NhaCungCapId), "Nhà cung cấp không tồn tại hoặc đã ngừng hoạt động.");
        }

        var soBaoGia = (moHinh.SoBaoGia ?? "").Trim();
        if (await _coSoDuLieu.BaoGia.AnyAsync(x => x.SoBaoGia == soBaoGia))
        {
            ModelState.AddModelError(nameof(moHinh.SoBaoGia), "Số báo giá này đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            moHinh.SoYeuCau = yeuCau.SoYeuCau;
            return View(await NapNhaCungCapAsync(moHinh));
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        var baoGia = new BaoGia
        {
            SoBaoGia = soBaoGia,
            YeuCauMuaId = yeuCau.Id,
            NhaCungCapId = moHinh.NhaCungCapId,
            NgayBaoGia = moHinh.NgayBaoGia.Date,
            NgayHetHan = moHinh.NgayHetHan?.Date,
            ThoiGianGiaoHangNgay = moHinh.ThoiGianGiaoHangNgay,
            DieuKienThanhToan=moHinh.DieuKienThanhToan?.Trim(),DieuKienGiaoNhan=moHinh.DieuKienGiaoNhan?.Trim(),
            ChiTiet = moHinh.ChiTiet.Select(x => new ChiTietBaoGia
            {
                VatTuId = x.VatTuId,
                SoLuong = x.SoLuong,
                DonGia = x.DonGia
            }).ToList()
        };
        _coSoDuLieu.BaoGia.Add(baoGia);
        _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac
        {
            NguoiDungId = nguoiDungId,
            NghiepVu = "BaoGia",
            HanhDong = "TaoBaoGia",
            MaChungTu = baoGia.SoBaoGia,
            ThoiDiem = DateTime.UtcNow
        });
        await _coSoDuLieu.SaveChangesAsync();
        await giaoDich.CommitAsync();
        TempData["ThongBao"] = "Đã ghi nhận báo giá.";
        return RedirectToAction(nameof(DanhSach), new { yeuCauMuaId = yeuCau.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles=VaiTroHeThong.NhanVienThuMua)]
    public async Task<IActionResult> LuaChon(LuaChonBaoGiaViewModel moHinh)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(DanhSach), new { yeuCauMuaId = await LayYeuCauMuaIdAsync(moHinh.BaoGiaId) });
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        var baoGia = await _coSoDuLieu.BaoGia.SingleOrDefaultAsync(x => x.Id == moHinh.BaoGiaId);
        if (baoGia is null)
        {
            return NotFound();
        }

        if (baoGia.NgayHetHan.HasValue && baoGia.NgayHetHan.Value.Date < DateTime.Today)
            return Conflict("Báo giá đã hết hiệu lực. Vui lòng chọn báo giá khác.");

        if (!await _coSoDuLieu.YeuCauMua.AnyAsync(x =>
                x.Id == baoGia.YeuCauMuaId && x.TrangThai == "DaPheDuyet"))
        {
            return Conflict("Yêu cầu mua không còn ở trạng thái đã phê duyệt.");
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        await QuyUoc.KhoaYeuCau(_coSoDuLieu,baoGia.YeuCauMuaId);
        if(await _coSoDuLieu.DonDatHang.AnyAsync(x=>x.YeuCauMuaId==baoGia.YeuCauMuaId))return Conflict("Yêu cầu đã có đơn, không thay đổi báo giá nguồn của đơn đã lập.");
        if(baoGia.NgayBaoGia.Date>QuyUoc.HomNay || !await _coSoDuLieu.NhaCungCap.AnyAsync(x=>x.Id==baoGia.NhaCungCapId && x.DangHoatDong))return Conflict("Báo giá chưa có hiệu lực hoặc nhà cung cấp đã ngừng dùng.");
        var dongNguon=await _coSoDuLieu.ChiTietYeuCauMua.Where(x=>x.YeuCauMuaId==baoGia.YeuCauMuaId).ToDictionaryAsync(x=>x.VatTuId,x=>x.SoLuong);
        var dongGia=await _coSoDuLieu.ChiTietBaoGia.Where(x=>x.BaoGiaId==baoGia.Id).Include(x=>x.VatTu).ToListAsync();
        if(dongNguon.Count==0 || dongGia.Count!=dongNguon.Count || dongGia.Any(x=>!dongNguon.ContainsKey(x.VatTuId)||x.SoLuong!=dongNguon[x.VatTuId]||x.DonGia<=0||!QuyUoc.LuongHopLe(x.SoLuong,x.VatTu?.DonViTinh)))return Conflict("Báo giá cần đủ các dòng và đúng khối lượng so sánh của yêu cầu, đúng quy cách và đơn giá dương.");
        var baoGiaCungYeuCau = await _coSoDuLieu.BaoGia
            .Where(x => x.YeuCauMuaId == baoGia.YeuCauMuaId).ToListAsync();
        foreach (var muc in baoGiaCungYeuCau)
        {
            if (muc.Id != baoGia.Id)
            {
                muc.DuocChon = false;
            }
        }

        await _coSoDuLieu.SaveChangesAsync();
        baoGia.DuocChon = true;
        baoGia.LyDoLuaChon = moHinh.LyDoLuaChon.Trim();
        baoGia.NguoiLuaChonId=nguoiDungId;baoGia.ThoiDiemLuaChon=DateTime.UtcNow;
        _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac
        {
            NguoiDungId = nguoiDungId,
            NghiepVu = "BaoGia",
            HanhDong = "LuaChonNhaCungCap",
            MaChungTu = baoGia.SoBaoGia,
            ChiTiet = moHinh.LyDoLuaChon.Trim(),
            ThoiDiem = DateTime.UtcNow
        });
        await _coSoDuLieu.SaveChangesAsync();
        await giaoDich.CommitAsync();
        TempData["ThongBao"] = "Đã ghi nhận lựa chọn và lý do.";
        return RedirectToAction(nameof(DanhSach), new { yeuCauMuaId = baoGia.YeuCauMuaId });
    }

    private async Task<int> LayYeuCauMuaIdAsync(int baoGiaId)
    {
        var yeuCauMuaId = await _coSoDuLieu.BaoGia.Where(x => x.Id == baoGiaId)
            .Select(x => (int?)x.YeuCauMuaId).SingleOrDefaultAsync();
        return yeuCauMuaId ?? 0;
    }

    private async Task<BaoGiaFormViewModel> NapNhaCungCapAsync(BaoGiaFormViewModel moHinh)
    {
        moHinh.NhaCungCap = await _coSoDuLieu.NhaCungCap.AsNoTracking()
            .Where(x => x.DangHoatDong).OrderBy(x => x.TenNhaCungCap)
            .Select(x => new SelectListItem(x.TenNhaCungCap, x.Id.ToString(), x.Id == moHinh.NhaCungCapId))
            .ToListAsync();
        return moHinh;
    }
}
