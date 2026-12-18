"""Tổng hợp TRX đã thực chạy. Không chạy test và không tự đánh dấu ca mới là đạt."""
from pathlib import Path
import argparse,csv,json,shutil,xml.etree.ElementTree as E
p=argparse.ArgumentParser();p.add_argument('--trx',default='TestResults/tienquy-toanbo.trx');args=p.parse_args()
r=Path(__file__).resolve().parents[1];out=r/'docs/MinhChungTienQuy';out.mkdir(parents=True,exist_ok=True)
source=r/args.trx;tree=E.parse(source);ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
counters=tree.find('.//t:ResultSummary/t:Counters',ns).attrib;times=tree.find('t:Times',ns).attrib
dest=out/('KetQuaTuDong_'+counters['total']+'.trx');shutil.copyfile(source,dest)
with (out/'DanhSachTest_DaChay.csv').open('w',encoding='utf-8-sig',newline='') as f:
    w=csv.writer(f);w.writerow(['Tên kiểm thử','Kết quả từ TRX','Thời gian','Ngày thực chạy'])
    for x in tree.findall('.//t:UnitTestResult',ns):w.writerow([x.get('testName'),x.get('outcome'),x.get('duration'),x.get('startTime')])
for name in ['T08-doclap.json','T11-thoigian-http.json','LamTronSQL.json','tienquy-donvi-cuoi.trx','DanhSachTestHienTai.txt']:
    if (r/'TestResults'/name).exists():shutil.copyfile(r/'TestResults'/name,out/name)
meta={'Nguon':str(source.relative_to(r)),'TRX':counters,'ThoiDiem':times,'LuuY':'Chỉ phản ánh ca và phiên bản ở lượt TRX được chỉ định. Không thay thế kiểm thử sinh trắc trên thiết bị thật, điện thoại vật lý, SMTP hoặc đánh giá người dùng.'}
(out/'TomTatTuDong.json').write_text(json.dumps(meta,ensure_ascii=False,indent=2),encoding='utf-8')
print('Đã lưu minh chứng:',counters['passed'],'/',counters['total'],'ca đạt; nguồn',args.trx)
