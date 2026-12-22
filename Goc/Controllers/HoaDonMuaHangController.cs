using System.Security.Claims;
using System.Data;
using DAChuyenNganh.Goc.Services;
using DAChuyenNganh.Services;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize(Roles = "QuanTriVien,KeToan")]
public class HoaDonMuaHangController : Controller
{
    private readonly CoSoDuLieuGoc _coSoDuLieu;

    public HoaDonMuaHangController(CoSoDuLieuGoc coSoDuLieu)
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

    [HttpGet]
    public async Task<IActionResult> ThemMoi(int donDatHangId)
    {
        var moHinh = await TaoMoHinhHoaDonAsync(donDatHangId);
        return moHinh is null ? NotFound() : View(moHinh);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> ThemMoi(HoaDonFormViewModel moHinh) => LuuAsync(moHinh, null, false);

    private async Task<IActionResult> LuuAsync(HoaDonFormViewModel moHinh, int? id, bool thayThe)
    {
        moHinh.HoaDonGocId = id; moHinh.LaThayThe = thayThe;
        if (id.HasValue && string.IsNullOrWhiteSpace(moHinh.LyDo))
            ModelState.AddModelError(nameof(moHinh.LyDo), "Phải ghi lý do sửa hoặc thay thế hóa đơn.");
        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        await GiaoDichNghiepVu.KhoaDonAsync(_coSoDuLieu, moHinh.DonDatHangId);
        var donDatHang = await _coSoDuLieu.DonDatHang.AsNoTracking()
            .Include(x => x.NhaCungCap).Include(x => x.ChiTiet)
            .SingleOrDefaultAsync(x => x.Id == moHinh.DonDatHangId &&
                (x.TrangThai == "DaPheDuyet" || x.TrangThai == "DaGiaoMotPhan" || x.TrangThai == "DaGiaoDu"));
        if (donDatHang is null)
        {
            return Conflict("Chỉ đơn đặt hàng đã được duyệt mới có thể nhận hóa đơn.");
        }

        HoaDonMuaHang? hoaDonCu = null;
        if (id.HasValue)
        {
            hoaDonCu = await _coSoDuLieu.HoaDonMuaHang.Include(x => x.ChiTiet).SingleOrDefaultAsync(x => x.Id == id);
            if (hoaDonCu is null) return NotFound();
            if (hoaDonCu.DonDatHangId != donDatHang.Id) return BadRequest("Không được đổi đơn hàng của hóa đơn.");
            if (!await DuocSuaAsync(hoaDonCu) || moHinh.RowVersion != Convert.ToBase64String(hoaDonCu.RowVersion))
                return Conflict("Hóa đơn đã thay đổi, đã hủy hoặc đã ghi công nợ. Hãy tải lại chứng từ.");
        }

        if (moHinh.NgayHoaDon.Date > DAChuyenNganh.Services.QuyUoc.HomNay || moHinh.HanThanhToan.Date < moHinh.NgayHoaDon.Date)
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

        if (await _coSoDuLieu.HoaDonMuaHang.AnyAsync(x =>
                x.NhaCungCapId == donDatHang.NhaCungCapId && x.SoHoaDon == (moHinh.SoHoaDon ?? string.Empty).Trim() && (thayThe || x.Id != id)))
        {
            ModelState.AddModelError(nameof(moHinh.SoHoaDon), "Số hóa đơn đã tồn tại cho nhà cung cấp này.");
        }

        if (ModelState.IsValid && moHinh.ChiTiet.Sum(x => DAChuyenNganh.Goc.Models.TienTe.ThanhTien(x.SoLuong, x.DonGia)) > DAChuyenNganh.Goc.Models.TienTe.GioiHanSoTien)
            ModelState.AddModelError(nameof(moHinh.ChiTiet), "Tổng tiền chi tiết vượt giới hạn lưu trữ. Hãy kiểm tra lại số lượng và đơn giá.");

        if (!ModelState.IsValid)
        {
            var moHinhMoi = await TaoMoHinhHoaDonAsync(moHinh.DonDatHangId, moHinh.ChiTiet);
            if (moHinhMoi is null)
            {
                return NotFound();
            }

            moHinhMoi.SoHoaDon = moHinh.SoHoaDon;
            moHinhMoi.NgayHoaDon = moHinh.NgayHoaDon;
            moHinhMoi.HanThanhToan = moHinh.HanThanhToan;
            moHinhMoi.HoaDonGocId = id; moHinhMoi.LaThayThe = thayThe; moHinhMoi.RowVersion = moHinh.RowVersion;
            moHinhMoi.TongTienKeKhai = moHinh.TongTienKeKhai; moHinhMoi.LyDo = moHinh.LyDo;
            await giaoDich.RollbackAsync();
            return View("ThemMoi", moHinhMoi);
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        if (hoaDonCu is not null) GhiAnhChup(hoaDonCu, nguoiDungId, "TruocDieuChinh", moHinh.LyDo!);
        var hoaDon = hoaDonCu is not null && !thayThe ? hoaDonCu : new HoaDonMuaHang
        {
            DonDatHangId = donDatHang.Id,
            NhaCungCapId = donDatHang.NhaCungCapId
        };
        hoaDon.SoHoaDon = (moHinh.SoHoaDon ?? string.Empty).Trim(); hoaDon.NgayHoaDon = moHinh.NgayHoaDon.Date;
        hoaDon.HanThanhToan = moHinh.HanThanhToan.Date; hoaDon.TrangThai = "ChoDoiChieu";
        hoaDon.TongTien = moHinh.TongTienKeKhai ?? moHinh.ChiTiet.Sum(x => DAChuyenNganh.Goc.Models.TienTe.ThanhTien(x.SoLuong, x.DonGia));
        foreach (var dongCu in hoaDon.ChiTiet.Where(x => !moHinh.ChiTiet.Any(y => y.ChiTietDonDatHangId == x.ChiTietDonDatHangId)).ToList())
            _coSoDuLieu.ChiTietHoaDonMuaHang.Remove(dongCu);
        foreach (var input in moHinh.ChiTiet)
        {
            var dong = hoaDon.ChiTiet.SingleOrDefault(x => x.ChiTietDonDatHangId == input.ChiTietDonDatHangId);
            if (dong is null) { dong = new ChiTietHoaDonMuaHang { ChiTietDonDatHangId = input.ChiTietDonDatHangId }; hoaDon.ChiTiet.Add(dong); }
            dong.SoLuong = input.SoLuong; dong.DonGia = input.DonGia;
        }
        if (hoaDon.Id == 0) _coSoDuLieu.HoaDonMuaHang.Add(hoaDon);
        if (hoaDonCu is not null && thayThe) hoaDonCu.TrangThai = "DaHuy";
        try
        {
            await _coSoDuLieu.SaveChangesAsync();
            HttpContext.RequestServices.GetRequiredService<DiemKiemThu>().SauKhiLuu("Goc.SauLuuHoaDon");
            GhiAnhChup(hoaDon, nguoiDungId, hoaDonCu is null ? "TaoHoaDon" : thayThe ? "HoaDonThayThe" : "SuaHoaDon", moHinh.LyDo ?? "Tiếp nhận hóa đơn");
            if (hoaDonCu is not null && thayThe)
            {
                _coSoDuLieu.LichSuThaoTac.Add(NhatKy(nguoiDungId, hoaDonCu.Id, "HuyDeThayThe", $"Thay bằng hóa đơn #{hoaDon.Id} ({hoaDon.SoHoaDon}). Lý do: {moHinh.LyDo}"));
                _coSoDuLieu.LichSuThaoTac.Add(NhatKy(nguoiDungId, hoaDon.Id, "ThamChieuHoaDonGoc", $"Thay thế hóa đơn #{hoaDonCu.Id} ({hoaDonCu.SoHoaDon})."));
            }
            await _coSoDuLieu.SaveChangesAsync(); await giaoDich.CommitAsync();
        }
        catch (DbUpdateException ex) when (ex is DbUpdateConcurrencyException || ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        { await giaoDich.RollbackAsync(); return Conflict("Hóa đơn vừa được xử lý hoặc số hóa đơn bị trùng. Hãy mở lại danh sách."); }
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
        var lichSu = await _coSoDuLieu.LichSuThaoTac.AsNoTracking()
            .Where(x => x.NghiepVu == "HoaDon" && (x.MaChungTu == $"HD-{id}" || x.MaChungTu == hoaDon.SoHoaDon)).OrderByDescending(x => x.Id).ToListAsync();
        var nguoiIds = lichSu.Select(x => x.NguoiDungId).Distinct().ToList();
        var tenNguoi = await _coSoDuLieu.Users.AsNoTracking().Where(x => nguoiIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.HoTen + " (" + x.Email + ")");
        return View(new ChiTietHoaDonViewModel { HoaDon = hoaDon, KetQuaDoiChieu = ketQua, LichSu = lichSu, TenNguoiDung = tenNguoi, ChoPhepDieuChinh = await DuocSuaAsync(hoaDon) });
    }

    [HttpGet]
    public Task<IActionResult> Sua(int id) => MoDieuChinhAsync(id, false);
    [HttpGet]
    public Task<IActionResult> ThayThe(int id) => MoDieuChinhAsync(id, true);
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Sua(int id, HoaDonFormViewModel model) => LuuAsync(model, id, false);
    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> ThayThe(int id, HoaDonFormViewModel model) => LuuAsync(model, id, true);

    private async Task<IActionResult> MoDieuChinhAsync(int id, bool thayThe)
    {
        var hd = await _coSoDuLieu.HoaDonMuaHang.AsNoTracking().Include(x => x.ChiTiet).SingleOrDefaultAsync(x => x.Id == id);
        if (hd is null) return NotFound();
        if (!await DuocSuaAsync(hd)) return Conflict("Hóa đơn đã ghi công nợ hoặc đã hủy; không thể thay đổi.");
        var model = await TaoMoHinhHoaDonAsync(hd.DonDatHangId, hd.ChiTiet.Select(x => new ChiTietHoaDonInputViewModel
            { ChiTietDonDatHangId = x.ChiTietDonDatHangId, SoLuong = x.SoLuong, DonGia = x.DonGia }).ToList());
        if (model is null) return NotFound();
        model.HoaDonGocId = id; model.LaThayThe = thayThe; model.RowVersion = Convert.ToBase64String(hd.RowVersion);
        model.SoHoaDon = thayThe ? "" : hd.SoHoaDon; model.NgayHoaDon = hd.NgayHoaDon;
        model.HanThanhToan = hd.HanThanhToan; model.TongTienKeKhai = hd.TongTien;
        return View("ThemMoi", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Huy(int id, HuyHoaDonViewModel model)
    {
        if (!ModelState.IsValid) return BadRequest("Cần lý do hủy và phiên bản chứng từ hiện tại.");
        var actor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(actor)) return Forbid();
        var orderId = await _coSoDuLieu.HoaDonMuaHang.AsNoTracking().Where(x => x.Id == id).Select(x => (int?)x.DonDatHangId).SingleOrDefaultAsync();
        if (orderId is null) return NotFound();
        await using var tx = await _coSoDuLieu.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        await GiaoDichNghiepVu.KhoaDonAsync(_coSoDuLieu, orderId.Value);
        var hd = await _coSoDuLieu.HoaDonMuaHang.Include(x => x.ChiTiet).SingleAsync(x => x.Id == id);
        if (!await DuocSuaAsync(hd) || model.RowVersion != Convert.ToBase64String(hd.RowVersion))
            return Conflict("Hóa đơn đã thay đổi, đã hủy hoặc đã ghi công nợ.");
        GhiAnhChup(hd, actor, "TruocHuy", model.LyDo); hd.TrangThai = "DaHuy";
        _coSoDuLieu.LichSuThaoTac.Add(NhatKy(actor, id, "HuyHoaDon", model.LyDo.Trim()));
        await _coSoDuLieu.SaveChangesAsync();
        HttpContext.RequestServices.GetRequiredService<DiemKiemThu>().SauKhiLuu("Goc.SauLuuHoaDon");
        await tx.CommitAsync(); TempData["ThongBao"] = "Đã hủy hóa đơn; chứng từ và lịch sử vẫn được lưu.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    private Task<bool> DuocSuaAsync(HoaDonMuaHang hd) => hd.TrangThai is "ChoDoiChieu" or "KhongHopLe"
        ? _coSoDuLieu.CongNoPhaiTra.AllAsync(x => x.HoaDonMuaHangId != hd.Id) : Task.FromResult(false);

    private static LichSuThaoTac NhatKy(string actor, int id, string action, string text) => new()
        { NguoiDungId = actor, NghiepVu = "HoaDon", HanhDong = action, MaChungTu = $"HD-{id}", ChiTiet = text, ThoiDiem = DateTime.UtcNow };

    private void GhiAnhChup(HoaDonMuaHang hd, string actor, string action, string reason)
    {
        _coSoDuLieu.LichSuThaoTac.Add(NhatKy(actor, hd.Id, action,
            $"Số: {hd.SoHoaDon}; đơn: {hd.DonDatHangId}; ngày: {hd.NgayHoaDon:dd/MM/yyyy}; hạn: {hd.HanThanhToan:dd/MM/yyyy}; tổng: {hd.TongTien}; trạng thái: {hd.TrangThai}. Lý do: {reason}"));
        foreach (var line in hd.ChiTiet)
            _coSoDuLieu.LichSuThaoTac.Add(NhatKy(actor, hd.Id, action + "ChiTiet", $"Dòng đơn #{line.ChiTietDonDatHangId}; lượng: {line.SoLuong}; giá: {line.DonGia}."));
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
        var daDoiChieu = await _coSoDuLieu.ChiTietHoaDonMuaHang.AsNoTracking()
            .Where(x => chiTietDonIds.Contains(x.ChiTietDonDatHangId) && x.HoaDonMuaHang!.TrangThai == "HopLe")
            .GroupBy(x => x.ChiTietDonDatHangId).Select(x => new { Id = x.Key, Luong = x.Sum(y => y.SoLuong) })
            .ToDictionaryAsync(x => x.Id, x => x.Luong);
        return new HoaDonFormViewModel
        {
            DonDatHangId = donDatHang.Id,
            SoDonDatHang = donDatHang.SoDonDatHang,
            ChiTiet = donDatHang.ChiTiet.Where(x => giaTriNhap is { Count: > 0 }
                ? giaTriNhap.Any(y => y.ChiTietDonDatHangId == x.Id)
                : soLuongDaNhan.GetValueOrDefault(x.Id) - daDoiChieu.GetValueOrDefault(x.Id) > 0)
                .Select(x =>
                {
                    var giaTri = giaTriNhap?.FirstOrDefault(y => y.ChiTietDonDatHangId == x.Id);
                    return new ChiTietHoaDonInputViewModel
                    {
                        ChiTietDonDatHangId = x.Id,
                        TenVatTu = $"{x.VatTu?.MaVatTu} - {x.VatTu?.TenVatTu}",
                        SoLuongDaNhan = Math.Max(0, soLuongDaNhan.GetValueOrDefault(x.Id) - daDoiChieu.GetValueOrDefault(x.Id)),
                        SoLuong = giaTri?.SoLuong ?? Math.Max(0, soLuongDaNhan.GetValueOrDefault(x.Id) - daDoiChieu.GetValueOrDefault(x.Id)),
                        DonGia = giaTri?.DonGia ?? x.DonGia
                    };
                }).ToList()
        };
    }
}
