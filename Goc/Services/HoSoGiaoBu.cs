using System.Text.Json;
using System.Text.Encodings.Web;
using DAChuyenNganh.Goc.Data;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Services;

// Chứng cứ giao bù lưu trong nhật ký hiện có, không thêm bảng hay cột vào CSDL gốc.
public record HoSoGiaoBu(int DonId, int DongPhieuGocId, int PhieuGocId, string SoPhieuGoc,
    decimal SoLuong, string LyDo, string XacNhan)
{
    public string ToJson() => JsonSerializer.Serialize(this, new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    public static async Task<List<HoSoGiaoBu>> DocAsync(CoSoDuLieuGoc db, int donId)
    {
        var records = await db.LichSuThaoTac.AsNoTracking().Where(x => x.NghiepVu == "NhapHang" &&
            x.HanhDong == "GiaoBuHangHong" && x.ChiTiet != null).Select(x => x.ChiTiet!).ToListAsync();
        var result = new List<HoSoGiaoBu>();
        foreach (var record in records)
        {
            var value = JsonSerializer.Deserialize<HoSoGiaoBu>(record);
            if (value?.DonId == donId) result.Add(value);
        }
        return result;
    }
}
