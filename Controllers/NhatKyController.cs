using DAChuyenNganh.Data;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.Controllers;
[Authorize(Roles=VaiTroHeThong.QuanTriVien)]
public class NhatKyController(QuanLyThuMuaDbContext db):Controller
{
    [HttpGet] public async Task<IActionResult> DanhSach(string? tuKhoa,string? nghiepVu)
    {
        var q=db.LichSuThaoTac.AsNoTracking().AsQueryable();if(!string.IsNullOrWhiteSpace(tuKhoa))q=q.Where(x=>(x.MaChungTu!=null&&x.MaChungTu.Contains(tuKhoa))||x.HanhDong.Contains(tuKhoa)||x.NguoiDungId.Contains(tuKhoa));if(!string.IsNullOrWhiteSpace(nghiepVu))q=q.Where(x=>x.NghiepVu==nghiepVu);
        return View(await q.OrderByDescending(x=>x.ThoiDiem).ThenByDescending(x=>x.Id).TrangAsync(this));
    }
}
