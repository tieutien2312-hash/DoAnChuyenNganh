using System.Net;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ThuMua.Tests;

public partial class ChucNangTests
{
    [SqlFact] public async Task FR06_den_FR21_quy_trinh_xuyen_suot_bay_vai_tro_va_cac_khoa_ngoai()
    {
        var marker="E2E-"+Guid.NewGuid().ToString("N")[..10];
        var department=await f.Db(db=>db.BoPhan.Select(x=>x.Id).FirstAsync());
        var item=await f.Db(db=>db.VatTu.Select(x=>x.Id).FirstAsync());
        var supplier=await f.Db(db=>db.NhaCungCap.Select(x=>x.Id).FirstAsync());
        var employee=await f.Login("nhanvien");
        await Status(await employee.Form("/YeuCauMua/ThemMoi",new()
        {
            ["BoPhanId"]=department.ToString(),["NgayCanHang"]=Date(7),["GhiChu"]=marker,
            ["ChiTiet[0].VatTuId"]=item.ToString(),["ChiTiet[0].SoLuong"]="20"
        }),HttpStatusCode.Redirect);
        var request=await f.Db(db=>db.YeuCauMua.SingleAsync(x=>x.GhiChu==marker));
        Assert.Equal("Nhap",request.TrangThai);
        await Status(await employee.Form("/YeuCauMua/GuiDuyet/"+request.Id),HttpStatusCode.Redirect);
        var approver=await f.Login("pheduyet");
        var proof=await f.EmailProof(approver,"YeuCau",request.Id);
        await Status(await approver.Form("/PheDuyetYeuCau/PheDuyet/"+request.Id,new(){["xacThucId"]=proof}),HttpStatusCode.Redirect);
        var buyer=await f.Login("thumua");
        var supplierCheaper=await f.Db(db=>db.NhaCungCap.Where(x=>x.Id!=supplier).Select(x=>x.Id).FirstAsync());
        await Status(await buyer.Form("/BaoGia/ThemMoi",new(){["YeuCauMuaId"]=request.Id.ToString(),["NhaCungCapId"]=supplierCheaper.ToString(),["SoBaoGia"]=marker+"-RE",["NgayBaoGia"]=Date(),["NgayHetHan"]=Date(10),["ThoiGianGiaoHangNgay"]="8",["ChiTiet[0].VatTuId"]=item.ToString(),["ChiTiet[0].SoLuong"]="20",["ChiTiet[0].DonGia"]="96000"}),HttpStatusCode.Redirect);
        await Status(await buyer.Form("/BaoGia/ThemMoi",new()
        {
            ["YeuCauMuaId"]=request.Id.ToString(),["NhaCungCapId"]=supplier.ToString(),["SoBaoGia"]=marker,
            ["NgayBaoGia"]=Date(),["NgayHetHan"]=Date(10),["ThoiGianGiaoHangNgay"]="2",
            ["ChiTiet[0].VatTuId"]=item.ToString(),["ChiTiet[0].SoLuong"]="20",["ChiTiet[0].DonGia"]="100000"
        }),HttpStatusCode.Redirect);
        var quote=await f.Db(db=>db.BaoGia.SingleAsync(x=>x.SoBaoGia==marker));
        await Status(await buyer.Form("/BaoGia/LuaChon",new(){["BaoGiaId"]=quote.Id.ToString(),["LyDoLuaChon"]="Đúng quy cách và thời gian giao hàng"}),HttpStatusCode.Redirect);
        await Status(await buyer.Form("/DonDatHang/ThemMoi",new(){["YeuCauMuaId"]=request.Id.ToString(),["BaoGiaId"]=quote.Id.ToString(),["GuiNgay"]="true"}),HttpStatusCode.Redirect);
        var order=await f.Db(db=>db.DonDatHang.Include(x=>x.ChiTiet).SingleAsync(x=>x.YeuCauMuaId==request.Id));
        Assert.Equal(2000000m,order.TongTien);
        proof=await f.EmailProof(approver,"DonHang",order.Id);
        await Status(await approver.Form("/PheDuyetDonHang/PheDuyet/"+order.Id,new(){["xacThucId"]=proof}),HttpStatusCode.Redirect);
        Assert.Contains("Đã xác thực bằng mã email",WebUtility.HtmlDecode(await approver.Client.GetStringAsync("/DonDatHang/ChiTiet/"+order.Id)));
        var warehouse=await f.Login("kho");var detail=order.ChiTiet.Single().Id.ToString();
        for(var round=0;round<2;round++)
        {
            await Status(await warehouse.Form("/NhapHang/ThemMoi",new()
            {
                ["DonDatHangId"]=order.Id.ToString(),["NgayNhap"]=Date(),["ChiTiet[0].ChiTietDonDatHangId"]=detail,
                ["ChiTiet[0].SoLuongThucNhan"]=round==0?"8":"12",["ChiTiet[0].SoLuongHong"]="0",["ChiTiet[0].TinhTrang"]="Đạt"
            }),HttpStatusCode.Redirect);
            Assert.Equal(round==0?"DaGiaoMotPhan":"DaGiaoDu",await f.Db(db=>db.DonDatHang.Where(x=>x.Id==order.Id).Select(x=>x.TrangThai).SingleAsync()));
        }
        var accountant=await f.Login("ketoan");
        await Status(await accountant.Form("/HoaDonMuaHang/ThemMoi",new()
        {
            ["DonDatHangId"]=order.Id.ToString(),["SoHoaDon"]=marker,["NgayHoaDon"]=Date(),["HanThanhToan"]=Date(30),["TongTienKeKhai"]="2000000",
            ["ChiTiet[0].ChiTietDonDatHangId"]=detail,["ChiTiet[0].SoLuong"]="20",["ChiTiet[0].DonGia"]="100000"
        }),HttpStatusCode.Redirect);
        var invoice=await f.Db(db=>db.HoaDonMuaHang.SingleAsync(x=>x.SoHoaDon==marker));
        await Status(await accountant.Form("/DoiChieuChungTu/DoiChieu/"+invoice.Id),HttpStatusCode.Redirect);
        var debt=await f.Db(db=>db.CongNoPhaiTra.SingleAsync(x=>x.HoaDonMuaHangId==invoice.Id));
        Assert.Equal(2000000m,debt.TongTienPhaiTra);
        await Status(await accountant.Form("/DoiChieuChungTu/DoiChieu/"+invoice.Id),HttpStatusCode.Conflict);
        for(var round=0;round<2;round++)
        {
            await Status(await accountant.Form("/ThanhToan/GhiNhan",new()
            {
                ["CongNoPhaiTraId"]=debt.Id.ToString(),["SoTien"]=round==0?"1200000":"800000",["NgayThanhToan"]=Date(),
                ["PhuongThuc"]="ChuyenKhoan",["MaGiaoDich"]=marker+"-"+round
            }),HttpStatusCode.Redirect);
            Assert.Equal(round==0?1200000m:2000000m,await f.Db(db=>db.GiaoDichThanhToan.Where(x=>x.CongNoPhaiTraId==debt.Id).SumAsync(x=>x.SoTien)));
        }
        var manager=await f.Login("quanly");await Status(await manager.Client.GetAsync("/BaoCao/DanhSach"),HttpStatusCode.OK);
        var admin=await f.Login("admin");await Status(await admin.Client.GetAsync("/TaiKhoan/QuanLy"),HttpStatusCode.OK);
        Assert.Equal(request.Id,quote.YeuCauMuaId);Assert.Equal(quote.Id,order.BaoGiaId);
        Assert.Equal(order.Id,invoice.DonDatHangId);Assert.Equal(supplier,invoice.NhaCungCapId);
        Assert.Equal(supplier,debt.NhaCungCapId);
        Assert.Equal(2,await f.Db(db=>db.PhieuNhapHang.CountAsync(x=>x.DonDatHangId==order.Id)));
        Assert.Equal(2,await f.Db(db=>db.GiaoDichThanhToan.CountAsync(x=>x.CongNoPhaiTraId==debt.Id)));
        Assert.True(await f.Db(db=>db.LichSuPheDuyetYeuCau.AnyAsync(x=>x.YeuCauMuaId==request.Id && x.HanhDong=="PheDuyet")));
        Assert.True(await f.Db(db=>db.LichSuPheDuyetDonHang.AnyAsync(x=>x.DonDatHangId==order.Id && x.HanhDong=="PheDuyet")));
        Assert.True(await f.Db(db=>db.LichSuThaoTac.AnyAsync(x=>x.MaChungTu==marker && x.HanhDong=="DoiChieuHopLe")));
    }
}
