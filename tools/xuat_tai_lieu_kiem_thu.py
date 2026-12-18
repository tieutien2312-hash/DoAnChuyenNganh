"""Create the test catalog and report chapter from the latest real TRX run.
Run with the bundled Python runtime (python-docx required).
"""
from pathlib import Path
import csv, html, json, re, shutil, xml.etree.ElementTree as ET
from datetime import datetime, timezone, timedelta
from ho_so_nghiem_thu import TEST_SPECS, them_ca_js, chuong_bo_sung, xuat as xuat_ho_so
from docx import Document
from docx.shared import Cm, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.oxml import OxmlElement
from docx.oxml.ns import qn

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'docs'; OUT.mkdir(exist_ok=True)
EVID=OUT/'MinhChung'; EVID.mkdir(exist_ok=True)
trx=ROOT/'TestResults'/'kiem-thu.trx'
tree=ET.parse(trx); ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
counters=tree.find('.//t:Counters',ns).attrib
if int(counters['failed']) or int(counters['notExecuted']):
    raise RuntimeError('Chỉ xuất chương kết quả khi lần chạy kiểm thử hoàn tất và đạt.')
shutil.copy2(trx,EVID/'KetQuaTuDong.trx')
results=sorted(tree.findall('.//t:UnitTestResult',ns),key=lambda x:x.attrib['testName'])
total=int(counters['total']); passed=int(counters['passed'])
unit=sum('PhienXacThucTests.' in r.attrib['testName'] for r in results)
times=tree.find('t:Times',ns).attrib
finished=datetime.fromisoformat(times['finish']).astimezone(timezone(timedelta(hours=7)))
date=finished.strftime('%d/%m/%Y'); moment=finished.strftime('%d/%m/%Y %H:%M:%S %z')

# requirement, use case name, implementation, SQL entities, test coverage
fr=[
('FR01','Đăng nhập','UC02','TaiKhoan/DangNhap','AspNetUsers, AspNetUserRoles','Đúng/sai mật khẩu; đủ 7 vai trò'),
('FR02','Đăng xuất','UC02','TaiKhoan/DangXuat','Cookie Identity','Thu hồi cookie đăng nhập'),
('FR03','Tài khoản và phân quyền','UC02','TaiKhoan/QuanLy, TaoTaiKhoan, CapNhat','AspNetUsers, AspNetRoles, AspNetUserRoles','Tạo/khóa tài khoản; chặn sai quyền'),
('FR04','Vật tư và nhóm vật tư','Danh mục nền','VatTu, DanhMucVatTu, BoPhan','VatTu, DanhMucVatTu, BoPhan','Thêm/sửa/ngừng; mã trùng; bỏ trống'),
('FR05','Nhà cung cấp','UC06 nhà cung cấp','NhaCungCap','NhaCungCap','Thêm/sửa/ngừng; mã trùng; bỏ trống'),
('FR06','Lập yêu cầu mua','UC01','YeuCauMua/ThemMoi, ChinhSua, GuiDuyet, Huy','YeuCauMua, ChiTietYeuCauMua','Số lượng 0/âm; nháp/gửi/hủy; luồng đầy đủ'),
('FR07','Theo dõi yêu cầu','UC01','YeuCauMua/DanhSach, ChiTiet','YeuCauMua, LichSuPheDuyetYeuCau','Chỉ xem phiếu của mình; giữ lịch sử'),
('FR08','Duyệt hoặc từ chối yêu cầu','UC01','PheDuyetYeuCau, XacThucPheDuyet','YeuCauMua, LichSuPheDuyetYeuCau, ThietBiXacThuc','OTP/passkey; lý do; chống bỏ qua/lặp/sai chứng từ'),
('FR09','Ghi nhận báo giá','UC03','BaoGia/ThemMoi','BaoGia, ChiTietBaoGia','Lập báo giá đúng yêu cầu; bỏ trống; hạn hiệu lực'),
('FR10','So sánh và chọn báo giá','UC03','BaoGia/DanhSach, LuaChon','BaoGia, ChiTietBaoGia, NhaCungCap','So sánh 3 mức giá; chọn và ghi lý do'),
('FR11','Lập đơn đặt hàng','UC04','DonDatHang/ThemMoi','DonDatHang, ChiTietDonDatHang, YeuCauMua, BaoGia','Chặn yêu cầu chưa duyệt; đúng báo giá đã chọn'),
('FR12','Duyệt đơn đặt hàng','UC04','PheDuyetDonHang, XacThucPheDuyet','DonDatHang, LichSuPheDuyetDonHang, ThietBiXacThuc','Luồng đầy đủ xác thực email trước khi duyệt đơn'),
('FR13','Tiếp nhận vật tư','UC06 nhận hàng và thanh toán','NhapHang','PhieuNhapHang, ChiTietPhieuNhap, ChiTietDonDatHang','Nhận 2 đợt; chặn vượt; lưu hàng hỏng'),
('FR14','Hóa đơn mua hàng','UC08 và UC13','HoaDonMuaHang','HoaDonMuaHang, ChiTietHoaDonMuaHang','Hóa đơn liên kết dòng đơn; số chứng từ trống'),
('FR15','Đối chiếu ba bên','UC08 và UC13','DoiChieuChungTu/DoiChieu','KetQuaDoiChieu, ChiTietPhieuNhap, ChiTietHoaDonMuaHang','Khớp; lệch giá; 20 nhận có 2 hỏng'),
('FR16','Xác nhận công nợ','UC10','DoiChieuChungTu/DoiChieu','CongNoPhaiTra, HoaDonMuaHang','Chỉ tạo khi khớp; không tạo trùng'),
('FR17','Ghi nhận thanh toán','UC06 nhận hàng và thanh toán','ThanhToan/GhiNhan','GiaoDichThanhToan, CongNoPhaiTra','2 lần trả một phần; chặn vượt số dư'),
('FR18','Theo dõi công nợ','UC10','CongNo/DanhSach, ChiTiet','CongNoPhaiTra, GiaoDichThanhToan','Mở màn hình; kiểm tra tổng giao dịch trong luồng đầy đủ'),
('FR19','Báo cáo thống kê','UC12','BaoCao/DanhSach, BaoCaoService','Tổng hợp yêu cầu, đơn, hóa đơn, thanh toán, công nợ','10 chỉ số và nhóm tháng/NCC khớp SQL; biên ngày; công nợ nhiều lần trả; đúng quyền'),
('FR20','Tìm kiếm và lọc','Dùng chung','YeuCauMua, DonDatHang, VatTu, NhaCungCap, CongNo','Truy vấn trên bảng chứng từ tương ứng','Lọc yêu cầu theo mã và trạng thái'),
('FR21','Lịch sử và dấu vết','Dùng chung','ChiTiet yêu cầu/đơn; ghi LichSuThaoTac','LichSuPheDuyetYeuCau, LichSuPheDuyetDonHang, LichSuThaoTac','Người thực hiện, thời điểm, phương thức xác thực; dấu vết đối chiếu')]
accounts=[('admin','Quản trị viên'),('nhanvien','Nhân viên bộ phận'),('pheduyet','Người phê duyệt'),('thumua','Nhân viên thu mua'),('kho','Nhân viên kho'),('ketoan','Kế toán'),('quanly','Quản lý khách sạn')]
scenarios=[
('KT-YC-01','Yêu cầu nháp','Thử chỉnh sửa, gửi duyệt hoặc hủy'),
('KT-YC-02','Yêu cầu chờ duyệt','Kiểm tra OTP/passkey; sau thử UI đã chuyển sang đã duyệt'),
('KT-YC-03','Yêu cầu bị từ chối','Kiểm tra trạng thái và lý do'),
('KT-YC-04, KT-BG-SS-1 đến 3','Yêu cầu đã duyệt, 3 báo giá','Tổng 1.500.000 / 1.600.000 / 1.700.000 đồng; báo giá 3 đã hết hạn'),
('KT-DDH-01','Đơn chờ duyệt','Xác thực trước khi duyệt đơn'),
('KT-DDH-02','Đơn đã duyệt, chưa nhận','Đặt 20; thử nhận 21 phải bị chặn'),
('KT-DDH-03, KT-HD-03','Đã nhận một phần','Nhận 10/20; hóa đơn 10, chờ đối chiếu'),
('KT-DDH-04, KT-HD-04, KT-TT-04','Công nợ trả một phần và quá hạn','Phải trả 1.500.000; đã trả 600.000; còn 900.000 đồng'),
('KT-DDH-05, KT-HD-05, KT-TT-05','Công nợ đã trả đủ','Phải trả và đã trả 1.500.000; số dư 0'),
('KT-DDH-06, KT-HD-06','Hóa đơn lệch giá','Đơn giá đặt 75.000, hóa đơn 80.000; không tạo công nợ'),
('KT-DDH-07, KT-HD-07','Bộ chứng từ khớp chờ đối chiếu','Nhận đủ 20, giá 75.000; có thể xác nhận công nợ'),
('KT-DDH-08, KT-HD-08, KT-PN-08','Nhận hàng có hàng hỏng','Thực nhận 20, hỏng 2; chỉ 18 được đối chiếu; hóa đơn 20 không đạt')]

