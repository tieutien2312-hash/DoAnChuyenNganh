"""Build traceability and design artifacts from executed tests and SQL metadata."""
from pathlib import Path
import csv,json,html,shutil,xml.etree.ElementTree as ET

TEST_SPECS=[
('FR19_bao_cao_va_SQL','FR19','4 kỳ: tháng 1, 2, 9 và cả năm 2024; dữ liệu ngoài kỳ, nhiều trạng thái','So 10 chỉ số, nhóm chi phí/thanh toán theo tháng và nhà cung cấp với SQL thuần','Khớp từng giá trị và từng nhóm; lưu số thực tế vào DoiChieuBaoCao.json'),
('FR19_chi_tinh_hoa_don','FR19','Hóa đơn hợp lệ, chờ và sai; ngày 31/1 23:59:59 và 29/2','Tổng hợp tháng 1 và tháng 2; kiểm tra hằng số biết trước','Mỗi tháng chi phí 800.000, thanh toán 200.000; không cộng hóa đơn không hợp lệ'),
('FR19_tach_nha_cung_cap','FR19','2 nhà cung cấp trùng tên nhưng khác ID và mã','Tổng hợp tháng 1/2024 theo nhà cung cấp','Giữ 2 nhóm riêng, tổng 300.000 và 500.000'),
('FR18_FR19_cong_no_khong','FR18, FR19','Khoản nợ có hai lần trả 80.000 và 120.000; kỳ không phát sinh','Tổng hợp công nợ hiện tại; so với giá trị biết trước','Phải trả 6.100.000; đã trả 2.700.000; còn 3.400.000; quá hạn 1.800.000'),
('FR19_giao_dien_hien_dung','FR19','Tháng 1/2024 với số liệu cố định','Mở báo cáo bằng tài khoản quản lý; đọc giá trị HTML đã định dạng','6 chỉ số tiền đúng; có nhãn công nợ hiện tại và mã nhà cung cấp'),
('FR19_ngay_bien','FR19','Năm 0001, 9999, chuỗi ngày sai hoặc khoảng quá 366 ngày','GET báo cáo theo tham số ca','HTTP 200; không lỗi tràn ngày hoặc lỗi máy chủ'),
('FR03_FR19_bao_cao_chi','FR03, FR19','5 tài khoản không có quyền báo cáo','Đăng nhập và GET báo cáo','Chuyển đến từ chối truy cập'),
('DATA_CHECK','Dữ liệu, FR06','Số lượng 0 hoặc -1 trên dòng yêu cầu','Ghi trực tiếp bằng EF xuống SQL, bỏ qua controller','SQL từ chối bởi CHECK'),
('DATA_FK','Dữ liệu, FR06','Dòng yêu cầu tham chiếu vật tư không tồn tại','Ghi trực tiếp vào SQL','SQL từ chối bởi FK'),
('DATA_UNIQUE','Dữ liệu, FR06','Số yêu cầu đã tồn tại','Ghi thêm yêu cầu cùng số','SQL từ chối bởi UNIQUE'),
('DATA_RESTRICT','Dữ liệu, FR11','Yêu cầu đã có đơn đặt hàng','Thử xóa yêu cầu trong context riêng','FK chặn xóa, giữ chuỗi chứng từ'),
('DATA_TRANSACTION','Dữ liệu, FR21','Thêm yêu cầu và dòng trong transaction chưa commit','Rollback rồi đọc bằng context mới','Không lưu nửa chứng từ'),
('DATA_ROWVERSION','Dữ liệu, FR21','Hai DbContext đọc cùng phiên bản yêu cầu','Context A sửa trước; B lưu theo phiên bản cũ','B nhận DbUpdateConcurrencyException; nội dung A không bị ghi đè'),
('DATA_SCHEMA','Dữ liệu, FR11, FR16, FR21','Các bảng sau migration thực tế','Đọc sys.columns, indexes, foreign_keys, check_constraints','Có FK chuỗi nghiệp vụ, UNIQUE công nợ/hóa đơn và CHECK thanh toán; xuất schema thật'),
('DATA_SCRIPT','Dữ liệu','CSDL mới ThuMua_KiemThu_Script_<guid>','Chạy sql/TaoCoSoDuLieu.sql hai lần trên CSDL riêng','Đủ migration và FK thiết bị; lần chạy lại không nhân đôi schema'),
('MOBILE_PASSKEY_HTTPS','FR08, FR12','HTTPS RP thu-mua.example.test, Android UA, chữ ký ES256 và UV=true','Đăng ký rồi xác minh và duyệt qua HTTP TestServer','Passkey được lưu, chứng từ đã duyệt; đây là thiết bị ảo, chưa phải cảm biến thật'),
('MOBILE_PASSKEY_chan','FR08, FR12','Credential đăng ký có RP hash của tên miền khác','Gửi hoàn tất đăng ký thiết bị với RP hash sai','HTTP 400; không đăng ký credential sai RP'),
('MOBILE_OTP','FR08, FR12','Origin HTTP LAN giả lập; mã từ hộp thư fixture','Gửi và xác minh OTP qua đường dẫn tương đối rồi duyệt','Duyệt đúng phiên trên host LAN mô phỏng; không phải SMTP thật'),
('MOBILE_bang_chung','FR08, FR12','Hai phiên trình duyệt cùng tài khoản','Phiên A xác minh; phiên B sử dụng bằng chứng A','Bị chặn, chứng từ vẫn chờ duyệt')]

def them_ca_js(root,rows):
    cases=ET.parse(root/'TestResults'/'TrinhDuyet.xml').getroot().findall('.//testcase')
    if not cases or any(c.find('failure') is not None or c.find('error') is not None or c.find('skipped') is not None for c in cases):
        raise RuntimeError('Kiểm thử JavaScript chưa hoàn tất đạt.')
    expected=[
        ('HTTPS','HTTPS, WebAuthn có nhưng không có Windows Hello','Khởi tạo approval.js trong VM mô phỏng DOM và capability','Nút passkey còn khả dụng; hướng dẫn dùng thiết bị khác'),
        ('HTTP LAN','HTTP LAN không có secure context','Khởi tạo script với hostname LAN','Passkey bị khóa và giải thích HTTPS; OTP vẫn khả dụng'),
        ('Trình duyệt thiếu','Không có PublicKeyCredential','Khởi tạo script thiếu WebAuthn','Không gọi xác thực hoặc tự duyệt'),
        ('Đăng ký','Trang /XacNhan/1; mật khẩu web; transport hybrid','Bấm đăng ký với response mô phỏng và đọc request','Endpoint đúng gốc controller, token CSRF đúng, giữ hybrid và xóa ô mật khẩu'),
        ('Hủy hộp thoại','navigator.credentials.get ném NotAllowedError','Bấm xác thực và mô phỏng người dùng hủy','Không gọi endpoint hoàn tất; không duyệt')]
    for i,c in enumerate(cases,1):
        name=c.attrib['name'];_,data,steps,result=next(s for s in expected if name.startswith(s[0]))
        rows.append({'ID':f'JS{i:02}','FR':'FR08, FR12','Loai':'Logic trình duyệt mô phỏng','DuLieu':data,'BuocThucHien':steps,'MongDoi':result,'ThucTe':'Đạt assertions trong Node VM; không phải thử trên phần cứng thật.','KetQua':'Đạt','ThoiLuong':c.attrib.get('time',''),'MaKiemThu':name})
    return len(cases)

