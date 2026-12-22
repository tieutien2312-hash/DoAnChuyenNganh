using System.Data;
using System.Security.Claims;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAChuyenNganh.Goc.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize(Roles = "QuanTriVien,NhanVienKho,KeToan")]
public class NhapHangController : Controller
{
    private readonly CoSoDuLieuGoc _coSoDuLieu;

    public NhapHangController(CoSoDuLieuGoc coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach()
    {
        var phieuNhap = await _coSoDuLieu.PhieuNhapHang.AsNoTracking()
            .Include(x => x.DonDatHang)
            .OrderByDescending(x => x.NgayNhap).ToListAsync();
        return View(new DanhSachPhieuNhapViewModel { PhieuNhap = phieuNhap });
    }

    [HttpGet]
    public async Task<IActionResult> ThemMoi(int donDatHangId)
    {
        var moHinh = await TaoMoHinhPhieuNhapAsync(donDatHangId);
        if (moHinh is null)
        {
            return NotFound();
        }

        return View(moHinh);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemMoi(PhieuNhapFormViewModel moHinh)
    {
        if (!Guid.TryParseExact(moHinh.MaYeuCau, "N", out _))
            ModelState.AddModelError(nameof(moHinh.MaYeuCau), "Mã biểu mẫu không hợp lệ; hãy mở lại màn hình nhận hàng.");
        if (moHinh.NgayNhap.Date > DAChuyenNganh.Services.QuyUoc.HomNay)
        {
            ModelState.AddModelError(nameof(moHinh.NgayNhap), "Ngày nhập không được ở tương lai.");
        }

        if (moHinh.ChiTiet.Select(x => x.ChiTietDonDatHangId).Distinct().Count() != moHinh.ChiTiet.Count)
        {
            ModelState.AddModelError(nameof(moHinh.ChiTiet), "Dòng đơn hàng bị lặp.");
        }

        if (!ModelState.IsValid)
        {
            var moHinhMoi = await TaoMoHinhPhieuNhapAsync(moHinh.DonDatHangId, moHinh.ChiTiet, moHinh.GhiChu);
            return moHinhMoi is null ? NotFound() : View(moHinhMoi);
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        await DAChuyenNganh.Goc.Services.GiaoDichNghiepVu.KhoaDonAsync(_coSoDuLieu, moHinh.DonDatHangId);
        var bienNhan = await _coSoDuLieu.LichSuThaoTac.AsNoTracking().SingleOrDefaultAsync(x =>
            x.NghiepVu == "NhapHang" && x.HanhDong == "BienNhanBieuMau" && x.MaChungTu == $"PN-{moHinh.DonDatHangId}-{moHinh.MaYeuCau}");
        if (bienNhan is not null)
        {
            var saved = System.Text.Json.JsonSerializer.Deserialize<BienNhanNhapHang>(bienNhan.ChiTiet!);
            if (bienNhan.NguoiDungId != nguoiDungId || saved?.DonId != moHinh.DonDatHangId)
                return Conflict("Mã biểu mẫu đã được sử dụng cho chứng từ khác.");
            TempData["ThongBao"] = "Phiếu nhận hàng đã được lưu trước đó; không ghi nhận trùng.";
            return RedirectToAction(nameof(ChiTiet), new { id = saved.PhieuId });
        }
        var donDatHang = await _coSoDuLieu.DonDatHang.Include(x => x.ChiTiet)
            .SingleOrDefaultAsync(x => x.Id == moHinh.DonDatHangId);
        if (donDatHang is null)
        {
            return NotFound();
        }

        if (donDatHang.TrangThai is not ("DaPheDuyet" or "DaGiaoMotPhan"))
        {
            return Conflict("Chỉ đơn đã duyệt và còn hàng cần nhận mới được nhập kho.");
        }

        if (moHinh.NgayNhap.Date < DAChuyenNganh.Services.QuyUoc.GioVietNam(donDatHang.NgayLap).Date)
            ModelState.AddModelError(nameof(moHinh.NgayNhap), "Ngày nhập không được trước ngày lập đơn đặt hàng.");

        var chiTietDonIds = donDatHang.ChiTiet.Select(x => x.Id).ToHashSet();
        if (moHinh.ChiTiet.Any(x => !chiTietDonIds.Contains(x.ChiTietDonDatHangId)))
        {
            return BadRequest("Phiếu nhập chứa dòng không thuộc đơn đặt hàng.");
        }

        var daNhan = await _coSoDuLieu.ChiTietPhieuNhap
            .Where(x => chiTietDonIds.Contains(x.ChiTietDonDatHangId))
            .GroupBy(x => x.ChiTietDonDatHangId)
            .Select(x => new { Id = x.Key, SoLuong = x.Sum(y => y.SoLuongThucNhan), HangTot = x.Sum(y => y.SoLuongThucNhan - y.SoLuongHong) })
            .ToDictionaryAsync(x => x.Id);
        var hoSoDaGiaoBu = await HoSoGiaoBu.DocAsync(_coSoDuLieu, donDatHang.Id);
        var hoSoMoi = new List<HoSoGiaoBu>();
        foreach (var dong in moHinh.ChiTiet)
        {
            var dongDon = donDatHang.ChiTiet.Single(x => x.Id == dong.ChiTietDonDatHangId);
            var daNhanDong = daNhan.GetValueOrDefault(dong.ChiTietDonDatHangId);
            var soLuongDaNhan = daNhanDong?.HangTot ?? 0;
            if (dong.SoLuongHong > dong.SoLuongThucNhan ||
                dong.SoLuongThucNhan + soLuongDaNhan > dongDon.SoLuong)
            {
                ModelState.AddModelError(nameof(moHinh.ChiTiet),
                    $"Số lượng nhận/hỏng vượt giới hạn của dòng {dong.TenVatTu}.");
            }
            var luongGiaoBu = Math.Min(dong.SoLuongThucNhan, Math.Max(0, (daNhanDong?.SoLuong ?? 0) + dong.SoLuongThucNhan - dongDon.SoLuong));
            if (luongGiaoBu > 0)
            {
                if (string.IsNullOrWhiteSpace(moHinh.GhiChu) || moHinh.GhiChu.Length > 300 || string.IsNullOrWhiteSpace(moHinh.XacNhanNhaCungCap))
                    ModelState.AddModelError(nameof(moHinh.GhiChu), "Giao bù hàng hỏng cần lý do tối đa 300 ký tự và thông tin nhà cung cấp xác nhận.");
                var goc = await _coSoDuLieu.ChiTietPhieuNhap.AsNoTracking().Include(x => x.PhieuNhapHang)
                    .SingleOrDefaultAsync(x => x.Id == dong.ChiTietPhieuNhapGocId && x.ChiTietDonDatHangId == dong.ChiTietDonDatHangId && x.PhieuNhapHang!.DonDatHangId == donDatHang.Id);
                var daBu = hoSoDaGiaoBu.Where(x => x.DongPhieuGocId == dong.ChiTietPhieuNhapGocId).Sum(x => x.SoLuong);
                if (goc is null || goc.SoLuongHong - daBu < luongGiaoBu || moHinh.NgayNhap.Date < goc.PhieuNhapHang!.NgayNhap.Date)
                    ModelState.AddModelError(nameof(moHinh.ChiTiet), "Phải chọn phiếu hỏng thuộc đúng dòng đơn, còn đủ lượng chưa giao bù và ngày không sau phiếu mới.");
                else hoSoMoi.Add(new HoSoGiaoBu(donDatHang.Id, goc.Id, goc.PhieuNhapHangId, goc.PhieuNhapHang.SoPhieuNhap,
                    luongGiaoBu, moHinh.GhiChu?.Trim() ?? "", moHinh.XacNhanNhaCungCap?.Trim() ?? ""));
            }
        }

        if (!ModelState.IsValid || moHinh.ChiTiet.All(x => x.SoLuongThucNhan == 0))
        {
            await giaoDich.RollbackAsync();
            if (moHinh.ChiTiet.All(x => x.SoLuongThucNhan == 0))
            {
                ModelState.AddModelError(nameof(moHinh.ChiTiet), "Phiếu nhập phải có ít nhất một số lượng thực nhận lớn hơn 0.");
            }

            var moHinhMoi = await TaoMoHinhPhieuNhapAsync(moHinh.DonDatHangId, moHinh.ChiTiet, moHinh.GhiChu);
            return moHinhMoi is null ? NotFound() : View(moHinhMoi);
        }

        if (hoSoMoi.Any(x => x.ToJson().Length > 1000))
            return BadRequest("Thông tin xác nhận quá dài. Hãy rút gọn lý do và nội dung nhà cung cấp xác nhận.");

        var phieuNhap = new PhieuNhapHang
        {
            SoPhieuNhap = $"PN-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..25],
            DonDatHangId = donDatHang.Id,
            NgayNhap = DateTime.SpecifyKind(moHinh.NgayNhap.Date, DateTimeKind.Utc),
            NguoiNhanId = nguoiDungId,
            GhiChu = moHinh.GhiChu?.Trim(),
            ChiTiet = moHinh.ChiTiet.Where(x => x.SoLuongThucNhan > 0).Select(x => new ChiTietPhieuNhap
            {
                ChiTietDonDatHangId = x.ChiTietDonDatHangId,
                SoLuongThucNhan = x.SoLuongThucNhan,
                SoLuongHong = x.SoLuongHong,
                TinhTrang = x.TinhTrang?.Trim()
            }).ToList()
        };
        _coSoDuLieu.PhieuNhapHang.Add(phieuNhap);
        foreach (var hoSo in hoSoMoi)
            _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac { NguoiDungId = nguoiDungId, NghiepVu = "NhapHang", HanhDong = "GiaoBuHangHong", MaChungTu = phieuNhap.SoPhieuNhap, ChiTiet = hoSo.ToJson() });

        // Hạn mức theo hàng tốt còn thiếu. Phần vật lý vượt lượng đặt chỉ bù được lượng hỏng đã có và phải ghi lý do.
        var daNhanTot=await _coSoDuLieu.ChiTietPhieuNhap
            .Where(x=>x.PhieuNhapHang!.DonDatHangId==donDatHang.Id)
            .GroupBy(x=>x.ChiTietDonDatHangId)
            .Select(x=>new {Id=x.Key,Luong=x.Sum(y=>y.SoLuongThucNhan-y.SoLuongHong)})
            .ToDictionaryAsync(x=>x.Id,x=>x.Luong);
        var soLuongDuSauPhieu = donDatHang.ChiTiet.All(x =>
            daNhanTot.GetValueOrDefault(x.Id) +
            moHinh.ChiTiet.Where(y => y.ChiTietDonDatHangId == x.Id).Sum(y => y.SoLuongThucNhan-y.SoLuongHong) >= x.SoLuong);
        var tongHangTot = daNhanTot.Values.Sum() + moHinh.ChiTiet.Sum(x => x.SoLuongThucNhan - x.SoLuongHong);
        donDatHang.TrangThai = soLuongDuSauPhieu ? "DaGiaoDu" : tongHangTot > 0 ? "DaGiaoMotPhan" : "DaPheDuyet";
        _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac
        {
            NguoiDungId = nguoiDungId,
            NghiepVu = "NhapHang",
            HanhDong = "GhiNhanNhap",
            MaChungTu = phieuNhap.SoPhieuNhap,
            ThoiDiem = DateTime.UtcNow
        });

        try
        {
            await _coSoDuLieu.SaveChangesAsync();
            HttpContext.RequestServices.GetRequiredService<DAChuyenNganh.Services.DiemKiemThu>().SauKhiLuu("Goc.SauNhapHang");
            _coSoDuLieu.LichSuThaoTac.Add(new LichSuThaoTac { NguoiDungId = nguoiDungId, NghiepVu = "NhapHang", HanhDong = "BienNhanBieuMau", MaChungTu = $"PN-{donDatHang.Id}-{moHinh.MaYeuCau}", ChiTiet = System.Text.Json.JsonSerializer.Serialize(new BienNhanNhapHang(donDatHang.Id, phieuNhap.Id)) });
            await _coSoDuLieu.SaveChangesAsync();
            await giaoDich.CommitAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            await giaoDich.RollbackAsync();
            return Conflict("Đơn hàng vừa được cập nhật bởi người khác. Hãy tải lại và kiểm tra số lượng còn thiếu.");
        }

        TempData["ThongBao"] = $"Đã ghi nhận phiếu nhập {phieuNhap.SoPhieuNhap}.";
        return RedirectToAction(nameof(ChiTiet), new { id = phieuNhap.Id });
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var phieuNhap = await _coSoDuLieu.PhieuNhapHang.AsNoTracking()
            .Include(x => x.DonDatHang).Include(x => x.ChiTiet)
            .ThenInclude(x => x.ChiTietDonDatHang).ThenInclude(x => x!.VatTu)
            .SingleOrDefaultAsync(x => x.Id == id);
        if (phieuNhap is null) return NotFound();
        var hoSo = await HoSoGiaoBu.DocAsync(_coSoDuLieu, phieuNhap.DonDatHangId);
        var audit = await _coSoDuLieu.LichSuThaoTac.AsNoTracking().Where(x => x.MaChungTu == phieuNhap.SoPhieuNhap && x.HanhDong == "GiaoBuHangHong").Select(x => x.ChiTiet!).ToListAsync();
        return View(new ChiTietPhieuNhapViewModel { PhieuNhap = phieuNhap, HoSoGiaoBu = hoSo.Where(x => audit.Contains(x.ToJson())).ToList() });
    }

    private async Task<PhieuNhapFormViewModel?> TaoMoHinhPhieuNhapAsync(
        int donDatHangId,
        List<ChiTietPhieuNhapInputViewModel>? giaTriNhap = null, string? ghiChu = null)
    {
        var donDatHang = await _coSoDuLieu.DonDatHang.AsNoTracking().Include(x => x.ChiTiet)
            .ThenInclude(x => x.VatTu)
            .SingleOrDefaultAsync(x => x.Id == donDatHangId &&
                                       (x.TrangThai == "DaPheDuyet" || x.TrangThai == "DaGiaoMotPhan"));
        if (donDatHang is null)
        {
            return null;
        }

        var chiTietIds = donDatHang.ChiTiet.Select(x => x.Id).ToList();
        var daNhan = await _coSoDuLieu.ChiTietPhieuNhap.AsNoTracking()
            .Where(x => chiTietIds.Contains(x.ChiTietDonDatHangId))
            .GroupBy(x => x.ChiTietDonDatHangId)
            .Select(x => new { Id = x.Key, SoLuong = x.Sum(y => y.SoLuongThucNhan - y.SoLuongHong) })
            .ToDictionaryAsync(x => x.Id, x => x.SoLuong);
        var dongNhap = donDatHang.ChiTiet
            .Where(x => x.SoLuong > daNhan.GetValueOrDefault(x.Id))
            .Select(x =>
            {
                var giaTri = giaTriNhap?.FirstOrDefault(y => y.ChiTietDonDatHangId == x.Id);
                return new ChiTietPhieuNhapInputViewModel
                {
                    ChiTietDonDatHangId = x.Id,
                    TenVatTu = $"{x.VatTu?.MaVatTu} - {x.VatTu?.TenVatTu} ({x.VatTu?.DonViTinh})",
                    SoLuongDat = x.SoLuong,
                    SoLuongDaNhan = daNhan.GetValueOrDefault(x.Id),
                    SoLuongThucNhan = giaTri?.SoLuongThucNhan ?? 0,
                    SoLuongHong = giaTri?.SoLuongHong ?? 0,
                    TinhTrang = giaTri?.TinhTrang
                    ,ChiTietPhieuNhapGocId = giaTri?.ChiTietPhieuNhapGocId
                };
            }).ToList();
        var hoSoBu = await HoSoGiaoBu.DocAsync(_coSoDuLieu, donDatHang.Id);
        var phieuHong = await _coSoDuLieu.ChiTietPhieuNhap.AsNoTracking().Include(x => x.PhieuNhapHang)
            .Where(x => x.PhieuNhapHang!.DonDatHangId == donDatHang.Id && x.SoLuongHong > 0).ToListAsync();
        foreach (var dong in dongNhap)
            dong.PhieuHong = phieuHong.Where(x => x.ChiTietDonDatHangId == dong.ChiTietDonDatHangId && x.SoLuongHong > hoSoBu.Where(y => y.DongPhieuGocId == x.Id).Sum(y => y.SoLuong))
                .Select(x => new SelectListItem($"{x.PhieuNhapHang!.SoPhieuNhap} · hỏng chưa bù {x.SoLuongHong - hoSoBu.Where(y => y.DongPhieuGocId == x.Id).Sum(y => y.SoLuong):0.###}", x.Id.ToString(), dong.ChiTietPhieuNhapGocId == x.Id)).ToList();

        return new PhieuNhapFormViewModel
        {
            MaYeuCau = Guid.NewGuid().ToString("N"),
            DonDatHangId = donDatHang.Id,
            SoDonDatHang = donDatHang.SoDonDatHang,
            GhiChu = ghiChu,
            ChiTiet = dongNhap
        };
    }

    private record BienNhanNhapHang(int DonId, int PhieuId);
}
