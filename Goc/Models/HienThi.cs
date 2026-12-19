using System.Globalization;

namespace DAChuyenNganh.Goc.Models;

public static class HienThi
{
    public static CultureInfo VanHoa { get; } = CultureInfo.GetCultureInfo("vi-VN");
    public static string TrangThai(string value)=>value switch {"Nhap"=>"Bản nháp","ChoPheDuyet"=>"Chờ phê duyệt","DaPheDuyet"=>"Đã phê duyệt","TuChoi"=>"Từ chối","DaHuy" or "Huy"=>"Đã hủy","DaGiaoMotPhan"=>"Giao một phần","DaGiaoDu"=>"Đã giao đủ hàng tốt","ChoDoiChieu"=>"Chờ đối chiếu","HopLe"=>"Hợp lệ","KhongHopLe"=>"Có sai lệch",_=>value};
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
