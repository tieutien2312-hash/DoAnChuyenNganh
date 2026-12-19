using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DAChuyenNganh.Goc.Services;
public record TrangDuLieu(int Trang,int SoTrang,int Tong,int MoiTrang);
public static class PhanTrang
{
    public static async Task<List<T>> TrangAsync<T>(this IQueryable<T> q,Controller c,int moiTrang=20)
    {
        var total=await q.CountAsync();var pages=Math.Max(1,(int)Math.Ceiling(total/(double)moiTrang));
        int.TryParse(c.Request.Query["trang"],out var page);page=Math.Clamp(page,1,pages);
        c.ViewData["PhanTrang"]=new TrangDuLieu(page,pages,total,moiTrang);return await q.Skip((page-1)*moiTrang).Take(moiTrang).ToListAsync();
    }
}
