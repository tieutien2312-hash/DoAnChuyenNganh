using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Services;

public class NhapHangService(QuanLyThuMuaDbContext db)
{
    public async Task<int> NhanAsync(PhieuNhapFormViewModel m,string user)
    {
        if(string.IsNullOrWhiteSpace(m.KhoaYeuCau)||m.KhoaYeuCau.Length>64)throw new LoiNghiepVu("Biểu mẫu thiếu mã chống gửi lặp. Hãy mở lại trang nhận hàng.");
        await using var tx=await db.Database.BeginTransactionAsync();
        await QuyUoc.KhoaDon(db,m.DonDatHangId);
        var old=await db.PhieuNhapHang.SingleOrDefaultAsync(x=>x.KhoaYeuCau==m.KhoaYeuCau);
        if(old is not null) {
            if(old.DonDatHangId!=m.DonDatHangId || old.NguoiNhanId!=user) throw new LoiNghiepVu("Mã thao tác không thuộc phiếu hiện tại. Hãy tải lại biểu mẫu.");
            return old.Id;
        }
        var don=await db.DonDatHang.Include(x=>x.ChiTiet).ThenInclude(x=>x.VatTu).SingleOrDefaultAsync(x=>x.Id==m.DonDatHangId)
            ?? throw new LoiNghiepVu("Không tìm thấy đơn đặt hàng.");
        if(don.TrangThai is not ("DaPheDuyet" or "DaGiaoMotPhan")) throw new LoiNghiepVu("Chỉ đơn đã duyệt và còn thiếu hàng tốt mới được nhận.");
        if(m.NgayNhap.Date<QuyUoc.GioVietNam(don.NgayLap).Date || m.NgayNhap.Date>QuyUoc.HomNay) throw new LoiNghiepVu("Ngày nhận phải từ ngày lập đơn đến hôm nay.");
        if(m.ChiTiet.Count==0 || m.ChiTiet.Select(x=>x.ChiTietDonDatHangId).Distinct().Count()!=m.ChiTiet.Count) throw new LoiNghiepVu("Phiếu nhận cần có dòng hàng, không lặp vật tư.");
        var daNhan=await db.ChiTietPhieuNhap.AsNoTracking().Where(x=>x.ChiTietDonDatHang!.DonDatHangId==don.Id)
            .Select(x=>new{x.ChiTietDonDatHangId,x.SoLuongThucNhan,x.SoLuongHong,x.PhieuNhapHang!.BienBanGiaoBuId}).ToListAsync();
        BienBanGiaoBu? bb=null;
        if(m.BienBanGiaoBuId.HasValue) {
            bb=await db.BienBanGiaoBu.Include(x=>x.ChiTietPhieuNhapGoc).ThenInclude(x=>x!.PhieuNhapHang).SingleOrDefaultAsync(x=>x.Id==m.BienBanGiaoBuId);
            if(bb is null || bb.TrangThai!="DaXacNhan" || bb.ChiTietPhieuNhapGoc!.PhieuNhapHang!.DonDatHangId!=don.Id) throw new LoiNghiepVu("Phiếu bù phải có biên bản đã xác nhận của đúng đơn.");
            if(m.ChiTiet.Count!=1 || m.ChiTiet[0].ChiTietDonDatHangId!=bb.ChiTietPhieuNhapGoc.ChiTietDonDatHangId) throw new LoiNghiepVu("Chỉ nhận bù dòng vật tư đã được biên bản cho phép.");
        }
        if(m.ChiTiet.All(x=>x.SoLuongThucNhan==0)) throw new LoiNghiepVu("Phiếu nhận phải có ít nhất một lượng thực nhận lớn hơn 0.");
        foreach(var line in m.ChiTiet) {
            var source=don.ChiTiet.SingleOrDefault(x=>x.Id==line.ChiTietDonDatHangId) ?? throw new LoiNghiepVu("Dòng nhận không thuộc đơn đặt hàng.");
            if(line.SoLuongThucNhan<0 || line.SoLuongHong<0 || line.SoLuongHong>line.SoLuongThucNhan) throw new LoiNghiepVu("Lượng hỏng phải từ 0 đến lượng thực nhận.");
            if(line.SoLuongThucNhan>0 && !QuyUoc.LuongHopLe(line.SoLuongThucNhan,source.VatTu?.DonViTinh)) throw new LoiNghiepVu("Vật tư đếm theo chiếc/cái/bộ cần số lượng nguyên.");
            if(line.SoLuongHong>0 && !QuyUoc.LuongHopLe(line.SoLuongHong,source.VatTu?.DonViTinh)) throw new LoiNghiepVu("Lượng hỏng phải đúng đơn vị đếm nguyên của vật tư.");
            if(line.SoLuongHong>0 && string.IsNullOrWhiteSpace(line.TinhTrang)) throw new LoiNghiepVu("Ghi rõ tình trạng và lý do hàng hỏng.");
            var received=daNhan.Where(x=>x.ChiTietDonDatHangId==source.Id).ToList();
            var tot=received.Sum(x=>x.SoLuongThucNhan-x.SoLuongHong);
            if(bb is null && received.Where(x=>x.BienBanGiaoBuId==null).Sum(x=>x.SoLuongThucNhan)+line.SoLuongThucNhan>source.SoLuong)
                throw new LoiNghiepVu("Nhận thông thường đã đủ hạn mức. Hàng hỏng phải có biên bản giao bù, không nhận thường thêm.");
            if(bb is not null && (line.SoLuongThucNhan>bb.SoLuongDuocBu-received.Where(x=>x.BienBanGiaoBuId==bb.Id).Sum(x=>x.SoLuongThucNhan) || line.SoLuongThucNhan>source.SoLuong-tot))
                throw new LoiNghiepVu("Lượng bù vượt hạn mức còn lại hoặc lượng hàng tốt còn thiếu.");
        }
        var phieu=new PhieuNhapHang {SoPhieuNhap=QuyUoc.So(m.BienBanGiaoBuId.HasValue?"PB":"PN"),DonDatHangId=don.Id,NgayNhap=m.NgayNhap.Date,NguoiNhanId=user,BienBanGiaoBuId=m.BienBanGiaoBuId,KhoaYeuCau=m.KhoaYeuCau,SoPhieuGiaoNcc=m.SoPhieuGiaoNcc?.Trim(),
            ChiTiet=m.ChiTiet.Where(x=>x.SoLuongThucNhan>0).Select(x=>new ChiTietPhieuNhap {ChiTietDonDatHangId=x.ChiTietDonDatHangId,SoLuongThucNhan=x.SoLuongThucNhan,SoLuongHong=x.SoLuongHong,TinhTrang=x.TinhTrang?.Trim()}).ToList()};
        db.PhieuNhapHang.Add(phieu);
        var goods=don.ChiTiet.ToDictionary(x=>x.Id,x=>daNhan.Where(r=>r.ChiTietDonDatHangId==x.Id).Sum(r=>r.SoLuongThucNhan-r.SoLuongHong)+m.ChiTiet.Where(r=>r.ChiTietDonDatHangId==x.Id).Sum(r=>r.SoLuongThucNhan-r.SoLuongHong));
        don.TrangThai=don.ChiTiet.All(x=>goods[x.Id]>=x.SoLuong)?"DaGiaoDu":goods.Values.Any(x=>x>0)?"DaGiaoMotPhan":"DaPheDuyet";
        db.LichSuThaoTac.Add(QuyUoc.NhatKy(user,"NhapHang",bb is null?"GhiNhanNhap":"NhanGiaoBu",phieu.SoPhieuNhap,$"Đơn {don.SoDonDatHang}; biên bản {bb?.SoBienBan}; trạng thái sau {don.TrangThai}."));
        await db.SaveChangesAsync();await tx.CommitAsync();return phieu.Id;
    }

