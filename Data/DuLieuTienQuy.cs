using DAChuyenNganh.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.Data;

// Dữ liệu mô phỏng có quan hệ thật, chỉ gọi từ lệnh seed Development có chốt tên CSDL.
public static class DuLieuTienQuy
{
    public static async Task TaoAsync(QuanLyThuMuaDbContext db)
    {
        DuLieuKiemThu.KiemTraCoSoDuLieu(db);
        if(await db.YeuCauMua.AnyAsync(x=>x.SoYeuCau=="TQ-YC-SOSANH")){await BoSungDauVetMoPhong(db);return;}
        var actors=await db.Users.Where(x=>new[]{"thumua@khachsan.test","kho@khachsan.test","ketoan@khachsan.test","admin@khachsan.test"}.Contains(x.Email)).ToDictionaryAsync(x=>x.Email!,x=>x.Id);
        var today=DAChuyenNganh.Services.QuyUoc.HomNay;
        await using var tx=await db.Database.BeginTransactionAsync();
        var bp=await db.BoPhan.OrderBy(x=>x.Id).FirstAsync();
        var item=await db.VatTu.OrderBy(x=>x.Id).FirstAsync();
        if(!await db.BoPhan.AnyAsync(x=>x.MaBoPhan=="TQ-LETAN"))db.BoPhan.Add(new(){MaBoPhan="TQ-LETAN",TenBoPhan="Lễ tân"});
        db.DanhMucVatTu.Add(new(){MaDanhMuc="TQ-VP",TenDanhMuc="Văn phòng phẩm"});
        var employee=await db.Users.SingleAsync(x=>x.Email=="nhanvien@khachsan.test");
        if(employee.BoPhanId==null)employee.BoPhanId=bp.Id;
        var suppliers=new[]{"Dệt khăn Minh Tâm","Dệt may An Phú","Đồ vải Bảo Ngọc","Dệt may An Phú"}.Select((n,i)=>new NhaCungCap {MaNhaCungCap="TQ-NCC"+(i+1),TenNhaCungCap=n,NguoiLienHe="Bộ phận kinh doanh",Email=$"kinhdoanh{i+1}@nhacungcap.test",DiaChi="TP. Hồ Chí Minh (dữ liệu mô phỏng)"}).ToArray();
        db.AddRange(suppliers);await db.SaveChangesAsync();
        YeuCauMua Req(string code,DateTime date,string state="DaPheDuyet")=>new(){SoYeuCau=code,BoPhanId=bp.Id,NguoiTaoId=employee.Id,NgayTao=date,NgayCanHang=date.AddDays(5),TrangThai=state,GhiChu="Bổ sung 20 khăn phục vụ buồng phòng; dữ liệu mô phỏng.",ChiTiet=[new(){VatTuId=item.Id,SoLuong=20}]};
        var request=Req("TQ-YC-SOSANH",today.AddDays(-3));request.NgayCanHang=today.AddDays(2);db.Add(request);db.Add(Req("TQ-YC-TU-DEMO",today,"Nhap"));await db.SaveChangesAsync();
        for(var i=0;i<3;i++)db.BaoGia.Add(new(){SoBaoGia="TQ-BG-"+(i+1),YeuCauMuaId=request.Id,NhaCungCapId=suppliers[i].Id,NgayBaoGia=today.AddDays(-3),NgayHetHan=i==2?today.AddDays(-1):today.AddDays(10),ThoiGianGiaoHangNgay=i==0?4:1,DieuKienThanhToan=i==1?"Sau 30 ngày":"Sau 15 ngày",DieuKienGiaoNhan="Giao tại kho khách sạn",ChiTiet=[new(){VatTuId=item.Id,SoLuong=20,DonGia=96000+i*4000}]});
        for(var month=5;month>=0;month--) {
            var day=new DateTime(today.Year,today.Month,1).AddMonths(-month).AddDays(2);if(day>today)day=today;
            var req=Req("TQ-YC-KY"+month,day);db.Add(req);await db.SaveChangesAsync();
            var quote=new BaoGia {SoBaoGia="TQ-BG-KY"+month,YeuCauMuaId=req.Id,NhaCungCapId=suppliers[month%4].Id,NgayBaoGia=day,NgayHetHan=day.AddDays(20),DuocChon=true,LyDoLuaChon="Đủ hàng, giao đúng hạn (mô phỏng)",NguoiLuaChonId=actors["thumua@khachsan.test"],ThoiDiemLuaChon=day,ChiTiet=[new(){VatTuId=item.Id,SoLuong=20,DonGia=100000+month*5000}]};
            db.Add(quote);await db.SaveChangesAsync();
            var order=new DonDatHang {SoDonDatHang="TQ-DDH-KY"+month,YeuCauMuaId=req.Id,BaoGiaId=quote.Id,NhaCungCapId=quote.NhaCungCapId,NguoiTaoId=actors["thumua@khachsan.test"],NgayLap=day,NgayDuKienGiao=day.AddDays(1),TrangThai=month==0?"DaGiaoMotPhan":"DaGiaoDu",TongTien=20*(100000+month*5000),ChiTiet=[new(){VatTuId=item.Id,SoLuong=20,DonGia=100000+month*5000}]};
            db.Add(order);await db.SaveChangesAsync();
            db.PhieuNhapHang.Add(new(){SoPhieuNhap="TQ-PN-KY"+month,DonDatHangId=order.Id,NgayNhap=day,NguoiNhanId=actors["kho@khachsan.test"],ChiTiet=[new(){ChiTietDonDatHangId=order.ChiTiet.First().Id,SoLuongThucNhan=20,SoLuongHong=month==0?2:0,TinhTrang=month==0?"2 khăn lỗi đường may, cần trả và nhận bù":"Đúng quy cách"}]});
            var invoice=new HoaDonMuaHang {SoHoaDon=month==0?"TQ-000326":"TQ-HD-KY"+month,DonDatHangId=order.Id,NhaCungCapId=order.NhaCungCapId,NgayHoaDon=day,HanThanhToan=month==1?today.AddDays(3):day.AddDays(20),TongTien=order.TongTien,TrangThai=month==0?"KhongHopLe":"HopLe",ChiTiet=[new(){ChiTietDonDatHangId=order.ChiTiet.First().Id,SoLuong=20,DonGia=100000+month*5000}]};
            db.Add(invoice);await db.SaveChangesAsync();
            db.KetQuaDoiChieu.Add(new(){HoaDonMuaHangId=invoice.Id,HopLe=month!=0,NguoiThucHienId=actors["ketoan@khachsan.test"],ChenhLechSoLuong=month==0?2:0,GhiChu=month==0?"Mô phỏng: 20 nhận, 2 hỏng, chỉ 18 tốt; hóa đơn 20 chưa được ghi nợ.":"Bộ chứng từ khớp (dữ liệu mô phỏng)."});
            if(month>0) {
                var debt=new CongNoPhaiTra {HoaDonMuaHangId=invoice.Id,NhaCungCapId=invoice.NhaCungCapId,TongTienPhaiTra=invoice.TongTien,HanThanhToan=invoice.HanThanhToan};db.Add(debt);await db.SaveChangesAsync();
                db.GiaoDichThanhToan.Add(new(){CongNoPhaiTraId=debt.Id,SoTien=month%2==0?invoice.TongTien:invoice.TongTien/2,NgayThanhToan=day,PhuongThuc="ChuyenKhoan",MaGiaoDich="TQ-TT-KY"+month,NguoiGhiNhanId=actors["ketoan@khachsan.test"],GhiChu="Dữ liệu mô phỏng theo kỳ"});
            }
        }
        db.LichSuThaoTac.Add(new(){NguoiDungId=actors["admin@khachsan.test"],NghiepVu="Demo",HanhDong="TaoBoDuLieuTienQuy",MaChungTu="TQ-YC-SOSANH",ChiTiet="Bộ dữ liệu mô phỏng, không phải giao dịch hoặc khảo sát doanh nghiệp thật."});
        await db.SaveChangesAsync();await tx.CommitAsync();await BoSungDauVetMoPhong(db);
    }