RULES=[
('BR01','Chỉ vai trò được cấp mới thực hiện nghiệp vụ; quản trị không duyệt thay','FR03, FR08, FR12, FR19','Must','Authorize trên controller/action; kiểm tra trạng thái tài khoản','nhan_vien_khong_mo|admin_khong_thay|bao_cao_chi_cho_dung_vai_tro'),
('BR02','Chỉ người tạo được sửa yêu cầu nháp, gửi/hủy theo trạng thái hợp lệ','FR06, FR07','Must','YeuCauMuaController; NguoiTaoId; TrangThai','nhan_vien_chi_xem|huy_yeu_cau_nhap|quy_trinh_xuyen_suot'),
('BR03','Chỉ chứng từ chờ duyệt được phê duyệt; từ chối cần lý do','FR08, FR12','Must','PheDuyetYeuCau/PheDuyetDonHang; lịch sử và rowversion','tu_choi_can_ly_do|quy_trinh_xuyen_suot'),
('BR04','Bằng chứng xác thực gắn tài khoản, phiên, chứng từ và nội dung; có hạn, dùng một lần','FR08, FR12','Must','ChungTuXacThucService, PhienXacThucStore; hash nội dung','goi_truc_tiep|ma_khong_dung_cho|chung_tu_thay_doi|duyet_dong_thoi|phien_thiet_bi_khac'),
('BR05','Báo giá được chọn phải còn hạn, đúng yêu cầu và từ nhà cung cấp hoạt động','FR09, FR10, FR11','Must','BaoGiaController, DonDatHangController; FK và UNIQUE có điều kiện','bao_gia_het_han|so_sanh_hien_gia|quy_trinh_xuyen_suot'),
('BR06','Mỗi yêu cầu tối đa một đơn; đơn được tạo từ yêu cầu đã duyệt','FR11','Must','UNIQUE DonDatHang.YeuCauMuaId; DonDatHangController','yeu_cau_chua_duyet|quy_trinh_xuyen_suot|luoc_do_SQL'),
('BR07','Nhận nhiều đợt; tổng thực nhận không vượt lượng đặt, hỏng không vượt thực nhận','FR13','Must','NhapHangController; CHECK ChiTietPhieuNhap; transaction','chan_nhan_vuot|hang_hong_khong|quy_trinh_xuyen_suot'),
('BR08','Chỉ lượng nhận đạt chất lượng còn khả dụng được đối chiếu hóa đơn','FR13, FR15','Must','DoiChieuChungTuController; SoLuongThucNhan trừ SoLuongHong và lượng đã lập hóa đơn hợp lệ','hang_hong_khong|hoa_don_lech_gia|quy_trinh_xuyen_suot'),
('BR09','Chỉ hóa đơn khớp mới tạo công nợ; một hóa đơn tối đa một công nợ','FR15, FR16','Must','UNIQUE CongNoPhaiTra.HoaDonMuaHangId; transaction đối chiếu','hoa_don_lech_gia|hang_hong_khong|quy_trinh_xuyen_suot|luoc_do_SQL'),
('BR10','Thanh toán dương, chia nhiều lần và không vượt số dư','FR17, FR18','Must','ThanhToanController; CHECK SoTien; cộng SUM giao dịch trong transaction','thanh_toan_vuot|quy_trinh_xuyen_suot|cong_no_khong_nhan_doi'),
('BR11','Giữ liên kết và lịch sử; lỗi giao dịch không lưu một phần; cập nhật cũ không ghi đè','FR07, FR21','Must','FK Restrict, transaction, rowversion và các bảng lịch sử','SQL_chan|rollback_khong|ROWVERSION|RESTRICT|OTP_dung_cap_nhat'),
('BR12','Báo cáo chỉ cộng hóa đơn hợp lệ trong kỳ; phân biệt nhà cung cấp bằng ID/mã','FR19','Must','BaoCaoService; sql/DoiChieuBaoCao.sql','bao_cao_va_SQL|chi_tinh_hoa_don|tach_nha_cung_cap|giao_dien_hien_dung'),
('BR13','Công nợ là số dư hiện tại mọi kỳ; ngày lọc áp dụng phát sinh chứng từ','FR18, FR19','Must','Nhãn phạm vi trên báo cáo; tổng giao dịch trước khi tổng hợp nợ','cong_no_khong_nhan_doi|bao_cao_va_SQL|giao_dien_hien_dung'),
('NFR01','Phân quyền và chống CSRF phải thực hiện ở máy chủ','FR03, FR08, FR12, FR19','Must','ASP.NET Core Identity/Authorize và antiforgery','nhan_vien_khong_mo|thieu_antiforgery|bao_cao_chi_cho_dung_vai_tro'),
('NFR02','Dữ liệu có PK/FK/UNIQUE/CHECK, migration và script có thể chạy lại','Dữ liệu','Must','QuanLyThuMuaDbContext; migration; sql/TaoCoSoDuLieu.sql','DATA_'),
('NFR03','Xác thực yêu cầu user verification; kiểm tra RP/origin/challenge/chữ ký','FR08, FR12','Must','IFido2; cho phép platform/cross-device; không lưu mẫu sinh trắc','passkey_|MOBILE_PASSKEY|thiết bị khác|transport hybrid'),
('NFR04','Hoạt động trên trình duyệt điện thoại, xử lý hủy và thiếu hỗ trợ rõ ràng','FR08, FR12','Must','Responsive CSS; endpoint theo origin hiện tại; hướng dẫn HTTPS','MOBILE_|HTTP LAN|Hủy hộp thoại|Trình duyệt thiếu'),
('NFR05','Có thông báo lỗi, tìm kiếm và dữ liệu demo theo vai trò','FR01, FR04, FR05, FR20','Should','Razor validation; lọc; DuLieuKiemThu; hướng dẫn chạy','bo_trong_|loc_yeu_cau|mat_khau_sai|chay_lai_khong_nhan_doi'),
('NFR06','Đánh giá khả năng sử dụng với người dùng và đo thời gian thực hiện tác vụ','Giá trị sử dụng','Should','Biểu mẫu thử nghiệm người dùng; chưa có kết quả người dùng thật',''),
]