# Each row describes the assertions actually implemented in Tests/*.cs.
specs=[
('bay_vai_tro','FR01','7 email theo vai trò, mật khẩu demo','Đăng nhập rồi mở tổng quan','HTTP chuyển hướng đăng nhập thành công; tổng quan mở được'),
('mat_khau_sai','FR01','Email nhân viên, mật khẩu sai','Gửi đăng nhập rồi thử vào tổng quan','Không có phiên đăng nhập hợp lệ'),
('dang_xuat_thu_hoi','FR02','Phiên nhân viên đang đăng nhập','POST đăng xuất rồi truy cập trang nội bộ','Chuyển về trang đăng nhập'),
('nhan_vien_khong_mo','FR03','Tài khoản nhân viên bộ phận','Mở đường dẫn quản trị/nghiệp vụ ngoài quyền','Không được truy cập chức năng'),
('tao_va_khoa_tai_khoan','FR03','Email .test mới, vai trò nhân viên','Quản trị tạo tài khoản rồi khóa bằng phiên bản hiện hành','Đúng vai trò; DangHoatDong=false'),
('cac_man_hinh_mo_duoc','FR04–FR19','Vai trò và đường dẫn ghi trong tham số ca','Đăng nhập vai trò rồi GET màn hình','HTTP 200; đây là kiểm tra mở trang'),
('chan_so_luong_khong_duong','FR06','Số lượng 0 hoặc -1','Lập yêu cầu với dòng vật tư không hợp lệ','Không thêm yêu cầu vào SQL'),
('nhan_vien_chi_xem','FR07','Phiếu thuộc người tạo khác','Nhân viên mở trực tiếp chi tiết phiếu','Không được đọc phiếu của người khác'),
('goi_truc_tiep','FR08','Thiếu bằng chứng hoặc mã bằng chứng giả','POST trực tiếp phê duyệt','Yêu cầu vẫn chờ duyệt; không bỏ qua xác thực'),
('admin_khong_thay','FR08','Tài khoản chỉ có quyền quản trị','POST phê duyệt yêu cầu','Không được thay người phê duyệt'),
('OTP_dung_cap_nhat','FR08, FR21','OTP đúng từ hộp thư kiểm thử','Gửi mã, xác minh rồi duyệt','Đã duyệt và có lịch sử phương thức email'),
('khong_dung_bang_chung','FR08','Bằng chứng của phiếu A; ID phiếu B','Dùng bằng chứng A để duyệt B','Bị từ chối; B vẫn chờ duyệt'),
('OTP_khong_hop_le','FR08','Chuỗi mã không gồm 6 số','Kiểm tra mã rồi thử duyệt','Không có bằng chứng hợp lệ; không duyệt'),
('chung_tu_thay_doi','FR08','Phiếu thay ghi chú sau khi xác thực','Duyệt bằng bằng chứng của nội dung cũ','Bị từ chối; yêu cầu xác thực lại'),
('thieu_antiforgery','FR08','Không gửi token chống CSRF','POST gửi OTP','HTTP 400'),
('tu_choi_can_ly_do','FR08','Lý do rỗng rồi lý do hợp lệ','Từ chối và thử phê duyệt lại','Thiếu lý do không đổi trạng thái; từ chối xong không duyệt lại'),
('bao_gia_het_han','FR09, FR10','KT-BG-SS-3 đã hết hạn','Chọn báo giá hết hạn','HTTP 409; DuocChon=false'),
('yeu_cau_chua_duyet','FR11','Yêu cầu đang chờ duyệt','Lập đơn đặt hàng','HTTP 409; không tạo đơn'),
('chan_nhan_vuot','FR13','KT-DDH-02 đặt 20, gửi thực nhận 21','Lập phiếu nhập vượt lượng đặt','Không thêm phiếu nhập'),
('hoa_don_lech_gia','FR15, FR16','KT-HD-06 đơn giá 80.000 thay 75.000','Đối chiếu ba bên','KhongHopLe; không có công nợ'),
('thanh_toan_vuot','FR17','Còn nợ 900.000, nhập 900.001','Ghi nhận thanh toán','Không thêm giao dịch'),
('chan_khoang_bao_cao','FR19','Từ 31/12/2026 đến 01/01/2026','Lọc báo cáo với khoảng đảo ngược','Hiện thông báo ngày bắt đầu phải trước hoặc bằng ngày kết thúc'),
('loc_yeu_cau','FR20','Từ khóa KT-YC-02, trạng thái ChoPheDuyet','GET danh sách với hai điều kiện','Có KT-YC-02; không có KT-YC-01 và KT-YC-03'),
('chay_lai_khong_nhan_doi','Dữ liệu','Bộ dữ liệu đã tạo','Chạy seeder lần nữa','Số yêu cầu không tăng'),
('bo_trong_ma','FR04, FR05','Mã để trống ở biểu mẫu danh mục','POST biểu mẫu trống','HTTP 200 kèm thông báo nhập mã; không lỗi máy chủ'),
('tao_sua_ngung_vat_tu','FR04','Nhóm mới, vật tư mới, mã trùng','Thêm nhóm/vật tư, thử mã trùng, sửa và ngừng','Một vật tư duy nhất; tên sửa đúng; ngừng sử dụng'),
('tao_sua_ngung_nha','FR05','Nhà cung cấp mới và mã trùng','Thêm, thử trùng, sửa, ngừng','Một nhà cung cấp; tên sửa đúng; DangHoatDong=false'),
('bo_trong_so_chung_tu','FR09, FR14','Số báo giá/hóa đơn rỗng','POST vào yêu cầu/đơn hợp lệ','Trả biểu mẫu lỗi nhập liệu; không lỗi máy chủ'),
('huy_yeu_cau_nhap','FR06, FR07, FR21','Yêu cầu ở trạng thái Nhap','Hủy rồi thử gửi duyệt','DaHuy; có lịch sử Huy; không gửi lại'),
('so_sanh_hien_gia','FR10','KT-YC-04 có 3 báo giá','Mở trang so sánh báo giá','Có tổng 1.500.000, 1.600.000 và 1.700.000'),
('hang_hong_khong','FR13, FR15, FR16','KT-HD-08 có 20 nhận và 2 hỏng','Đối chiếu hóa đơn số lượng 20','Chênh lệch lượng 2; không tạo công nợ'),
('passkey_can_mat_khau','FR08','Mật khẩu đăng ký thiết bị sai','Xin tùy chọn đăng ký passkey','HTTP 400'),
('passkey_chan_sai','FR08','Origin giả hoặc cờ UV=false','Đăng ký thiết bị ảo, gửi assertion rồi thử duyệt','Không cấp bằng chứng; không duyệt'),
('passkey_chu_ky_that','FR08, FR21','Thiết bị ảo ký ES256 hợp lệ, UV=true','Đăng ký, xác minh chữ ký rồi duyệt','Đã duyệt; có lịch sử passkey'),
('OTP_dung_chi','FR08','OTP 123456, đúng ngữ cảnh','Xác minh rồi lấy bằng chứng hai lần','Chỉ lần đầu dùng được'),
('OTP_khoa_sau','FR08','Nhập sai 5 lần rồi nhập đúng','Xác minh OTP liên tiếp','Mã bị khóa sau 5 lần sai'),
('OTP_het_han','FR08','Đồng hồ kiểm thử tiến đủ 5 phút','Kiểm tra mã sau hạn','Không chấp nhận mã'),
('ma_khong_dung_cho','FR08','Thay tài khoản/phiên/security stamp/loại hoặc nội dung phiếu','Dùng mã với ngữ cảnh khác','Không chấp nhận mã'),
('ma_cu_mat','FR08','Hai OTP nối tiếp cho cùng ngữ cảnh','Kiểm tra mã cũ rồi mã mới','Mã cũ vô hiệu, mã mới hợp lệ'),
('bang_chung_da_xac','FR08','Mã đúng rồi chờ đủ 2 phút','Dùng bằng chứng sau hạn','Bằng chứng hết hiệu lực'),
('duyet_dong_thoi','FR08','10 tác vụ cùng dùng một bằng chứng','Thực hiện song song việc tiêu thụ bằng chứng','Chỉ một tác vụ nhận được bằng chứng'),
('gioi_han_gui_email','FR08','Các lần gửi cách nhau 0/30 giây; cửa sổ 5 phút','Yêu cầu nhiều mã và tiến đồng hồ','Chặn gửi quá nhanh/quá 3 lần; khôi phục sau cửa sổ'),
('thach_thuc_passkey','FR08','Một thách thức passkey','Bắt đầu xác minh hai lần','Chỉ một lần được bắt đầu; chưa có bằng chứng duyệt'),
('dang_ky_thiet_bi_khong','FR08','Thách thức có loại DangKy','Thử dùng làm bằng chứng phê duyệt','Không chấp nhận'),
('passkey_khong_hoi','FR08','Phiên hết hạn trong lúc kiểm tra chữ ký','Xác nhận passkey sau 5 phút','Không hồi sinh phiên hết hạn'),
('ma_xac_minh_sat','FR08','Xác minh lúc 4 phút 54 giây, dùng sau 1 phút 54 giây','Dùng bằng chứng trong 2 phút từ khi xác minh','Bằng chứng vẫn còn hiệu lực'),
('quy_trinh_xuyen_suot','FR03, FR06–FR19, FR21','2 đơn vị vật tư × 100.000; nhận 1+1; trả 100.000+100.000','7 vai trò thao tác HTTP từ yêu cầu đến báo cáo và quản trị','Khớp FK yêu cầu–báo giá–đơn–nhập–hóa đơn–nợ–thanh toán; lịch sử đúng; không đối chiếu trùng')]
specs.extend(TEST_SPECS)
rows=[]
for i,r in enumerate(results,1):
    name=r.attrib['testName']
    found=next((s for s in sorted(specs,key=lambda x:len(x[0]),reverse=True) if s[0] in name),None)
    if not found: raise RuntimeError('Thiếu mô tả ca '+name)
    _,code,inp,steps,expected=found
    if 'PhienXacThucTests.' in name: level='Đơn vị'
    elif 'quy_trinh_xuyen_suot' in name: level='Tích hợp toàn quy trình'
    elif 'ToanVenDuLieuTests.' in name: level='Tích hợp SQL và ràng buộc'
    else: level='Tích hợp HTTP và SQL'
    params=name[name.find('('):] if '(' in name else ''
    row={'ID':f'KT{i:03}','FR':code,'Loai':level,'DuLieu':inp+(' | '+params if params else ''),'BuocThucHien':steps,'MongDoi':expected,'ThucTe':'Các điều kiện kiểm tra trong mã nguồn đều đạt.','KetQua':'Đạt' if r.attrib['outcome']=='Passed' else r.attrib['outcome'],'ThoiLuong':r.attrib['duration'],'MaKiemThu':name}
    rows.append(row)
