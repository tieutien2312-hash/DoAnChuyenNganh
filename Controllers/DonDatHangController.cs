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

[Authorize(Roles = "QuanTriVien,NhanVienThuMua,NguoiPheDuyet,NhanVienKho,KeToan,QuanLyKhachSan")]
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
    public async Task<IActionResult> DanhSach(string? tuKhoa, string? trangThai,bool treHan=false)
    {
        var query=DonDatHangDuocXem().AsNoTracking().Include(x=>x.NhaCungCap).Include(x=>x.YeuCauMua).AsQueryable();
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            tuKhoa=tuKhoa.Trim();
            query=query.Where(x=>x.SoDonDatHang.Contains(tuKhoa) || x.NhaCungCap!.TenNhaCungCap.Contains(tuKhoa));
        }
        if (!string.IsNullOrWhiteSpace(trangThai)) query=query.Where(x=>x.TrangThai==trangThai);
        if(treHan)query=query.Where(x=>x.NgayDuKienGiao<DateTime.Today && (x.TrangThai=="DaPheDuyet" || x.TrangThai=="DaGiaoMotPhan"));
        var donDatHang=await query.OrderByDescending(x=>x.NgayLap).ThenByDescending(x=>x.Id).TrangAsync(this);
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
        await QuyUoc.KhoaYeuCau(_coSoDuLieu,yeuCau.Id);
        baoGia=await _coSoDuLieu.BaoGia.Include(x=>x.NhaCungCap).Include(x=>x.ChiTiet).SingleAsync(x=>x.Id==moHinh.BaoGiaId);
        if(!baoGia.DuocChon || baoGia.NgayBaoGia.Date>QuyUoc.HomNay || baoGia.NgayHetHan?.Date<QuyUoc.HomNay || baoGia.NhaCungCap is not {DangHoatDong:true})return Conflict("Báo giá nguồn đã thay đổi, sai hiệu lực hoặc NCC ngừng dùng. Hãy chọn lại.");
        var nhuCau=await _coSoDuLieu.ChiTietYeuCauMua.Where(x=>x.YeuCauMuaId==yeuCau.Id).ToDictionaryAsync(x=>x.VatTuId,x=>x.SoLuong);
        if(baoGia.ChiTiet.Count!=nhuCau.Count || baoGia.ChiTiet.Any(x=>!nhuCau.ContainsKey(x.VatTuId) || x.SoLuong<=0 || x.SoLuong>nhuCau[x.VatTuId])) return Conflict("Báo giá thiếu dòng hoặc lượng vượt yêu cầu đã duyệt.");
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
            NgayDuKienGiao=QuyUoc.HomNay.AddDays(baoGia.ThoiGianGiaoHangNgay??0),
            TrangThai = moHinh.GuiNgay?"ChoPheDuyet":"Nhap",
            TongTien = baoGia.ChiTiet.Sum(x => QuyUoc.ThanhTien(x.SoLuong,x.DonGia)),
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
            HanhDong = moHinh.GuiNgay?"GuiDuyet":"TaoNhap",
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
        TempData["ThongBao"] = $"Đã lập đơn {donDatHang.SoDonDatHang}. " + (moHinh.GuiNgay?"Đã gửi phê duyệt.":"Kiểm tra nội dung rồi gửi phê duyệt.");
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
            .Select(x => new { ChiTietDonDatHangId = x.Key, SoLuong = x.Sum(y => y.SoLuongThucNhan-y.SoLuongHong) })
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

    [Authorize(Roles=VaiTroHeThong.NhanVienThuMua),HttpGet]
    public async Task<IActionResult> ChinhSua(int id)
    {
        var d=await _coSoDuLieu.DonDatHang.AsNoTracking().Include(x=>x.ChiTiet).ThenInclude(x=>x.VatTu).SingleOrDefaultAsync(x=>x.Id==id && x.NguoiTaoId==QuyUoc.Nguoi(User));
        if(d is null)return NotFound();
        if(d.TrangThai is not ("Nhap" or "TuChoi"))return Conflict("Chỉ sửa bản nháp hoặc đơn bị từ chối chưa có chứng từ sau.");
        return View(new SuaDonViewModel{Id=id,SoDon=d.SoDonDatHang,PhienBan=Convert.ToBase64String(d.RowVersion),NgayDuKienGiao=d.NgayDuKienGiao??QuyUoc.HomNay,Dong=d.ChiTiet.Select(x=>new SuaDongDon{Id=x.Id,Ten=x.VatTu?.TenVatTu??"",SoLuong=x.SoLuong,DonGia=x.DonGia}).ToList()});
    }
    [Authorize(Roles=VaiTroHeThong.NhanVienThuMua),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> ChinhSua(SuaDonViewModel m)
    {
        await using var tx=await _coSoDuLieu.Database.BeginTransactionAsync();await QuyUoc.KhoaDon(_coSoDuLieu,m.Id);
        var d=await _coSoDuLieu.DonDatHang.Include(x=>x.ChiTiet).ThenInclude(x=>x.VatTu).Include(x=>x.BaoGia).ThenInclude(x=>x!.ChiTiet).SingleOrDefaultAsync(x=>x.Id==m.Id && x.NguoiTaoId==QuyUoc.Nguoi(User));
        if(d is null)return NotFound();
        if(d.TrangThai is not ("Nhap" or "TuChoi") || await _coSoDuLieu.PhieuNhapHang.AnyAsync(x=>x.DonDatHangId==d.Id) || await _coSoDuLieu.HoaDonMuaHang.AnyAsync(x=>x.DonDatHangId==d.Id))return Conflict("Đơn đã gửi/chốt hoặc có chứng từ sau, không thể sửa.");
        if(m.PhienBan!=Convert.ToBase64String(d.RowVersion))return Conflict("Nội dung đã thay đổi. Tải lại trang trước khi sửa.");
        var yc=await _coSoDuLieu.ChiTietYeuCauMua.Where(x=>x.YeuCauMuaId==d.YeuCauMuaId).ToDictionaryAsync(x=>x.VatTuId,x=>x.SoLuong);
        if(m.Dong.Count!=d.ChiTiet.Count || m.Dong.Select(x=>x.Id).Distinct().Count()!=m.Dong.Count || m.Dong.Any(x=>!d.ChiTiet.Any(y=>y.Id==x.Id)))ModelState.AddModelError("","Các dòng phải khớp đơn nguồn.");
        foreach(var row in m.Dong){var line=d.ChiTiet.SingleOrDefault(x=>x.Id==row.Id);if(line is null)continue;row.Ten=line.VatTu?.TenVatTu??"";row.DonGia=line.DonGia;row.ToiDa=Math.Min(yc.GetValueOrDefault(line.VatTuId),d.BaoGia?.ChiTiet.SingleOrDefault(x=>x.VatTuId==line.VatTuId)?.SoLuong??0);if(!QuyUoc.LuongHopLe(row.SoLuong,line.VatTu?.DonViTinh)||row.SoLuong>row.ToiDa)ModelState.AddModelError("","Số lượng cần dương, đúng đơn vị và không vượt yêu cầu/báo giá.");}
        if(m.NgayDuKienGiao<QuyUoc.HomNay)ModelState.AddModelError(nameof(m.NgayDuKienGiao),"Hẹn giao không trước hôm nay.");
        if(!ModelState.IsValid){m.SoDon=d.SoDonDatHang;return View(m);}
        var before=System.Text.Json.JsonSerializer.Serialize(new{d.TrangThai,d.PhienBanNoiDung,d.NgayDuKienGiao,Dong=d.ChiTiet.Select(x=>new{x.Id,x.VatTuId,x.SoLuong,x.DonGia})});
        foreach(var row in m.Dong)d.ChiTiet.Single(x=>x.Id==row.Id).SoLuong=row.SoLuong;
        d.NgayDuKienGiao=m.NgayDuKienGiao.Date;d.TrangThai="Nhap";d.PhienBanNoiDung++;d.TongTien=d.ChiTiet.Sum(x=>QuyUoc.ThanhTien(x.SoLuong,x.DonGia));
        var audit=QuyUoc.NhatKy(QuyUoc.Nguoi(User),"DonDatHang","SuaPhienBan",d.SoDonDatHang,m.LyDo.Trim());audit.DuLieuTruoc=before;audit.DuLieuSau=System.Text.Json.JsonSerializer.Serialize(new{d.TrangThai,d.PhienBanNoiDung,d.NgayDuKienGiao,Dong=d.ChiTiet.Select(x=>new{x.Id,x.VatTuId,x.SoLuong,x.DonGia})});_coSoDuLieu.Add(audit);
        _coSoDuLieu.LichSuPheDuyetDonHang.Add(new(){DonDatHangId=d.Id,NguoiThucHienId=QuyUoc.Nguoi(User),HanhDong="SuaPhienBan",LyDo=$"Phiên bản {d.PhienBanNoiDung}: {m.LyDo.Trim()}"});
        await _coSoDuLieu.SaveChangesAsync();await tx.CommitAsync();return RedirectToAction(nameof(ChiTiet),new{id=d.Id});
    }
    [Authorize(Roles=VaiTroHeThong.NhanVienThuMua),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> GuiDuyet(int id)
    {
        await using var tx=await _coSoDuLieu.Database.BeginTransactionAsync();await QuyUoc.KhoaDon(_coSoDuLieu,id);
        var d=await _coSoDuLieu.DonDatHang.Include(x=>x.BaoGia).ThenInclude(x=>x!.NhaCungCap).Include(x=>x.ChiTiet).SingleOrDefaultAsync(x=>x.Id==id && x.NguoiTaoId==QuyUoc.Nguoi(User));
        if(d is null)return NotFound();if(d.TrangThai!="Nhap")return Conflict("Chỉ bản nháp được gửi. Đơn từ chối cần sửa thành phiên bản mới.");
        if(d.ChiTiet.Count==0 || d.BaoGia is not {DuocChon:true} || d.BaoGia.NhaCungCap is not {DangHoatDong:true} || d.BaoGia.NgayBaoGia.Date>QuyUoc.HomNay || d.BaoGia.NgayHetHan?.Date<QuyUoc.HomNay)return Conflict("Báo giá nguồn chưa/sai hiệu lực, thiếu dòng hoặc NCC ngừng dùng. Kiểm tra trước khi gửi.");
        d.TrangThai="ChoPheDuyet";_coSoDuLieu.LichSuPheDuyetDonHang.Add(new(){DonDatHangId=id,NguoiThucHienId=QuyUoc.Nguoi(User),HanhDong="GuiDuyet",LyDo=$"Phiên bản {d.PhienBanNoiDung}"});await _coSoDuLieu.SaveChangesAsync();await tx.CommitAsync();return RedirectToAction(nameof(ChiTiet),new{id});
    }
    [Authorize(Roles=VaiTroHeThong.NhanVienThuMua),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Huy(int id,string lyDo)
    {
        if(string.IsNullOrWhiteSpace(lyDo)||lyDo.Trim().Length>500)return BadRequest("Ghi lý do hủy tối đa 500 ký tự.");
        await using var tx=await _coSoDuLieu.Database.BeginTransactionAsync();await QuyUoc.KhoaDon(_coSoDuLieu,id);
        var d=await _coSoDuLieu.DonDatHang.SingleOrDefaultAsync(x=>x.Id==id && x.NguoiTaoId==QuyUoc.Nguoi(User));if(d is null)return NotFound();
        if(d.TrangThai is not ("Nhap" or "ChoPheDuyet") || await _coSoDuLieu.PhieuNhapHang.AnyAsync(x=>x.DonDatHangId==id)||await _coSoDuLieu.HoaDonMuaHang.AnyAsync(x=>x.DonDatHangId==id))return Conflict("Chỉ hủy nháp/chờ duyệt chưa có chứng từ phụ thuộc.");
        d.TrangThai="DaHuy";_coSoDuLieu.LichSuPheDuyetDonHang.Add(new(){DonDatHangId=id,NguoiThucHienId=QuyUoc.Nguoi(User),HanhDong="Huy",LyDo=lyDo.Trim()});await _coSoDuLieu.SaveChangesAsync();await tx.CommitAsync();return RedirectToAction(nameof(ChiTiet),new{id});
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
