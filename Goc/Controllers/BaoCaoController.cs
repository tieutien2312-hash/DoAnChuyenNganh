using DAChuyenNganh.Goc.Models.ViewModels;
using DAChuyenNganh.Goc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DAChuyenNganh.Goc.Controllers;

[Authorize(Roles = "QuanTriVien,KeToan,QuanLyKhachSan")]
public class BaoCaoController : Controller
{
    private readonly BaoCaoService _baoCaoService;
    private readonly XuatBaoCaoService _xuat;

    public BaoCaoController(BaoCaoService baoCaoService, XuatBaoCaoService xuat)
    {
        _baoCaoService = baoCaoService;
        _xuat = xuat;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(DateTime? tuNgay, DateTime? denNgay, int? boPhanId=null, int? nhaCungCapId=null, int? nhomId=null)
    {
        var ngayKetThuc = denNgay?.Date ?? DAChuyenNganh.Services.QuyUoc.HomNay;
        var dauThang = new DateTime(ngayKetThuc.Year, ngayKetThuc.Month, 1);
        var ngayBatDau = tuNgay?.Date ?? dauThang.AddMonths(-Math.Min(11, (dauThang.Year - 1) * 12 + dauThang.Month - 1));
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
            ngayBatDau = new DateTime(DAChuyenNganh.Services.QuyUoc.HomNay.Year, DAChuyenNganh.Services.QuyUoc.HomNay.Month, 1).AddMonths(-11);
            ngayKetThuc = DAChuyenNganh.Services.QuyUoc.HomNay;
        }

        var moHinh = await _baoCaoService.LayBaoCaoAsync(ngayBatDau, ngayKetThuc, boPhanId, nhaCungCapId, nhomId);
        return View(moHinh);
    }

    [HttpGet]
    public IActionResult PowerBI() => View(model:PowerBIService.EmbedUrl(HttpContext.RequestServices.GetRequiredService<IConfiguration>()));

    [HttpGet]
    [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public IActionResult KetNoiPowerBI() => File(PowerBIService.KetNoi(HttpContext.RequestServices.GetRequiredService<IConfiguration>().GetConnectionString("KetNoiMacDinh")),"application/json","TienQuy.pbids");

    [HttpGet]
    public IActionResult DuAnPowerBI() => File(PowerBIService.DuAn(),"application/zip","TienQuy-PowerBI.zip");

    [HttpGet]
    public async Task<IActionResult> Xuat(DateTime tuNgay, DateTime denNgay, string? dinhDang="xlsx", int? boPhanId=null, int? nhaCungCapId=null, int? nhomId=null)
    {
        if(!ModelState.IsValid || tuNgay==default || denNgay==default)
            return BadRequest("Cần nhập đủ ngày bắt đầu và ngày kết thúc hợp lệ.");
        if(tuNgay.Date>denNgay.Date || (denNgay.Date-tuNgay.Date).TotalDays>366)
            return BadRequest("Chọn kỳ báo cáo đúng thứ tự, tối đa 366 ngày.");
        if(Request.Query.TryGetValue(nameof(dinhDang),out var dinhDangGuiLen) && string.IsNullOrWhiteSpace(dinhDangGuiLen.ToString()))
            return BadRequest("Định dạng báo cáo không được để trống.");
        var format=dinhDang?.ToLowerInvariant();
        if(format is not ("xlsx" or "pdf" or "csv"))return BadRequest("Định dạng báo cáo không được hỗ trợ.");
        var m=await _baoCaoService.LayBaoCaoAsync(tuNgay,denNgay,boPhanId,nhaCungCapId,nhomId);
        var name=$"TienQuy-BaoCao-{tuNgay:yyyyMMdd}-{denNgay:yyyyMMdd}."+format;
        return format switch
        {
            "pdf"=>File(_xuat.Pdf(m),"application/pdf",name),
            "csv"=>File(_xuat.Csv(m),"text/csv; charset=utf-8",name),
            _=>File(_xuat.Excel(m),"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",name)
        };
    }
}
