using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Services;
using DAChuyenNganh.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ThuMua.Tests;

// Chỉ tạo chứng từ KT-NX riêng trong schema đang có; không tạo DB hoặc migration.
[Collection("DatabaseGocSerial")]
public partial class NhanXetThayGocTests
{
    private static async Task<JsonElement> JsonOkAsync(HttpResponseMessage response)
    { Assert.Equal(HttpStatusCode.OK, response.StatusCode); return (await response.Content.ReadFromJsonAsync<JsonElement>()).Clone(); }
    private record HoSo(string Tag, int Request, int Quote, int Supplier, int Material, int Order, int Line);
    private static async Task<HoSo> TaoAsync(AppHeThongGoc app, bool coDon = true) => await app.Db(async db =>
    {
        var tag = "KT-NX-" + Guid.NewGuid().ToString("N")[..10];
        var buyer = await db.Users.Where(x => x.Email == "thumua1@gmail.com").Select(x => x.Id).SingleAsync();
        var employee = await db.Users.Where(x => x.Email == "nhanvien1@gmail.com").Select(x => x.Id).SingleAsync();
        var material = await db.VatTu.Where(x => x.DangHoatDong).MinAsync(x => x.Id);
        var supplier = new NhaCungCap { MaNhaCungCap = tag, TenNhaCungCap = "NCC kiểm thử " + tag, DangHoatDong = true };
        var request = new YeuCauMua { SoYeuCau = tag, BoPhanId = await db.BoPhan.Where(x => x.DangHoatDong).MinAsync(x => x.Id),
            NguoiTaoId = employee, NgayCanHang = QuyUoc.HomNay.AddDays(7), TrangThai = "DaPheDuyet", GhiChu = "KIỂM THỬ · " + tag,
            ChiTiet = [new() { VatTuId = material, SoLuong = 20 }] };
        var quote = new BaoGia { SoBaoGia = tag + "-BG", YeuCauMua = request, NhaCungCap = supplier,
            NgayBaoGia = QuyUoc.HomNay.AddDays(-2), NgayHetHan = QuyUoc.HomNay.AddDays(10), DuocChon = true,
            LyDoLuaChon = "Hồ sơ kiểm thử riêng", ChiTiet = [new() { VatTuId = material, SoLuong = 20, DonGia = 100000 }] };
        db.Add(quote); DonDatHang? order = null;
        if (coDon)
        {
            order = new DonDatHang { SoDonDatHang = tag + "-DH", YeuCauMua = request, NhaCungCap = supplier, BaoGia = quote,
                NgayLap = DateTime.UtcNow.AddDays(-1), TrangThai = "DaPheDuyet", TongTien = 2000000, NguoiTaoId = buyer,
                ChiTiet = [new() { VatTuId = material, SoLuong = 20, DonGia = 100000 }] };
            db.Add(order);
        }
        await db.SaveChangesAsync();
        return new HoSo(tag, request.Id, quote.Id, supplier.Id, material, order?.Id ?? 0, order?.ChiTiet.Single().Id ?? 0);
    });
    private static Dictionary<string, string> Nhan(HoSo h, string qty = "20", string bad = "0") => new()
    {
        ["MaYeuCau"] = Guid.NewGuid().ToString("N"),
        ["DonDatHangId"] = h.Order.ToString(), ["NgayNhap"] = QuyUoc.HomNay.ToString("yyyy-MM-dd"),
        ["ChiTiet[0].ChiTietDonDatHangId"] = h.Line.ToString(), ["ChiTiet[0].TenVatTu"] = "Khăn kiểm thử",
        ["ChiTiet[0].SoLuongThucNhan"] = qty, ["ChiTiet[0].SoLuongHong"] = bad
    };
    private static Dictionary<string, string> HoaDon(HoSo h, string suffix = "HD", string qty = "20") => new()
    {
        ["DonDatHangId"] = h.Order.ToString(), ["SoHoaDon"] = h.Tag + "-" + suffix,
        ["NgayHoaDon"] = QuyUoc.HomNay.ToString("yyyy-MM-dd"), ["HanThanhToan"] = QuyUoc.HomNay.AddDays(30).ToString("yyyy-MM-dd"),
        ["ChiTiet[0].ChiTietDonDatHangId"] = h.Line.ToString(), ["ChiTiet[0].TenVatTu"] = "Khăn kiểm thử",
        ["ChiTiet[0].SoLuong"] = qty, ["ChiTiet[0].DonGia"] = "100000"
    };
    private static Dictionary<string, string> Tien(int id, string amount, string? nonce = null) => new()
    {
        ["CongNoPhaiTraId"] = id.ToString(), ["SoTien"] = amount, ["PhuongThuc"] = "ChuyenKhoan",
        ["NgayThanhToan"] = QuyUoc.HomNay.ToString("yyyy-MM-dd"), ["MaYeuCau"] = nonce ?? Guid.NewGuid().ToString("N"),
        ["GhiChu"] = "KIỂM THỬ · không chuyển tiền thực tế"
    };
    private static async Task<int> LapHoaDonAsync(AppHeThongGoc app, PhienHttp accountant, HoSo h, string suffix = "HD", string qty = "20")
    {
        Assert.Equal(HttpStatusCode.Redirect, (await accountant.Form("/HoaDonMuaHang/ThemMoi", HoaDon(h, suffix, qty))).StatusCode);
        return await app.Db(db => db.HoaDonMuaHang.Where(x => x.SoHoaDon == h.Tag + "-" + suffix).Select(x => x.Id).SingleAsync());
    }
    private static Task<string> PhienBanAsync(AppHeThongGoc app, int id) => app.Db(async db =>
        Convert.ToBase64String(await db.HoaDonMuaHang.Where(x => x.Id == id).Select(x => x.RowVersion).SingleAsync()));
    private static async Task<int> LapNoAsync(AppHeThongGoc app, HoSo h, PhienHttp warehouse, PhienHttp accountant)
    {
        Assert.Equal(HttpStatusCode.Redirect, (await warehouse.Form("/NhapHang/ThemMoi", Nhan(h))).StatusCode);
        var invoice = await LapHoaDonAsync(app, accountant, h);
        Assert.Equal(HttpStatusCode.Redirect, (await accountant.Form("/DoiChieuChungTu/DoiChieu/" + invoice)).StatusCode);
        return await app.Db(db => db.CongNoPhaiTra.Where(x => x.HoaDonMuaHangId == invoice).Select(x => x.Id).SingleAsync());
    }

