const {test}=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const vm=require('node:vm');
const source=fs.readFileSync(path.join(__dirname,'../wwwroot/js/approval.js'),'utf8');

async function browser({secure=true,supported=true,platform=false,cancel=false}={}) {
  const elements=new Map(),calls=[],credentials=[];let submits=0;
  function element(id) {
    if(!elements.has(id)) elements.set(id,{value:'',textContent:'',className:'',disabled:false,open:false,dataset:{},listeners:{},classList:{remove(){},add(){}},addEventListener(type,fn){this.listeners[type]=fn;},focus(){},requestSubmit(){submits++;}});
    return elements.get(id);
  }
  Object.assign(element('approval').dataset,{kind:'YeuCau',id:'17',api:'/XacThucPheDuyet/',hasPasskey:'false',mailLocal:'false'});
  const publicKey={isUserVerifyingPlatformAuthenticatorAvailable:async()=>platform};
  const context={document:{getElementById:element,querySelector:()=>({value:'csrf-test'})},
    window:{isSecureContext:secure,PublicKeyCredential:supported?publicKey:undefined,location:{origin:'https://thu-mua.example.test',href:'https://thu-mua.example.test/XacThucPheDuyet/XacNhan/17?loai=YeuCau'}},
    PublicKeyCredential:publicKey,URL,Uint8Array,atob:s=>Buffer.from(s,'base64').toString('binary'),btoa:s=>Buffer.from(s,'binary').toString('base64'),setInterval,clearInterval,
    fetch:async(url,options)=>{calls.push({url:String(url),...options});return{ok:true,json:async()=>String(url).endsWith('DangKyTuyChon')?{phienId:'register-session',options:{challenge:'AQ',user:{id:'AQ'},excludeCredentials:[],authenticatorSelection:{residentKey:'preferred',userVerification:'required'}}}:String(url).endsWith('TuyChonPasskey')?{phienId:'verify-session',options:{challenge:'AQ',allowCredentials:[]}}:{thanhCong:true}};},
    navigator:{credentials:{create:async(options)=>{credentials.push(options);return{id:'AQ',rawId:new Uint8Array([1]).buffer,response:{clientDataJSON:new Uint8Array([2]).buffer,attestationObject:new Uint8Array([3]).buffer,getTransports:()=>['hybrid']},getClientExtensionResults:()=>({})};},get:async()=>{if(cancel){const error=new Error('cancelled');error.name='NotAllowedError';throw error;}throw new Error('Unexpected get');}}}
  };
  vm.runInNewContext(source,context,{filename:'approval.js'});await new Promise(resolve=>setImmediate(resolve));
  return{element,calls,credentials,get submits(){return submits;},click:async id=>element(id).listeners.click({currentTarget:element(id)})};
}
test('HTTPS: máy không có Windows Hello vẫn chọn được điện thoại hoặc thiết bị khác',async()=>{
  const b=await browser({platform:false});assert.equal(b.element('verify-passkey').disabled,false);assert.equal(b.element('register-passkey').disabled,false);assert.match(b.element('device-note').textContent,/điện thoại/);
});
test('HTTP LAN: giải thích cần HTTPS cho sinh trắc và giữ OTP khả dụng',async()=>{
  const b=await browser({secure:false});assert.equal(b.element('verify-passkey').disabled,true);assert.equal(b.element('register-passkey').disabled,true);assert.match(b.element('device-note').textContent,/HTTPS/);assert.equal(b.element('send-email').disabled,false);assert.equal(b.submits,0);
});
test('Trình duyệt thiếu WebAuthn: không tạo bằng chứng hoặc duyệt tự động',async()=>{
  const b=await browser({supported:false});assert.equal(b.element('verify-passkey').disabled,true);assert.match(b.element('device-note').textContent,/chưa hỗ trợ passkey/);assert.equal(b.calls.length,0);assert.equal(b.submits,0);
});
test('Đăng ký từ trang chi tiết: đúng endpoint, CSRF, transport hybrid và xóa mật khẩu',async()=>{
  const b=await browser();b.element('device-password').value='password-test';await b.click('register-passkey');
  assert.equal(b.calls.length,2);assert.equal(b.calls[0].url,'https://thu-mua.example.test/XacThucPheDuyet/DangKyTuyChon');assert.equal(b.calls[0].headers['X-CSRF-TOKEN'],'csrf-test');
  assert.equal(b.credentials[0].publicKey.authenticatorSelection.authenticatorAttachment,undefined);assert.equal(b.credentials[0].publicKey.authenticatorSelection.userVerification,'required');
  assert.equal(JSON.parse(b.calls[1].body).credential.response.transports[0],'hybrid');assert.equal(b.element('device-password').value,'');assert.equal(b.element('approval').dataset.hasPasskey,'true');assert.equal(b.submits,0);
});
test('Hủy hộp thoại thiết bị: không gọi hoàn tất và không duyệt chứng từ',async()=>{
  const b=await browser({cancel:true});b.element('approval').dataset.hasPasskey='true';await b.click('verify-passkey');assert.equal(b.calls.length,1);assert.equal(b.submits,0);assert.match(b.element('verification-message').textContent,/Bạn đã hủy/);
});