js_total=them_ca_js(ROOT,rows)
with (OUT/'CaKiemThu.csv').open('w',encoding='utf-8-sig',newline='') as f:
    writer=csv.DictWriter(f,fieldnames=rows[0].keys());writer.writeheader();writer.writerows(rows)
with (OUT/'DuLieuTheoChucNang.csv').open('w',encoding='utf-8-sig',newline='') as f:
    writer=csv.writer(f);writer.writerow(['MaChungTu','TinhHuongBanDau','DuLieuVaMucDich']);writer.writerows(scenarios)

refs=[
('Microsoft','Integration tests in ASP.NET Core','https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-8.0'),
('Passwordless','FIDO2 .NET library','https://github.com/passwordless-lib/fido2-net-lib'),
('Microsoft','Windows Hello for Business','https://learn.microsoft.com/en-us/windows/security/identity-protection/hello-for-business/'),
('Google','Sign in with app passwords','https://support.google.com/accounts/answer/185833'),
('Google','Supported environments for passkeys','https://developers.google.com/identity/passkeys/supported-environments'),
('MDN Web Docs','PublicKeyCredentialCreationOptions','https://developer.mozilla.org/en-US/docs/Web/API/PublicKeyCredentialCreationOptions'),
('Max Vakhtbovych / Pexels','Bedroom in Light Colors with Soft Bed','https://www.pexels.com/photo/bedroom-in-light-colors-with-soft-bed-6782338/'),
('Pexels','Free Stock Photo and Video License','https://www.pexels.com/license/')]
reftext=[f'[{i}] {author}, “{title}”, không ghi năm. [Online]. Available: {url}. [Accessed: {date}].' for i,(author,title,url) in enumerate(refs,1)]
(OUT/'TaiLieuThamKhao.txt').write_text('\n\n'.join(reftext),encoding='utf-8-sig')
css='''body{font:16px/1.65 "Segoe UI",Arial,sans-serif;color:#20372f;background:#f3f6f2;margin:0}main{max-width:1100px;margin:auto;padding:40px 28px 80px}h1{font-size:32px;line-height:1.2}h2{margin-top:36px}a{color:#176354}table{border-collapse:collapse;width:100%;background:white;font-size:14px}th,td{padding:12px 14px;border:1px solid #d8e1d9;text-align:left;vertical-align:top}th{background:#e5eddf}pre{white-space:pre-wrap;background:#18382f;color:#ecf5e9;padding:20px;border-radius:8px}code{font-size:14px;overflow-wrap:anywhere}.note{padding:18px 22px;background:#fff3ce;border-radius:8px}nav{display:flex;gap:20px;flex-wrap:wrap}.badge{background:#dceccd;border-radius:8px;padding:10px 18px;display:inline-block}.overflow{overflow:auto}img{max-width:100%;height:auto;border:1px solid #d8e1d9}.cards{display:grid;grid-template-columns:repeat(auto-fit,minmax(250px,1fr));gap:20px}input{font:inherit;padding:12px;border:1px solid #a2b6a8;width:100%;box-sizing:border-box;margin:18px 0}small{color:#66766a}@media print{body{background:white}main{padding:0}nav,input{display:none}table{font-size:10px}h2{break-after:avoid}tr{break-inside:avoid}}'''
def esc(v):return html.escape(str(v))
def table(headers,data):
    return '<div class="overflow"><table><thead><tr>'+''.join('<th>'+esc(v)+'</th>' for v in headers)+'</tr></thead><tbody>'+''.join('<tr>'+''.join('<td>'+esc(v)+'</td>' for v in row)+'</tr>' for row in data)+'</tbody></table></div>'
