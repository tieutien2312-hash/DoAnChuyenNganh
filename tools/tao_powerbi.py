"""Tạo định nghĩa dự án Power BI; chỉ chứa truy vấn SELECT, không chứa bản ghi hoặc mật khẩu."""
from pathlib import Path
import json

ROOT=Path(__file__).resolve().parents[1]/'integrations'/'PowerBI'
def write(path,value):
    p=ROOT/path;p.parent.mkdir(parents=True,exist_ok=True)
    p.write_text(json.dumps(value,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
counter=0
def uid():
    global counter
    counter+=1
    return f'{counter:020x}'
def table(name,columns,query,measures):
    cols=[]
    for col,typ in columns:
        item={'name':col,'dataType':typ,'sourceColumn':col,'summarizeBy':'none'}
        if typ=='decimal':item['formatString']='#,##0.00'
        if typ=='dateTime':item['formatString']='dd/MM/yyyy'
        cols.append(item)
    return {'name':name,'columns':cols,'measures':[{'name':m,'expression':e,'formatString':'#,##0.##'} for m,e in measures],
            'partitions':[{'name':name,'mode':'import','source':{'type':'m','expression':[
                'let',f'    Source = Sql.Database(MayChu, CoSoDuLieu, [Query="{query.replace(chr(34),chr(34)*2)}", CreateNavigationProperties=false])','in','    Source']}}]}

flow="""SELECT h.Id AS Id,CAST(h.NgayHoaDon AS date) AS Ngay,DATEFROMPARTS(YEAR(h.NgayHoaDon),MONTH(h.NgayHoaDon),1) AS Thang,N'ChiPhi' AS Loai,h.TongTien AS SoTien FROM dbo.HoaDonMuaHang h WHERE h.TrangThai=N'HopLe' UNION ALL SELECT t.Id,CAST(t.NgayThanhToan AS date),DATEFROMPARTS(YEAR(t.NgayThanhToan),MONTH(t.NgayThanhToan),1),N'ThanhToan',t.SoTien FROM dbo.GiaoDichThanhToan t"""
debt="""SELECT c.Id,n.MaNhaCungCap+N' · '+n.TenNhaCungCap AS NhaCungCap,h.SoHoaDon,c.HanThanhToan AS Han,c.TongTienPhaiTra AS PhaiTra,COALESCE(t.DaTra,0) AS DaTra,c.TongTienPhaiTra-COALESCE(t.DaTra,0) AS ConNo,CASE WHEN c.HanThanhToan<CAST(GETDATE() AS date) AND c.TongTienPhaiTra>COALESCE(t.DaTra,0) THEN c.TongTienPhaiTra-COALESCE(t.DaTra,0) ELSE 0 END AS QuaHan FROM dbo.CongNoPhaiTra c JOIN dbo.HoaDonMuaHang h ON h.Id=c.HoaDonMuaHangId JOIN dbo.NhaCungCap n ON n.Id=c.NhaCungCapId LEFT JOIN (SELECT CongNoPhaiTraId,SUM(SoTien) AS DaTra FROM dbo.GiaoDichThanhToan GROUP BY CongNoPhaiTraId) t ON t.CongNoPhaiTraId=c.Id WHERE h.TrangThai=N'HopLe'"""
cost="""SELECT c.Id,CAST(h.NgayHoaDon AS date) AS Ngay,n.MaNhaCungCap+N' · '+n.TenNhaCungCap AS NhaCungCap,b.MaBoPhan+N' · '+b.TenBoPhan AS BoPhan,g.MaDanhMuc+N' · '+g.TenDanhMuc AS Nhom,CAST(ROUND(c.SoLuong*c.DonGia,2) AS decimal(18,2)) AS ThanhTien FROM dbo.ChiTietHoaDonMuaHang c JOIN dbo.HoaDonMuaHang h ON h.Id=c.HoaDonMuaHangId JOIN dbo.DonDatHang d ON d.Id=h.DonDatHangId JOIN dbo.YeuCauMua y ON y.Id=d.YeuCauMuaId JOIN dbo.BoPhan b ON b.Id=y.BoPhanId JOIN dbo.NhaCungCap n ON n.Id=h.NhaCungCapId JOIN dbo.ChiTietDonDatHang cd ON cd.Id=c.ChiTietDonDatHangId JOIN dbo.VatTu v ON v.Id=cd.VatTuId JOIN dbo.DanhMucVatTu g ON g.Id=v.DanhMucVatTuId WHERE h.TrangThai=N'HopLe'"""
receipt="""SELECT p.Id,CAST(p.NgayNhap AS date) AS Ngay,COALESCE(MAX(CASE WHEN c.SoLuongHong>0 THEN 1 ELSE 0 END),0) AS CoHangHong FROM dbo.PhieuNhapHang p LEFT JOIN dbo.ChiTietPhieuNhap c ON c.PhieuNhapHangId=p.Id GROUP BY p.Id,p.NgayNhap"""
queries={'DongTien':flow,'CongNo':debt,'ChiPhi':cost,'YeuCau':"SELECT Id,SoYeuCau AS Ma,TrangThai FROM dbo.YeuCauMua",'DonHang':"SELECT Id,SoDonDatHang AS Ma,TrangThai FROM dbo.DonDatHang",'PhieuNhan':receipt}
tables=[
table('DongTien',[('Id','int64'),('Ngay','dateTime'),('Thang','dateTime'),('Loai','string'),('SoTien','decimal')],flow,[('Chi phí hợp lệ','CALCULATE(SUM(DongTien[SoTien]), DongTien[Loai] = "ChiPhi")'),('Đã thanh toán','CALCULATE(SUM(DongTien[SoTien]), DongTien[Loai] = "ThanhToan")')]),
table('CongNo',[('Id','int64'),('NhaCungCap','string'),('SoHoaDon','string'),('Han','dateTime'),('PhaiTra','decimal'),('DaTra','decimal'),('ConNo','decimal'),('QuaHan','decimal')],debt,[('Còn nợ hiện tại','SUM(CongNo[ConNo])'),('Nợ quá hạn','SUM(CongNo[QuaHan])')]),
table('ChiPhi',[('Id','int64'),('Ngay','dateTime'),('NhaCungCap','string'),('BoPhan','string'),('Nhom','string'),('ThanhTien','decimal')],cost,[('Chi phí theo dòng','SUM(ChiPhi[ThanhTien])')]),
table('YeuCau',[('Id','int64'),('Ma','string'),('TrangThai','string')],queries['YeuCau'],[('Số yêu cầu','COUNTROWS(YeuCau)')]),
table('DonHang',[('Id','int64'),('Ma','string'),('TrangThai','string')],queries['DonHang'],[('Số đơn','COUNTROWS(DonHang)')]),
table('PhieuNhan',[('Id','int64'),('Ngay','dateTime'),('CoHangHong','int64')],receipt,[('Số phiếu nhận','COUNTROWS(PhieuNhan)'),('Phiếu có hàng hỏng','CALCULATE(COUNTROWS(PhieuNhan), PhieuNhan[CoHangHong] = 1)')])]
model={'name':'TienQuy','compatibilityLevel':1567,'model':{'culture':'vi-VN','defaultPowerBIDataSourceVersion':'powerBI_V3','expressions':[
    {'name':'MayChu','kind':'m','expression':'"localhost" meta [IsParameterQuery=true, Type="Text", IsParameterQueryRequired=true]'},
    {'name':'CoSoDuLieu','kind':'m','expression':'"ThuMuaVatTuKhachSan" meta [IsParameterQuery=true, Type="Text", IsParameterQueryRequired=true]'}], 'tables':tables}}
write(Path('TienQuy.SemanticModel/model.bim'),model)
write(Path('TienQuy.SemanticModel/definition.pbism'),{'$schema':'https://developer.microsoft.com/json-schemas/fabric/item/semanticModel/definitionProperties/1.0.0/schema.json','version':'1.0','settings':{}})
write(Path('TienQuy.pbip'),{'$schema':'https://developer.microsoft.com/json-schemas/fabric/pbip/pbipProperties/1.0.0/schema.json','version':'1.0','artifacts':[{'report':{'path':'TienQuy.Report'}}],'settings':{'enableAutoRecovery':True}})
write(Path('TienQuy.Report/definition.pbir'),{'$schema':'https://developer.microsoft.com/json-schemas/fabric/item/report/definitionProperties/2.0.0/schema.json','version':'4.0','datasetReference':{'byPath':{'path':'../TienQuy.SemanticModel'}}})
base='https://developer.microsoft.com/json-schemas/fabric/item/report/definition/'
write(Path('TienQuy.Report/definition/version.json'),{'$schema':base+'versionMetadata/1.0.0/schema.json','version':'2.0.0'})
write(Path('TienQuy.Report/definition/report.json'),{'$schema':base+'report/2.0.0/schema.json','themeCollection':{}})
def field(t,n,measure=True):return {('Measure' if measure else 'Column'):{'Expression':{'SourceRef':{'Entity':t}},'Property':n}}
def projection(t,n,measure=True):return {'field':field(t,n,measure),'queryRef':t+'.'+n,'nativeQueryRef':n}
def visual(page,title,kind,x,y,w,h,roles):
    name=uid()
    title_text="'"+title.replace("'","''")+"'"
    title_object={'properties':{'show':{'expr':{'Literal':{'Value':'true'}}},'text':{'expr':{'Literal':{'Value':title_text}}}}}
    v={'$schema':base+'visualContainer/2.0.0/schema.json','name':name,
       'position':{'x':x,'y':y,'z':y+x,'width':w,'height':h,'tabOrder':y+x},
       'visual':{'visualType':kind,'query':{'queryState':{role:{'projections':[projection(*args) for args in fields]} for role,fields in roles.items()}},
                 'drillFilterOtherVisuals':True,'visualContainerObjects':{'title':[title_object]}}}
    write(Path(f'TienQuy.Report/definition/pages/{page}/visuals/{name}/visual.json'),v)
pages=[]
for label in ['Tổng quan toàn bộ thời gian','Chi phí và công nợ hiện tại','Tiến độ yêu cầu đến nhận hàng']:
    page=uid();pages.append(page);write(Path(f'TienQuy.Report/definition/pages/{page}/page.json'),{'$schema':base+'page/2.0.0/schema.json','name':page,'displayName':label,'displayOption':'FitToPage','height':720,'width':1280})
write(Path('TienQuy.Report/definition/pages/pages.json'),{'$schema':base+'pagesMetadata/1.0.0/schema.json','pageOrder':pages,'activePageName':pages[0]})
for i,(t,m) in enumerate([('DongTien','Chi phí hợp lệ'),('DongTien','Đã thanh toán'),('CongNo','Còn nợ hiện tại')]):visual(pages[0],m+' (VND)','card',20+i*420,20,400,160,{'Values':[(t,m,True)]})
visual(pages[0],'Chi phí theo tháng hóa đơn và thanh toán theo tháng giao dịch','clusteredColumnChart',20,210,1240,480,{'Category':[('DongTien','Thang',False)],'Y':[('DongTien','Chi phí hợp lệ',True),('DongTien','Đã thanh toán',True)]})
for i,(col,title) in enumerate([('NhaCungCap','Chi phí theo nhà cung cấp'),('BoPhan','Chi phí theo bộ phận'),('Nhom','Chi phí theo nhóm vật tư')]):
    visual(pages[1],title,'clusteredBarChart',20+(i%2)*630,20+(i//2)*350,610,330,{'Category':[('ChiPhi',col,False)],'Y':[('ChiPhi','Chi phí theo dòng',True)]})
visual(pages[1],'Công nợ tại lần Refresh gần nhất','tableEx',650,370,610,330,{'Values':[('CongNo','NhaCungCap',False),('CongNo','SoHoaDon',False),('CongNo','Han',False),('CongNo','ConNo',False)]})
visual(pages[2],'Trạng thái yêu cầu','clusteredBarChart',20,20,610,450,{'Category':[('YeuCau','TrangThai',False)],'Y':[('YeuCau','Số yêu cầu',True)]})
visual(pages[2],'Trạng thái đơn hàng','clusteredBarChart',650,20,610,450,{'Category':[('DonHang','TrangThai',False)],'Y':[('DonHang','Số đơn',True)]})
for i,m in enumerate(['Số phiếu nhận','Phiếu có hàng hỏng']):visual(pages[2],m,'card',20+i*630,500,610,180,{'Values':[('PhieuNhan',m,True)]})
write(Path('KiemTraTruyVan.json'),queries)
print(f'Đã tạo dự án với {len(tables)} bảng nguồn, {len(pages)} trang và 12 biểu đồ/thẻ. Không chứa bản ghi SQL.')