    private static async Task BoSungDauVetMoPhong(QuanLyThuMuaDbContext db)
    {
        var approver=await db.Users.Where(x=>x.Email=="pheduyet@khachsan.test").Select(x=>x.Id).SingleAsync();
        await using var tx=await db.Database.BeginTransactionAsync();
        var requests=await db.YeuCauMua.Where(x=>x.SoYeuCau.StartsWith("TQ-") && x.TrangThai=="DaPheDuyet" && !db.LichSuPheDuyetYeuCau.Any(h=>h.YeuCauMuaId==x.Id&&h.HanhDong=="PheDuyet")).ToListAsync();
        foreach(var r in requests){db.LichSuPheDuyetYeuCau.Add(new(){YeuCauMuaId=r.Id,NguoiThucHienId=r.NguoiTaoId,HanhDong="GuiDuyet",ThoiDiem=r.NgayTao,LyDo="Khởi tạo dữ liệu mô phỏng có nhận diện TQ."});db.LichSuPheDuyetYeuCau.Add(new(){YeuCauMuaId=r.Id,NguoiThucHienId=approver,HanhDong="PheDuyet",ThoiDiem=r.NgayTao.AddMinutes(1),LyDo="Trạng thái duyệt khởi tạo cho mô phỏng; không phải xác thực sinh trắc trên thiết bị thật."});}
        var orders=await db.DonDatHang.Where(x=>x.SoDonDatHang.StartsWith("TQ-") && (x.TrangThai=="DaPheDuyet"||x.TrangThai=="DaGiaoMotPhan"||x.TrangThai=="DaGiaoDu") && !db.LichSuPheDuyetDonHang.Any(h=>h.DonDatHangId==x.Id&&h.HanhDong=="PheDuyet")).ToListAsync();
        foreach(var d in orders)db.LichSuPheDuyetDonHang.Add(new(){DonDatHangId=d.Id,NguoiThucHienId=approver,HanhDong="PheDuyet",ThoiDiem=d.NgayLap,LyDo="Đơn mẫu được khởi tạo để thử các bước sau; không phải giao dịch doanh nghiệp thật."});
        // Sửa đúng lỗi trạng thái của bộ seed phiên bản trước trên DB thử, không sửa lượng nhận.
        var old=await db.DonDatHang.Include(x=>x.ChiTiet).SingleOrDefaultAsync(x=>x.SoDonDatHang=="KT-DDH-08");
        if(old is not null && old.TrangThai is "DaGiaoDu" or "DaGiaoMotPhan"){
            var goods=await db.ChiTietPhieuNhap.Where(x=>x.ChiTietDonDatHang!.DonDatHangId==old.Id).GroupBy(x=>x.ChiTietDonDatHangId).Select(g=>new{Id=g.Key,Tot=g.Sum(x=>x.SoLuongThucNhan-x.SoLuongHong)}).ToDictionaryAsync(x=>x.Id,x=>x.Tot);
            var state=old.ChiTiet.All(x=>goods.GetValueOrDefault(x.Id)>=x.SoLuong)?"DaGiaoDu":goods.Values.Any(x=>x>0)?"DaGiaoMotPhan":"DaPheDuyet";
            if(old.TrangThai!=state){old.TrangThai=state;db.LichSuThaoTac.Add(DAChuyenNganh.Services.QuyUoc.NhatKy(approver,"Demo","DongBoR32",old.SoDonDatHang,"Sửa trạng thái seed cũ theo hàng tốt, không sửa phiếu nhận hoặc giao dịch."));}
        }
        await db.SaveChangesAsync();await tx.CommitAsync();
    }
}
