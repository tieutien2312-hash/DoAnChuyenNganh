using System.Text.Json;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace ThuMua.Tests;
public class T08DocLapTests
{
    [SqlFact] public async Task T08_no800k_kytruoc_phatsinh2tr_tra1tr2_du_no1tr6_SQL_khop()
    {
        var name="ThuMuaVatTuKhachSan_Test_KiemThu_T08_"+Guid.NewGuid().ToString("N");
        if(!name.StartsWith("ThuMuaVatTuKhachSan_Test_KiemThu_T08_"))throw new InvalidOperationException();
        await using var db=new QuanLyThuMuaDbContext(new DbContextOptionsBuilder<QuanLyThuMuaDbContext>().UseSqlServer($"Server=localhost;Database={name};Integrated Security=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=False").Options);
        await db.Database.MigrateAsync();
        db.Users.Add(new NguoiDung{Id="t08",HoTen="Tác nhân dữ liệu T08",UserName="t08@khachsan.test",Email="t08@khachsan.test"});
        var bp=new BoPhan{MaBoPhan="T08-BP",TenBoPhan="Buồng phòng"};var nh=new DanhMucVatTu{MaDanhMuc="T08-NH",TenDanhMuc="Đồ vải"};
        var a=new NhaCungCap{MaNhaCungCap="T08-A",TenNhaCungCap="Dệt may An Phú"};var b=new NhaCungCap{MaNhaCungCap="T08-B",TenNhaCungCap=a.TenNhaCungCap};db.AddRange(bp,nh,a,b);await db.SaveChangesAsync();
        var vt=new VatTu{MaVatTu="T08-VT",TenVatTu="Khăn tắm",DonViTinh="Cái",DanhMucVatTuId=nh.Id};db.Add(vt);await db.SaveChangesAsync();
        var cases=new[]{("TRUOC",new DateTime(2025,4,30,23,59,59),800000m,"HopLe",a.Id),("NAY",new DateTime(2025,5,1),2000000m,"HopLe",a.Id),("CHO",new DateTime(2025,5,31,23,59,59),900000m,"ChoDoiChieu",b.Id),("SAI",new DateTime(2025,5,15),700000m,"KhongHopLe",b.Id),("HUY",new DateTime(2025,5,20),600000m,"Huy",b.Id)};
        foreach(var (code,date,amount,state,ncc) in cases){
            var yc=new YeuCauMua{SoYeuCau="T08-YC-"+code,BoPhanId=bp.Id,NguoiTaoId="t08",NgayTao=date,NgayCanHang=date,TrangThai="DaPheDuyet",ChiTiet=[new(){VatTuId=vt.Id,SoLuong=20}]};db.Add(yc);await db.SaveChangesAsync();
            var bg=new BaoGia{SoBaoGia="T08-BG-"+code,YeuCauMuaId=yc.Id,NhaCungCapId=ncc,NgayBaoGia=date,DuocChon=true,ChiTiet=[new(){VatTuId=vt.Id,SoLuong=20,DonGia=amount/20}]};db.Add(bg);await db.SaveChangesAsync();
            var d=new DonDatHang{SoDonDatHang="T08-DH-"+code,YeuCauMuaId=yc.Id,BaoGiaId=bg.Id,NhaCungCapId=ncc,NguoiTaoId="t08",NgayLap=date,TrangThai="DaGiaoDu",TongTien=amount,ChiTiet=[new(){VatTuId=vt.Id,SoLuong=20,DonGia=amount/20}]};db.Add(d);await db.SaveChangesAsync();
            db.Add(new PhieuNhapHang{SoPhieuNhap="T08-PN-"+code,DonDatHangId=d.Id,NgayNhap=date,NguoiNhanId="t08",ChiTiet=[new(){ChiTietDonDatHangId=d.ChiTiet.First().Id,SoLuongThucNhan=20}]});
            var h=new HoaDonMuaHang{SoHoaDon="T08-HD-"+code,DonDatHangId=d.Id,NhaCungCapId=ncc,NgayHoaDon=date,HanThanhToan=date.AddDays(30),TrangThai=state,TongTien=amount,ChiTiet=[new(){ChiTietDonDatHangId=d.ChiTiet.First().Id,SoLuong=20,DonGia=amount/20}]};db.Add(h);await db.SaveChangesAsync();
            if(state=="HopLe"){var no=new CongNoPhaiTra{HoaDonMuaHangId=h.Id,NhaCungCapId=ncc,TongTienPhaiTra=amount,HanThanhToan=h.HanThanhToan};db.Add(no);await db.SaveChangesAsync();if(code=="NAY")db.Add(new GiaoDichThanhToan{CongNoPhaiTraId=no.Id,SoTien=1200000,NgayThanhToan=new DateTime(2025,5,31,23,59,59),NguoiGhiNhanId="t08",PhuongThuc="ChuyenKhoan",MaGiaoDich="T08-TT"});await db.SaveChangesAsync();}
        }
        var m=await new BaoCaoService(db).LayBaoCaoAsync(new(2025,5,1),new(2025,5,31));
        Assert.Equal(2000000m,m.TongChiPhi);Assert.Equal(1200000m,m.TongThanhToanTrongKy);Assert.Equal(1600000m,m.TongConNo);
        Assert.Equal(2000000m,m.TheoBoPhan.Sum(x=>x.SoTien));Assert.Equal(2000000m,m.TheoNhom.Sum(x=>x.SoTien));
        Assert.Equal(2,await db.NhaCungCap.CountAsync(x=>x.TenNhaCungCap==a.TenNhaCungCap));Assert.Single(m.MuaHangTheoNhaCungCap);Assert.Equal(a.Id,m.MuaHangTheoNhaCungCap.Single().NhaCungCapId);
        var other=await new BaoCaoService(db).LayBaoCaoAsync(new(2025,5,1),new(2025,5,31),nhaCungCapId:b.Id);
        Assert.Equal(1,other.SoHoaDonChuaDoiChieu);Assert.Equal(0m,other.TongChiPhi);Assert.Equal(0m,other.TongConNo);
        await db.Database.OpenConnectionAsync();using var cmd=db.Database.GetDbConnection().CreateCommand();cmd.CommandText="SELECT (SELECT SUM(TongTien) FROM HoaDonMuaHang WHERE TrangThai=N'HopLe' AND NgayHoaDon>='20250501' AND NgayHoaDon<'20250601'), (SELECT SUM(SoTien) FROM GiaoDichThanhToan WHERE NgayThanhToan>='20250501' AND NgayThanhToan<'20250601'),(SELECT SUM(TongTienPhaiTra) FROM CongNoPhaiTra)-(SELECT SUM(SoTien) FROM GiaoDichThanhToan)";using var reader=await cmd.ExecuteReaderAsync();Assert.True(await reader.ReadAsync());Assert.Equal(m.TongChiPhi,reader.GetDecimal(0));Assert.Equal(m.TongThanhToanTrongKy,reader.GetDecimal(1));Assert.Equal(m.TongConNo,reader.GetDecimal(2));
        var dir=Path.Combine(BaoCaoFixture.Root,"TestResults");Directory.CreateDirectory(dir);await File.WriteAllTextAsync(Path.Combine(dir,"T08-doclap.json"),JsonSerializer.Serialize(new{Database=name,m.TongChiPhi,m.TongThanhToanTrongKy,m.TongConNo,SQLKhop=true},new JsonSerializerOptions{WriteIndented=true}));
        // Giữ CSDL thử để kiểm tra lại bằng SSMS.
    }
}
