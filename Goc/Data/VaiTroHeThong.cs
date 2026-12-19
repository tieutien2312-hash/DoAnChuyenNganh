namespace DAChuyenNganh.Goc.Data;

public static class VaiTroHeThong
{
    public const string QuanTriVien = "QuanTriVien";
    public const string NhanVienBoPhan = "NhanVienBoPhan";
    public const string NguoiPheDuyet = "NguoiPheDuyet";
    public const string NhanVienThuMua = "NhanVienThuMua";
    public const string NhanVienKho = "NhanVienKho";
    public const string KeToan = "KeToan";
    public const string QuanLyKhachSan = "QuanLyKhachSan";

    public static IReadOnlyDictionary<string, string> TenHienThi { get; } =
        new Dictionary<string, string>
        {
            [QuanTriVien] = "Quản trị viên",
            [NhanVienBoPhan] = "Nhân viên bộ phận",
            [NguoiPheDuyet] = "Người phê duyệt",
            [NhanVienThuMua] = "Nhân viên thu mua",
            [NhanVienKho] = "Nhân viên kho",
            [KeToan] = "Kế toán",
            [QuanLyKhachSan] = "Quản lý khách sạn"
        };
}