def page(title,body):return '<!doctype html><html lang="vi"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>'+esc(title)+'</title><style>'+css+'</style><main>'+body+'</main></html>'
nav='<nav><a href="KIEM_THU.html">Kết quả kiểm thử</a><a href="DOI_CHIEU_THIET_KE.html">FR và thiết kế</a><a href="HO_SO_NGHIEM_THU.html">Tiêu chí của thầy</a><a href="HUONG_DAN_SINH_TRAC_DIEN_THOAI.html">Passkey điện thoại</a><a href="Chuong_4_Kiem_thu_he_thong.docx">Chương kiểm thử Word</a></nav>'
setup='''dotnet restore .\\DAChuyenNganh.csproj
if (!(Test-Path .\\appsettings.Development.json)) { Copy-Item .\\appsettings.Development.example.json .\\appsettings.Development.json }
dotnet run --project .\\DAChuyenNganh.csproj --launch-profile kiemthu -- --tao-du-lieu-kiem-thu=true
dotnet run --project .\\DAChuyenNganh.csproj --launch-profile kiemthu'''
smtp='''dotnet user-secrets set "Email:Mode" "Smtp"
dotnet user-secrets set "Email:Host" "smtp.gmail.com"
dotnet user-secrets set "Email:Port" "587"
dotnet user-secrets set "Email:From" "<email gửi thực tế>"
dotnet user-secrets set "Email:Username" "<email gửi thực tế>"
dotnet user-secrets set "Email:Password" "<mật khẩu ứng dụng tự nhập trên máy>"'''
manual=[('UI01','Đăng nhập và xem trang tổng quan','Đạt','MinhChung/01_Tong_quan.jpg'),('UI02','Lọc đúng mã và trạng thái yêu cầu','Đạt','MinhChung/02_Loc_yeu_cau.jpg'),('UI03','OTP cục bộ đã duyệt KT-YC-02; kiểm tra lại lịch sử sau đổi giao diện','Đạt','MinhChung/05_Duyet_OTP_thanh_cong.jpg'),('UI04','Bố cục 390 px và menu điện thoại; không tràn ngang','Đạt','MinhChung/04_Xac_thuc_dien_thoai.jpg'),('UI05','Chuyển nền sáng và tối','Đạt','MinhChung/06_Giao_dien_nen_toi.jpg'),('UI06','Trang đăng nhập có ảnh thật ở máy tính và điện thoại','Đạt','MinhChung/07_Dang_nhap.jpg'),('UI07','Báo cáo hiển thị rõ phạm vi kỳ và công nợ hiện tại','Đạt','MinhChung/08_Bao_cao.jpg'),('MAN01','Vân tay/Face ID và xác thực chéo thiết bị trên điện thoại thật','Chưa xác minh phần cứng','Cần điện thoại có khóa màn hình và địa chỉ HTTPS hợp lệ'),('MAN02','Nhận OTP qua Gmail thật','Chưa xác minh SMTP thật','Cần cấu hình tài khoản gửi và email người duyệt'),('MAN03','Đánh giá người dùng và thời gian thực hiện tác vụ','Chưa khảo sát','PhieuThuNghiemNguoiDung.csv')]
body=nav+f'<h1>Dữ liệu và kết quả kiểm thử hệ thống thu mua</h1><p class="badge">{passed}/{total} ca .NET đạt · {unit} ca đơn vị · {total-unit} ca tích hợp · {js_total} ca JavaScript đạt · {esc(moment)}</p>'
body+='<p>Bộ kiểm thử chạy với SQL Server LocalDB thật và các vai trò của ứng dụng. Kết quả này chứng minh các ca đã thực hiện, không phải tỷ lệ bao phủ toàn bộ mã nguồn hoặc mọi nhánh nghiệp vụ.</p><h2>Mở và chạy dự án</h2><pre>'+esc(setup)+'</pre>'
body+='<p>Mở thư mục dự án bằng VS Code. Chọn cấu hình “Thu mua khách sạn - dữ liệu kiểm thử” để F5. Địa chỉ: <a href="http://localhost:5176">http://localhost:5176</a>. Profile kiemthu ưu tiên CSDL riêng, tránh cấu hình SQL cũ trong User Secrets. Nếu tệp Development đã có cấu hình riêng thì kiểm tra nội dung trước khi sao chép đè.</p>'
body+='<h2>Tài khoản thử nghiệm</h2><p>Mật khẩu chung: <code>(đặt qua cấu hình riêng Demo:MatKhau)</code>. Các địa chỉ .test là dữ liệu giả. Người phê duyệt và quản trị là hai vai trò khác nhau; quản trị không được duyệt thay.</p>'+table(['Email','Vai trò'],[(a+'@khachsan.test',b) for a,b in accounts])
body+='<h2>Bộ dữ liệu theo chức năng</h2><p>3 bộ phận, 3 nhóm, 6 vật tư, 3 nhà cung cấp, 12 yêu cầu và 8 đơn mẫu. Các ngày được tính theo ngày tạo dữ liệu. Bảng mô tả trạng thái ban đầu; thao tác demo có thể thay đổi trạng thái. Seeder không xóa dữ liệu và không đặt lại giao dịch đã thử.</p>'+table(['Mã','Trạng thái ban đầu','Dữ liệu và mục đích'],scenarios)
body+='<h2>Xác thực sinh trắc và mã email</h2><p>Passkey sử dụng WebAuthn với yêu cầu xác minh người dùng. Thiết bị có thể dùng vân tay, Face ID hoặc mã mở khóa theo hệ điều hành. Máy chủ chỉ lưu khóa công khai, mã credential và bộ đếm. Máy tính thiếu Windows Hello vẫn được chọn điện thoại/thiết bị khác khi trình duyệt hỗ trợ. Xem <a href="HUONG_DAN_SINH_TRAC_DIEN_THOAI.html">hướng dẫn điện thoại và HTTPS</a>; phần cứng thật chưa được xác minh.</p>'
body+='<p class="note">Chế độ cục bộ hiện tại là PickupDirectory: OTP được ghi vào <code>.local/mail/*.eml</code>, nằm ngoài wwwroot và không được phục vụ qua HTTP. Đây không phải email đã được Gmail chuyển phát. Mở thư .eml mới nhất bằng ứng dụng đọc thư để lấy mã cho chính phiên thử nghiệm.</p>'
body+='<p>Mã OTP có 6 chữ số, hiệu lực 5 phút, tối đa 5 lần sai. Gửi lại cách ít nhất 30 giây, tối đa 3 lần/5 phút. Sau xác minh, bằng chứng duyệt có hiệu lực 2 phút và dùng một lần, gắn với tài khoản, phiên đăng nhập và nội dung chứng từ. Nếu nội dung thay đổi, phải xác thực lại.</p><h2>Cấu hình Gmail thật</h2><p>Nhập các cấu hình sau trên máy bằng User Secrets; thay các chỗ giữ chỗ. Không ghi mật khẩu vào mã nguồn hoặc gửi qua chat. Với Gmail SMTP, tài khoản phù hợp cần bật xác minh hai bước để dùng mật khẩu ứng dụng theo hướng dẫn Google [4]. Chính sách tài khoản trường học/cơ quan có thể không cho dùng cách này.</p><pre>'+esc(smtp)+'</pre><p>Quản trị cập nhật email thật của tài khoản người duyệt trong trang Tài khoản, sau đó đăng nhập lại. Chạy ứng dụng bằng profile kiemthu. Chỉ đánh dấu kiểm thử Gmail đạt sau khi nhận được thư thật và duyệt thành công. Khi triển khai tên miền khác, cấu hình Passkey:Domain và Passkey:Origins tương ứng, dùng HTTPS; localhost được dùng cho kiểm thử.</p>'
body+='<h2>Chạy lại kiểm thử</h2><pre>'+esc('dotnet test .\\Tests\\ThuMua.Tests.csproj --logger "trx;LogFileName=kiem-thu.trx" --results-directory .\\TestResults\nnode --test --test-reporter=junit --test-reporter-destination=TestResults/TrinhDuyet.xml Tests/approval-browser.test.cjs')+'</pre><p>Fixture tạo CSDL ThuMua_KiemThu_Auto_&lt;guid&gt; riêng, áp dụng migration và seeder; chỉ xóa đúng CSDL của fixture. Ca kiểm tra script cũng tạo CSDL riêng ThuMua_KiemThu_Script_&lt;guid&gt;, chạy script hai lần rồi dọn CSDL đó. Không dùng dữ liệu demo đang mở hoặc CSDL cũ của nhóm.</p><p><a href="DOI_CHIEU_BAO_CAO_SQL.html">Kết quả đối chiếu 10 chỉ số với SQL</a> · <a href="MinhChung/TrinhDuyet.xml">JUnit 5 ca logic trình duyệt</a> · <a href="HO_SO_NGHIEM_THU.html">Ma trận tiêu chí và bằng chứng</a></p>'
body+='<h2>Kết quả thao tác giao diện và hạng mục còn cần thử</h2>'+table(['Mã','Nội dung','Kết quả','Bằng chứng hoặc điều kiện'],manual)
body+='<h2>Danh sách ca tự động</h2><p><a href="CaKiemThu.csv">Tải bảng CSV có dữ liệu, bước, mong đợi và kết quả</a> · <a href="MinhChung/KetQuaTuDong.trx">TRX lần chạy thực tế</a></p><input id="search" placeholder="Tìm theo mã FR, dữ liệu, tình huống…" aria-label="Tìm ca kiểm thử">'
body+='<section id="test-cases">'+table(['ID','Yêu cầu','Dữ liệu','Thực hiện','Mong đợi','Kết quả'],[(r['ID'],r['FR'],r['DuLieu'],r['BuocThucHien'],r['MongDoi'],r['KetQua']) for r in rows])+'</section>'
body+='<h2>Ảnh minh chứng</h2><div class="cards">'+''.join(f'<figure><a href="{esc(url)}"><img src="{esc(url)}" alt="{esc(label)}"></a><figcaption>{esc(label)}</figcaption></figure>' for _,label,status,url in manual if url.endswith('.jpg'))+'</div>'
body+='<h2>Tài liệu tham khảo</h2>'+''.join(f'<p>[{i}] {esc(a)}, “{esc(t)}”, không ghi năm. [Online]. Available: <a href="{esc(u)}">{esc(u)}</a>. [Accessed: {date}].</p>' for i,(a,t,u) in enumerate(refs,1))
body+='''<script>document.querySelector('#search').addEventListener('input',e=>{const q=e.target.value.toLocaleLowerCase('vi');document.querySelectorAll('#test-cases tbody tr').forEach(r=>r.hidden=!r.textContent.toLocaleLowerCase('vi').includes(q))})</script>'''
(OUT/'KIEM_THU.html').write_text(page('Dữ liệu và kết quả kiểm thử',body),encoding='utf-8')

