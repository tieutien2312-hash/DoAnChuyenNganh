using DAChuyenNganh.Models.ViewModels;
using DAChuyenNganh.Data;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,QuanLyKhachSan")]
public class BaoCaoController : Controller
{
    private readonly BaoCaoService _baoCaoService;

    public BaoCaoController(BaoCaoService baoCaoService)
    {
        _baoCaoService = baoCaoService;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(DateTime? tuNgay, DateTime? denNgay)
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

        var moHinh = await _baoCaoService.LayBaoCaoAsync(ngayBatDau, ngayKetThuc);
        return View(moHinh);
    }
}
