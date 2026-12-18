using DAChuyenNganh.Data;
using DAChuyenNganh.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DAChuyenNganh.Services;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = "QuanTriVien,KeToan,QuanLyKhachSan")]
public class CongNoController : Controller
{
    private readonly QuanLyThuMuaDbContext _coSoDuLieu;

    public CongNoController(QuanLyThuMuaDbContext coSoDuLieu)
    {
        _coSoDuLieu = coSoDuLieu;
    }

    [HttpGet]
    public async Task<IActionResult> DanhSach(bool quaHan = false,bool sapHan=false,string? tuKhoa=null,int? nhaCungCapId=null,bool conNo=false)
    {
        var truyVan = _coSoDuLieu.CongNoPhaiTra.AsNoTracking()
            .Include(x => x.NhaCungCap).Include(x => x.HoaDonMuaHang)
            .Include(x => x.GiaoDich).AsQueryable();
        if (quaHan)
        {
            truyVan = truyVan.Where(x => x.HanThanhToan < DateTime.Today);
        }
        if(sapHan)truyVan=truyVan.Where(x=>x.HanThanhToan>=DateTime.Today && x.HanThanhToan<=DateTime.Today.AddDays(7));
        if(quaHan || sapHan || conNo)truyVan=truyVan.Where(x=>x.TongTienPhaiTra>(x.GiaoDich.Sum(y=>(decimal?)y.SoTien)??0));
        if(nhaCungCapId.HasValue)truyVan=truyVan.Where(x=>x.NhaCungCapId==nhaCungCapId);
        if(!string.IsNullOrWhiteSpace(tuKhoa))truyVan=truyVan.Where(x=>x.HoaDonMuaHang!.SoHoaDon.Contains(tuKhoa) || x.NhaCungCap!.MaNhaCungCap.Contains(tuKhoa) || x.NhaCungCap.TenNhaCungCap.Contains(tuKhoa));

        var paid=_coSoDuLieu.GiaoDichThanhToan.GroupBy(x=>x.CongNoPhaiTraId).Select(g=>new{Id=g.Key,Tien=g.Sum(x=>x.SoTien)});
        var balances=from n in truyVan join p in paid on n.Id equals p.Id into joins from p in joins.DefaultIfEmpty()
            select new{Tong=n.TongTienPhaiTra,Da=(decimal?)p.Tien??0,Con=n.TongTienPhaiTra>((decimal?)p.Tien??0)?n.TongTienPhaiTra-((decimal?)p.Tien??0):0,n.HanThanhToan};
        var stats=await balances.GroupBy(x=>1).Select(g=>new{Tong=g.Sum(x=>x.Tong),Da=g.Sum(x=>x.Da),Con=g.Sum(x=>x.Con),QuaHan=g.Count(x=>x.Con>0&&x.HanThanhToan<DateTime.Today)}).SingleOrDefaultAsync();
        var danhSach = await truyVan.OrderBy(x => x.HanThanhToan).ThenBy(x=>x.Id).TrangAsync(this);
        var cacKhoan = danhSach.Select(x =>
        {
            var daThanhToan = x.GiaoDich.Sum(y => y.SoTien);
            return new CongNoItemViewModel
            {
                CongNo = x,
                DaThanhToan = daThanhToan,
                ConNo = Math.Max(0, x.TongTienPhaiTra - daThanhToan)
            };
        }).ToList();
        return View(new DanhSachCongNoViewModel
        {
            CongNo = cacKhoan,
            TongPhaiTra = stats?.Tong??0,
            TongDaThanhToan = stats?.Da??0,
            TongConNo = stats?.Con??0,
            SoKhoanQuaHan = stats?.QuaHan??0,
            ChiXemQuaHan = quaHan
        });
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var congNo = await _coSoDuLieu.CongNoPhaiTra.AsNoTracking()
            .Include(x => x.NhaCungCap).Include(x => x.HoaDonMuaHang).Include(x => x.GiaoDich)
            .SingleOrDefaultAsync(x => x.Id == id);
        if (congNo is null)
        {
            return NotFound();
        }

        var daThanhToan = congNo.GiaoDich.Sum(x => x.SoTien);
        return View(new ChiTietCongNoViewModel
        {
            CongNo = congNo,
            DaThanhToan = daThanhToan,
            ConNo = Math.Max(0, congNo.TongTienPhaiTra - daThanhToan)
        });
    }
}