mapping=[('DMVatTu','DanhMucVatTu','Nhóm vật tư'),('PhieuYCMua','YeuCauMua','Phiếu yêu cầu mua'),('TT_BaoGia','BaoGia','Báo giá nhà cung cấp'),('HoaDonMH','HoaDonMuaHang','Hóa đơn mua hàng'),('KQ_DoiChieu','KetQuaDoiChieu','Kết quả đối chiếu'),('CongNo','CongNoPhaiTra','Khoản phải trả'),('GiaoDichTT','GiaoDichThanhToan','Giao dịch thanh toán')]
authflow='''flowchart TD
  A[Người phê duyệt mở chứng từ] --> B{Đúng quyền và đang chờ duyệt}
  B -->|Không| X[Từ chối xử lý]
  B -->|Có| C[Hiển thị nội dung cần duyệt]
  C --> D{Chọn phương thức}
  D -->|Windows Hello hoặc passkey| E[Thách thức WebAuthn cho tài khoản và chứng từ]
  E --> F[Thiết bị xác minh người dùng và ký]
  F --> G[Máy chủ kiểm tra origin RP challenge chữ ký và UV]
  D -->|Email| H[Gửi OTP 6 số đến email người duyệt]
  H --> I[Kiểm tra mã hạn và số lần sai]
  G --> J{Xác thực hợp lệ}
  I --> J
  J -->|Không| C
  J -->|Có| K[Bằng chứng 2 phút gắn phiên và nội dung]
  K --> L[POST phê duyệt cùng token CSRF]
  L --> M{Đúng chứng từ và bằng chứng chưa dùng}
  M -->|Không| X
  M -->|Có| N[Transaction cập nhật trạng thái và lịch sử]
  N --> O[Chuyển đến công đoạn tiếp theo]
'''
(OUT/'LuongXacThucPheDuyet.mmd').write_text(authflow,encoding='utf-8')
body=nav+'<h1>Đối chiếu yêu cầu thiết kế và mã nguồn</h1><p>Bảng này dùng để đồng bộ phần code và kiểm thử với báo cáo của nhóm. Phạm vi nghiệp vụ giữ theo FR01–FR21. Điểm bổ sung là xác thực danh tính trước khi phê duyệt yêu cầu và đơn đặt hàng.</p><p class="note">Báo cáo gốc dùng UC06 cho cả “Quản lý nhà cung cấp” và “Nhận hàng và thanh toán”; phần hóa đơn xuất hiện ở UC08 và UC13. Bảng dưới giữ nguyên nhãn để nhận ra nội dung, dùng FR làm khóa đối chiếu ổn định. Nhóm cần thống nhất lại số UC trong mục lục, sơ đồ và đặc tả; chưa thể khẳng định các activity/BPMN còn đang làm đã khớp hoàn toàn.</p>'
body+='<h2>Ma trận FR đến chức năng và dữ liệu</h2>'+table(['FR','Yêu cầu','UC trong báo cáo','Controller hoặc route','Bảng CSDL','Kiểm thử đã thực hiện'],fr)
body+='<h2>Đối chiếu tên bảng</h2><p>Báo cáo và mã nguồn dùng một số tên khác nhau. Đây là ánh xạ khái niệm; không phải hai schema giống hệt cột và khóa. Khi vẽ ERD triển khai, dùng tên và khóa trong migration/QuanLyThuMuaDbContext hiện tại.</p>'+table(['Tên trong mô hình báo cáo','Tên thực tế trong code','Ý nghĩa'],mapping)
body+='<h2>Các liên kết cần thể hiện</h2><p>Yêu cầu → báo giá được chọn → đơn đặt hàng → phiếu nhập và hóa đơn → kết quả đối chiếu → công nợ → nhiều giao dịch thanh toán. Dòng nhập và dòng hóa đơn cùng trỏ về ChiTietDonDatHang; nhờ đó kiểm tra nhận cộng dồn, loại hàng hỏng, số đã xuất hóa đơn hợp lệ và số dư công nợ.</p><p>Mã người thực hiện được lưu trong các trường NguoiTaoId/NguoiThucHienId/NguoiNhanId. Các trường người thực hiện của lịch sử gốc chưa có khóa ngoại vật lý đến Identity; màn hình tra cứu tên theo ID. Không vẽ quan hệ vật lý không có trong migration. Quan hệ mới AspNetUsers → ThietBiXacThuc có khóa ngoại Restrict và mã credential duy nhất.</p><p><a href="LienKetBangThucTe.mmd">Mã Mermaid các quan hệ cốt lõi</a> · <a href="LuongXacThucPheDuyet.mmd">Mã Mermaid luồng xác thực</a></p>'
body+='<h2>Bổ sung vào activity và sequence duyệt</h2><ol><li>Người duyệt mở chứng từ, hệ thống kiểm tra quyền và trạng thái chờ.</li><li>Hiển thị nội dung, số lượng và tổng tiền nếu là đơn hàng.</li><li>Chọn Windows Hello/passkey hoặc OTP email; thiết bị không hỗ trợ có thể chọn email.</li><li>Máy chủ kiểm tra kết quả xác thực và gắn bằng chứng với phiên, người dùng, phiên bản/nội dung chứng từ.</li><li>Chỉ sau khi nhận bằng chứng dùng một lần, hệ thống mới cập nhật trạng thái và ghi lịch sử trong transaction.</li><li>Sai mã, hết hạn, hủy Windows Hello hoặc chứng từ đã đổi thì giữ trạng thái, thông báo để xác thực lại. Hai lần duyệt không tạo hai kết quả.</li></ol><p>Trong sequence, thêm lifeline Trình duyệt, XacThucPheDuyetController, PhienXacThucStore, IFido2 hoặc SMTP, Controller phê duyệt và SQL Server. Luồng từ chối vẫn yêu cầu lý do; bước xác thực bổ sung áp dụng cho thao tác phê duyệt. Passkey cần đăng ký thiết bị trước bằng mật khẩu hiện tại và xác minh trên thiết bị.</p><pre>'+esc(authflow)+'</pre>'
body+='<h2>Các điều kiện phải thống nhất trong đặc tả</h2><ul><li>Yêu cầu ở Nhap mới được sửa; người tạo mới gửi/hủy theo trạng thái hợp lệ.</li><li>Chỉ yêu cầu đã duyệt và báo giá đang hiệu lực, đã chọn, từ nhà cung cấp hoạt động mới lập đơn.</li><li>Đơn đã duyệt mới nhận hàng; nhận nhiều đợt nhưng không vượt lượng đặt. Hàng hỏng được ghi riêng và loại khỏi lượng đối chiếu.</li><li>Hóa đơn lệch không sinh công nợ. Không có luồng duyệt ngoại lệ trong phiên bản này.</li><li>Thanh toán được chia nhiều lần, không quá số dư; số đã trả được cộng từ giao dịch, không lưu lặp trên công nợ.</li><li>Đơn đã nhận đủ có thể chứa hàng hỏng; DaGiaoDu thể hiện đã tiếp nhận đủ lượng giao, không khẳng định tất cả đạt chất lượng.</li></ul>'
(OUT/'DOI_CHIEU_THIET_KE.html').write_text(page('Đối chiếu yêu cầu và thiết kế',body),encoding='utf-8')
trace=xuat_ho_so(ROOT,rows,fr,date,total,unit,js_total,page,table,nav)

