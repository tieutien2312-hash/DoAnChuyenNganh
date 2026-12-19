(() => {
  // Giữ vị trí cuộn riêng của menu khi MVC tải lại trang.
  const menu = document.querySelector('.side-nav');
  if (menu) {
    const key = 'tienquy.sidebar.scrollTop';
    let saved = 0;
    try { saved = Number(sessionStorage.getItem(key)) || 0; } catch { /* Storage có thể bị trình duyệt chặn. */ }
    const restore = () => { menu.scrollTop = Math.max(0, saved); };
    const remember = () => {
      saved = menu.scrollTop;
      try { sessionStorage.setItem(key, String(saved)); } catch { /* Menu vẫn sử dụng bình thường. */ }
    };
    restore();
    menu.addEventListener('scroll', remember, { passive: true });
    menu.addEventListener('click', remember, true);
    window.addEventListener('pagehide', remember);
    window.addEventListener('pageshow', restore);
  }
  document.querySelectorAll('[data-print]').forEach(b=>b.addEventListener('click',()=>window.print()));
  document.querySelectorAll('form[data-confirm]').forEach(form=>form.addEventListener('submit',e=>{if(!window.confirm(form.dataset.confirm))e.preventDefault();}));
  document.querySelectorAll('[data-toggle-password]').forEach(b=>b.addEventListener('click',()=>{const field=document.getElementById(b.dataset.togglePassword);field.type=field.type==='password'?'text':'password';b.textContent=field.type==='password'?'Hiện':'Ẩn';b.setAttribute('aria-pressed',String(field.type==='text'));}));
  // Một hệ biểu tượng nét mảnh cho menu, không phụ thuộc CDN khi demo offline.
  const paths={TrangChu:'M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z',BaoCao:'M4 3v18h17M8 16V9m5 7V5m5 11v-5',YeuCauMua:'M7 3h10l3 3v15H4V3zM8 9h8M8 13h8M8 17h5',DonDatHang:'m3 7 9-4 9 4v11l-9 4-9-4zM3 7l9 4 9-4M12 11v11',NhapHang:'M3 4h18v16H3zM12 7v9m-4-4 4 4 4-4',GiaoBu:'M4 8h15m-4-4 4 4-4 4M20 16H5m4-4-4 4 4 4',HoaDonMuaHang:'M5 3h14v18l-3-2-4 2-4-2-3 2zM8 7h8M8 11h8M8 15h5',DoiChieuChungTu:'M4 7h15m-4-4 4 4-4 4M20 17H5m4-4-4 4 4 4',CongNo:'M4 5h16v15H4zM4 9h16M14 14h6M7 15h3',ThanhToan:'M3 5h18v14H3zM3 10h18M6 15h4',TaiKhoan:'M16 21v-2a4 4 0 0 0-4-4H7a4 4 0 0 0-4 4v2M9 3a4 4 0 1 0 0 8 4 4 0 0 0 0-8M17 4a4 4 0 0 1 0 7m1 4a4 4 0 0 1 3 4v2',NhaCungCap:'M3 21h18M5 21V5h14v16M9 8h2m2 0h2M9 12h2m2 0h2M10 21v-5h4v5'};
  document.querySelectorAll('.side-nav a').forEach(a=>{const key=(a.getAttribute('href')||'/').split('/')[1]||'TrangChu';const old=a.querySelector('span');if(old){const svg=document.createElementNS('http://www.w3.org/2000/svg','svg');svg.setAttribute('viewBox','0 0 24 24');svg.setAttribute('aria-hidden','true');svg.classList.add('nav-svg');const p=document.createElementNS(svg.namespaceURI,'path');p.setAttribute('d',paths[key]||paths.YeuCauMua);svg.appendChild(p);old.replaceWith(svg);}});
})();
document.querySelector('.nav-toggle')?.addEventListener('click',()=>{if(window.innerWidth>1024)document.body.classList.toggle('sidebar-compact');});
document.querySelectorAll('.side-nav a').forEach(a=>{a.title=a.textContent.trim();});
document.querySelectorAll('form').forEach(f=>{let dirty=false;f.addEventListener('input',()=>dirty=true);f.addEventListener('submit',e=>{if(e.defaultPrevented||!f.checkValidity())return;dirty=false;if((f.method||'').toLowerCase()==='post'){setTimeout(()=>{f.querySelectorAll('button[type=submit],button:not([type])').forEach(b=>{b.disabled=true;b.setAttribute('aria-busy','true');});},0);}});if(f.querySelector('textarea')&&f.method==='post')window.addEventListener('beforeunload',e=>{if(dirty){e.preventDefault();e.returnValue='';}});});
document.addEventListener('keydown',e=>{if(e.key==='Escape'){document.body.classList.remove('menu-open');document.querySelector('.nav-toggle')?.setAttribute('aria-expanded','false');}});