    [MauGocFact]
    public async Task R32_Khong_co_hang_tot_giu_trang_thai_duyet_va_chan_ngay_nhan_truoc_don()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var kho = await app.Login("kho1@gmail.com");
        var invalid = Nhan(h, "2", "2"); invalid["NgayNhap"] = QuyUoc.HomNay.AddDays(-3).ToString("yyyy-MM-dd");
        Assert.Equal(HttpStatusCode.OK, (await kho.Form("/NhapHang/ThemMoi", invalid)).StatusCode);
        Assert.False(await app.Db(db => db.PhieuNhapHang.AnyAsync(x => x.DonDatHangId == h.Order)));
        Assert.Equal(HttpStatusCode.Redirect, (await kho.Form("/NhapHang/ThemMoi", Nhan(h, "2", "2"))).StatusCode);
        Assert.Equal("DaPheDuyet", await app.Db(db => db.DonDatHang.Where(x => x.Id == h.Order).Select(x => x.TrangThai).SingleAsync()));
    }

    [MauGocTheory]
    [InlineData("ChuaHieuLuc")]
    [InlineData("HetHan")]
    [InlineData("NccNgung")]
    public async Task R16_R18_Chan_bao_gia_khong_du_dieu_kien_khi_chon_va_lap_don(string kind)
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app, false); var buyer = await app.Login("thumua1@gmail.com");
        await app.Db(async db => { var q = await db.BaoGia.FindAsync(h.Quote); var n = await db.NhaCungCap.FindAsync(h.Supplier);
            if (kind == "ChuaHieuLuc") q!.NgayBaoGia = QuyUoc.HomNay.AddDays(1);
            if (kind == "HetHan") q!.NgayHetHan = QuyUoc.HomNay.AddDays(-1);
            if (kind == "NccNgung") n!.DangHoatDong = false;
            return await db.SaveChangesAsync(); });
        Assert.Equal(HttpStatusCode.Conflict, (await buyer.Form("/BaoGia/LuaChon", new() { ["BaoGiaId"] = h.Quote.ToString(), ["LyDoLuaChon"] = "Không được phép" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await buyer.Form("/DonDatHang/ThemMoi", new() { ["YeuCauMuaId"] = h.Request.ToString(), ["BaoGiaId"] = h.Quote.ToString() })).StatusCode);
        Assert.False(await app.Db(db => db.DonDatHang.AnyAsync(x => x.YeuCauMuaId == h.Request)));
    }

    [MauGocFact]
    public async Task Don_da_phat_hanh_khong_bi_vo_hieu_khi_bao_gia_het_han_sau_do()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var kho = await app.Login("kho1@gmail.com");
        await app.Db(async db => { (await db.BaoGia.FindAsync(h.Quote))!.NgayHetHan = QuyUoc.HomNay.AddDays(-1); return await db.SaveChangesAsync(); });
        Assert.Equal(HttpStatusCode.Redirect, (await kho.Form("/NhapHang/ThemMoi", Nhan(h))).StatusCode);
        Assert.Equal("DaGiaoDu", await app.Db(db => db.DonDatHang.Where(x => x.Id == h.Order).Select(x => x.TrangThai).SingleAsync()));
    }

    [MauGocFact]
    public async Task R32_Giao_bu_phai_tham_chieu_dung_phieu_hong_va_khong_bu_qua_luong()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var other = await TaoAsync(app);
        var kho = await app.Login("kho1@gmail.com");
        Assert.Equal(HttpStatusCode.Redirect, (await kho.Form("/NhapHang/ThemMoi", Nhan(h, "20", "2"))).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await kho.Form("/NhapHang/ThemMoi", Nhan(other, "20", "2"))).StatusCode);
        var goc = await app.Db(db => db.ChiTietPhieuNhap.Where(x => x.ChiTietDonDatHangId == h.Line).Select(x => x.Id).SingleAsync());
        var sai = await app.Db(db => db.ChiTietPhieuNhap.Where(x => x.ChiTietDonDatHangId == other.Line).Select(x => x.Id).SingleAsync());
        var form = Nhan(h, "2"); form["GhiChu"] = "Đổi hai khăn rách"; form["XacNhanNhaCungCap"] = "NCC xác nhận qua văn bản KT";
        form["ChiTiet[0].ChiTietPhieuNhapGocId"] = sai.ToString();
        Assert.Equal(HttpStatusCode.OK, (await kho.Form("/NhapHang/ThemMoi", form)).StatusCode);
        form["ChiTiet[0].ChiTietPhieuNhapGocId"] = goc.ToString();
        var saved = await kho.Form("/NhapHang/ThemMoi", form); Assert.Equal(HttpStatusCode.Redirect, saved.StatusCode);
        Assert.Contains("Hồ sơ giao bù", WebUtility.HtmlDecode(await kho.Client.GetStringAsync(saved.Headers.Location)));
        Assert.Equal(2m, (await app.Db(db => HoSoGiaoBu.DocAsync(db, h.Order))).Sum(x => x.SoLuong));
        Assert.Equal(HttpStatusCode.Redirect, (await kho.Form("/NhapHang/ThemMoi", form)).StatusCode); // gửi lại trả đúng phiếu cũ
        Assert.Equal(2, await app.Db(db => db.PhieuNhapHang.CountAsync(x => x.DonDatHangId == h.Order)));
        form["MaYeuCau"] = Guid.NewGuid().ToString("N");
        Assert.Equal(HttpStatusCode.Conflict, (await kho.Form("/NhapHang/ThemMoi", form)).StatusCode);
    }

    [MauGocFact]
    public async Task Hoa_don_ke_khai_sai_tong_sua_co_ly_do_giu_lich_su_va_khoa_sau_ghi_no()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var kho = await app.Login("kho1@gmail.com"); var kt = await app.Login("ketoan1@gmail.com");
        await kho.Form("/NhapHang/ThemMoi", Nhan(h)); var form = HoaDon(h); form["TongTienKeKhai"] = "2100000";
        Assert.Equal(HttpStatusCode.Redirect, (await kt.Form("/HoaDonMuaHang/ThemMoi", form)).StatusCode);
        var id = await app.Db(db => db.HoaDonMuaHang.Where(x => x.SoHoaDon == h.Tag + "-HD").Select(x => x.Id).SingleAsync());
        await kt.Form("/DoiChieuChungTu/DoiChieu/" + id);
        Assert.False(await app.Db(db => db.CongNoPhaiTra.AnyAsync(x => x.HoaDonMuaHangId == id)));
        var row = await PhienBanAsync(app, id); form["RowVersion"] = row; form["TongTienKeKhai"] = "2000000";
        Assert.Equal(HttpStatusCode.OK, (await kt.Form("/HoaDonMuaHang/Sua/" + id, form)).StatusCode); // thiếu lý do
        form["LyDo"] = "NCC xác nhận nhập nhầm tổng";
        Assert.Equal(HttpStatusCode.Redirect, (await kt.Form("/HoaDonMuaHang/Sua/" + id, form)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await kt.Form("/HoaDonMuaHang/Sua/" + id, form)).StatusCode); // phiên cũ
        Assert.Contains(await app.Db(db => db.LichSuThaoTac.Where(x => x.MaChungTu == "HD-" + id).Select(x => x.ChiTiet!).ToListAsync()), x => x.Contains("2100000"));
        Assert.Equal(HttpStatusCode.Redirect, (await kt.Form("/DoiChieuChungTu/DoiChieu/" + id)).StatusCode);
        form["RowVersion"] = await PhienBanAsync(app, id);
        Assert.Equal(HttpStatusCode.Conflict, (await kt.Form("/HoaDonMuaHang/Huy/" + id, form)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await kt.Form("/HoaDonMuaHang/Sua/" + id, form)).StatusCode);
        Assert.Equal(2, await app.Db(db => db.KetQuaDoiChieu.CountAsync(x => x.HoaDonMuaHangId == id)));
    }

    [MauGocFact]
    public async Task Hoa_don_huy_thay_the_co_lich_su_khong_duoc_doi_chieu_ban_huy()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var kho = await app.Login("kho1@gmail.com"); var kt = await app.Login("ketoan1@gmail.com");
        await kho.Form("/NhapHang/ThemMoi", Nhan(h)); var id = await LapHoaDonAsync(app, kt, h);
        var form = HoaDon(h, "MOI"); form["RowVersion"] = await PhienBanAsync(app, id); form["LyDo"] = "Thay hóa đơn sai số chứng từ";
        Assert.Equal(HttpStatusCode.Redirect, (await kt.Form("/HoaDonMuaHang/ThayThe/" + id, form)).StatusCode);
        Assert.Equal("DaHuy", await app.Db(db => db.HoaDonMuaHang.Where(x => x.Id == id).Select(x => x.TrangThai).SingleAsync()));
        Assert.Equal(HttpStatusCode.Conflict, (await kt.Form("/DoiChieuChungTu/DoiChieu/" + id)).StatusCode);
        var moi = await app.Db(db => db.HoaDonMuaHang.Where(x => x.SoHoaDon == h.Tag + "-MOI").Select(x => x.Id).SingleAsync());
        Assert.True(await app.Db(db => db.LichSuThaoTac.AnyAsync(x => x.MaChungTu == "HD-" + moi && x.HanhDong == "ThamChieuHoaDonGoc")));
        Assert.Equal(HttpStatusCode.Redirect, (await kt.Form("/HoaDonMuaHang/Huy/" + moi, new() { ["LyDo"] = "NCC thu hồi", ["RowVersion"] = await PhienBanAsync(app, moi) })).StatusCode);
        Assert.False(await app.Db(db => db.CongNoPhaiTra.AnyAsync(x => x.HoaDonMuaHangId == id || x.HoaDonMuaHangId == moi)));
    }

    [MauGocFact]
    public async Task Hai_lan_nhan_dong_thoi_khong_vuot_don_va_hai_hoa_don_khong_dung_chung_hang_tot()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app);
        var kho1 = await app.Login("kho1@gmail.com"); var kho2 = await app.Login("kho1@gmail.com");
        var receive = await Task.WhenAll(kho1.Form("/NhapHang/ThemMoi", Nhan(h, "12")), kho2.Form("/NhapHang/ThemMoi", Nhan(h, "12")));
        Assert.Single(receive, x => x.StatusCode == HttpStatusCode.Redirect);
        Assert.DoesNotContain(receive, x => (int)x.StatusCode >= 500);
        Assert.Equal(12m, await app.Db(db => db.ChiTietPhieuNhap.Where(x => x.ChiTietDonDatHangId == h.Line).SumAsync(x => x.SoLuongThucNhan - x.SoLuongHong)));
        var kt1 = await app.Login("ketoan1@gmail.com"); var kt2 = await app.Login("ketoan1@gmail.com");
        var a = await LapHoaDonAsync(app, kt1, h, "A", "12"); var b = await LapHoaDonAsync(app, kt2, h, "B", "12");
        var result = await Task.WhenAll(kt1.Form("/DoiChieuChungTu/DoiChieu/" + a), kt2.Form("/DoiChieuChungTu/DoiChieu/" + b));
        Assert.All(result, x => Assert.Equal(HttpStatusCode.Redirect, x.StatusCode));
        Assert.Equal(1, await app.Db(db => db.CongNoPhaiTra.CountAsync(x => x.HoaDonMuaHangId == a || x.HoaDonMuaHangId == b)));
        Assert.Equal(1, await app.Db(db => db.HoaDonMuaHang.CountAsync(x => (x.Id == a || x.Id == b) && x.TrangThai == "KhongHopLe")));
    }

    [MauGocFact]
    public async Task Thanh_toan_dong_thoi_chan_vuot_no_gui_lai_bieu_mau_khong_lap_ke_ca_khong_ma_ngan_hang()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var kho = await app.Login("kho1@gmail.com");
        var kt1 = await app.Login("ketoan1@gmail.com"); var kt2 = await app.Login("ketoan1@gmail.com"); var debt = await LapNoAsync(app, h, kho, kt1);
        var old = Tien(debt, "1"); old["NgayThanhToan"] = QuyUoc.HomNay.AddDays(-1).ToString("yyyy-MM-dd");
        Assert.Equal(HttpStatusCode.OK, (await kt1.Form("/ThanhToan/GhiNhan", old)).StatusCode);
        Assert.False(await app.Db(db => db.GiaoDichThanhToan.AnyAsync(x => x.CongNoPhaiTraId == debt)));
        var nonce = Guid.NewGuid().ToString("N");
        var replay = await Task.WhenAll(kt1.Form("/ThanhToan/GhiNhan", Tien(debt, "500000", nonce)), kt2.Form("/ThanhToan/GhiNhan", Tien(debt, "500000", nonce)));
        Assert.All(replay, x => Assert.Equal(HttpStatusCode.Redirect, x.StatusCode));
        Assert.Equal(1, await app.Db(db => db.GiaoDichThanhToan.CountAsync(x => x.CongNoPhaiTraId == debt)));
        var more = await Task.WhenAll(kt1.Form("/ThanhToan/GhiNhan", Tien(debt, "1000000")), kt2.Form("/ThanhToan/GhiNhan", Tien(debt, "1000000")));
        Assert.Single(more, x => x.StatusCode == HttpStatusCode.Redirect);
        Assert.DoesNotContain(more, x => (int)x.StatusCode >= 500);
        Assert.Equal(1500000m, await app.Db(db => db.GiaoDichThanhToan.Where(x => x.CongNoPhaiTraId == debt).SumAsync(x => x.SoTien)));
    }

    [MauGocTheory]
    [InlineData("Goc.SauNhapHang")]
    [InlineData("Goc.SauLuuHoaDon")]
    [InlineData("Goc.SauDoiChieu")]
    [InlineData("Goc.SauThanhToan")]
    public async Task Loi_sau_SaveChanges_rollback_du_lieu_va_nhat_ky_sau_do_thu_lai_thanh_cong(string point)
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var kho = await app.Login("kho1@gmail.com"); var kt = await app.Login("ketoan1@gmail.com");
        string path; Dictionary<string, string> form; int invoice = 0, debt = 0;
        if (point == "Goc.SauNhapHang") { path = "/NhapHang/ThemMoi"; form = Nhan(h); }
        else
        {
            await kho.Form("/NhapHang/ThemMoi", Nhan(h));
            if (point == "Goc.SauLuuHoaDon") { path = "/HoaDonMuaHang/ThemMoi"; form = HoaDon(h); }
            else
            {
                invoice = await LapHoaDonAsync(app, kt, h);
                if (point == "Goc.SauDoiChieu") { path = "/DoiChieuChungTu/DoiChieu/" + invoice; form = new(); }
                else
                {
                    await kt.Form("/DoiChieuChungTu/DoiChieu/" + invoice);
                    debt = await app.Db(db => db.CongNoPhaiTra.Where(x => x.HoaDonMuaHangId == invoice).Select(x => x.Id).SingleAsync());
                    path = "/ThanhToan/GhiNhan"; form = Tien(debt, "1200000");
                }
            }
        }
        var actor = point == "Goc.SauNhapHang" ? kho : kt;
        var auditBefore = await app.Db(db => db.LichSuThaoTac.CountAsync());
        app.Fault.Diem = point;
        try { Assert.Equal(HttpStatusCode.ServiceUnavailable, (await actor.Form(path, form)).StatusCode); }
        finally { app.Fault.Diem = null; }
        Assert.Equal(auditBefore, await app.Db(db => db.LichSuThaoTac.CountAsync()));
        if (point == "Goc.SauNhapHang") Assert.False(await app.Db(db => db.PhieuNhapHang.AnyAsync(x => x.DonDatHangId == h.Order)));
        if (point == "Goc.SauLuuHoaDon") Assert.False(await app.Db(db => db.HoaDonMuaHang.AnyAsync(x => x.DonDatHangId == h.Order)));
        if (point == "Goc.SauDoiChieu")
        {
            Assert.False(await app.Db(db => db.CongNoPhaiTra.AnyAsync(x => x.HoaDonMuaHangId == invoice)));
            Assert.False(await app.Db(db => db.KetQuaDoiChieu.AnyAsync(x => x.HoaDonMuaHangId == invoice)));
            Assert.Equal("ChoDoiChieu", await app.Db(db => db.HoaDonMuaHang.Where(x => x.Id == invoice).Select(x => x.TrangThai).SingleAsync()));
        }
        if (point == "Goc.SauThanhToan") Assert.False(await app.Db(db => db.GiaoDichThanhToan.AnyAsync(x => x.CongNoPhaiTraId == debt)));
        Assert.Equal(HttpStatusCode.Redirect, (await actor.Form(path, form)).StatusCode);
    }

    [MauGocFact]
    public async Task Passkey_dang_ky_xac_thuc_duyet_dung_chung_tu_khong_dung_lai_va_go_duoc()
    {
        using var app = new AppHeThongGoc(); using var device = new ThietBiAo();
        var approver = await app.Login("pheduyet1@gmail.com"); var h = await TaoAsync(app, false); var other = await TaoAsync(app, false);
        await app.Db(async db => { foreach (var id in new[] { h.Request, other.Request }) (await db.YeuCauMua.FindAsync(id))!.TrangThai = "ChoPheDuyet"; return await db.SaveChangesAsync(); });
        var userId = await app.Db(db => db.Users.Where(x => x.Email == "pheduyet1@gmail.com").Select(x => x.Id).SingleAsync());
        string? tokenName = null;
        try
        {
            var start = await JsonOkAsync(await approver.Json("DangKyTuyChon", new { matKhau = Environment.GetEnvironmentVariable("THUMUA_MATKHAU_TEST") }));
            var credential = device.DangKy(start.GetProperty("options"), "http://localhost:5188");
            var credentialId = JsonSerializer.SerializeToElement(credential).GetProperty("rawId").GetString()!;
            tokenName = PasskeyGocStore.Ten(WebEncoders.Base64UrlDecode(credentialId));
            var registration = new { phienId = start.GetProperty("phienId").GetString(), credential };
            await JsonOkAsync(await approver.Json("DangKyHoanTat", registration));
            Assert.Equal(HttpStatusCode.BadRequest, (await approver.Json("DangKyHoanTat", registration)).StatusCode);
            Assert.Contains("Passkey của bạn", WebUtility.HtmlDecode(await approver.Client.GetStringAsync("/XacThucPheDuyet/ThietBi")));
            var options = await JsonOkAsync(await approver.Json("TuyChonPasskey", new { loai = "YeuCau", id = h.Request }));
            var proof = options.GetProperty("phienId").GetString();
            await JsonOkAsync(await approver.Json("KiemTraPasskey", new { loai = "YeuCau", id = h.Request, phienId = proof,
                credential = device.XacThuc(options.GetProperty("options"), userId, "http://localhost:5188") }));
            Assert.Equal(HttpStatusCode.BadRequest, (await approver.Form("/PheDuyetYeuCau/PheDuyet/" + other.Request, new() { ["xacThucId"] = proof! })).StatusCode);
            Assert.Equal(HttpStatusCode.Redirect, (await approver.Form("/PheDuyetYeuCau/PheDuyet/" + h.Request, new() { ["xacThucId"] = proof! })).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await approver.Form("/PheDuyetYeuCau/PheDuyet/" + h.Request, new() { ["xacThucId"] = proof! })).StatusCode);
            Assert.True(await app.Db(db => db.LichSuPheDuyetYeuCau.AnyAsync(x => x.YeuCauMuaId == h.Request && x.LyDo!.Contains("passkey"))));
            Assert.Equal(HttpStatusCode.Redirect, (await approver.Form("/XacThucPheDuyet/GoThietBi", new() { ["credentialId"] = credentialId, ["matKhau"] = Environment.GetEnvironmentVariable("THUMUA_MATKHAU_TEST")! })).StatusCode);
            Assert.False(await app.Db(db => db.UserTokens.AnyAsync(x => x.UserId == userId && x.LoginProvider == PasskeyGocStore.Provider && x.Name == tokenName)));
        }
        finally
        {
            if (tokenName is not null) await app.Db(async db => { var own = await db.UserTokens.SingleOrDefaultAsync(x => x.UserId == userId && x.LoginProvider == PasskeyGocStore.Provider && x.Name == tokenName); if (own is not null) db.UserTokens.Remove(own); return await db.SaveChangesAsync(); });
        }
    }

    [MauGocTheory]
    [InlineData(false, "http://localhost:5188")]
    [InlineData(true, "https://other.example.test")]
    public async Task Passkey_thieu_xac_minh_thiet_bi_hoac_sai_dia_chi_web_khong_duoc_dang_ky(bool verified, string origin)
    {
        using var app = new AppHeThongGoc(); using var device = new ThietBiAo(); var approver = await app.Login("pheduyet1@gmail.com");
        var before = await app.Db(db => db.UserTokens.CountAsync(x => x.LoginProvider == PasskeyGocStore.Provider));
        var start = await JsonOkAsync(await approver.Json("DangKyTuyChon", new { matKhau = Environment.GetEnvironmentVariable("THUMUA_MATKHAU_TEST") }));
        Assert.Equal(HttpStatusCode.BadRequest, (await approver.Json("DangKyHoanTat", new { phienId = start.GetProperty("phienId").GetString(), credential = device.DangKy(start.GetProperty("options"), origin, verified) })).StatusCode);
        Assert.Equal(before, await app.Db(db => db.UserTokens.CountAsync(x => x.LoginProvider == PasskeyGocStore.Provider)));
    }

    [MauGocFact]
    public async Task Tao_don_dong_thoi_va_loi_giua_chung_khong_tao_trung_don_cho_mot_yeu_cau()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app, false); var buyer = await app.Login("thumua1@gmail.com");
        Dictionary<string, string> Form() => new() { ["YeuCauMuaId"] = h.Request.ToString(), ["BaoGiaId"] = h.Quote.ToString() };
        app.Fault.Diem = "Goc.SauTaoDon";
        try { Assert.Equal(HttpStatusCode.ServiceUnavailable, (await buyer.Form("/DonDatHang/ThemMoi", Form())).StatusCode); }
        finally { app.Fault.Diem = null; }
        Assert.False(await app.Db(db => db.DonDatHang.AnyAsync(x => x.YeuCauMuaId == h.Request)));
        var second = await app.Login("thumua1@gmail.com");
        var result = await Task.WhenAll(buyer.Form("/DonDatHang/ThemMoi", Form()), second.Form("/DonDatHang/ThemMoi", Form()));
        Assert.Single(result, x => x.StatusCode == HttpStatusCode.Redirect);
        Assert.Single(result, x => x.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal(1, await app.Db(db => db.DonDatHang.CountAsync(x => x.YeuCauMuaId == h.Request)));
    }

    [MauGocFact]
    public async Task Doi_chieu_cung_hoa_don_dong_thoi_chi_tao_mot_ket_qua_va_mot_cong_no()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var kho = await app.Login("kho1@gmail.com");
        var kt = await app.Login("ketoan1@gmail.com"); var second = await app.Login("ketoan1@gmail.com");
        await kho.Form("/NhapHang/ThemMoi", Nhan(h)); var id = await LapHoaDonAsync(app, kt, h);
        var result = await Task.WhenAll(kt.Form("/DoiChieuChungTu/DoiChieu/" + id), second.Form("/DoiChieuChungTu/DoiChieu/" + id));
        Assert.Single(result, x => x.StatusCode == HttpStatusCode.Redirect);
        Assert.Single(result, x => x.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal(1, await app.Db(db => db.CongNoPhaiTra.CountAsync(x => x.HoaDonMuaHangId == id)));
        Assert.Equal(1, await app.Db(db => db.KetQuaDoiChieu.CountAsync(x => x.HoaDonMuaHangId == id)));
    }

    [MauGocFact]
    public async Task Bao_cao_doi_chieu_SQL_phan_biet_no_hien_tai_ky_ngay_va_nha_cung_cap_trung_ten()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var other = await TaoAsync(app);
        var kho = await app.Login("kho1@gmail.com"); var kt = await app.Login("ketoan1@gmail.com");
        var debt = await LapNoAsync(app, h, kho, kt); await LapNoAsync(app, other, kho, kt);
        Assert.Equal(HttpStatusCode.Redirect, (await kt.Form("/ThanhToan/GhiNhan", Tien(debt, "500000"))).StatusCode);
        var duplicateName = "Nhà cung cấp cùng tên " + h.Tag;
        await app.Db(async db =>
        {
            foreach (var id in new[] { h.Supplier, other.Supplier }) (await db.NhaCungCap.FindAsync(id))!.TenNhaCungCap = duplicateName;
            (await db.YeuCauMua.FindAsync(h.Request))!.NgayTao = QuyUoc.DauNgayUtc(QuyUoc.HomNay).AddMinutes(30);
            (await db.DonDatHang.FindAsync(h.Order))!.NgayLap = QuyUoc.DauNgayUtc(QuyUoc.HomNay).AddMinutes(45);
            return await db.SaveChangesAsync();
        });
        var pending = await LapHoaDonAsync(app, kt, h, "CHO", "1");
        var invalid = await LapHoaDonAsync(app, kt, h, "SAI", "1");
        await kt.Form("/DoiChieuChungTu/DoiChieu/" + invalid);
        var today = await app.Db(db => new DAChuyenNganh.Goc.Services.BaoCaoService(db).LayBaoCaoAsync(QuyUoc.HomNay, QuyUoc.HomNay, nhaCungCapId: h.Supplier));
        Assert.Equal(2000000m, today.TongChiPhi); Assert.Equal(500000m, today.TongThanhToanTrongKy); Assert.Equal(1500000m, today.TongConNo);
        Assert.Equal(1, today.SoHoaDonChuaDoiChieu); Assert.Equal(1, today.SoYeuCau); Assert.Equal(1, today.SoDonDatHang);
        var sqlCost = await app.Db(db => db.HoaDonMuaHang.Where(x => x.NhaCungCapId == h.Supplier && x.TrangThai == "HopLe" && x.NgayHoaDon >= QuyUoc.HomNay && x.NgayHoaDon < QuyUoc.HomNay.AddDays(1)).SumAsync(x => x.TongTien));
        Assert.Equal(sqlCost, today.TongChiPhi);
        var prior = await app.Db(db => new DAChuyenNganh.Goc.Services.BaoCaoService(db).LayBaoCaoAsync(QuyUoc.HomNay.AddDays(-3), QuyUoc.HomNay.AddDays(-2), nhaCungCapId: h.Supplier));
        Assert.Equal(0m, prior.TongChiPhi); Assert.Equal(0m, prior.TongThanhToanTrongKy); Assert.Equal(1500000m, prior.TongConNo);
        var all = await app.Db(db => new DAChuyenNganh.Goc.Services.BaoCaoService(db).LayBaoCaoAsync(QuyUoc.HomNay, QuyUoc.HomNay));
        var sameName = all.MuaHangTheoNhaCungCap.Where(x => x.TenNhaCungCap == duplicateName).ToList();
        Assert.Equal(2, sameName.Count); Assert.Equal(2, sameName.Select(x => x.NhaCungCapId).Distinct().Count());
        Assert.Equal(HttpStatusCode.Redirect, (await kt.Form("/HoaDonMuaHang/Huy/" + pending, new() { ["RowVersion"] = await PhienBanAsync(app, pending), ["LyDo"] = "Chứng từ kiểm thử thu hồi" })).StatusCode);
        var afterCancel = await app.Db(db => new DAChuyenNganh.Goc.Services.BaoCaoService(db).LayBaoCaoAsync(QuyUoc.HomNay, QuyUoc.HomNay, nhaCungCapId: h.Supplier));
        Assert.Equal(0, afterCancel.SoHoaDonChuaDoiChieu); Assert.Equal(2000000m, afterCancel.TongChiPhi);
    }

    [MauGocFact]
    public async Task Bo_trong_ma_chung_tu_va_so_tien_qua_lon_hien_loi_nhap_lieu_khong_loi_may_chu()
    {
        using var app = new AppHeThongGoc(); var h = await TaoAsync(app); var kho = await app.Login("kho1@gmail.com");
        var kt = await app.Login("ketoan1@gmail.com"); var buyer = await app.Login("thumua1@gmail.com");
        await kho.Form("/NhapHang/ThemMoi", Nhan(h));
        var invoice = HoaDon(h); invoice["SoHoaDon"] = "";
        Assert.Equal(HttpStatusCode.OK, (await kt.Form("/HoaDonMuaHang/ThemMoi", invoice)).StatusCode);
        invoice["SoHoaDon"] = h.Tag + "-LON"; invoice["ChiTiet[0].SoLuong"] = "999999999"; invoice["ChiTiet[0].DonGia"] = "999999999999.99";
        Assert.Equal(HttpStatusCode.OK, (await kt.Form("/HoaDonMuaHang/ThemMoi", invoice)).StatusCode);
        Assert.False(await app.Db(db => db.HoaDonMuaHang.AnyAsync(x => x.DonDatHangId == h.Order)));
        foreach (var route in new[] { "/NhaCungCap/ThemMoi", "/VatTu/ThemMoi", "/BoPhan/ThemMoi", "/DanhMucVatTu/ThemMoi" })
        {
            var actor = route is "/BoPhan/ThemMoi" or "/DanhMucVatTu/ThemMoi" ? await app.Login("admin1@gmail.com") : buyer;
            Assert.Equal(HttpStatusCode.OK, (await actor.Form(route, new())).StatusCode);
        }
        var quote = new Dictionary<string, string> { ["YeuCauMuaId"] = h.Request.ToString(), ["SoBaoGia"] = "", ["NhaCungCapId"] = h.Supplier.ToString() };
        Assert.Equal(HttpStatusCode.OK, (await buyer.Form("/BaoGia/ThemMoi", quote)).StatusCode);
    }
}
