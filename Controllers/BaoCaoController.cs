using DAChuyenNganh.Models.ViewModels;
using DAChuyenNganh.Data;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,QuanLyKhachSan,KeToan")]
public class BaoCaoController : Controller
{
    private readonly BaoCaoService _baoCaoService;

    public BaoCaoController(BaoCaoService baoCaoService)
    {
        _baoCaoService = baoCaoService;
    }
    [HttpGet] public async Task<IActionResult> Xuat(DateTime tuNgay,DateTime denNgay,int? boPhanId=null,int? nhaCungCapId=null,int? nhomId=null) {
        if(tuNgay>denNgay || (denNgay-tuNgay).TotalDays>366)return BadRequest("Chọn kỳ báo cáo tối đa 366 ngày, đúng thứ tự.");
        var m=await _baoCaoService.LayBaoCaoAsync(tuNgay,denNgay,boPhanId,nhaCungCapId,nhomId);
        var rows=new List<string[]> {new[]{"Báo cáo thu mua Tiên Quý","Từ "+tuNgay.ToString("dd/MM/yyyy"),"Đến "+denNgay.ToString("dd/MM/yyyy")},new[]{"Chỉ số","Số tiền (VND)","Phạm vi"},new[]{"Chi phí hợp lệ",m.TongChiPhi.ToString(System.Globalization.CultureInfo.InvariantCulture),"Trong kỳ"},new[]{"Thanh toán",m.TongThanhToanTrongKy.ToString(System.Globalization.CultureInfo.InvariantCulture),"Trong kỳ"},new[]{"Còn nợ",m.TongConNo.ToString(System.Globalization.CultureInfo.InvariantCulture),"Hiện tại, tất cả kỳ"},new[]{"Mã NCC","Tên NCC","Chi phí trong kỳ"}};
        rows.AddRange(m.MuaHangTheoNhaCungCap.Select(x=>new[]{x.MaNhaCungCap,x.TenNhaCungCap,x.TongTien.ToString(System.Globalization.CultureInfo.InvariantCulture)}));
        rows.Add(new[]{"Phân tích dòng hóa đơn","Lọc nhóm vật tư chỉ áp dụng phần này",nhomId?.ToString()??"Tất cả nhóm"});
        rows.Add(new[]{"Bộ phận","Tên","Chi phí"});rows.AddRange(m.TheoBoPhan.Select(x=>new[]{x.Ma,x.Ten,x.SoTien.ToString(System.Globalization.CultureInfo.InvariantCulture)}));
        rows.Add(new[]{"Nhóm vật tư","Tên","Chi phí"});rows.AddRange(m.TheoNhom.Select(x=>new[]{x.Ma,x.Ten,x.SoTien.ToString(System.Globalization.CultureInfo.InvariantCulture)}));
        static string Cell(string s) {if(s.TrimStart().StartsWith('=') || s.TrimStart().StartsWith('+') || s.TrimStart().StartsWith('-') || s.TrimStart().StartsWith('@'))s="'"+s;return "\""+s.Replace("\"","\"\"")+"\"";}
        var csv=string.Join("\r\n",rows.Select(r=>string.Join(",",r.Select(Cell))));
        var bytes=System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(csv)).ToArray();return File(bytes,"text/csv; charset=utf-8","TienQuy-BaoCao-"+denNgay.ToString("yyyyMMdd")+".csv");
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(DateTime? tuNgay, DateTime? denNgay,int? boPhanId=null,int? nhaCungCapId=null,int? nhomId=null)
    {
        var ngayKetThuc = denNgay?.Date ?? DateTime.Today;
        var dauThang = new DateTime(ngayKetThuc.Year, ngayKetThuc.Month, 1);
        var soThangLui = Math.Min(11,(dauThang.Year-1)*12+dauThang.Month-1);
        var ngayBatDau = tuNgay?.Date ?? dauThang.AddMonths(-soThangLui);
        if (ngayBatDau > ngayKetThuc)
        {
            ModelState.AddModelError(string.Empty, "Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
        }
        else if ((ngayKetThuc - ngayBatDau).TotalDays > 366)
        {
            ModelState.AddModelError(string.Empty, "Khoảng báo cáo không được vượt quá 366 ngày.");
        }

        if (!ModelState.IsValid)
        {
            ngayBatDau = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-11);
            ngayKetThuc = DateTime.Today;
        }

        var moHinh = await _baoCaoService.LayBaoCaoAsync(ngayBatDau, ngayKetThuc,boPhanId,nhaCungCapId,nhomId);
        return View(moHinh);
    }
}
