using DAChuyenNganh.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Data;

public static class DuLieuKiemThu
{
    // Giá trị chỉ tồn tại trong tiến trình; bản demo CLI bắt buộc có cấu hình riêng.
    public static string MatKhau { get; } = Environment.GetEnvironmentVariable("Demo__MatKhau")
        ?? Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24))+"aA1!";
    public static readonly (string Ma,string Ten,string VaiTro)[] TaiKhoan =
    [
        ("admin","Quản trị viên",VaiTroHeThong.QuanTriVien),
        ("nhanvien","Nhân viên buồng phòng",VaiTroHeThong.NhanVienBoPhan),
        ("pheduyet","Người phê duyệt",VaiTroHeThong.NguoiPheDuyet),
        ("thumua","Nhân viên thu mua",VaiTroHeThong.NhanVienThuMua),
        ("kho","Nhân viên kho",VaiTroHeThong.NhanVienKho),
        ("ketoan","Nhân viên kế toán",VaiTroHeThong.KeToan),
        ("quanly","Quản lý khách sạn",VaiTroHeThong.QuanLyKhachSan)
    ];

    public static void KiemTraCoSoDuLieu(QuanLyThuMuaDbContext db)
    {
        var name=db.Database.GetDbConnection().Database;
        if (!name.Contains("KiemThu",StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Dữ liệu mẫu chỉ được thêm vào CSDL có tên chứa KiemThu. Không dùng CSDL thật.");
    }

    public static async Task TaoAsync(QuanLyThuMuaDbContext db,UserManager<NguoiDung> users,RoleManager<IdentityRole> roles,string? matKhau=null)
    {
        KiemTraCoSoDuLieu(db);
        await KhoiTaoDuLieu.TaoVaiTroAsync(roles);
        var ids=new Dictionary<string,string>();
        foreach(var (ma,ten,vaiTro) in TaiKhoan)
        {
            var user=await users.FindByEmailAsync(ma+"@khachsan.test");
            if(user is null)
            {
                user=new NguoiDung {Id="kt-"+ma,Email=ma+"@khachsan.test",UserName=ma+"@khachsan.test",HoTen=ten,EmailConfirmed=true,DangHoatDong=true};
                var result=await users.CreateAsync(user,matKhau??MatKhau);
                if(!result.Succeeded)throw new InvalidOperationException(string.Join("; ",result.Errors.Select(x=>x.Description)));
                var roleResult=await users.AddToRoleAsync(user,vaiTro);
                if(!roleResult.Succeeded)throw new InvalidOperationException("Không gán được vai trò kiểm thử.");
            }
            ids[ma]=user.Id;
        }
        // A committed marker makes a second run idempotent without resetting any test transactions.
        if(await db.YeuCauMua.AnyAsync(x=>x.SoYeuCau=="KT-YC-01"))
        {
            await TaoTinhHuongHangHongAsync(db);
            return;
        }
        await using var tx=await db.Database.BeginTransactionAsync();
        var departments=new[] {"Buồng phòng","Nhà hàng","Kỹ thuật"}.Select((ten,i)=>new BoPhan {MaBoPhan="KT-BP-"+(i+1),TenBoPhan=ten}).ToArray();
        var groups=new[] {"Đồ vải khách sạn","Vật tư vệ sinh","Thiết bị vận hành"}.Select((ten,i)=>new DanhMucVatTu {MaDanhMuc="KT-NHOM-"+(i+1),TenDanhMuc=ten}).ToArray();
        db.AddRange(departments);db.AddRange(groups);await db.SaveChangesAsync();
        var employee=await users.FindByIdAsync(ids["nhanvien"]);if(employee is not null && employee.BoPhanId is null){employee.BoPhanId=departments[0].Id;await db.SaveChangesAsync();}
        var items=new[]
        {
            new VatTu {MaVatTu="KT-VT-01",TenVatTu="Khăn tắm cotton 70 × 140 cm",DonViTinh="Cái",DanhMucVatTuId=groups[0].Id},
            new VatTu {MaVatTu="KT-VT-02",TenVatTu="Ga giường trắng 1,8 m",DonViTinh="Bộ",DanhMucVatTuId=groups[0].Id},
            new VatTu {MaVatTu="KT-VT-03",TenVatTu="Nước lau sàn 5 lít",DonViTinh="Can",DanhMucVatTuId=groups[1].Id},
            new VatTu {MaVatTu="KT-VT-04",TenVatTu="Túi rác vệ sinh 60 × 80 cm",DonViTinh="Cuộn",DanhMucVatTuId=groups[1].Id},
            new VatTu {MaVatTu="KT-VT-05",TenVatTu="Bóng đèn LED 9 W",DonViTinh="Cái",DanhMucVatTuId=groups[2].Id},
            new VatTu {MaVatTu="KT-VT-06",TenVatTu="Ổ cắm điện 3 chấu",DonViTinh="Cái",DanhMucVatTuId=groups[2].Id}
        };
        var suppliers=new[] {"Vật tư An Bình","Đồ vải Minh Phát","Thiết bị Hưng Thịnh"}.Select((ten,i)=>new NhaCungCap
        {MaNhaCungCap="KT-NCC-"+(i+1),TenNhaCungCap=ten,Email="ncc"+(i+1)+"@nhacungcap.test",SoDienThoai="090000000"+(i+1),DiaChi="TP. Hồ Chí Minh",NguoiLienHe="Bộ phận kinh doanh"}).ToArray();
        db.AddRange(items);db.AddRange(suppliers);await db.SaveChangesAsync();
        var today=DateTime.UtcNow.Date;
        YeuCauMua Request(string number,string state,int item=0,decimal qty=20) => new()
        {
            SoYeuCau=number,BoPhanId=departments[item%3].Id,NguoiTaoId=ids["nhanvien"],NgayTao=today.AddDays(-4),
            NgayCanHang=today.AddDays(7),TrangThai=state,GhiChu="Bổ sung vật tư phục vụ khách lưu trú.",
            ChiTiet=[new ChiTietYeuCauMua {VatTuId=items[item].Id,SoLuong=qty}]
        };
        var initial=new[] { Request("KT-YC-01","Nhap"), Request("KT-YC-02","ChoPheDuyet",1),Request("KT-YC-03","TuChoi",2),Request("KT-YC-04","DaPheDuyet") };
        db.AddRange(initial);await db.SaveChangesAsync();
        for(var i=0;i<3;i++)
            db.BaoGia.Add(new BaoGia {SoBaoGia="KT-BG-SS-"+(i+1),YeuCauMuaId=initial[3].Id,NhaCungCapId=suppliers[i].Id,
                NgayBaoGia=today.AddDays(-2),NgayHetHan=i==2?today.AddDays(-1):today.AddDays(15),ThoiGianGiaoHangNgay=2+i,
                ChiTiet=[new ChiTietBaoGia {VatTuId=items[0].Id,SoLuong=20,DonGia=75000+i*5000}]});
        foreach(var d in initial)
            db.LichSuPheDuyetYeuCau.Add(new LichSuPheDuyetYeuCau {YeuCauMuaId=d.Id,NguoiThucHienId=ids[d.TrangThai=="TuChoi"?"pheduyet":"nhanvien"],HanhDong=d.TrangThai=="TuChoi"?"TuChoi":"TaoMoi",LyDo=d.TrangThai=="TuChoi"?"Chưa đủ căn cứ về nhu cầu sử dụng.":"Khởi tạo kịch bản kiểm thử."});

        for(var scenario=1;scenario<=7;scenario++)
        {
            var req=Request($"KT-YC-DH-{scenario:00}","DaPheDuyet",(scenario-1)%items.Length);
            db.Add(req);await db.SaveChangesAsync();
            var detail=req.ChiTiet.Single();
            var quote=new BaoGia {SoBaoGia=$"KT-BG-DH-{scenario:00}",YeuCauMuaId=req.Id,NhaCungCapId=suppliers[scenario%3].Id,NgayBaoGia=today.AddDays(-3),NgayHetHan=today.AddDays(20),DuocChon=true,LyDoLuaChon="Giá và thời gian giao hàng phù hợp.",ChiTiet=[new ChiTietBaoGia {VatTuId=detail.VatTuId,SoLuong=20,DonGia=75000}]};
            db.Add(quote);await db.SaveChangesAsync();
            var order=new DonDatHang {SoDonDatHang=$"KT-DDH-{scenario:00}",YeuCauMuaId=req.Id,NhaCungCapId=quote.NhaCungCapId,BaoGiaId=quote.Id,NguoiTaoId=ids["thumua"],NgayLap=today.AddDays(-3),TrangThai=scenario==1?"ChoPheDuyet":scenario==2?"DaPheDuyet":scenario==3?"DaGiaoMotPhan":"DaGiaoDu",TongTien=1500000,ChiTiet=[new ChiTietDonDatHang {VatTuId=detail.VatTuId,SoLuong=20,DonGia=75000}]};
            db.Add(order);await db.SaveChangesAsync();
            db.LichSuPheDuyetDonHang.Add(new LichSuPheDuyetDonHang {DonDatHangId=order.Id,NguoiThucHienId=ids["thumua"],HanhDong="GuiDuyet",LyDo="Khởi tạo kịch bản kiểm thử."});
            if(scenario<=2)continue;
            var row=order.ChiTiet.Single();
            var received=scenario==3?10m:20m;
            db.PhieuNhapHang.Add(new PhieuNhapHang {SoPhieuNhap=$"KT-PN-{scenario:00}",DonDatHangId=order.Id,NguoiNhanId=ids["kho"],NgayNhap=today.AddDays(-2),ChiTiet=[new ChiTietPhieuNhap {ChiTietDonDatHangId=row.Id,SoLuongThucNhan=received,SoLuongHong=0,TinhTrang="Đúng quy cách"}]});
            var valid=scenario is 4 or 5;
            var price=scenario==6?80000:75000;
            var invoice=new HoaDonMuaHang {SoHoaDon=$"KT-HD-{scenario:00}",DonDatHangId=order.Id,NhaCungCapId=order.NhaCungCapId,NgayHoaDon=today.AddDays(-2),HanThanhToan=scenario==4?today.AddDays(-1):today.AddDays(10),TongTien=received*price,TrangThai=valid?"HopLe":"ChoDoiChieu",ChiTiet=[new ChiTietHoaDonMuaHang {ChiTietDonDatHangId=row.Id,SoLuong=received,DonGia=price}]};
            db.Add(invoice);await db.SaveChangesAsync();
            if(valid)
            {
                db.KetQuaDoiChieu.Add(new KetQuaDoiChieu {HoaDonMuaHangId=invoice.Id,HopLe=true,GhiChu="Chứng từ khớp trong kịch bản ban đầu."});
                var debt=new CongNoPhaiTra {HoaDonMuaHangId=invoice.Id,NhaCungCapId=invoice.NhaCungCapId,TongTienPhaiTra=invoice.TongTien,HanThanhToan=invoice.HanThanhToan};
                db.Add(debt);await db.SaveChangesAsync();
                db.GiaoDichThanhToan.Add(new GiaoDichThanhToan {CongNoPhaiTraId=debt.Id,SoTien=scenario==4?600000:invoice.TongTien,NgayThanhToan=today.AddDays(-1),PhuongThuc="ChuyenKhoan",MaGiaoDich=$"KT-TT-{scenario:00}",NguoiGhiNhanId=ids["ketoan"]});
            }
        }
        await db.SaveChangesAsync();await tx.CommitAsync();
        await TaoTinhHuongHangHongAsync(db);
    }

    private static async Task TaoTinhHuongHangHongAsync(QuanLyThuMuaDbContext db)
    {
        if(await db.DonDatHang.AnyAsync(x=>x.SoDonDatHang=="KT-DDH-08"))return;
        await using var tx=await db.Database.BeginTransactionAsync();
        var day=DateTime.UtcNow.Date;
        var item=await db.VatTu.SingleAsync(x=>x.MaVatTu=="KT-VT-01");
        var supplier=await db.NhaCungCap.SingleAsync(x=>x.MaNhaCungCap=="KT-NCC-1");
        var department=await db.BoPhan.SingleAsync(x=>x.MaBoPhan=="KT-BP-1");
        var request=new YeuCauMua {SoYeuCau="KT-YC-DH-08",BoPhanId=department.Id,NguoiTaoId="kt-nhanvien",NgayCanHang=day.AddDays(7),TrangThai="DaPheDuyet",GhiChu="Kiểm thử loại hàng hỏng khỏi số lượng được đối chiếu.",ChiTiet=[new ChiTietYeuCauMua {VatTuId=item.Id,SoLuong=20}]};
        db.Add(request);await db.SaveChangesAsync();
        var quote=new BaoGia {SoBaoGia="KT-BG-DH-08",YeuCauMuaId=request.Id,NhaCungCapId=supplier.Id,NgayBaoGia=day,NgayHetHan=day.AddDays(15),DuocChon=true,LyDoLuaChon="Đúng quy cách.",ChiTiet=[new ChiTietBaoGia {VatTuId=item.Id,SoLuong=20,DonGia=75000}]};
        db.Add(quote);await db.SaveChangesAsync();
        var order=new DonDatHang {SoDonDatHang="KT-DDH-08",YeuCauMuaId=request.Id,BaoGiaId=quote.Id,NhaCungCapId=supplier.Id,NguoiTaoId="kt-thumua",TrangThai="DaGiaoMotPhan",TongTien=1500000,ChiTiet=[new ChiTietDonDatHang {VatTuId=item.Id,SoLuong=20,DonGia=75000}]};
        db.Add(order);await db.SaveChangesAsync();var line=order.ChiTiet.Single();
        db.Add(new PhieuNhapHang {SoPhieuNhap="KT-PN-08",DonDatHangId=order.Id,NguoiNhanId="kt-kho",NgayNhap=day,ChiTiet=[new ChiTietPhieuNhap {ChiTietDonDatHangId=line.Id,SoLuongThucNhan=20,SoLuongHong=2,TinhTrang="18 đạt, 2 hỏng"}]});
        db.Add(new HoaDonMuaHang {SoHoaDon="KT-HD-08",DonDatHangId=order.Id,NhaCungCapId=supplier.Id,NgayHoaDon=day,HanThanhToan=day.AddDays(10),TongTien=1500000,TrangThai="ChoDoiChieu",ChiTiet=[new ChiTietHoaDonMuaHang {ChiTietDonDatHangId=line.Id,SoLuong=20,DonGia=75000}]});
        db.Add(new LichSuPheDuyetDonHang {DonDatHangId=order.Id,NguoiThucHienId="kt-pheduyet",HanhDong="PheDuyet",LyDo="Khởi tạo tình huống hàng hỏng trong bộ dữ liệu kiểm thử."});
        await db.SaveChangesAsync();await tx.CommitAsync();
    }
}