# A separate chapter ready to insert into the group report; the source .doc is untouched.
doc=Document(); sec=doc.sections[0]
sec.page_width=Cm(21);sec.page_height=Cm(29.7)
sec.top_margin=Cm(2.2);sec.bottom_margin=Cm(2.0);sec.left_margin=Cm(2.7);sec.right_margin=Cm(2.0)
for s in ('Normal','Title','Heading 1','Heading 2','Heading 3'):
    st=doc.styles[s];st.font.name='Times New Roman';st.font.color.rgb=RGBColor(0,0,0)
    st._element.get_or_add_rPr().rFonts.set(qn('w:ascii'),'Times New Roman');st._element.rPr.rFonts.set(qn('w:hAnsi'),'Times New Roman')
    for attr in ('asciiTheme','hAnsiTheme','eastAsiaTheme','cstheme'):
        st._element.rPr.rFonts.attrib.pop(qn('w:'+attr),None)
    st.font.size=Pt(13)
normal=doc.styles['Normal'];normal.paragraph_format.line_spacing=1.18;normal.paragraph_format.space_after=Pt(6)
normal.paragraph_format.alignment=WD_ALIGN_PARAGRAPH.JUSTIFY
for s in ('Heading 1','Heading 2','Heading 3'):
    st=doc.styles[s];st.font.bold=True;st.font.size=Pt(14 if s=='Heading 1' else 13)
    st.paragraph_format.space_before=Pt(10);st.paragraph_format.space_after=Pt(6)
    st.paragraph_format.keep_with_next=True
