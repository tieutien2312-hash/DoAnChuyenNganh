using System.Data;
using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using DAChuyenNganh.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ThuMua.Tests;

public sealed class BaoCaoFixture : IAsyncLifetime
{
    public WebFixture Data {get;}=new();
    public async Task InitializeAsync()
    {
        ChoPhepSqlTests.KiemTra();
        await Data.InitializeAsync();
        await Data.Db(async db=>
        {
            var original=await db.NhaCungCap.SingleAsync(x=>x.MaNhaCungCap=="KT-NCC-1");
            var duplicate=new NhaCungCap {MaNhaCungCap="BC-NCC-TRUNG-TEN",TenNhaCungCap=original.TenNhaCungCap};
            db.Add(duplicate);await db.SaveChangesAsync();
            var bp=await db.BoPhan.Select(x=>x.Id).FirstAsync();var item=await db.VatTu.Select(x=>x.Id).FirstAsync();
            var cases=new[] {
                ("JAN-A",new DateTime(2024,1,1),300000m,"HopLe",duplicate.Id,-1),
                ("JAN-B",new DateTime(2024,1,31,23,59,59),500000m,"HopLe",original.Id,0),
                ("FEB-A",new DateTime(2024,2,1),200000m,"HopLe",original.Id,-1),
                ("DEC-A",new DateTime(2023,12,31,23,59,59),400000m,"HopLe",original.Id,1),
                ("JAN-PENDING",new DateTime(2024,1,15),900000m,"ChoDoiChieu",original.Id,-1),
                ("JAN-INVALID",new DateTime(2024,1,20),700000m,"KhongHopLe",original.Id,-1),
                ("FEB-LEAP",new DateTime(2024,2,29,23,59,59),600000m,"HopLe",original.Id,-1),
                ("MAR-A",new DateTime(2024,3,1),1100000m,"HopLe",original.Id,1)
            };
            foreach(var (code,date,amount,state,supplier,due) in cases)
            {
                var req=new YeuCauMua {SoYeuCau="BC-YC-"+code,BoPhanId=bp,NguoiTaoId="kt-nhanvien",NgayTao=date,NgayCanHang=date.AddDays(1),TrangThai="DaPheDuyet",ChiTiet=[new ChiTietYeuCauMua {VatTuId=item,SoLuong=1}]};
                db.Add(req);await db.SaveChangesAsync();
                var quote=new BaoGia {SoBaoGia="BC-BG-"+code,YeuCauMuaId=req.Id,NhaCungCapId=supplier,NgayBaoGia=date,NgayHetHan=date.AddDays(30),DuocChon=true,ChiTiet=[new ChiTietBaoGia {VatTuId=item,SoLuong=1,DonGia=state=="KhongHopLe"?amount-50000:amount}]};
                db.Add(quote);await db.SaveChangesAsync();
                var order=new DonDatHang {SoDonDatHang="BC-DH-"+code,YeuCauMuaId=req.Id,BaoGiaId=quote.Id,NhaCungCapId=supplier,NguoiTaoId="kt-thumua",NgayLap=date,TrangThai="DaGiaoDu",TongTien=quote.ChiTiet.Single().DonGia,ChiTiet=[new ChiTietDonDatHang {VatTuId=item,SoLuong=1,DonGia=quote.ChiTiet.Single().DonGia}]};
                db.Add(order);await db.SaveChangesAsync();var line=order.ChiTiet.Single().Id;
                db.Add(new PhieuNhapHang {SoPhieuNhap="BC-PN-"+code,DonDatHangId=order.Id,NguoiNhanId="kt-kho",NgayNhap=date,ChiTiet=[new ChiTietPhieuNhap {ChiTietDonDatHangId=line,SoLuongThucNhan=1}]});
                var invoice=new HoaDonMuaHang {SoHoaDon="BC-HD-"+code,DonDatHangId=order.Id,NhaCungCapId=supplier,NgayHoaDon=date,HanThanhToan=DateTime.Today.AddDays(due),TongTien=amount,TrangThai=state,ChiTiet=[new ChiTietHoaDonMuaHang {ChiTietDonDatHangId=line,SoLuong=1,DonGia=amount}]};
                db.Add(invoice);await db.SaveChangesAsync();
                if(state!="ChoDoiChieu")db.Add(new KetQuaDoiChieu {HoaDonMuaHangId=invoice.Id,HopLe=state=="HopLe",ChenhLechDonGia=state=="HopLe"?0:50000});
                if(state=="HopLe")
                {
                    var debt=new CongNoPhaiTra {HoaDonMuaHangId=invoice.Id,NhaCungCapId=supplier,TongTienPhaiTra=amount,HanThanhToan=invoice.HanThanhToan};
                    db.Add(debt);await db.SaveChangesAsync();
                    var payments=code switch {"JAN-B"=>new[]{80000m,120000m},"FEB-A"=>new[]{200000m},"DEC-A"=>new[]{100000m},"MAR-A"=>new[]{100000m},_=>Array.Empty<decimal>()};
                    for(var i=0;i<payments.Length;i++)db.Add(new GiaoDichThanhToan {CongNoPhaiTraId=debt.Id,SoTien=payments[i],NgayThanhToan=date,PhuongThuc="ChuyenKhoan",MaGiaoDich="BC-TT-"+code+"-"+i,NguoiGhiNhanId="kt-ketoan"});
                }
            }
            return await db.SaveChangesAsync();
        });
    }
    public Task DisposeAsync()=>Data.DisposeAsync();
    public Task<BaoCaoViewModel> Report(DateTime from,DateTime to)=>Data.Db(db=>new BaoCaoService(db).LayBaoCaoAsync(from,to));
    public static string Root
    {
        get { var dir=new DirectoryInfo(AppContext.BaseDirectory);while(dir is not null && !File.Exists(Path.Combine(dir.FullName,"DAChuyenNganh.csproj")))dir=dir.Parent;return dir?.FullName??throw new InvalidOperationException("Không tìm thấy thư mục dự án."); }
    }
}