def xuat(root,rows,fr,date,total,unit,js_total,page,table,nav):
    out=root/'docs'; design=out/'ThietKe';design.mkdir(exist_ok=True);evid=out/'MinhChung'
    for source,dest in [('LuocDoSQL.json',design/'LuocDoSQL.json'),('DoiChieuBaoCao.json',evid/'DoiChieuBaoCao.json'),('TrinhDuyet.xml',evid/'TrinhDuyet.xml')]:
        shutil.copy2(root/'TestResults'/source,dest)
    schema=json.loads((design/'LuocDoSQL.json').read_text('utf-8-sig'))
    trace=[]
    for code,text,functions,priority,where,patterns in RULES:
        keys=patterns.split('|') if patterns else []
        tests=[r['ID'] for r in rows if any(k.lower() in r['MaKiemThu'].lower() for k in keys)]
        trace.append((code,text,functions,priority,where,', '.join(tests),'Có ca tự động đã chạy' if tests else 'Cần người dùng thử và ghi nhận'))
    with (out/'MaTranYeuCauQuyTacKiemThu.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.writer(f);w.writerow(['Ma','QuyTacHoacTieuChiNghiemThu','FR','UuTien','HienThuc','CaKiemThu','TrangThai']);w.writerows(trace)
    foreign=schema['KhoaNgoai']; indexes=schema['ChiMuc'];primary={}
    for index in indexes:
        if index['KhoaChinh']:primary.setdefault(index['Bang'],[]).append(index['Cot'])
    def one_child(fk):
        unique=[i for i in indexes if i['Bang']==fk['BangCon'] and i['DuyNhat'] and not i['DieuKien']]
        groups={}
        for i in unique:groups.setdefault(i['ChiMuc'],[]).append(i['Cot'])
        return any(cols==[fk['CotCon']] for cols in groups.values())
    erd=['erDiagram']
    for fk in foreign:
        one=one_child(fk)
        line='--' if fk['CotCon'] in primary[fk['BangCon']] else '..'
        erd.append(f"  {fk['BangCha']} {'|o' if fk['ChoNull'] else '||'}{line}{'o|' if one else 'o{'} {fk['BangCon']} : {fk['CotCon']}")
    (out/'LienKetBangThucTe.mmd').write_text('\n'.join(erd)+'\n',encoding='utf-8')
    ie=['@startuml','!pragma layout smetana','hide circle','skinparam linetype ortho','skinparam monochrome true','left to right direction']
    for name in sorted(primary):
        ie.append('entity '+name+' {')
        wanted=set(primary[name])|{k['CotCon'] for k in foreign if k['BangCon']==name}
        for c in schema['Cot']:
            if c['Bang']==name and c['Cot'] in wanted:
                key='PK' if c['Cot'] in primary[name] else 'FK'
                ie.append('  '+('' if c['ChoNull'] else '* ')+c['Cot']+' : '+c['Kieu']+' <<'+key+'>>')
        ie.append('}')
    for fk in foreign:
        line='--' if fk['CotCon'] in primary[fk['BangCon']] else '..'
        ie.append(f"{fk['BangCha']} {'|o' if fk['ChoNull'] else '||'}{line}{'o|' if one_child(fk) else 'o{'} {fk['BangCon']} : {fk['CotCon']}")
    ie+=['note "Only PK/FK columns are shown. Full columns and constraints: TuDienDuLieu.html / LuocDoSQL.json.\\nCardinality comes from physical SQL constraints, not minimum lines required by business validation." as N','@enduml']
    (design/'ERDTrienKhai.puml').write_text('\n'.join(ie),encoding='utf-8')
    # Entity class diagram uses actual SQL scalar properties and FK multiplicity.
    domain=[n for n in sorted(primary) if not n.startswith('AspNet')]+['AspNetUsers']
    alias=lambda n:'NguoiDung' if n=='AspNetUsers' else n
    uml=['@startuml','hide methods','skinparam classAttributeIconSize 0','skinparam monochrome true','left to right direction']
    for name in domain:
        uml.append('class '+alias(name)+' {')
        for c in schema['Cot']:
            if c['Bang']!=name:continue
            marker=' <<PK>>' if c['Cot'] in primary.get(name,[]) else ' <<FK>>' if any(k['BangCon']==name and k['CotCon']==c['Cot'] for k in foreign) else ''
            uml.append('  +'+c['Cot']+' : '+c['Kieu']+('?' if c['ChoNull'] else '')+marker)
        uml.append('}')
    for fk in foreign:
        if fk['BangCon'] in domain and fk['BangCha'] in domain:uml.append(f'{alias(fk["BangCha"])} "{("0..1" if fk["ChoNull"] else "1")}" -- "{("0..1" if one_child(fk) else "0..*")}" {alias(fk["BangCon"])} : {fk["CotCon"]}')
    uml+=['note "NguoiDung maps to AspNetUsers. FK multiplicities are from SQL.\\nActor IDs without physical FK are described separately in the data dictionary." as N','@enduml']
    (design/'SoDoLopMien.puml').write_text('\n'.join(uml),encoding='utf-8')
    usecase=r'''@startuml
left to right direction
actor "Nhân viên bộ phận" as NV
actor "Người phê duyệt" as PD
actor "Nhân viên thu mua" as TM
actor "Nhân viên kho" as KHO
actor "Kế toán" as KT
actor "Quản lý khách sạn" as QL
actor "Quản trị viên" as AD
rectangle "Quản lý thu mua khách sạn" {
 usecase "Lập và theo dõi yêu cầu\nFR06 FR07" as YC
 usecase "Phê duyệt yêu cầu\nFR08" as DYC
 usecase "Từ chối yêu cầu hoặc đơn\nFR08 FR12" as TC
 usecase "Xác thực bằng passkey hoặc OTP" as MFA
 usecase "Quản lý vật tư và nhóm\nFR04" as DM
 usecase "Quản lý nhà cung cấp\nFR05" as NCC
 usecase "Ghi nhận so sánh và chọn báo giá\nFR09 FR10" as BG
 usecase "Lập đơn đặt hàng\nFR11" as DH
 usecase "Phê duyệt đơn\nFR12" as DDH
 usecase "Tiếp nhận vật tư\nFR13" as NH
 usecase "Hóa đơn và đối chiếu\nFR14 FR15 FR16" as HD
 usecase "Công nợ và thanh toán\nFR17 FR18" as TT
 usecase "Báo cáo thống kê\nFR19" as BC
 usecase "Tài khoản và bộ phận\nFR03" as USER
 usecase "Tra cứu theo quyền\nFR07 FR20 FR21" as VIEW
}
NV -- YC
PD -- DYC
PD -- DDH
PD -- TC
DYC ..> MFA : <<include>>
DDH ..> MFA : <<include>>
TM -- DM
AD -- DM
TM -- NCC
TM -- BG
TM -- DH
KHO -- NH
KT -- HD
KT -- TT
QL -- BC
QL -- VIEW
NV -- VIEW
PD -- VIEW
TM -- VIEW
KHO -- VIEW
KT -- VIEW
AD -- BC
AD -- USER
AD -- VIEW
note bottom of VIEW : Người dùng chỉ tra cứu phạm vi được cấp.\nQuản trị không tự có quyền thao tác nghiệp vụ khác.
note bottom of MFA : Từ chối cần lý do; nhánh từ chối không yêu cầu MFA.\nTất cả chức năng nội bộ yêu cầu đăng nhập FR01 FR02.
@enduml
'''
    (design/'UseCaseTheoVaiTro.puml').write_text(usecase,encoding='utf-8')
    sequence=r'''@startuml
actor "Người phê duyệt" as U
participant "Trình duyệt" as B
participant "XacThucPheDuyetController" as C
participant "Thiết bị / điện thoại" as D
participant "IFido2 / SMTP" as F
participant "PhienXacThucStore" as S
participant "Controller phê duyệt" as P
database "SQL Server" as DB
U -> B : Kiểm tra và duyệt chứng từ
B -> C : GET XacNhan (loai, id)
C -> DB : Đọc trạng thái và nội dung
C --> B : Tóm tắt chứng từ
alt Passkey
 B -> C : POST TuyChonPasskey
 C -> S : Lưu challenge gắn tài khoản/phiên/nội dung
 C --> B : AssertionOptions với UV required
 B -> D : navigator.credentials.get
 D --> B : Chữ ký sau xác minh người dùng
 B -> C : POST KiemTraPasskey
 C -> F : Kiểm tra RP origin challenge chữ ký UV counter
else Email OTP
 B -> C : POST GuiEmail
 C -> S : Lưu hash OTP thời hạn và số lần sai
 C -> F : Gửi OTP đến email của người duyệt
 U -> B : Nhập OTP
 B -> C : POST KiemTraEmail
 C -> S : Kiểm tra mã hạn số lần sai và ngữ cảnh
end
alt Xác thực hợp lệ
 C -> S : Đánh dấu bằng chứng 2 phút
 C --> B : ID bằng chứng dùng một lần
 B -> P : POST PheDuyet cùng ID và token CSRF
 P -> DB : Đọc lại chứng từ và rowversion
 P -> S : Tiêu thụ bằng chứng đúng ngữ cảnh
 group Transaction
 P -> DB : Cập nhật trạng thái và ghi lịch sử
 end
 P --> B : Kết quả phê duyệt
else Sai / hủy / hết hạn / nội dung đổi
 C --> B : Thông báo không phê duyệt
end
@enduml
'''
    (design/'SequenceXacThucPheDuyet.puml').write_text(sequence,encoding='utf-8')
    activity=r'''@startuml
title Luồng trình diễn nhận đủ rồi lập hóa đơn
start
:Nhân viên lập yêu cầu nháp;
:Kiểm tra bộ phận vật tư số lượng;
:Gửi phê duyệt;
if (Người duyệt chấp thuận?) then (Có)
 :Xác thực passkey hoặc OTP;
 if (Xác thực đúng chứng từ và còn hiệu lực?) then (Có)
  :Cập nhật đã duyệt và lịch sử;
 else (Không)
  :Giữ chờ duyệt và thông báo;
  stop
 endif
else (Không)
 :Nhập lý do và ghi từ chối;
 stop
endif
:Thu mua nhập so sánh chọn báo giá còn hiệu lực;
:Lập đơn từ báo giá đã chọn;
:Người duyệt kiểm tra đơn;
if (Chấp thuận đơn?) then (Có)
 :Xác thực phê duyệt đơn;
 if (Xác thực thành công?) then (Có)
  :Cập nhật duyệt đơn và lịch sử;
 else (Không)
  :Giữ chờ duyệt và thông báo;
  stop
 endif
else (Không)
 :Nhập lý do và ghi từ chối đơn;
 stop
endif
repeat
 :Kho ghi nhận thực nhận và hàng hỏng;
repeat while (Chưa đủ lượng giao?) is (Có)
note right: Đây là một luồng chính.\nHệ thống cũng cho lập hóa đơn\ncho lượng nhận đạt của từng đợt.
:Kế toán ghi hóa đơn;
:Đối chiếu đơn hàng hàng đạt và hóa đơn;
if (Khớp?) then (Có)
 :Tạo công nợ duy nhất;
 repeat
  :Ghi thanh toán không vượt số dư;
 repeat while (Còn nợ?) is (Có)
 :Xem báo cáo và lịch sử;
else (Không)
 :Không xác nhận công nợ;
endif
stop
@enduml
'''
    (design/'ActivityThuMua.puml').write_text(activity,encoding='utf-8')
    # A readable overview is available without a diagram rendering service.
    labels=[('Yêu cầu mua','YeuCauMua',20,25),('Báo giá','BaoGia',285,25),('Đơn đặt hàng','DonDatHang',550,25),('Nhập hàng','PhieuNhapHang',815,25),('Hóa đơn','HoaDonMuaHang',550,185),('Đối chiếu','KetQuaDoiChieu',815,185),('Công nợ','CongNoPhaiTra',815,345),('Thanh toán','GiaoDichThanhToan',550,345)]
    svg=['<svg xmlns="http://www.w3.org/2000/svg" width="1100" height="500" viewBox="0 0 1100 500"><rect width="1100" height="500" fill="#f7f9f4"/><defs><marker id="a" markerWidth="8" markerHeight="8" refX="6" refY="3" orient="auto"><path d="M0 0 L6 3 L0 6" fill="#76886b"/></marker></defs>']
    for path in ['M255 72 H280','M520 72 H545','M785 72 H810','M667 120 V180','M785 232 H810','M932 120 V180','M932 280 V340','M815 392 H790']:
        svg.append(f'<path d="{path}" stroke="#76886b" fill="none" marker-end="url(#a)"/>')
    for label,name,x,y in labels:
        svg.append(f'<rect x="{x}" y="{y}" width="235" height="95" rx="10" fill="#fff" stroke="#d8e2ce"/><text x="{x+18}" y="{y+33}" font-family="Arial,sans-serif" font-size="16" fill="#36543a">{html.escape(label)}</text><text x="{x+18}" y="{y+62}" font-family="Arial,sans-serif" font-size="12" fill="#71816a">{name}</text>')
    svg.append('<text x="28" y="475" font-family="Arial,sans-serif" font-size="13" fill="#6a7861">Sơ lược nghiệp vụ. Dòng nhập và dòng hóa đơn cùng tham chiếu ChiTietDonDatHang. Xem ERD để biết FK đầy đủ.</text></svg>')
    (design/'ChuoiChungTu.svg').write_text(''.join(svg),encoding='utf-8')
    criteria=[
        ('Bước 1–2 Bài toán và khảo sát','Đã có phạm vi thu mua trong báo cáo Tuần 6; bộ dữ liệu là mô phỏng.','Nhóm xác nhận nguồn khảo sát, AS-IS/TO-BE và các giả định; không trình bày như chính sách doanh nghiệp đã đo.'),
        ('Bước 3 Yêu cầu và tiêu chí nghiệm thu','Ma trận FR, BR, NFR, ưu tiên và mã ca kiểm thử.','MaTranYeuCauQuyTacKiemThu.csv; bảng quy tắc bên dưới.'),
        ('Bước 4 Dữ liệu và ràng buộc','Schema xuất từ sys.*; PK/FK/UNIQUE/CHECK; script tạo mới được thử chạy 2 lần.','ThietKe/LuocDoSQL.json; sql/TaoCoSoDuLieu.sql; ToanVenDuLieuTests.'),
        ('Bước 5 Mô hình thống nhất','ERD theo FK thật; sơ đồ lớp miền, use case vai trò, activity và sequence duyệt.','Nguồn sơ đồ .puml/.mmd; nhóm ghép vào báo cáo cuối và thống nhất số UC.'),
        ('Bước 6 Hệ thống hoạt động','Luồng yêu cầu đến thanh toán; 7 vai trò; giao diện responsive và ảnh chụp thật.','QuyTrinhTests; dữ liệu demo; README; nguồn ảnh được ghi nhận.'),
        ('Bước 7 AI/BI theo phạm vi','Báo cáo theo kỳ và công nợ hiện tại đã có SQL đối chiếu.','Không coi việc dùng AI viết code là tính năng AI sản phẩm; mọi mở rộng cần phù hợp SRS đã duyệt.'),
        ('Bước 8 Kiểm thử và đánh giá',f'{total} ca .NET và {js_total} ca JavaScript đạt trong lần chạy được lưu.','Có TRX, JUnit, số liệu SQL và kịch bản demo. Cảm biến thật, khảo sát người dùng, KPI vận hành còn chờ xác minh.')]
    content=nav+'<h1>Hồ sơ đối chiếu tiêu chí và nghiệm thu</h1><p>Đối chiếu theo tài liệu “CÁC NỘI DUNG CẦN NGHIÊM TÚC BÁM SÁT”, các bước 1–8. Trạng thái dưới đây ghi đúng bằng chứng có thể kiểm tra; không quy đổi số ca đạt thành phần trăm điểm đồ án.</p>'+table(['Tiêu chí','Đã chuẩn bị','Bằng chứng hoặc việc cần xác nhận'],criteria)
    content+='<h2>Liên kết nghiệp vụ yêu cầu code và kiểm thử</h2><p>Quy tắc từ báo cáo Tuần 6 và luồng đang triển khai; các giá trị mẫu là giả định kiểm thử. Không thêm ngưỡng phê duyệt theo số tiền khi chưa có quy tắc được nhóm xác nhận. Tiêu chí nghiệm thu của mỗi dòng là thực hiện đúng mệnh đề và vượt qua các ca liên quan.</p>'+table(['Mã','Quy tắc hoặc tiêu chí','FR','Ưu tiên','Nơi thực hiện','Ca đã chạy','Trạng thái'],trace)
    content+='<h2>CSDL và sự nhất quán</h2><p><a href="../sql/TaoCoSoDuLieu.sql">Script CSDL idempotent</a> · <a href="ThietKe/LuocDoSQL.json">Schema SQL thực tế</a> · <a href="LienKetBangThucTe.mmd">ERD từ FK</a> · <a href="ThietKe/SoDoLopMien.puml">Sơ đồ lớp miền</a></p><img src="ThietKe/ChuoiChungTu.svg" alt="Các nhóm chứng từ và quan hệ của quy trình thu mua">'
    content+='<p>Ảnh trên là sơ lược các nhóm chứng từ: nhập hàng và hóa đơn đều liên kết đơn hàng; KetQuaDoiChieu trỏ hóa đơn. Quan hệ vật lý chính xác nằm trong ERD/schema kèm theo, không suy ra quan hệ từ vị trí các ô.</p>'
    content+='<h2>Phụ thuộc hàm và chuẩn hóa</h2><ul><li>Danh mục: ID và mã duy nhất xác định tên, thuộc tính. Tên nhóm, tên nhà cung cấp không phải khóa; nhà cung cấp trùng tên vẫn được tổng hợp riêng theo ID/mã.</li><li>Chi tiết yêu cầu/báo giá/đơn có khóa ID và khóa duy nhất ghép chứng từ–vật tư. Số lượng và đơn giá thuộc dòng, không chép các thuộc tính danh mục vào mỗi dòng.</li><li>Chi tiết nhập và hóa đơn tham chiếu dòng đặt hàng; không lưu lại VatTuId độc lập ở hai bảng này, tránh lệch vật tư so với đơn.</li><li>Identity tách người dùng, vai trò và bảng nối nhiều–nhiều. Công nợ có HoaDonMuaHangId duy nhất; các lần thanh toán tách riêng và tổng đã trả được truy vấn từ giao dịch.</li><li>Phải giải thích rõ dữ liệu trên chứng từ: TongTien được lưu và kiểm tra với chi tiết; NhaCungCapId trên hóa đơn/công nợ được sao chép và kiểm tra với chứng từ nguồn. Đây là các điểm dư thừa có kiểm soát cần nêu trong thiết kế. Có PK/FK không tự chứng minh toàn bộ lược đồ đạt 3NF; nhóm phải thống nhất phụ thuộc hàm và vai trò dữ liệu chứng từ trong bản phân tích cuối.</li><li>Các ID người thực hiện của những bảng nghiệp vụ gốc chưa có FK vật lý đến AspNetUsers. Schema xuất thật không vẽ các cạnh này như FK; luồng phần mềm lấy người thao tác từ phiên đăng nhập. ThietBiXacThuc có FK vật lý đến AspNetUsers.</li></ul>'
    content+='<h2>Mô hình để ghép vào báo cáo</h2><p>Ảnh SVG có thể mở và phóng to; nguồn PlantUML dùng để sửa khi mô hình thay đổi.</p><ul>'+''.join(f'<li><a href="ThietKe/{name}.svg">{label} (SVG)</a> · <a href="ThietKe/{name}.puml">nguồn</a></li>' for name,label in [('ERDTrienKhai','ERD triển khai'),('SoDoLopMien','Lớp dữ liệu miền'),('UseCaseTheoVaiTro','Use case theo quyền'),('ActivityThuMua','Activity luồng chính'),('SequenceXacThucPheDuyet','Sequence xác thực phê duyệt')])+'</ul><p>Kiến trúc: Razor + JavaScript → MVC controller → dịch vụ nghiệp vụ/Identity/Fido2 → EF Core → SQL Server. SMTP và bộ xác thực thiết bị là các thành phần bên ngoài; bằng chứng tạm lưu bộ nhớ tiến trình.</p>'
    content+='<h2>KPI dùng để giải thích báo cáo</h2><p><a href="DOI_CHIEU_BAO_CAO_SQL.html">Số liệu ứng dụng và SQL đã đối chiếu</a></p>'+table(['Chỉ số','Định nghĩa','Phạm vi'],[
        ('Chi phí mua hợp lệ','SUM(HoaDonMuaHang.TongTien) với TrangThai=HopLe','Theo ngày hóa đơn trong kỳ'),('Thanh toán','SUM(GiaoDichThanhToan.SoTien)','Theo ngày thanh toán trong kỳ'),('Còn nợ','Tổng max(PhảiTrả − SUM(ĐãTrả), 0) theo từng khoản','Hiện tại, tất cả kỳ'),('Quá hạn','Còn nợ và hạn thanh toán trước ngày hiện tại','Hiện tại; đến hạn hôm nay chưa bị tính quá hạn'),('Chờ đối chiếu','Chỉ trạng thái ChoDoiChieu','Hiện tại; không cộng KhongHopLe vào số chờ'),('Tỷ lệ đúng nghiệp vụ trong test','Số ca đạt / số ca đã thực thi','Chỉ bộ ca và dữ liệu kiểm thử; không đại diện hiệu quả tại doanh nghiệp')])
    content+='<h2>Kịch bản demo liên thông</h2><ol><li>Nhân viên tạo yêu cầu 2 đơn vị; thử nhập 0 để thấy lỗi, rồi gửi duyệt.</li><li>Người duyệt xem đúng nội dung, đăng ký passkey nếu cần, xác thực rồi duyệt. Thử dùng bằng chứng cho chứng từ khác phải bị chặn.</li><li>Thu mua nhập báo giá, ghi lý do chọn và lập đơn; người duyệt xác thực duyệt đơn.</li><li>Kho nhận 1 rồi 1; kiểm tra giao một phần sang giao đủ. Thử vượt lượng đặt.</li><li>Kế toán lập hóa đơn 2 × 100.000; đối chiếu và tạo công nợ 200.000.</li><li>Trả hai lần 100.000; xem số dư về 0 và lịch sử. Thử trả vượt số dư.</li><li>Quản lý xem báo cáo; đối chiếu bằng sql/DoiChieuBaoCao.sql ở cùng khoảng ngày và cùng CSDL.</li></ol><p>Chạy demo trên CSDL kiểm thử riêng. Seeder giữ giao dịch đã thực hiện; các lần chạy tự động luôn tạo CSDL mới.</p>'
    content+='<h2>Nghiệm thu người dùng và thiết bị thật</h2><p><a href="PhieuThuNghiemNguoiDung.csv">Phiếu thử nghiệm trống</a> dành cho người dùng thực hiện và ghi thời gian/lỗi/nhận xét. Các dòng chưa đo để trống; không điền mức giảm thời gian hoặc tỷ lệ hài lòng giả định.</p><p><a href="HUONG_DAN_SINH_TRAC_DIEN_THOAI.html">Hướng dẫn passkey trên điện thoại</a>. Chữ ký đã kiểm tra bằng thiết bị ảo; kết quả đó không thay việc xác nhận cảm biến thật và trình duyệt trên máy người dùng.</p>'
    (out/'HO_SO_NGHIEM_THU.html').write_text(page('Hồ sơ đối chiếu tiêu chí và nghiệm thu',content),encoding='utf-8')
    tasks=[('ND01','Nhân viên','Lập và gửi một yêu cầu hợp lệ'),('ND02','Người duyệt','Đăng ký và xác thực passkey bằng điện thoại trên HTTPS'),('ND03','Thu mua','So sánh báo giá và lập đơn'),('ND04','Kho','Nhận hai đợt và ghi hàng hỏng'),('ND05','Kế toán','Đối chiếu và trả hai lần'),('ND06','Quản lý','Tìm báo cáo và giải thích số dư công nợ')]
    if not (out/'PhieuThuNghiemNguoiDung.csv').exists():
        with (out/'PhieuThuNghiemNguoiDung.csv').open('w',encoding='utf-8-sig',newline='') as f:
            w=csv.writer(f);w.writerow(['Ma','VaiTro','TacVu','MaNguoiThu','ThietBiTrinhDuyet','NgayThu','BatDau','KetThuc','ThoiGianGiay','ThanhCong','LoiGapPhai','NhanXet','NguoiXacNhan']);w.writerows([(*t,*(['']*10)) for t in tasks])
    phone=nav+'<h1>Xác thực vân tay và khuôn mặt trên điện thoại</h1><p>Phương thức chính được tích hợp là WebAuthn/passkey với UserVerification=required. Điện thoại có thể dùng vân tay hoặc Face ID; hệ điều hành có thể yêu cầu mã mở khóa. Website không thể bảo đảm mọi lần đều dùng riêng sinh trắc và không thu mẫu sinh trắc.</p>'
    phone+='<h2>Đăng ký và phê duyệt</h2><ol><li>Mở website qua tên miền HTTPS hợp lệ trong Chrome/Edge/Safari có hỗ trợ passkey. Điện thoại cần có phương thức khóa màn hình và nhà cung cấp passkey đã thiết lập.</li><li>Đăng nhập tài khoản người duyệt, chọn chứng từ chờ xử lý và bấm Kiểm tra &amp; duyệt.</li><li>Mở Đăng ký thiết bị. Nhập mật khẩu tài khoản web, không phải mật khẩu laptop. Với tài khoản demo, dùng mật khẩu ghi trong hướng dẫn dữ liệu kiểm thử.</li><li>Trình duyệt mở hộp thoại thiết bị. Chọn tạo passkey trên điện thoại hiện tại, hoặc điện thoại/thiết bị khác nếu trình duyệt cung cấp. Lựa chọn quét QR do trình duyệt và nhà cung cấp passkey hiển thị.</li><li>Sau đăng ký, bấm Vân tay / Face ID / Passkey; hoàn thành xác minh trên thiết bị. Chỉ khi máy chủ xác minh hợp lệ, hệ thống mới cập nhật trạng thái và lịch sử.</li><li>Hủy hộp thoại hoặc dùng sai thiết bị không được duyệt. Ghi lại thiết bị, trình duyệt, kết quả trong phiếu nghiệm thu.</li></ol>'
    phone+='<h2>Máy tính chưa có Windows Hello</h2><p>Giao diện không còn vô hiệu hóa toàn bộ passkey chỉ vì thiếu bộ xác thực nền tảng. Trên trình duyệt hỗ trợ, có thể dùng passkey từ điện thoại/khóa bảo mật. Nếu mọi thiết bị đều chưa có phương thức mở khóa hoặc chưa có trình cung cấp passkey, cần người dùng thiết lập trước trên thiết bị.</p>'
    phone+='<h2>Chạy local và HTTPS</h2><p>localhost trên điện thoại là chính điện thoại, không phải laptop. Profile <code>dien-thoai-giao-dien</code> mở trên IP của máy tính trong cùng Wi-Fi để thử giao diện/OTP. HTTP LAN không phải môi trường để thử sinh trắc.</p><pre>dotnet run --launch-profile dien-thoai-giao-dien</pre><p>Mở http://&lt;IP-máy-tính&gt;:5176 trên điện thoại. Không tự mở firewall hoặc tạo tunnel công khai. Muốn thử passkey trên điện thoại, dùng hosting/tên miền HTTPS được cấu hình đúng. Chứng chỉ tự ký localhost không tự được điện thoại tin cậy.</p>'
    phone+='<p>File <code>appsettings.Production.example.json</code> mô tả cấu hình mẫu. Passkey:Domain là tên miền, không gồm scheme hoặc cổng; Passkey:Origins là địa chỉ HTTPS đầy đủ. Thay chỗ giữ chỗ và cấp cấu hình riêng trên máy chủ. Credential gắn với RP/domain; passkey đăng ký cho localhost không mặc nhiên dùng được ở tên miền mới.</p>'
    phone+='<h2>Trạng thái đã kiểm tra</h2><p>Đã có kiểm thử chữ ký ES256 trên HTTPS/domain riêng mô phỏng, chặn RP hash sai, bằng chứng khác phiên và logic trình duyệt khi không có Windows Hello. Các kiểm thử này dùng thiết bị ảo/capability mô phỏng. Chưa có biên bản xác nhận bằng cảm biến thật của điện thoại người dùng.</p><p>OTP email là phương án dự phòng. PickupDirectory chỉ lưu thư cục bộ; muốn Gmail thật cần SMTP và email thật của người duyệt.</p>'
    phone+='<h2>Tài liệu chính thức</h2><p><a href="https://developers.google.com/identity/passkeys/supported-environments">Google về môi trường và xác thực chéo thiết bị</a> · <a href="https://developer.mozilla.org/en-US/docs/Web/API/PublicKeyCredentialCreationOptions">MDN về tạo passkey và HTTPS</a></p>'
    (out/'HUONG_DAN_SINH_TRAC_DIEN_THOAI.html').write_text(page('Sinh trắc và điện thoại',phone),encoding='utf-8')
    dictionary=[]
    for name in sorted(primary):
        dictionary.append((name,', '.join(primary[name]),'; '.join(f"{k['CotCon']} → {k['BangCha']}.{k['CotCha']}" for k in foreign if k['BangCon']==name)))
    (design/'TuDienDuLieu.html').write_text(page('Từ điển dữ liệu',nav.replace('href="','href="../')+'<h1>Từ điển dữ liệu từ SQL thực tế</h1><p>Độ dài là số byte sys.columns.max_length; -1 là kiểu MAX. JSON kèm theo còn có precision/scale cho số thập phân. PK ghép và chỉ mục UNIQUE xem trong LuocDoSQL.json.</p>'+table(['Bảng','Khóa chính','Khóa ngoại'],dictionary)+'<h2>Cột và kiểu</h2>'+table(['Bảng','Cột','Kiểu','Độ dài lưu trữ','Null'],[(c['Bang'],c['Cot'],c['Kieu'],c['DoDai'],c['ChoNull']) for c in schema['Cot']])+'<h2>CHECK</h2>'+table(['Bảng','Tên','Điều kiện'],[(c['Bang'],c['Ten'],c['DieuKien']) for c in schema['CHECK']])),encoding='utf-8')
    evidence=json.loads((evid/'DoiChieuBaoCao.json').read_text('utf-8-sig'))
    labels={'SoYeuCau':'Yêu cầu trong kỳ','SoDonDatHang':'Đơn trong kỳ','SoPhieuNhap':'Phiếu nhập trong kỳ','SoHoaDonChuaDoiChieu':'Chờ đối chiếu hiện tại','TongChiPhi':'Chi phí hợp lệ trong kỳ','TongThanhToanTrongKy':'Thanh toán trong kỳ','TongCongNo':'Phải trả hiện tại','TongDaThanhToan':'Đã trả lũy kế','TongConNo':'Còn nợ hiện tại','CongNoQuaHan':'Quá hạn hiện tại'}
    content=nav+'<h1>Đối chiếu báo cáo ứng dụng với SQL</h1><p>Số thực tế từ lần chạy tích hợp, đọc BaoCaoService và thực thi SQL độc lập trên cùng CSDL fixture. Không lấy các số này từ CSDL demo người dùng đang mở. Mỗi kỳ so đủ 10 chỉ số và các dòng nhóm tháng/nhà cung cấp; ca kiểm tra riêng còn dùng các hằng số biết trước.</p><p><a href="../sql/DoiChieuBaoCao.sql">SQL để chạy thủ công</a> · <a href="MinhChung/DoiChieuBaoCao.json">JSON thực chạy</a></p>'
    content+='<p>Thời điểm UTC: '+html.escape(evidence['ThoiDiemUtc'])+'. CSDL thử: '+html.escape(evidence['CoSoDuLieu'])+'. CSDL fixture đã được dọn sau test; muốn tái hiện, chạy lại bộ kiểm thử.</p>'
    for period in evidence['KetQua']:
        content+='<h2>'+period['TuNgay']+' đến '+period['DenNgay']+'</h2>'+table(['Chỉ số','Ứng dụng','SQL','Kết quả'],[(labels[k],format(v,',.0f').replace(',','.'),format(period['SQL'][k],',.0f').replace(',','.'),'Khớp' if v==period['SQL'][k] else 'Lệch') for k,v in period['UngDung'].items()])
        content+=f'<p>Nhóm chi phí tháng: {period["SoNhomChiPhi"]}; nhóm thanh toán tháng: {period["SoNhomThanhToan"]}; nhóm nhà cung cấp: {period["SoNhaCungCap"]}. Kết quả so từng dòng: {period["KetQua"]}.</p>'
    content+='<h2>Cách hiểu phạm vi</h2><p>Chi phí chỉ cộng hóa đơn HopLe theo ngày hóa đơn. Thanh toán theo ngày giao dịch. Công nợ và chờ đối chiếu phản ánh hiện tại ở tất cả kỳ; hóa đơn KhongHopLe không được gộp vào số chờ. Tổng thanh toán được gom theo từng khoản nợ trước khi tổng hợp để không nhân số nợ khi có nhiều giao dịch.</p>'
    (out/'DOI_CHIEU_BAO_CAO_SQL.html').write_text(page('Báo cáo đối chiếu SQL',content),encoding='utf-8')
    return trace

def chuong_bo_sung(root,para,heading,newpage,wtable):
    newpage();heading('4.7 Đối chiếu báo cáo với SQL độc lập')
    para('BaoCaoTests tạo thêm các bộ chứng từ có ngày cố định ở tháng 12/2023, tháng 1–3/2024; có hóa đơn hợp lệ, chờ và sai, nhà cung cấp trùng tên, lần trả một phần và thời điểm cuối ngày. Cùng một CSDL, BaoCaoService được so với sql/DoiChieuBaoCao.sql; ca khác kiểm tra các giá trị hằng số biết trước và số hiển thị trên HTML.')
    evidence=json.loads((root/'docs/MinhChung/DoiChieuBaoCao.json').read_text('utf-8-sig'));jan=evidence['KetQua'][0]
    metricnames=['Yêu cầu trong kỳ','Đơn đặt hàng trong kỳ','Phiếu nhập trong kỳ','Hóa đơn chờ đối chiếu hiện tại','Chi phí hợp lệ trong kỳ (đồng)','Thanh toán trong kỳ (đồng)','Phải trả hiện tại (đồng)','Đã trả lũy kế (đồng)','Còn nợ hiện tại (đồng)','Quá hạn hiện tại (đồng)']
    fmt=lambda v:format(v,',.0f').replace(',','.')
    para('Kỳ 01/01/2024–31/01/2024 có kết quả thực tế như sau. Các số công nợ bao gồm mọi kỳ của CSDL fixture, khác với số đang có trong CSDL demo.')
    wtable(['Chỉ số','Ứng dụng','SQL'],[(label,fmt(v),fmt(jan['SQL'][key])) for label,(key,v) in zip(metricnames,jan['UngDung'].items())],[8.3,4.0,4.0])
    para('Cả 10 chỉ số đều khớp. Bộ kiểm tra còn so từng dòng chi phí/thanh toán theo tháng và nhà cung cấp, không chỉ so tổng cuối cùng.')
    wtable(['Kỳ 2024','Chi phí hợp lệ','Thanh toán','Kết quả'],[(('Cả năm' if p['DenNgay']=='2024-12-31' else p['TuNgay'][5:7]),fmt(p['UngDung']['TongChiPhi']),fmt(p['UngDung']['TongThanhToanTrongKy']),p['KetQua']) for p in evidence['KetQua']],[3.0,4.5,4.5,4.3])
    para('Chi phí loại hóa đơn không hợp lệ và tính đủ cuối ngày, kể cả 29/2. Nhà cung cấp nhóm bằng ID/mã; thanh toán gom theo từng khoản trước khi tổng hợp nợ để không nhân nợ khi trả nhiều lần. Chờ đối chiếu chỉ gồm ChoDoiChieu. JSON thực chạy và HTML đối chiếu nằm trong hồ sơ kèm theo.')
    newpage();heading('4.8 Toàn vẹn dữ liệu và liên kết thiết kế')
    para('Chín ca DATA kiểm tra trực tiếp SQL và EF Core, bổ sung cho các ca từ giao diện/controller. Nhờ ghi thẳng vào SQL, các ca ràng buộc xác nhận cơ sở dữ liệu vẫn bảo vệ dữ liệu khi bỏ qua kiểm tra nhập liệu.')
    wtable(['Nhóm','Dữ liệu và cách kiểm tra','Kết quả'],[
        ('CHECK (2 ca)','Ghi số lượng 0 và -1 xuống SQL','Bị từ chối'),('FK / UNIQUE','Vật tư không tồn tại; trùng số yêu cầu','Bị từ chối'),('Restrict','Xóa yêu cầu đã có đơn hàng','Giữ liên kết'),('Transaction','Thêm đầu phiếu và dòng rồi rollback','Không lưu dở'),('Rowversion','Hai context sửa cùng một phiên bản','Chặn ghi đè cũ'),('Schema','Xuất cột, PK, FK, UNIQUE, CHECK từ sys.*','Khớp liên kết'),('Script CSDL','Tạo CSDL mới, chạy script hai lần','Đủ migration và FK')],[3.1,9.6,3.6])
    para('LuocDoSQL.json được xuất từ CSDL đã migration. LienKetBangThucTe.mmd dùng FK, khả năng null và chỉ mục duy nhất để mô tả bội số vật lý; SoDoLopMien.puml dùng cùng nguồn. Các ID người thao tác chưa có FK vật lý trong schema gốc được ghi rõ, không tự vẽ thành quan hệ FK.')
    para('UseCaseTheoVaiTro.puml, ActivityThuMua.puml và SequenceXacThucPheDuyet.puml mô tả quyền, luồng chính và xác thực. Activity minh họa đường nhận đủ rồi lập hóa đơn; phần mềm cũng hỗ trợ hóa đơn cho lượng nhận đạt từng đợt. MaTranYeuCauQuyTacKiemThu.csv nối BR01–BR13 và NFR01–NFR06 với FR, nơi thực hiện và mã ca thực chạy.')
    para('Không kết luận toàn bộ lược đồ đạt 3NF chỉ dựa vào PK/FK. Hồ sơ giải thích phụ thuộc hàm, bảng nối Identity, dòng nhập/hóa đơn tham chiếu dòng đặt hàng và các giá trị dư thừa có kiểm soát như tổng tiền/nhà cung cấp. Nhóm cần thống nhất phân tích này với ERD cuối cùng.')
    para('HO_SO_NGHIEM_THU.html đối chiếu tài liệu của thầy theo chuỗi BUSINESS → DATA → SYSTEM → INTELLIGENCE → VALUE. Bằng chứng khảo sát AS-IS/TO-BE, mục tiêu vận hành và số UC cuối cùng vẫn cần nhóm xác nhận; bộ dữ liệu demo không thay cho số liệu doanh nghiệp.')
    newpage();heading('4.9 Sinh trắc điện thoại và nghiệm thu thực tế')
    para('Passkey được tích hợp với yêu cầu xác minh người dùng; kiểm tra origin, RP, challenge, chữ ký và bộ đếm. Máy thiếu Windows Hello vẫn được chọn điện thoại hoặc thiết bị khác khi trình duyệt hỗ trợ. Vân tay, Face ID hoặc mã mở khóa do thiết bị quyết định; ứng dụng không thể bắt buộc mọi lần chỉ dùng sinh trắc [5], [6].')
    para('Bốn ca MOBILE kiểm tra HTTPS/domain riêng bằng chữ ký ES256 ảo, RP hash sai, OTP trên host LAN giả lập và chống chuyển bằng chứng sang phiên khác. Năm ca Node VM kiểm tra lựa chọn chéo thiết bị, HTTPS, thiếu WebAuthn, endpoint/CSRF và xử lý hủy. Đây chưa phải biên bản thử cảm biến điện thoại thật.')
    para('Cách thử điện thoại: bật khóa màn hình và passkey; mở tên miền HTTPS hợp lệ; đăng nhập người duyệt; mở chứng từ chờ; đăng ký thiết bị bằng mật khẩu tài khoản web; sau đó bấm “Vân tay / Face ID / Passkey” và xác minh. QR hoặc lựa chọn điện thoại khác do trình duyệt cung cấp. Passkey gắn với RP/domain; đăng ký ở localhost không mặc nhiên dùng được trên tên miền mới.')
    para('Profile dien-thoai-giao-dien dùng IP laptop trong cùng Wi-Fi để thử bố cục/OTP. HTTP LAN không đáp ứng WebAuthn; chứng chỉ tự ký localhost không tự được điện thoại tin cậy. Hướng dẫn HTTPS và cấu hình mẫu nằm trong HUONG_DAN_SINH_TRAC_DIEN_THOAI.html.')
    para('SMTP thật chưa được xác minh. PickupDirectory chỉ ghi tệp email cục bộ. Muốn nghiệm thu Gmail, cấu hình tài khoản gửi riêng trên máy, cập nhật email người duyệt, nhận thư thật, xác minh và kiểm tra lịch sử.')
    para('Phiên xác thực và giới hạn gửi mã lưu trong bộ nhớ một tiến trình. Khởi động lại làm mất phiên đang chờ; nhiều máy chủ cần kho dùng chung và tiêu thụ bằng chứng nguyên tử. Kiểm thử tải, xâm nhập độc lập, mất mạng SMTP và cảm biến thật nằm ngoài kết quả tự động này.')
    para('PhieuThuNghiemNguoiDung.csv có sáu tác vụ để ghi thời gian, lỗi và nhận xét. Các giá trị chưa đo để trống; chưa có cơ sở công bố tỷ lệ tiết kiệm thời gian hoặc mức hài lòng. Nhóm hoàn thiện bằng khảo sát thực tế, thử thiết bị thật và ghép sơ đồ thống nhất; không dùng tỷ lệ test đạt thay các bước này.')