doc.styles['Title'].font.size=Pt(16);doc.styles['Title'].font.bold=True
doc.styles['Title'].paragraph_format.alignment=WD_ALIGN_PARAGRAPH.CENTER
doc.core_properties.title='Chương 4 Kiểm thử hệ thống quản lý thu mua khách sạn'
doc.core_properties.author='Nhóm 6'
footer=sec.footer.paragraphs[0];footer.alignment=WD_ALIGN_PARAGRAPH.CENTER
field=OxmlElement('w:fldSimple');field.set(qn('w:instr'),'PAGE');footer._p.append(field)
def para(text='',style=None):
    p=doc.add_paragraph(text,style);p.paragraph_format.widow_control=True;return p
NEED_PAGE=False
def heading(text):
    global NEED_PAGE
    p=para(text,'Heading 1')
    if NEED_PAGE:p.paragraph_format.page_break_before=True;NEED_PAGE=False
    return p
def newpage():
    global NEED_PAGE
    NEED_PAGE=True
def wtable(headers,data,widths):
    t=doc.add_table(rows=1,cols=len(headers));t.alignment=WD_TABLE_ALIGNMENT.CENTER;t.autofit=False
    t.style='Table Grid'
    borders=OxmlElement('w:tblBorders')
    for side in ('top','left','bottom','right','insideH','insideV'):
        border=OxmlElement('w:'+side);border.set(qn('w:val'),'single');border.set(qn('w:sz'),'4');border.set(qn('w:color'),'D9D9D9');borders.append(border)
    t._tbl.tblPr.append(borders)
    for c,w in zip(t.columns,widths):c.width=Cm(w)
    for c,text,w in zip(t.rows[0].cells,headers,widths):
        c.width=Cm(w);c.text=text
    repeat=OxmlElement('w:tblHeader');t.rows[0]._tr.get_or_add_trPr().append(repeat)
    for row in data:
        cells=t.add_row().cells
        for c,text,w in zip(cells,row,widths):c.width=Cm(w);c.text=str(text)
    for n,row in enumerate(t.rows):
        cant=OxmlElement('w:cantSplit');row._tr.get_or_add_trPr().append(cant)
        for col,c in enumerate(row.cells):
            c.vertical_alignment=WD_CELL_VERTICAL_ALIGNMENT.CENTER
            tcpr=c._tc.get_or_add_tcPr();m=OxmlElement('w:tcMar')
            if n==0:
                shade=OxmlElement('w:shd');shade.set(qn('w:fill'),'E7EDF2');tcpr.append(shade)
            for side in ('top','left','bottom','right'):
                el=OxmlElement('w:'+side);el.set(qn('w:w'),'70');el.set(qn('w:type'),'dxa');m.append(el)
            tcpr.append(m)
            for p in c.paragraphs:
                p.paragraph_format.line_spacing=1.05;p.paragraph_format.space_after=Pt(2);p.paragraph_format.space_before=Pt(2)
                p.alignment=WD_ALIGN_PARAGRAPH.LEFT if col else WD_ALIGN_PARAGRAPH.CENTER
                for r in p.runs:r.font.size=Pt(11);r.bold=n==0
    spacer=doc.add_paragraph();spacer.paragraph_format.space_after=Pt(0);spacer.paragraph_format.line_spacing=Pt(3)
    spacer.add_run().font.size=Pt(3)
    return t
def pic(filename,caption,width=16):
    path=EVID/filename
    if path.exists():
        p=doc.add_paragraph();p.alignment=WD_ALIGN_PARAGRAPH.CENTER;p.add_run().add_picture(str(path),width=Cm(width))
        p=para(caption);p.alignment=WD_ALIGN_PARAGRAPH.CENTER
        for r in p.runs:r.italic=True;r.font.size=Pt(11)

para('CHƯƠNG 4 KIỂM THỬ HỆ THỐNG','Title')
para(f'Kiểm thử hệ thống quản lý thu mua vật tư khách sạn được thực hiện ngày {date}. Lần chạy gần nhất có {passed}/{total} ca .NET và {js_total}/{js_total} ca JavaScript đạt. Nội dung tập trung vào nghiệp vụ, quyền thao tác, liên kết dữ liệu, đối chiếu báo cáo với SQL và xác thực phê duyệt.')
heading('4.1 Mục tiêu và phạm vi kiểm thử')
para('Mục tiêu là kiểm tra chức năng theo các yêu cầu FR01–FR21, từ đăng nhập, quản lý danh mục, lập và duyệt yêu cầu, báo giá, đơn đặt hàng đến tiếp nhận, hóa đơn, đối chiếu, công nợ và thanh toán. Dữ liệu được kiểm tra theo cả kết quả HTTP và trạng thái thực tế trong SQL Server.')
para('Các trường hợp không hợp lệ gồm sai quyền, thiếu dữ liệu, số lượng không dương, báo giá hết hiệu lực, nhận vượt lượng đặt, hóa đơn lệch và thanh toán vượt số dư. Bổ sung xác thực bằng Windows Hello/passkey hoặc OTP email tại hai bước duyệt; không bổ sung nghiệp vụ thu mua ngoài đặc tả.')
heading('4.2 Môi trường và công cụ')
wtable(['Thành phần','Cấu hình sử dụng'],[
('Hệ điều hành','Windows; múi giờ Asia/Saigon'),('Ứng dụng','ASP.NET Core MVC; đích .NET 8; EF Core và Identity 8.0.19'),('Cơ sở dữ liệu','SQL Server LocalDB; CSDL demo ThuMuaKhachSan_KiemThu'),('Tự động hóa','xUnit; Microsoft.AspNetCore.Mvc.Testing 8.0.19; WebApplicationFactory'),('Xác thực thiết bị','Fido2.AspNet 4.0.0; thiết bị ảo dùng chữ ký ES256'),('Trình duyệt','Kiểm tra giao diện trên localhost; khung 1440 × 900 và 390 × 844'),('Email kiểm thử','Hộp thư giả trong test tự động; PickupDirectory khi thao tác giao diện'),('Bằng chứng','TRX, bảng ca kiểm thử CSV và ảnh chụp giao diện')],[4.1,12.2])
para('CSDL của test tự động mang tên ThuMua_KiemThu_Auto_ kèm GUID riêng, được migration và tạo dữ liệu trước khi chạy. Fixture chỉ xóa đúng CSDL của chính lần chạy sau khi kết thúc; CSDL demo và dữ liệu cũ của nhóm được tách riêng.')