    public async Task<int> LapBienBanAsync(int dongNhanId,decimal luong,string? lyDo,string user,string? khoaYeuCau=null)
    {
        var source=await db.ChiTietPhieuNhap.AsNoTracking().Include(x=>x.PhieuNhapHang).Include(x=>x.ChiTietDonDatHang).ThenInclude(x=>x!.VatTu).SingleOrDefaultAsync(x=>x.Id==dongNhanId)
            ?? throw new LoiNghiepVu("Không có dòng nhận gốc.");
        await using var tx=await db.Database.BeginTransactionAsync();await QuyUoc.KhoaDon(db,source.PhieuNhapHang!.DonDatHangId);
        khoaYeuCau??=Guid.NewGuid().ToString("N");if(khoaYeuCau.Length is <16 or >64)throw new LoiNghiepVu("Mở lại biểu mẫu để có mã chống gửi lặp hợp lệ.");
        var so="BB-"+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(khoaYeuCau)))[..22];
        var old=await db.BienBanGiaoBu.SingleOrDefaultAsync(x=>x.SoBienBan==so);
        if(old is not null){if(old.ChiTietPhieuNhapGocId!=dongNhanId || old.NguoiLapId!=user || old.SoLuongDuocBu!=luong || old.LyDo!=lyDo?.Trim())throw new LoiNghiepVu("Mã thao tác đã dùng cho nội dung khác.");return old.Id;}
        var handled=await db.BienBanGiaoBu.Where(x=>x.ChiTietPhieuNhapGocId==dongNhanId).SumAsync(x=>(decimal?)x.SoLuongDuocBu)??0;
        if(luong<=0 || luong>source.SoLuongHong-handled) throw new LoiNghiepVu("Lượng được bù vượt phần hỏng chưa lập biên bản hoặc không dương.");
        if(!QuyUoc.LuongHopLe(luong,source.ChiTietDonDatHang?.VatTu?.DonViTinh))throw new LoiNghiepVu("Lượng giao bù phải đúng đơn vị đếm của vật tư.");
        if(string.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length>500) throw new LoiNghiepVu("Ghi lý do xác nhận trả hàng hỏng và thỏa thuận bù (tối đa 500 ký tự).");
        var bb=new BienBanGiaoBu {SoBienBan=so,ChiTietPhieuNhapGocId=dongNhanId,SoLuongDuocBu=luong,LyDo=lyDo.Trim(),NguoiLapId=user};
        db.BienBanGiaoBu.Add(bb);db.LichSuThaoTac.Add(QuyUoc.NhatKy(user,"GiaoBu","XacNhanBienBan",bb.SoBienBan,$"Dòng nhận gốc {dongNhanId}; lượng được bù {luong}; {bb.LyDo}"));
        await db.SaveChangesAsync();await tx.CommitAsync();return bb.Id;
    }
}