public sealed class BaoCaoTests(BaoCaoFixture f) : IClassFixture<BaoCaoFixture>
{
    private static Dictionary<string,decimal> Metrics(BaoCaoViewModel vm)=>new()
    {
        ["SoYeuCau"]=vm.SoYeuCau,["SoDonDatHang"]=vm.SoDonDatHang,["SoPhieuNhap"]=vm.SoPhieuNhap,["SoHoaDonChuaDoiChieu"]=vm.SoHoaDonChuaDoiChieu,
        ["TongChiPhi"]=vm.TongChiPhi,["TongThanhToanTrongKy"]=vm.TongThanhToanTrongKy,["TongCongNo"]=vm.TongCongNo,["TongDaThanhToan"]=vm.TongDaThanhToan,["TongConNo"]=vm.TongConNo,["CongNoQuaHan"]=vm.CongNoQuaHan
    };
    [SqlFact] public async Task FR19_bao_cao_va_SQL_khop_tat_ca_chi_so()
    {
        var evidence=new List<object>();
        foreach(var (from,to) in new[]{(new DateTime(2024,1,1),new DateTime(2024,1,31)),(new DateTime(2024,2,1),new DateTime(2024,2,29)),(new DateTime(2024,9,1),new DateTime(2024,9,30)),(new DateTime(2024,1,1),new DateTime(2024,12,31))})
        {
            var vm=await f.Report(from,to);var actual=Metrics(vm);
            var sql=await f.Data.Db(async db=>
            {
                await db.Database.OpenConnectionAsync();using var cmd=db.Database.GetDbConnection().CreateCommand();
                var source=await File.ReadAllTextAsync(Path.Combine(BaoCaoFixture.Root,"sql","DoiChieuBaoCao.sql"));
                cmd.CommandText=source.Split("-- BAT_DAU_TRUY_VAN",StringSplitOptions.None)[1];
                foreach(var (key,value) in new[]{("@TuNgay",from),("@DenNgay",to),("@HomNay",DateTime.Today)}) {var p=cmd.CreateParameter();p.ParameterName=key;p.DbType=DbType.Date;p.Value=value;cmd.Parameters.Add(p);}
                using var reader=await cmd.ExecuteReaderAsync();Assert.True(await reader.ReadAsync());var values=new Dictionary<string,decimal>();
                for(var i=0;i<reader.FieldCount;i++)values[reader.GetName(i)]=Convert.ToDecimal(reader.GetValue(i));
                var monthly=new List<(int Year,int Month,decimal Money)>();await reader.NextResultAsync();while(await reader.ReadAsync())monthly.Add((reader.GetInt32(0),reader.GetInt32(1),reader.GetDecimal(2)));
                var paid=new List<(int Year,int Month,decimal Money)>();await reader.NextResultAsync();while(await reader.ReadAsync())paid.Add((reader.GetInt32(0),reader.GetInt32(1),reader.GetDecimal(2)));
                var suppliers=new List<(int Id,string Code,string Name,decimal Money)>();await reader.NextResultAsync();while(await reader.ReadAsync())suppliers.Add((reader.GetInt32(0),reader.GetString(1),reader.GetString(2),reader.GetDecimal(3)));
                return (values,monthly,paid,suppliers);
            });
            foreach(var metric in actual)Assert.Equal(sql.values[metric.Key],metric.Value);
            Assert.Equal(sql.monthly,vm.ChiPhiTheoThang.Select(x=>(x.Nam,x.Thang,x.TongTien)));
            Assert.Equal(sql.paid,vm.ThanhToanTheoThang.Select(x=>(x.Nam,x.Thang,x.TongTien)));
            Assert.Equal(sql.suppliers,vm.MuaHangTheoNhaCungCap.Select(x=>(x.NhaCungCapId,x.MaNhaCungCap,x.TenNhaCungCap,x.TongTien)));
            evidence.Add(new {TuNgay=from.ToString("yyyy-MM-dd"),DenNgay=to.ToString("yyyy-MM-dd"),UngDung=actual,SQL=sql.values,SoNhomChiPhi=sql.monthly.Count,SoNhomThanhToan=sql.paid.Count,SoNhaCungCap=sql.suppliers.Count,KetQua="Đạt"});
        }
        var folder=Path.Combine(BaoCaoFixture.Root,"TestResults");Directory.CreateDirectory(folder);
        await File.WriteAllTextAsync(Path.Combine(folder,"DoiChieuBaoCao.json"),JsonSerializer.Serialize(new {ThoiDiemUtc=DateTimeOffset.UtcNow,CoSoDuLieu=f.Data.App.DatabaseName,PhuongPhap="BaoCaoService so với SQL thuần và các bộ kết quả theo tháng/nhà cung cấp",KetQua=evidence},new JsonSerializerOptions {WriteIndented=true}));
    }
    [SqlFact] public async Task FR19_chi_tinh_hoa_don_hop_le_va_du_ngay_cuoi()
    {
        var jan=await f.Report(new(2024,1,1),new(2024,1,31));var feb=await f.Report(new(2024,2,1),new(2024,2,29));
        Assert.Equal(800000m,jan.TongChiPhi);Assert.Equal(200000m,jan.TongThanhToanTrongKy);Assert.Equal(4,jan.SoYeuCau);Assert.Equal(4,jan.SoDonDatHang);Assert.Equal(4,jan.SoPhieuNhap);
        Assert.Equal(800000m,feb.TongChiPhi);Assert.Equal(200000m,feb.TongThanhToanTrongKy);Assert.Equal(2,feb.SoYeuCau);
        Assert.Equal(5,jan.SoHoaDonChuaDoiChieu);Assert.Single(jan.ChiPhiTheoThang);Assert.Equal(1,jan.ChiPhiTheoThang[0].Thang);
    }
    [SqlFact] public async Task FR19_tach_nha_cung_cap_trung_ten()
    {
        var vm=await f.Report(new(2024,1,1),new(2024,1,31));Assert.Equal(2,vm.MuaHangTheoNhaCungCap.Count);
        Assert.Single(vm.MuaHangTheoNhaCungCap.Select(x=>x.TenNhaCungCap).Distinct());Assert.Equal(2,vm.MuaHangTheoNhaCungCap.Select(x=>x.NhaCungCapId).Distinct().Count());
        Assert.Equal(new[]{300000m,500000m},vm.MuaHangTheoNhaCungCap.Select(x=>x.TongTien).Order().ToArray());
    }
    [SqlFact] public async Task FR18_FR19_cong_no_khong_nhan_doi_khi_thanh_toan_nhieu_lan()
    {
        var vm=await f.Report(new(2024,9,1),new(2024,9,30));Assert.Equal(0,vm.TongChiPhi);Assert.Empty(vm.ChiPhiTheoThang);Assert.Empty(vm.MuaHangTheoNhaCungCap);
        Assert.Equal(6100000m,vm.TongCongNo);Assert.Equal(2700000m,vm.TongDaThanhToan);Assert.Equal(3400000m,vm.TongConNo);Assert.Equal(1800000m,vm.CongNoQuaHan);
    }
    [SqlFact] public async Task FR19_giao_dien_hien_dung_so_lieu_va_pham_vi()
    {
        var p=await f.Data.Login("quanly");var html=WebUtility.HtmlDecode(await p.Client.GetStringAsync("/BaoCao/DanhSach?tuNgay=2024-01-01&denNgay=2024-01-31"));
        foreach(var (key,value) in new[]{("TongChiPhi",800000m),("TongThanhToanTrongKy",200000m),("TongCongNo",6100000m),("TongDaThanhToan",2700000m),("TongConNo",3400000m),("CongNoQuaHan",1800000m)})
        {
            var match=Regex.Match(html,"data-metric=\""+key+"\"[^>]*>([^<]+)");Assert.True(match.Success,key);
            Assert.Equal(value,decimal.Parse(match.Groups[1].Value.Replace("₫","").Trim(),CultureInfo.GetCultureInfo("vi-VN")));
        }
        Assert.Contains("Công nợ hiện tại",html);Assert.Contains("BC-NCC-TRUNG-TEN",html);
    }
    [SqlTheory]
    [InlineData("?tuNgay=9999-12-01&denNgay=9999-12-31")]
    [InlineData("?denNgay=0001-01-01")]
    [InlineData("?tuNgay=khong-phai-ngay&denNgay=2024-01-31")]
    [InlineData("?tuNgay=2020-01-01&denNgay=2026-12-04")]
    public async Task FR19_ngay_bien_va_du_lieu_sai_khong_loi_may_chu(string query)
    {
        var p=await f.Data.Login("quanly");var response=await p.Client.GetAsync("/BaoCao/DanhSach"+query);Assert.Equal(HttpStatusCode.OK,response.StatusCode);
    }
    [SqlTheory][InlineData("nhanvien")][InlineData("pheduyet")][InlineData("thumua")][InlineData("kho")]
    public async Task FR03_FR19_bao_cao_chi_cho_dung_vai_tro(string role)
    {
        var p=await f.Data.Login(role);var response=await p.Client.GetAsync("/BaoCao/DanhSach");Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);Assert.Contains("TuChoi",response.Headers.Location!.ToString());
    }
}
