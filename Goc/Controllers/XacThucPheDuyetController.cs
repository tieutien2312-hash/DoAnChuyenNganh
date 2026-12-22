using System.Security.Cryptography;
using DAChuyenNganh.Goc.Data;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using DAChuyenNganh.Goc.Services;
using DAChuyenNganh.Services;
using ChungTuXacThucService=DAChuyenNganh.Goc.Services.ChungTuXacThucService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
namespace DAChuyenNganh.Goc.Controllers;
[Authorize(Roles=VaiTroHeThong.NguoiPheDuyet)]
[AutoValidateAntiforgeryToken]
[EnableRateLimiting("xac-thuc")]
[RequestSizeLimit(65536)]
public partial class XacThucPheDuyetController(UserManager<NguoiDung> users, ChungTuXacThucService documents,
    PhienXacThucStore store, IGuiMaXacThuc mail, ILogger<XacThucPheDuyetController> logger,
    IConfiguration config, IWebHostEnvironment environment, CoSoDuLieuGoc db, SignInManager<NguoiDung> signIn,
    Fido2NetLib.IFido2 fido, PasskeyGocStore keys):Controller
{
    [HttpGet]
    public async Task<IActionResult> XacNhan(string loai, int id)
    {
        var vm=await documents.LayAsync(loai,id);
        if(vm is null)return Conflict("Chứng từ không tồn tại hoặc không còn ở trạng thái chờ duyệt.");
        var user=await users.GetUserAsync(User);
        if(user is null)return Forbid();
        try { vm.Email=EmailPheDuyet.CheDiaChi(EmailPheDuyet.NguoiNhan(user.Email??"",config,environment.IsDevelopment())); }
        catch(InvalidOperationException) { vm.Email="chưa cấu hình email nhận thực tế"; }
        vm.CoPasskey=(await keys.LayAsync(user.Id)).Count > 0;
        vm.HopThuCucBo=environment.IsDevelopment() && config["Email:Mode"]=="PickupDirectory";
        await documents.NguCanhAsync(vm.DauVanTay);
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> XacNhanMatKhau([FromBody] XacThucMatKhauInput input)
    {
        if (!ModelState.IsValid) return BadRequest(new { loi = "Vui lòng nhập mật khẩu tài khoản website." });
        var doc = await documents.LayAsync(input.Loai, input.Id);
        if (doc is null) return Conflict(new { loi = "Chứng từ không tồn tại, do bạn tự lập hoặc không còn chờ duyệt." });
        var user = await users.GetUserAsync(User);
        if (user is not { DangHoatDong: true }) return Forbid();
        var context = await documents.NguCanhAsync(doc.DauVanTay);
        if (context is null) return Forbid();

        var result = await signIn.CheckPasswordSignInAsync(user, input.MatKhau, lockoutOnFailure: true);
        if (result.IsLockedOut)
            return StatusCode(423, new { loi = "Tài khoản tạm thời bị khóa. Hãy đăng nhập lại sau thời gian khóa." });
        if (!result.Succeeded)
            return BadRequest(new { loi = "Mật khẩu không đúng hoặc tài khoản không được phép xác nhận." });

        var hienTai = await documents.LayAsync(input.Loai, input.Id);
        if (hienTai?.DauVanTay != doc.DauVanTay)
            return Conflict(new { loi = "Nội dung chứng từ vừa thay đổi. Hãy mở lại để kiểm tra trước khi duyệt." });
        var phien = store.TaoSauKhiKiemTraMatKhau(context);
        return Json(new { phienId = phien.Id, thanhCong = true, phuongThuc = "MatKhau" });
    }

    [HttpPost]
    public async Task<IActionResult> GuiEmail([FromBody] BatDauXacThucInput input)
    {
        if(!ModelState.IsValid)return BadRequest(new {loi="Chứng từ không hợp lệ."});
        var doc=await documents.LayAsync(input.Loai,input.Id);
        if(doc is null)return Conflict(new {loi="Chứng từ đã được xử lý. Hãy tải lại danh sách."});
        var context=await documents.NguCanhAsync(doc.DauVanTay);
        var user=await users.GetUserAsync(User);
        if(context is null || user is null)return Forbid();
        if(!user.EmailConfirmed || string.IsNullOrWhiteSpace(user.Email))
            return BadRequest(new {loi="Tài khoản cần có email đã được xác nhận để nhận mã."});
        string recipient;
        try { recipient=EmailPheDuyet.NguoiNhan(user.Email,config,environment.IsDevelopment()); }
        catch(InvalidOperationException) { return StatusCode(503,new {loi="Chưa cấu hình email nhận thực tế cho tài khoản này. Liên hệ quản trị viên để thiết lập gửi mã."}); }
        if(!store.ChoPhepGuiEmail(user.Id))return StatusCode(429,new {loi="Vui lòng chờ trước khi gửi lại mã. Mỗi 5 phút được gửi tối đa 3 lần."});
        var otp=RandomNumberGenerator.GetInt32(1000000).ToString("D6");
        var phien=store.Tao(context,"Email","",otp);
        try { await mail.GuiAsync(recipient,doc.SoChungTu,otp,HttpContext.RequestAborted); }
        catch(Exception ex)
        {
            logger.LogWarning(ex,"Không gửi được mã xác thực phê duyệt.");
            return StatusCode(503,new {loi="Chưa gửi được email xác thực. Vui lòng kiểm tra cấu hình gửi thư và liên hệ người quản trị."});
        }
        return Json(new {phienId=phien.Id,email=EmailPheDuyet.CheDiaChi(recipient),hieuLucGiay=300});
    }

    [HttpPost]
    public async Task<IActionResult> KiemTraEmail([FromBody] KiemTraOtpInput input)
    {
        if(!ModelState.IsValid)return BadRequest(new {loi="Vui lòng nhập mã xác thực gồm 6 chữ số."});
        var doc=await documents.LayAsync(input.Loai,input.Id);
        var context=doc is null ? null : await documents.NguCanhAsync(doc.DauVanTay);
        if(context is null || !store.KiemTraOtp(input.PhienId,context,input.Ma))
            return BadRequest(new {loi="Mã không đúng, đã hết hạn hoặc nhập sai quá 5 lần. Hãy yêu cầu mã mới."});
        return Json(new {phienId=input.PhienId,thanhCong=true});
    }

}
