"""Tạo ba BPMN 2.0 có lane và tọa độ, không sửa bản Word gốc."""
from pathlib import Path
from xml.etree import ElementTree as E

NS={'bpmn':'http://www.omg.org/spec/BPMN/20100524/MODEL','bpmndi':'http://www.omg.org/spec/BPMN/20100524/DI','dc':'http://www.omg.org/spec/DD/20100524/DC','di':'http://www.omg.org/spec/DD/20100524/DI'}
for k,v in NS.items():E.register_namespace(k,v)
def tag(k,n):return '{'+NS[k]+'}'+n
out=Path(__file__).resolve().parents[1]/'docs'/'SoDoTienQuy';out.mkdir(parents=True,exist_ok=True)
def diagram(code,title,lanes,nodes,flows):
    root=E.Element(tag('bpmn','definitions'),id='Def_'+code,targetNamespace='urn:nhom6:tienquy:20261217',exporter='Nhom6',exporterVersion='20261217')
    process=E.SubElement(root,tag('bpmn','process'),id=code,name=title,isExecutable='false')
    E.SubElement(process,tag('bpmn','documentation')).text='Mô hình đề xuất đồng bộ bản triển khai 17/12/2026; không phải khảo sát doanh nghiệp thật. Các quyết định lưu bằng transaction và được kiểm tra lại phía server.'
    laneSet=E.SubElement(process,tag('bpmn','laneSet'),id=code+'_lanes')
    shapes={};elements={}
    for lane_idx,lane_name in enumerate(lanes):
        lane=E.SubElement(laneSet,tag('bpmn','lane'),id=code+'_lane_'+str(lane_idx),name=lane_name)
        for node_id,typ,name,col,row in nodes:
            if row==lane_idx:E.SubElement(lane,tag('bpmn','flowNodeRef')).text=node_id
    for node_id,typ,name,col,row in nodes:
        elements[node_id]=E.SubElement(process,tag('bpmn',typ),id=node_id,name=name)
        w,h=(36,36) if 'Event' in typ else (50,50) if 'Gateway' in typ else (146,68)
        shapes[node_id]=(90+col*190,70+row*165,w,h)
    for i,(src,dst,label) in enumerate(flows):
        fid=code+'_f'+str(i);E.SubElement(process,tag('bpmn','sequenceFlow'),id=fid,sourceRef=src,targetRef=dst,**({'name':label} if label else {}))
        E.SubElement(elements[src],tag('bpmn','outgoing')).text=fid;E.SubElement(elements[dst],tag('bpmn','incoming')).text=fid
    di=E.SubElement(root,tag('bpmndi','BPMNDiagram'),id=code+'_diagram');plane=E.SubElement(di,tag('bpmndi','BPMNPlane'),id=code+'_plane',bpmnElement=code)
    maxx=max(x+w for x,y,w,h in shapes.values())+60
    for i,_ in enumerate(lanes):
        s=E.SubElement(plane,tag('bpmndi','BPMNShape'),id=code+'_lane_shape'+str(i),bpmnElement=code+'_lane_'+str(i),isHorizontal='true');E.SubElement(s,tag('dc','Bounds'),x='20',y=str(30+i*165),width=str(maxx),height='165')
    for nid,(x,y,w,h) in shapes.items():
        s=E.SubElement(plane,tag('bpmndi','BPMNShape'),id=nid+'_shape',bpmnElement=nid);E.SubElement(s,tag('dc','Bounds'),x=str(x),y=str(y),width=str(w),height=str(h))
    for i,(src,dst,label) in enumerate(flows):
        a,b=shapes[src],shapes[dst];edge=E.SubElement(plane,tag('bpmndi','BPMNEdge'),id=code+'_edge'+str(i),bpmnElement=code+'_f'+str(i))
        x1,y1=a[0]+a[2],a[1]+a[3]/2;x2,y2=b[0],b[1]+b[3]/2
        E.SubElement(edge,tag('di','waypoint'),x=str(x1),y=str(y1))
        if abs(y1-y2)>1:
            middle=max(x1,x2)+25;E.SubElement(edge,tag('di','waypoint'),x=str(middle),y=str(y1));E.SubElement(edge,tag('di','waypoint'),x=str(middle),y=str(y2))
        E.SubElement(edge,tag('di','waypoint'),x=str(x2),y=str(y2))
    E.indent(root);E.ElementTree(root).write(out/(code+'.bpmn'),encoding='utf-8',xml_declaration=True)
    # Kiểm tra mọi nguồn/đích và shape cùng mô hình.
    assert all(a in elements and b in elements for a,b,_ in flows)
    assert len(shapes)==len(elements)

