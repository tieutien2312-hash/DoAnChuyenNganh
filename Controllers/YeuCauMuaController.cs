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

[Authorize(Roles = "QuanTriVien,NhanVienBoPhan,NguoiPheDuyet,NhanVienThuMua,QuanLyKhachSan,KeToan,NhanVienKho")]
public class YeuCauMuaController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public YeuCauMuaController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(string? tuKhoa, string? trangThai)
    {
        var truyVan = YeuCauDuocXem().AsNoTracking().Include(x => x.BoPhan).AsQueryable();
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa=tuKhoa.Trim();
            truyVan=truyVan.Where(x=>x.SoYeuCau.Contains(tuKhoa) || x.BoPhan!.TenBoPhan.Contains(tuKhoa));
        }
        if (!string.IsNullOrWhiteSpace(trangThai)) truyVan=truyVan.Where(x=>x.TrangThai==trangThai);

        return View(new DanhSachYeuCauMuaViewModel { YeuCauMua = await truyVan.OrderByDescending(x=>x.NgayTao).ThenByDescending(x=>x.Id).TrangAsync(this) });
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienBoPhan)]
    [HttpGet]
    public async Task<IActionResult> ThemMoi()
    {
        var moHinh = new YeuCauMuaFormViewModel { NgayCanHang = DateTime.Today.AddDays(7) };
        return View(await NapDanhSachLuaChonAsync(moHinh));
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienBoPhan)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemMoi(YeuCauMuaFormViewModel moHinh)
    {
        await KiemTraYeuCauAsync(moHinh);
        if (!ModelState.IsValid)
        {
            return View(await NapDanhSachLuaChonAsync(moHinh));
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(nguoiDungId))
        {
            return Forbid();
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        var yeuCau = new YeuCauMua
        {
            SoYeuCau = $"YC-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..25],
            NgayTao = DateTime.UtcNow,
            NgayCanHang = moHinh.NgayCanHang.GetValueOrDefault().Date,
            BoPhanId = moHinh.BoPhanId,
            NguoiTaoId = nguoiDungId,
            TrangThai = "Nhap",
            GhiChu = moHinh.GhiChu?.Trim(),
            ChiTiet = moHinh.ChiTiet.Select(x => new ChiTietYeuCauMua
            {
                VatTuId = x.VatTuId,
                SoLuong = x.SoLuong
            }).ToList()
        };
        _coSoDuLieu.YeuCauMua.Add(yeuCau);
        _coSoDuLieu.LichSuPheDuyetYeuCau.Add(new LichSuPheDuyetYeuCau
        {
            YeuCauMua = yeuCau,
            NguoiThucHienId = nguoiDungId,
            HanhDong = "TaoMoi",
            ThoiDiem = DateTime.UtcNow
        });
        await _coSoDuLieu.SaveChangesAsync();
        await giaoDich.CommitAsync();
        TempData["ThongBao"] = $"Đã lưu yêu cầu {yeuCau.SoYeuCau} ở trạng thái nháp.";
        return RedirectToAction(nameof(ChiTiet), new { id = yeuCau.Id });
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienBoPhan)]
    [HttpGet]
    public async Task<IActionResult> ChinhSua(int id)
    {
        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var yeuCau = await _coSoDuLieu.YeuCauMua.AsNoTracking()
            .Include(x => x.ChiTiet)
            .SingleOrDefaultAsync(x => x.Id == id && x.NguoiTaoId == nguoiDungId && x.TrangThai == "Nhap");
        if (yeuCau is null)
        {
            return NotFound();
        }

        var moHinh = new YeuCauMuaFormViewModel
        {
            Id = yeuCau.Id,
            BoPhanId = yeuCau.BoPhanId,
            NgayCanHang = yeuCau.NgayCanHang,
            GhiChu = yeuCau.GhiChu,
            ChiTiet = yeuCau.ChiTiet.Select(x => new ChiTietYeuCauMuaInputViewModel
            {
                VatTuId = x.VatTuId,
                SoLuong = x.SoLuong
            }).ToList()
        };
        ViewData["Title"] = "Chỉnh sửa yêu cầu mua";
        return View("ThemMoi", await NapDanhSachLuaChonAsync(moHinh));
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienBoPhan)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChinhSua(int id, YeuCauMuaFormViewModel moHinh)
    {
        if (id != moHinh.Id)
        {
            return BadRequest();
        }

        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var yeuCau = await _coSoDuLieu.YeuCauMua
            .Include(x => x.ChiTiet)
            .SingleOrDefaultAsync(x => x.Id == id);
        if (yeuCau is null)
        {
            return NotFound();
        }

        if (yeuCau.NguoiTaoId != nguoiDungId || yeuCau.TrangThai != "Nhap")
        {
            return Conflict("Chỉ người tạo mới có thể chỉnh sửa yêu cầu ở trạng thái nháp.");
        }

        await KiemTraYeuCauAsync(moHinh);
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Chỉnh sửa yêu cầu mua";
            return View("ThemMoi", await NapDanhSachLuaChonAsync(moHinh));
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        _coSoDuLieu.ChiTietYeuCauMua.RemoveRange(yeuCau.ChiTiet);
        yeuCau.BoPhanId = moHinh.BoPhanId;
        yeuCau.NgayCanHang = moHinh.NgayCanHang.GetValueOrDefault().Date;
        yeuCau.GhiChu = moHinh.GhiChu?.Trim();
        yeuCau.ChiTiet = moHinh.ChiTiet.Select(x => new ChiTietYeuCauMua
        {
            VatTuId = x.VatTuId,
            SoLuong = x.SoLuong
        }).ToList();
        _coSoDuLieu.LichSuPheDuyetYeuCau.Add(new LichSuPheDuyetYeuCau
        {
            YeuCauMuaId = yeuCau.Id,
            NguoiThucHienId = nguoiDungId!,
            HanhDong = "CapNhatNhap",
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
            return Conflict("Yêu cầu vừa được cập nhật bởi người khác. Hãy tải lại trang.");
        }

        TempData["ThongBao"] = "Đã cập nhật bản nháp.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var yeuCau = await YeuCauDuocXem().AsNoTracking()
            .Include(x => x.BoPhan).Include(x => x.ChiTiet).ThenInclude(x => x.VatTu)
            .SingleOrDefaultAsync(x => x.Id == id);
        if (yeuCau is null)
        {
            return NotFound();
        }

        var duocSuaYeuCau = User.IsInRole(VaiTroHeThong.NhanVienBoPhan) &&
                            yeuCau.NguoiTaoId == User.FindFirstValue(ClaimTypes.NameIdentifier);
        var lichSu = await _coSoDuLieu.LichSuPheDuyetYeuCau.AsNoTracking()
            .Where(x => x.YeuCauMuaId == id).OrderBy(x => x.ThoiDiem).ThenBy(x=>x.Id)
            .Select(x=>new LichSuXuLyViewModel(x.HanhDong,x.ThoiDiem,
                _coSoDuLieu.Users.Where(u=>u.Id==x.NguoiThucHienId).Select(u=>u.HoTen).FirstOrDefault()??x.NguoiThucHienId,x.LyDo)).ToListAsync();
        return View(new ChiTietYeuCauMuaViewModel
        {
            YeuCauMua = yeuCau,
            LichSu = lichSu,
            DuocGuiDuyet = duocSuaYeuCau && yeuCau.TrangThai == "Nhap",
            DuocHuy = duocSuaYeuCau && (yeuCau.TrangThai is "Nhap" or "ChoPheDuyet")
        });
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienBoPhan)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuiDuyet(int id)
    {
        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        await QuyUoc.KhoaYeuCau(_coSoDuLieu,id);
        var yeuCau = await _coSoDuLieu.YeuCauMua.Include(x=>x.ChiTiet).ThenInclude(x=>x.VatTu).ThenInclude(x=>x!.DanhMucVatTu).Include(x=>x.BoPhan).SingleOrDefaultAsync(x => x.Id == id);
        if (yeuCau is null)
        {
            return NotFound();
        }

        if (yeuCau.NguoiTaoId != nguoiDungId || yeuCau.TrangThai != "Nhap")
        {
            return Conflict("Yêu cầu không còn ở trạng thái nháp hoặc bạn không phải người tạo.");
        }

        if(string.IsNullOrWhiteSpace(yeuCau.GhiChu) || yeuCau.NgayCanHang.Date<QuyUoc.HomNay || yeuCau.ChiTiet.Count==0 || yeuCau.BoPhan is not {DangHoatDong:true} || yeuCau.ChiTiet.Any(x=>x.VatTu is not {DangHoatDong:true} || x.VatTu.DanhMucVatTu is not {DangHoatDong:true} || !QuyUoc.LuongHopLe(x.SoLuong,x.VatTu.DonViTinh)))
            return Conflict("Bổ sung lý do, ngày cần và các dòng vật tư đang hoạt động trước khi gửi.");
        yeuCau.TrangThai = "ChoPheDuyet";
        _coSoDuLieu.LichSuPheDuyetYeuCau.Add(new LichSuPheDuyetYeuCau
        {
            YeuCauMuaId = yeuCau.Id,
            NguoiThucHienId = nguoiDungId!,
            HanhDong = "GuiDuyet",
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
            return Conflict("Yêu cầu vừa được cập nhật bởi người khác. Hãy tải lại trang.");
        }

        TempData["ThongBao"] = "Đã gửi yêu cầu chờ phê duyệt.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    [Authorize(Roles = VaiTroHeThong.NhanVienBoPhan)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Huy(int id)
    {
        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var yeuCau = await _coSoDuLieu.YeuCauMua.SingleOrDefaultAsync(x => x.Id == id);
        if (yeuCau is null)
        {
            return NotFound();
        }

        if (yeuCau.NguoiTaoId != nguoiDungId || yeuCau.TrangThai is not ("Nhap" or "ChoPheDuyet"))
        {
            return Conflict("Chỉ người tạo mới có thể hủy yêu cầu đang nháp hoặc chờ duyệt.");
        }

        await using var giaoDich = await _coSoDuLieu.Database.BeginTransactionAsync();
        yeuCau.TrangThai = "DaHuy";
        _coSoDuLieu.LichSuPheDuyetYeuCau.Add(new LichSuPheDuyetYeuCau
        {
            YeuCauMuaId = yeuCau.Id,
            NguoiThucHienId = nguoiDungId!,
            HanhDong = "Huy",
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
            return Conflict("Yêu cầu vừa được xử lý bởi người khác. Hãy tải lại trang.");
        }

        TempData["ThongBao"] = "Đã hủy yêu cầu mua.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    private IQueryable<YeuCauMua> YeuCauDuocXem()
    {
        if (User.IsInRole(VaiTroHeThong.QuanTriVien))
        {
            return _coSoDuLieu.YeuCauMua;
        }

        var laNhanVienBoPhan = User.IsInRole(VaiTroHeThong.NhanVienBoPhan);
        var laNguoiPheDuyet = User.IsInRole(VaiTroHeThong.NguoiPheDuyet);
        var laNhanVienThuMua = User.IsInRole(VaiTroHeThong.NhanVienThuMua);
        var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return _coSoDuLieu.YeuCauMua.Where(x =>
            (laNhanVienBoPhan && x.NguoiTaoId == nguoiDungId) ||
            (laNguoiPheDuyet && (x.TrangThai == "ChoPheDuyet" || x.TrangThai == "TuChoi")) ||
            ((laNguoiPheDuyet || laNhanVienThuMua || User.IsInRole(VaiTroHeThong.QuanLyKhachSan)||User.IsInRole(VaiTroHeThong.KeToan)||User.IsInRole(VaiTroHeThong.NhanVienKho)) && x.TrangThai == "DaPheDuyet"));
    }

    private async Task KiemTraYeuCauAsync(YeuCauMuaFormViewModel moHinh)
    {
        var nguoi=await _coSoDuLieu.Users.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==User.FindFirstValue(ClaimTypes.NameIdentifier));
        if(nguoi?.BoPhanId is int boPhan) {moHinh.BoPhanId=boPhan;ModelState.Remove(nameof(moHinh.BoPhanId));}
        else ModelState.AddModelError(nameof(moHinh.BoPhanId),"Tài khoản chưa được gán bộ phận. Nhờ quản trị cập nhật hồ sơ trước khi lập yêu cầu.");
        if (moHinh.NgayCanHang is DateTime ngayCanHang && ngayCanHang.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(moHinh.NgayCanHang), "Ngày cần hàng không được ở quá khứ.");
        }

        if (moHinh.ChiTiet.Count > 100)
        {
            ModelState.AddModelError(nameof(moHinh.ChiTiet), "Một yêu cầu không được vượt quá 100 dòng vật tư.");
        }

        if (moHinh.ChiTiet.Select(x => x.VatTuId).Distinct().Count() != moHinh.ChiTiet.Count)
        {
            ModelState.AddModelError(nameof(moHinh.ChiTiet), "Mỗi vật tư chỉ được xuất hiện một lần trong yêu cầu.");
        }

        if (!await _coSoDuLieu.BoPhan.AnyAsync(x => x.Id == moHinh.BoPhanId && x.DangHoatDong))
        {
            ModelState.AddModelError(nameof(moHinh.BoPhanId), "Bộ phận không tồn tại hoặc đã ngừng hoạt động.");
        }

        var vatTuIds = moHinh.ChiTiet.Select(x => x.VatTuId).Distinct().ToList();
        var soVatTuHopLe = await _coSoDuLieu.VatTu.CountAsync(x => vatTuIds.Contains(x.Id) && x.DangHoatDong && x.DanhMucVatTu!.DangHoatDong);
        var donVi=await _coSoDuLieu.VatTu.Where(x=>vatTuIds.Contains(x.Id)).ToDictionaryAsync(x=>x.Id,x=>x.DonViTinh);
        if(moHinh.ChiTiet.Any(x=>!QuyUoc.LuongHopLe(x.SoLuong,donVi.GetValueOrDefault(x.VatTuId))))ModelState.AddModelError(nameof(moHinh.ChiTiet),"Số lượng phải dương; vật tư đếm theo chiếc/cái/bộ phải là số nguyên.");
        if (soVatTuHopLe != vatTuIds.Count)
        {
            ModelState.AddModelError(nameof(moHinh.ChiTiet), "Một hoặc nhiều vật tư không tồn tại hoặc đã ngừng hoạt động.");
        }
    }

    private async Task<YeuCauMuaFormViewModel> NapDanhSachLuaChonAsync(YeuCauMuaFormViewModel moHinh)
    {
        if (moHinh.ChiTiet.Count == 0)
        {
            moHinh.ChiTiet.Add(new ChiTietYeuCauMuaInputViewModel());
        }

        var boPhanHoSo=await _coSoDuLieu.Users.Where(x=>x.Id==User.FindFirstValue(ClaimTypes.NameIdentifier)).Select(x=>x.BoPhanId).SingleOrDefaultAsync();
        if(boPhanHoSo.HasValue)moHinh.BoPhanId=boPhanHoSo.Value;
        moHinh.BoPhan = await _coSoDuLieu.BoPhan.AsNoTracking()
            .Where(x => x.DangHoatDong && x.Id==boPhanHoSo).OrderBy(x => x.TenBoPhan)
            .Select(x => new SelectListItem(x.TenBoPhan, x.Id.ToString())).ToListAsync();
        moHinh.VatTu = await _coSoDuLieu.VatTu.AsNoTracking()
            .Where(x => x.DangHoatDong && x.DanhMucVatTu!.DangHoatDong).OrderBy(x => x.TenVatTu)
            .Select(x => new SelectListItem($"{x.MaVatTu} - {x.TenVatTu} ({x.DonViTinh})", x.Id.ToString()))
            .ToListAsync();
        return moHinh;
    }
}
