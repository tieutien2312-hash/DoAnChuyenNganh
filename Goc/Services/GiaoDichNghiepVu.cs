using DAChuyenNganh.Goc.Data;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Services;

public static class GiaoDichNghiepVu
{
    // Mọi thao tác phân bổ hàng tốt và thanh toán cùng một đơn đều khóa cùng hàng cha.
    // Khóa phải được lấy trong transaction, trước khi đọc các số tổng để quyết định ghi.
    public static Task KhoaDonAsync(CoSoDuLieuGoc db, int id) =>
        db.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM dbo.DonDatHang WITH (UPDLOCK,HOLDLOCK) WHERE Id={id}");

    public static Task KhoaYeuCauAsync(CoSoDuLieuGoc db, int id) =>
        db.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM dbo.YeuCauMua WITH (UPDLOCK,HOLDLOCK) WHERE Id={id}");
}