newpage();heading('4.3 Bộ dữ liệu kiểm thử theo chức năng')
para('Bộ dữ liệu có 7 tài khoản theo vai trò, 3 bộ phận, 3 nhóm vật tư, 6 vật tư và 3 nhà cung cấp. Các email có hậu tố .test là dữ liệu giả. Ngày cần hàng, hiệu lực báo giá và hạn thanh toán được tính tương đối theo ngày tạo dữ liệu.')
wtable(['Tài khoản','Vai trò'],[(a+'@khachsan.test',b) for a,b in accounts],[7.4,8.9])
para('Các chứng từ mẫu liên kết bằng khóa ngoại. Những trường hợp nghiệp vụ chính được chuẩn bị như sau.')
wtable(['Mã mẫu','Tình huống và giá trị kiểm tra'],[(s[0],s[1]+'. '+s[2]) for s in scenarios[3:]],[5.4,10.9])
para('KT-YC-01 là bản nháp; KT-YC-02 ban đầu chờ duyệt; KT-YC-03 bị từ chối. Seeder không đặt lại các giao dịch đã thử. Khi kiểm tra giao diện, KT-YC-02 đã được duyệt bằng OTP cục bộ.')

newpage();heading('4.4 Đối chiếu yêu cầu chức năng và kiểm thử')
para('Mỗi FR được nối với chức năng triển khai và ca kiểm tra tương ứng. Một số kiểm tra chỉ xác nhận mở trang đúng quyền; chúng không đại diện cho kiểm thử đầy đủ mọi nhánh của chức năng. Chi tiết dữ liệu, bước thực hiện và mong đợi của từng ca nằm trong CaKiemThu.csv.')
wtable(['FR','Chức năng','Mã nguồn và mức kiểm tra'],[(r[0],r[1],r[3]+'. '+r[5]) for r in fr[:11]],[1.5,4.8,10.0])
para('Các nhãn use case trong báo cáo cần thống nhất khi hoàn thiện sơ đồ: UC06 đang dùng cho hai nhóm nội dung, còn phần hóa đơn được trình bày ở cả UC08 và UC13. Mã FR được dùng để giữ liên kết ổn định giữa đặc tả, hiện thực và kiểm thử.')
newpage();heading('4.4 Đối chiếu các công đoạn tiếp theo')
wtable(['FR','Chức năng','Mã nguồn và mức kiểm tra'],[(r[0],r[1],r[3]+'. '+r[5]) for r in fr[11:]],[1.5,4.8,10.0])
para('Chuỗi dữ liệu cốt lõi gồm YeuCauMua → BaoGia → DonDatHang → PhieuNhapHang và HoaDonMuaHang → KetQuaDoiChieu → CongNoPhaiTra → GiaoDichThanhToan. ChiTietPhieuNhap và ChiTietHoaDonMuaHang cùng tham chiếu ChiTietDonDatHang để kiểm tra lượng và giá trên đúng dòng đặt hàng.')
para('Bảng mới ThietBiXacThuc liên kết AspNetUsers bằng NguoiDungId và lưu khóa công khai của thiết bị. Không có bảng lưu mẫu vân tay, ảnh khuôn mặt hoặc OTP dạng rõ trong CSDL nghiệp vụ.')

newpage();heading('4.5 Các kịch bản kiểm thử tiêu biểu')
examples=[
('quy_trinh_xuyen_suot','Quy trình thu mua đầy đủ'),('goi_truc_tiep','Ngăn bỏ qua xác thực phê duyệt'),('OTP_dung_cap_nhat','Duyệt yêu cầu bằng mã email'),('passkey_chu_ky_that','Xác minh passkey bằng chữ ký hợp lệ')]
for key,title in examples:
    row=next(r for r in rows if key in r['MaKiemThu']);para(row['ID']+' '+title,'Heading 2')
    para('Dữ liệu: '+row['DuLieu']+'. Thực hiện: '+row['BuocThucHien']+'.')
    para('Mong đợi: '+row['MongDoi']+'. Kết quả thực tế: đạt toàn bộ điều kiện kiểm tra trong lần chạy TRX.')
para('Thiết bị ảo trong kiểm thử passkey tạo chữ ký ES256 và dữ liệu WebAuthn để đi qua bộ kiểm tra thật ở máy chủ. Đây là kiểm thử giao thức và chữ ký, chưa phải thao tác vân tay hoặc khuôn mặt trên cảm biến thật.')
newpage();heading('4.5 Các kịch bản kiểm tra dữ liệu không hợp lệ')
for key,title in [('chan_nhan_vuot','Nhận vượt số lượng đặt'),('hang_hong_khong','Loại hàng hỏng khi đối chiếu'),('hoa_don_lech_gia','Hóa đơn lệch đơn giá'),('thanh_toan_vuot','Thanh toán vượt công nợ')]:
    row=next(r for r in rows if key in r['MaKiemThu']);para(row['ID']+' '+title,'Heading 2')
    para('Dữ liệu: '+row['DuLieu']+'. Thực hiện: '+row['BuocThucHien']+'.')
    para('Mong đợi: '+row['MongDoi']+'. Kết quả thực tế: đạt; trạng thái và số bản ghi liên quan được kiểm tra trực tiếp trong SQL.')
para('Các ca khác kiểm tra nhập thiếu mã, mã trùng, quyền người dùng, đăng xuất, yêu cầu của người khác, lý do từ chối, nội dung thay đổi sau xác thực, hạn mã và sử dụng lại bằng chứng. Tất cả có mã nguồn thực thi trong thư mục Tests.')

newpage();heading('4.6 Tổng hợp kết quả và minh chứng')
wtable(['Nhóm kiểm tra','Số ca','Kết quả'],[('Đơn vị cho phiên xác thực',unit,'Đạt'),('Tích hợp HTTP và SQL, gồm luồng đầy đủ',total-unit,'Đạt'),('Logic trình duyệt bằng Node VM',js_total,'Đạt'),('Tổng ca tự động',total+js_total,'0 lỗi, 0 bỏ qua'),('Thao tác giao diện','7 mục','Đạt UI01–UI07')],[9.0,2.2,5.1])
para(f'Lần chạy kết thúc lúc {moment}. Kết quả lấy từ KetQuaTuDong.trx, không điền giả định theo kết quả mong đợi. Kiểm tra migration xác nhận model không có thay đổi chưa được migration. Bộ kiểm thử không đo tỷ lệ bao phủ mã nguồn hoặc khả năng chịu tải.')
pic('01_Tong_quan.jpg','Hình 4.1 Tổng quan với ảnh thật, tông màu sáng và quy trình thu mua')
para('Giao diện đã kiểm tra đăng nhập, lọc yêu cầu, menu điện thoại, báo cáo và nền sáng/tối. Ở 390 px, các trang đăng nhập, duyệt và báo cáo không tràn ngang. OTP cục bộ đã duyệt KT-YC-02; lịch sử phương thức mã email được kiểm tra lại sau khi đổi giao diện. Ảnh phòng thật lấy từ Pexels, ghi tác giả và nguồn [7], [8].')

chuong_bo_sung(ROOT,para,heading,newpage,wtable)
newpage()
heading('Tài liệu tham khảo')
for text in reftext:
    p=para(text)
    p.paragraph_format.line_spacing=1.05
    for r in p.runs:r.font.size=Pt(11)
for element in (doc.styles._element,doc.element):
    for border in list(element.iter(qn('w:pBdr'))):
        border.getparent().remove(border)
doc.save(OUT/'Chuong_4_Kiem_thu_he_thong.docx')
print(json.dumps({'dotnet':total,'passed':passed,'unit':unit,'integration':total-unit,'javascript':js_total,'catalog':len(rows),'finished':moment},ensure_ascii=False))
