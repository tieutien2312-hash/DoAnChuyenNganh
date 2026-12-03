using System.Globalization;

namespace DAChuyenNganh.Models;

public static class HienThi
{
    public static CultureInfo VanHoa { get; } = CultureInfo.GetCultureInfo("vi-VN");
    public static string HanhDong(string action) => action switch
    {
        "TaoMoi" => "Tạo yêu cầu",
        "CapNhatNhap" => "Cập nhật bản nháp",
        "GuiDuyet" => "Gửi phê duyệt",
        "PheDuyet" => "Phê duyệt",
        "TuChoi" => "Từ chối",
        "Huy" => "Hủy yêu cầu",
        _ => action
    };
}