diagram('YeuCauVaPheDuyet','Yêu cầu mua và phê duyệt',['Nhân viên bộ phận','Người phê duyệt','Hệ thống'],[
 ('yc_start','startEvent','Phát sinh nhu cầu',0,0),('yc_lap','userTask','Lập/sửa nháp đúng bộ phận',1,0),('yc_gui','userTask','Gửi yêu cầu',2,0),('yc_check','serviceTask','Kiểm tra quyền, ngày, lý do, dòng và phiên',3,2),('yc_auth','userTask','Xem căn cứ và xác thực chứng từ',4,1),('yc_gate','exclusiveGateway','Quyết định?',5,1),('yc_no','userTask','Từ chối có lý do; giữ lịch sử',6,1),('yc_yes','serviceTask','Duyệt và lịch sử cùng transaction',6,2),('yc_endno','endEvent','Bị từ chối',7,1),('yc_endyes','endEvent','Yêu cầu đã duyệt',7,2)
],[('yc_start','yc_lap',''),('yc_lap','yc_gui',''),('yc_gui','yc_check',''),('yc_check','yc_auth','Hợp lệ; lỗi trả về biểu mẫu'),('yc_auth','yc_gate',''),('yc_gate','yc_no','Từ chối'),('yc_gate','yc_yes','Duyệt + bằng chứng hợp lệ'),('yc_no','yc_endno',''),('yc_yes','yc_endyes','')])
diagram('DatHangVaNhanHang','Báo giá, đơn và nhận hàng',['Thu mua','Người phê duyệt','Kho'],[
 ('dh_start','startEvent','Yêu cầu đã duyệt',0,0),('dh_bg','userTask','Ghi/so sánh và chọn báo giá có lý do',1,0),('dh_lap','userTask','Lập một đơn hoặc sửa phiên bản cùng ID',2,0),('dh_gui','userTask','Gửi đơn nháp',3,0),('dh_duyet','userTask','Xem nguồn, xác thực và quyết định',4,1),('dh_gate','exclusiveGateway','Duyệt?',5,1),('dh_sua','userTask','Từ chối có lý do; thu mua sửa phiên bản',6,0),('dh_nhan','userTask','Nhận từng đợt; ghi hỏng/tốt',6,2),('dh_hong','exclusiveGateway','Hỏng cần bù?',7,2),('dh_bb','userTask','Xác nhận trả hỏng và căn cứ bù đúng hạn mức',8,2),('dh_bu','userTask','Nhận bù theo biên bản; kiểm hạn mức',9,2),('dh_du','exclusiveGateway','Mọi dòng đủ tốt?',10,2),('dh_end','endEvent','Đã giao đủ hàng tốt',11,2)
],[('dh_start','dh_bg',''),('dh_bg','dh_lap',''),('dh_lap','dh_gui',''),('dh_gui','dh_duyet',''),('dh_duyet','dh_gate',''),('dh_gate','dh_sua','Từ chối'),('dh_sua','dh_lap','Chưa có chứng từ sau'),('dh_gate','dh_nhan','Đã duyệt'),('dh_nhan','dh_hong',''),('dh_hong','dh_bb','Có'),('dh_bb','dh_bu',''),('dh_bu','dh_du',''),('dh_hong','dh_du','Không'),('dh_du','dh_end','Đủ'),('dh_du','dh_nhan','Còn thiếu: nhận thường còn hạn mức hoặc căn cứ bù mới')])
diagram('HoaDonCongNoThanhToan','Hóa đơn, đối chiếu và thanh toán',['Kế toán','Hệ thống','Quản lý'],[
 ('hd_start','startEvent','NCC gửi hóa đơn',0,0),('hd_nhap','userTask','Nhập tổng kê khai và dòng',1,0),('hd_xem','userTask','Xem đối chiếu ba bên',2,0),('hd_lock','serviceTask','Khóa đơn, đọc lại khả dụng từng dòng',3,1),('hd_gate','exclusiveGateway','Đúng nguồn, giá, lượng, tổng?',4,1),('hd_sai','userTask','Lưu sai; sửa/hủy/thay thế hoặc chờ kho bù',5,0),('hd_no','serviceTask','Ghi kết quả, một nợ và audit; commit',5,1),('hd_tra','userTask','Ghi nhận từng lần trả',6,0),('hd_khoa','serviceTask','Khóa nợ; kiểm số dư, mã/nonce; ghi audit',7,1),('hd_du','exclusiveGateway','Còn nợ?',8,1),('hd_bc','userTask','Theo dõi báo cáo, cảnh báo và nguồn',9,2),('hd_end','endEvent','Tất toán',10,2)
],[('hd_start','hd_nhap',''),('hd_nhap','hd_xem',''),('hd_xem','hd_lock','Xác nhận'),('hd_lock','hd_gate',''),('hd_gate','hd_sai','Sai; không có nợ'),('hd_sai','hd_xem','Chủ động đối chiếu lại'),('hd_gate','hd_no','Hợp lệ'),('hd_no','hd_tra',''),('hd_tra','hd_khoa',''),('hd_khoa','hd_du','Commit; lỗi rollback'),('hd_du','hd_tra','Có'),('hd_du','hd_bc','Không'),('hd_bc','hd_end','')])
print('Đã tạo và kiểm tra cấu trúc 3 BPMN 2.0 trong',out)
