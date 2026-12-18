using System.Security.Claims;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAChuyenNganh.Services;

namespace DAChuyenNganh.Controllers;

[Authorize]
public class TrangChuController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public TrangChuController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    public async Task<IActionResult> DanhSach(DateTime? tuNgay=null,DateTime? denNgay=null)
    {
        if(User.IsInRole(VaiTroHeThong.QuanLyKhachSan) || User.IsInRole(VaiTroHeThong.KeToan)) {
            var to=denNgay?.Date??QuyUoc.HomNay;var first=new DateTime(to.Year,to.Month,1);var from=tuNgay?.Date??first.AddMonths(-Math.Min(5,(first.Year-1)*12+first.Month-1));
            if(from>to || (to-from).TotalDays>366) {TempData["Loi"]="Chọn khoảng ngày đúng thứ tự, tối đa 366 ngày.";to=QuyUoc.HomNay;from=new DateTime(to.Year,to.Month,1).AddMonths(-5);}
            return View("DieuHanh",await HttpContext.RequestServices.GetRequiredService<DieuHanhService>().LayAsync(from,to));
        }
        var moHinh = new TrangChuViewModel();
        var laQuanTriVien = User.IsInRole(VaiTroHeThong.QuanTriVien);
        var laNhanVienThuMua = User.IsInRole(VaiTroHeThong.NhanVienThuMua);
        var laNhanVienBoPhan = User.IsInRole(VaiTroHeThong.NhanVienBoPhan);
        var laNguoiPheDuyet = User.IsInRole(VaiTroHeThong.NguoiPheDuyet);
        var laNhanVienKho = User.IsInRole(VaiTroHeThong.NhanVienKho);
        var laKeToan = User.IsInRole(VaiTroHeThong.KeToan);
        var laQuanLyKhachSan = User.IsInRole(VaiTroHeThong.QuanLyKhachSan);

        if (laQuanTriVien || laNhanVienThuMua)
        {
            moHinh.ChiSo.Add(("Vật tư đang hoạt động", await _coSoDuLieu.VatTu.CountAsync(x => x.DangHoatDong)));
            moHinh.ChiSo.Add(("Nhà cung cấp", await _coSoDuLieu.NhaCungCap.CountAsync(x => x.DangHoatDong)));
        }

        var hoaDonChoDoiChieu = _coSoDuLieu.HoaDonMuaHang.Where(x => x.TrangThai == "ChoDoiChieu");
        var yeuCauChoDuyet = _coSoDuLieu.YeuCauMua.Where(x => x.TrangThai == "ChoPheDuyet");
        if (laQuanTriVien)
        {
            moHinh.ChiSo.Add(("Yêu cầu chờ duyệt", await yeuCauChoDuyet.CountAsync()));
            moHinh.ChiSo.Add(("Hóa đơn chờ đối chiếu", await hoaDonChoDoiChieu.CountAsync()));
            return View(moHinh);
        }

        if (laNhanVienBoPhan)
        {
            var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var yeuCauCuaToi = _coSoDuLieu.YeuCauMua.AsNoTracking().Where(x => x.NguoiTaoId == nguoiDungId);
            var theoTrangThai = await yeuCauCuaToi.GroupBy(x => x.TrangThai)
                .ToDictionaryAsync(nhom => nhom.Key, nhom => nhom.Count());
            moHinh.YeuCauGanDay = new DanhSachYeuCauMuaViewModel
            {
                YeuCauMua = await yeuCauCuaToi.Include(x => x.BoPhan)
                    .OrderByDescending(x => x.NgayTao).ThenByDescending(x => x.Id).Take(5).ToListAsync()
            };
            moHinh.ChiSo.Add(("Yêu cầu của tôi", theoTrangThai.Values.Sum()));
            moHinh.ChiSo.Add(("Bản nháp của tôi", theoTrangThai.GetValueOrDefault("Nhap")));
            moHinh.ChiSo.Add(("Yêu cầu của tôi chờ duyệt", theoTrangThai.GetValueOrDefault("ChoPheDuyet")));
            moHinh.ChiSo.Add(("Yêu cầu của tôi đã duyệt", theoTrangThai.GetValueOrDefault("DaPheDuyet")));
        }

        if (laNguoiPheDuyet)
        {
            moHinh.ChiSo.Add(("Yêu cầu chờ duyệt", await yeuCauChoDuyet.CountAsync()));
            moHinh.ChiSo.Add(("Đơn đặt hàng chờ duyệt", await _coSoDuLieu.DonDatHang.CountAsync(x => x.TrangThai == "ChoPheDuyet")));
        }

        if (laNhanVienThuMua)
        {
            moHinh.ChiSo.Add(("Yêu cầu đã duyệt chưa có đơn", await _coSoDuLieu.YeuCauMua.CountAsync(x =>
                x.TrangThai == "DaPheDuyet" && !_coSoDuLieu.DonDatHang.Any(don => don.YeuCauMuaId == x.Id))));
            moHinh.ChiSo.Add(("Đơn đặt hàng", await _coSoDuLieu.DonDatHang.CountAsync()));
        }

        if (laNhanVienKho)
        {
            moHinh.ChiSo.Add(("Đơn chờ nhận hàng", await _coSoDuLieu.DonDatHang.CountAsync(x => x.TrangThai == "DaPheDuyet")));
            moHinh.ChiSo.Add(("Đơn đã nhận một phần", await _coSoDuLieu.DonDatHang.CountAsync(x => x.TrangThai == "DaGiaoMotPhan")));
            moHinh.ChiSo.Add(("Phiếu nhập hàng", await _coSoDuLieu.PhieuNhapHang.CountAsync()));
        }

        if (laKeToan)
        {
            moHinh.ChiSo.Add(("Hóa đơn chờ đối chiếu", await hoaDonChoDoiChieu.CountAsync()));
            moHinh.ChiSo.Add(("Hóa đơn đối chiếu chưa đạt", await _coSoDuLieu.HoaDonMuaHang.CountAsync(x => x.TrangThai == "KhongHopLe")));
        }

        if (laKeToan || laQuanLyKhachSan)
        {
            var homNay = DateTime.Today;
            var khoanConNo = _coSoDuLieu.CongNoPhaiTra.Where(x =>
                x.TongTienPhaiTra > (x.GiaoDich.Sum(y => (decimal?)y.SoTien) ?? 0));
            moHinh.ChiSo.Add(("Khoản công nợ còn phải trả", await khoanConNo.CountAsync()));
            moHinh.ChiSo.Add(("Khoản công nợ quá hạn", await khoanConNo.CountAsync(x => x.HanThanhToan < homNay)));
        }

        return View(moHinh);
    }
}
