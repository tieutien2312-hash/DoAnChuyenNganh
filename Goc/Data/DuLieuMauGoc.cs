using DAChuyenNganh.Goc.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Data;

/// <summary>Dữ liệu minh họa có mã MAU26; chỉ thêm khi chạy lệnh rõ ràng, không sửa schema/tài khoản/dữ liệu cũ.</summary>
public static class DuLieuMauGoc
{
    public const string Prefix = "MAU26-";

    public static async Task<string> TaoAsync(CoSoDuLieuGoc db)
    {
        if (await db.YeuCauMua.AnyAsync(x => x.SoYeuCau.StartsWith(Prefix)))
            return "Bộ MAU26 đã tồn tại; không thêm trùng và không ghi đè dữ liệu.";
        var people = await (from u in db.Users join ur in db.UserRoles on u.Id equals ur.UserId
                            join r in db.Roles on ur.RoleId equals r.Id
                            select new { u.Id, Role = r.Name }).ToListAsync();
        string Actor(string role) => people.FirstOrDefault(p => p.Role == role)?.Id
            ?? throw new InvalidOperationException("Cần tài khoản hiện có với vai trò " + role + ". Không tự tạo tài khoản.");
        var employee = Actor(VaiTroHeThong.NhanVienBoPhan);
        var buyer = Actor(VaiTroHeThong.NhanVienThuMua);
        var approver = Actor(VaiTroHeThong.NguoiPheDuyet);
        var receiver = Actor(VaiTroHeThong.NhanVienKho);
        var accountant = Actor(VaiTroHeThong.KeToan);
        if (await db.BoPhan.AnyAsync(x => x.MaBoPhan.StartsWith(Prefix)))
            throw new InvalidOperationException("Có mã danh mục MAU26 từ trước. Dừng để không ghi đè.");

        await using var transaction = await db.Database.BeginTransactionAsync();
        string[] departmentNames = ["Buồng phòng", "Lễ tân", "Nhà hàng", "Bếp", "Kỹ thuật", "Giặt ủi", "Spa", "An ninh"];
        string[] groupNames = ["Đồ vải", "Vệ sinh", "Tiêu hao phòng khách", "Thực phẩm", "Đồ uống", "Điện nước", "Văn phòng phẩm", "An toàn"];
        string[][] names = [
            ["Khăn tắm cotton", "Khăn mặt", "Ga giường trắng", "Vỏ gối cotton", "Áo choàng tắm", "Thảm chân phòng tắm"],
            ["Nước lau sàn", "Dung dịch vệ sinh kính", "Nước giặt", "Nước xả vải", "Găng tay vệ sinh", "Túi rác"],
            ["Dầu gội chai nhỏ", "Sữa tắm chai nhỏ", "Bàn chải đánh răng", "Dép đi trong phòng", "Giấy vệ sinh", "Túi giặt là"],
            ["Gạo thơm", "Dầu ăn", "Bột mì", "Đường trắng", "Muối ăn", "Trà túi lọc"],
            ["Nước suối 500 ml", "Cà phê rang xay", "Sữa tươi", "Nước cam đóng hộp", "Trà xanh", "Đường gói"],
            ["Bóng đèn LED 9 W", "Ổ cắm điện", "Vòi sen", "Dây cấp nước", "Pin AA", "Băng keo điện"],
            ["Giấy A4", "Bút bi xanh", "Sổ bàn giao", "Bìa hồ sơ", "Mực in", "Giấy in hóa đơn"],
            ["Khẩu trang", "Găng tay y tế", "Băng gạc", "Áo phản quang", "Đèn pin", "Biển cảnh báo sàn ướt"]
        ];
        string[][] units = [
            ["Chiếc", "Chiếc", "Bộ", "Chiếc", "Chiếc", "Chiếc"],
            ["Lít", "Lít", "Lít", "Lít", "Đôi", "Cuộn"],
            ["Chai", "Chai", "Bộ", "Đôi", "Cuộn", "Chiếc"],
            ["Kg", "Lít", "Kg", "Kg", "Kg", "Hộp"],
            ["Thùng", "Kg", "Thùng", "Thùng", "Hộp", "Hộp"],
            ["Bóng", "Chiếc", "Bộ", "Dây", "Vỉ", "Cuộn"],
            ["Ram", "Hộp", "Quyển", "Tập", "Hộp", "Cuộn"],
            ["Hộp", "Hộp", "Hộp", "Chiếc", "Chiếc", "Chiếc"]
        ];
        var departments = departmentNames.Select((n, i) => new BoPhan { MaBoPhan = $"{Prefix}BP-{i + 1:00}", TenBoPhan = n + " (Mẫu)" }).ToArray();
        var groups = groupNames.Select((n, i) => new DanhMucVatTu { MaDanhMuc = $"{Prefix}DM-{i + 1:00}", TenDanhMuc = n + " (Mẫu)" }).ToArray();
        string[] supplierNames = ["Dệt may An Phú", "Đồ vải Minh Tâm", "Gia dụng Bình An", "Vệ sinh Nam Việt", "Vật tư Hưng Thịnh", "Thực phẩm Tươi Việt", "Đồ uống Minh Long", "Điện nước Hải Minh", "Văn phòng phẩm Hồng Hà", "Bảo hộ An Khang", "Tiện nghi Phương Nam", "Tổng hợp Thành Công"];
        var suppliers = supplierNames.Select((n, i) => new NhaCungCap
        {
            MaNhaCungCap = $"{Prefix}NCC-{i + 1:00}", TenNhaCungCap = n + " (Mẫu)",
            Email = $"ncc{i + 1:00}@example.test", DiaChi = "Địa chỉ minh họa — dữ liệu phục vụ đồ án", NguoiLienHe = "Liên hệ mẫu " + (i + 1)
        }).ToArray();
        db.AddRange(departments); db.AddRange(groups); db.AddRange(suppliers);
        var materials = new List<VatTu>();
        for (var g = 0; g < 8; g++) for (var n = 0; n < 6; n++)
            materials.Add(new VatTu { MaVatTu = $"{Prefix}VT-{g * 6 + n + 1:000}", TenVatTu = names[g][n], DonViTinh = units[g][n], DanhMucVatTu = groups[g], MoTa = "Mẫu minh họa phục vụ kiểm thử đồ án Nhóm 6." });
        db.AddRange(materials);
        await db.SaveChangesAsync();

        var today = DateTime.Today;
        var startMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-5);
        var receiptCount = 0; var invoiceCount = 0; var debtCount = 0;
        for (var i = 0; i < 60; i++)
        {
            var orderIndex = i - 22;
            var completed = orderIndex >= 18 && orderIndex < 30;
            var partial = orderIndex >= 14 && orderIndex < 18;
            var date = completed || partial ? startMonth.AddMonths(i % 6).AddDays(i % 14) : today.AddDays(-4);
            if (date > today.AddDays(-6) && (completed || partial)) date = today.AddDays(-6);
            var requestState = i < 8 ? "Nhap" : i < 18 ? "ChoPheDuyet" : i < 22 ? "TuChoi" : "DaPheDuyet";
            var lines = Enumerable.Range(0, 2 + i % 2).Select(n => new ChiTietYeuCauMua
            {
                VatTuId = materials[(i * 3 + n) % materials.Count].Id, SoLuong = 10 + (i + n) % 6 * 5
            }).ToList();
            var request = new YeuCauMua
            {
                SoYeuCau = $"{Prefix}YC-{i + 1:000}", BoPhanId = departments[i % 8].Id, NguoiTaoId = employee,
                NgayTao = date, NgayCanHang = (completed || partial ? date : today).AddDays(7), TrangThai = requestState,
                GhiChu = "DỮ LIỆU MẪU · " + (i < 22 ? "Dùng để thử thao tác tiếp theo." : "Hồ sơ minh họa quy trình thu mua, không phải giao dịch thực tế."), ChiTiet = lines
            };
            db.Add(request);
            db.Add(new LichSuPheDuyetYeuCau { YeuCauMua = request, NguoiThucHienId = employee, HanhDong = "TaoMoi", ThoiDiem = date, LyDo = "Khởi tạo dữ liệu mẫu." });
            if (i >= 8) db.Add(new LichSuPheDuyetYeuCau { YeuCauMua = request, NguoiThucHienId = employee, HanhDong = "GuiDuyet", ThoiDiem = date.AddHours(1), LyDo = "Lịch sử mẫu." });
            if (i >= 18) db.Add(new LichSuPheDuyetYeuCau { YeuCauMua = request, NguoiThucHienId = approver, HanhDong = i < 22 ? "TuChoi" : "PheDuyet", ThoiDiem = date.AddHours(2), LyDo = i < 22 ? "Mẫu từ chối: cần làm rõ quy cách và nhu cầu." : "Lịch sử minh họa đã duyệt; không phải bằng chứng OTP của phiên hiện tại." });
            if (i < 22) continue;

            BaoGia? selected = null;
            for (var candidate = 0; candidate < 3; candidate++)
            {
                var quotation = new BaoGia
                {
                    SoBaoGia = $"{Prefix}BG-{i + 1:000}-{candidate + 1}", YeuCauMua = request, NhaCungCapId = suppliers[(i + candidate) % suppliers.Length].Id,
                    NgayBaoGia = date.AddDays(1), NgayHetHan = date.AddDays(30), ThoiGianGiaoHangNgay = candidate == 0 ? 14 : candidate == 1 ? 3 : 7,
                    DuocChon = candidate == 1, LyDoLuaChon = candidate == 1 ? "Mẫu: giao trong ba ngày, đáp ứng ngày cần; nhà cung cấp giá thấp hơn giao quá trễ." : null,
                    ChiTiet = lines.Select((line, n) => new ChiTietBaoGia { VatTuId = line.VatTuId, SoLuong = line.SoLuong, DonGia = 12000 + (i % 12) * 5000 + n * 2000 + candidate * 500 }).ToList()
                };
                db.Add(quotation); if (quotation.DuocChon) selected = quotation;
            }
            if (orderIndex >= 30) continue;
            var orderState = orderIndex < 4 ? "Nhap" : orderIndex < 8 ? "ChoPheDuyet" : orderIndex < 10 ? "TuChoi" : completed ? "DaGiaoDu" : partial ? "DaGiaoMotPhan" : "DaPheDuyet";
            var order = new DonDatHang
            {
                SoDonDatHang = $"{Prefix}DDH-{orderIndex + 1:000}", YeuCauMua = request, BaoGia = selected, NhaCungCapId = selected!.NhaCungCapId,
                NguoiTaoId = buyer, NgayLap = date.AddDays(2), TrangThai = orderState,
                ChiTiet = selected.ChiTiet.Select(x => new ChiTietDonDatHang { VatTuId = x.VatTuId, SoLuong = x.SoLuong, DonGia = x.DonGia }).ToList()
            };
            order.TongTien = order.ChiTiet.Sum(x => Math.Round(x.SoLuong * x.DonGia, 2)); db.Add(order);
            db.Add(new LichSuPheDuyetDonHang { DonDatHang = order, NguoiThucHienId = buyer, HanhDong = "TaoMoi", ThoiDiem = date.AddDays(2), LyDo = "Đơn mẫu từ báo giá đã chọn." });
            if (orderIndex >= 4) db.Add(new LichSuPheDuyetDonHang { DonDatHang = order, NguoiThucHienId = buyer, HanhDong = "GuiDuyet", ThoiDiem = date.AddDays(2).AddHours(1), LyDo = "Lịch sử mẫu." });
            if (orderIndex >= 8) db.Add(new LichSuPheDuyetDonHang { DonDatHang = order, NguoiThucHienId = approver, HanhDong = orderIndex < 10 ? "TuChoi" : "PheDuyet", ThoiDiem = date.AddDays(2).AddHours(2), LyDo = "Lịch sử mẫu; không thay thế xác thực khi thao tác thật." });
            if (!completed && !partial) continue;

            var receipt = new PhieuNhapHang
            {
                SoPhieuNhap = $"{Prefix}PN-{++receiptCount:000}", DonDatHang = order, NgayNhap = date.AddDays(4), NguoiNhanId = receiver,
                GhiChu = partial ? "Mẫu: nhận một phần, có hàng hỏng; chưa nhận đủ hàng tốt." : "Mẫu: hàng nhận đủ và đạt chất lượng.",
                ChiTiet = order.ChiTiet.Select(x => new ChiTietPhieuNhap { ChiTietDonDatHang = x, SoLuongThucNhan = partial ? x.SoLuong / 2 : x.SoLuong, SoLuongHong = partial ? 1 : 0, TinhTrang = partial ? "Một đơn vị bị lỗi, chưa tính vào hàng tốt." : "Đạt" }).ToList()
            };
            db.Add(receipt);
            var valid = completed && orderIndex % 3 != 0;
            var waiting = !valid && (partial ? orderIndex == 14 : orderIndex % 2 == 0);
            var invoice = new HoaDonMuaHang
            {
                SoHoaDon = $"{Prefix}HD-{++invoiceCount:000}", DonDatHang = order, NhaCungCapId = order.NhaCungCapId,
                NgayHoaDon = date.AddDays(5), HanThanhToan = date.AddDays(orderIndex % 2 == 0 ? 12 : 45), TrangThai = valid ? "HopLe" : waiting ? "ChoDoiChieu" : "KhongHopLe",
                ChiTiet = order.ChiTiet.Select(x => new ChiTietHoaDonMuaHang { ChiTietDonDatHang = x, SoLuong = x.SoLuong, DonGia = valid || partial ? x.DonGia : x.DonGia + 500 }).ToList()
            };
            invoice.TongTien = invoice.ChiTiet.Sum(x => Math.Round(x.SoLuong * x.DonGia, 2)); db.Add(invoice);
            if (!waiting) db.Add(new KetQuaDoiChieu { HoaDonMuaHangId = 0, ThoiDiem = date.AddDays(5).AddHours(1), HopLe = valid, ChenhLechSoLuong = partial ? receipt.ChiTiet.Sum(x => x.ChiTietDonDatHang!.SoLuong - x.SoLuongThucNhan + x.SoLuongHong) : 0, ChenhLechDonGia = valid || partial ? 0 : order.ChiTiet.Sum(x => x.SoLuong * 500), GhiChu = valid ? "MẪU: đơn – nhận hàng – hóa đơn khớp." : "MẪU: sai lệch số lượng hàng tốt hoặc đơn giá; không tạo công nợ." });
            // Kết quả đối chiếu không có navigation trong mô hình gốc; gán FK sau SaveChanges.
            var reconciliation = db.ChangeTracker.Entries<KetQuaDoiChieu>().LastOrDefault(e => e.Entity.HoaDonMuaHangId == 0)?.Entity;
            if (valid)
            {
                var debt = new CongNoPhaiTra { HoaDonMuaHang = invoice, NhaCungCapId = invoice.NhaCungCapId, TongTienPhaiTra = invoice.TongTien, HanThanhToan = invoice.HanThanhToan }; db.Add(debt); debtCount++;
                db.Add(new GiaoDichThanhToan { CongNoPhaiTra = debt, SoTien = Math.Round(debt.TongTienPhaiTra * (debtCount % 2 == 0 ? 1m : .4m), 2), NgayThanhToan = date.AddDays(6), PhuongThuc = "ChuyenKhoan", MaGiaoDich = $"{Prefix}TT-{debtCount:000}", NguoiGhiNhanId = accountant, GhiChu = "Thanh toán mô phỏng, không phát sinh giao dịch ngân hàng." });
            }
            if (reconciliation is not null) db.Entry(reconciliation).State = EntityState.Detached;
            await db.SaveChangesAsync();
            if (reconciliation is not null) { reconciliation.HoaDonMuaHangId = invoice.Id; db.Add(reconciliation); }
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return $"Đã thêm bộ MAU26: 8 bộ phận, 8 nhóm, 48 vật tư, 12 nhà cung cấp, 60 yêu cầu, 114 báo giá, 30 đơn, {receiptCount} phiếu nhập, {invoiceCount} hóa đơn, {debtCount} công nợ. Không đổi schema hoặc tài khoản.";
    }
}
