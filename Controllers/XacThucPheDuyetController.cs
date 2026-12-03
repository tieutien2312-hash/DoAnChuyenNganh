using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using DAChuyenNganh.Models.ViewModels;
using DAChuyenNganh.Services;
using Fido2NetLib;
using Fido2NetLib.Objects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Controllers;

[Authorize(Roles = VaiTroHeThong.NguoiPheDuyet)]
[AutoValidateAntiforgeryToken]
[EnableRateLimiting("xac-thuc")]
[RequestSizeLimit(65536)]
public class XacThucPheDuyetController(QuanLyThuMuaDbContext db, UserManager<NguoiDung> users,
    SignInManager<NguoiDung> signIn, IFido2 fido, ChungTuXacThucService documents,
    PhienXacThucStore store, IGuiMaXacThuc mail, ILogger<XacThucPheDuyetController> logger,
    IConfiguration config, IWebHostEnvironment environment) : Controller
{
    [HttpGet]
    public async Task<IActionResult> XacNhan(string loai, int id)
    {
        var vm=await documents.LayAsync(loai,id);
        if(vm is null)return Conflict("Chứng từ không tồn tại hoặc không còn ở trạng thái chờ duyệt.");
        var user=await users.GetUserAsync(User);
        if(user is null)return Forbid();
        vm.Email=CheEmail(user.Email??"");
        vm.CoPasskey=await db.ThietBiXacThuc.AnyAsync(x=>x.NguoiDungId==user.Id);
        vm.HopThuCucBo=environment.IsDevelopment() && config["Email:Mode"]=="PickupDirectory";
        await documents.NguCanhAsync(vm.DauVanTay);
        return View(vm);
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
        if(!store.ChoPhepGuiEmail(user.Id))return StatusCode(429,new {loi="Vui lòng chờ trước khi gửi lại mã. Mỗi 5 phút được gửi tối đa 3 lần."});
        var otp=RandomNumberGenerator.GetInt32(1000000).ToString("D6");
        var phien=store.Tao(context,"Email","",otp);
        try { await mail.GuiAsync(user.Email,doc.SoChungTu,otp,HttpContext.RequestAborted); }
        catch(Exception ex)
        {
            logger.LogWarning(ex,"Không gửi được mã xác thực phê duyệt.");
            return StatusCode(503,new {loi="Chưa gửi được email xác thực. Vui lòng kiểm tra cấu hình gửi thư hoặc dùng Windows Hello."});
        }
        return Json(new {phienId=phien.Id,email=CheEmail(user.Email),hieuLucGiay=300});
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

    [HttpPost]
    public async Task<IActionResult> TuyChonPasskey([FromBody] BatDauXacThucInput input)
    {
        if(!ModelState.IsValid)return BadRequest(new {loi="Chứng từ không hợp lệ."});
        var doc=await documents.LayAsync(input.Loai,input.Id);
        var context=doc is null ? null : await documents.NguCanhAsync(doc.DauVanTay);
        if(context is null)return Conflict(new {loi="Chứng từ không còn chờ duyệt."});
        var credentials=await db.ThietBiXacThuc.AsNoTracking().Where(x=>x.NguoiDungId==context.NguoiDungId).ToListAsync();
        if(credentials.Count==0)return BadRequest(new {loi="Hãy đăng ký Windows Hello/passkey cho tài khoản này trước."});
        var options=fido.GetAssertionOptions(new GetAssertionOptionsParams
        {
            AllowedCredentials=credentials.Select(x=>new PublicKeyCredentialDescriptor(WebEncoders.Base64UrlDecode(x.MaKhoa))).ToList(),
            UserVerification=UserVerificationRequirement.Required
        });
        var phien=store.Tao(context,"Passkey",options.ToJson());
        return Json(new {phienId=phien.Id,options=JsonSerializer.Deserialize<JsonElement>(options.ToJson())});
    }

    [HttpPost]
    public async Task<IActionResult> KiemTraPasskey([FromBody] XacThucKetQuaInput input)
    {
        if(!ModelState.IsValid)return BadRequest(new {loi="Phản hồi xác thực không hợp lệ."});
        var doc=await documents.LayAsync(input.Loai,input.Id);
        var context=doc is null ? null : await documents.NguCanhAsync(doc.DauVanTay);
        var phien=context is null ? null : store.BatDauKiemTra(input.PhienId,context,"Passkey");
        if(phien is null)return BadRequest(new {loi="Phiên xác thực đã hết hạn hoặc đã được sử dụng."});
        try
        {
            var keyId=WebEncoders.Base64UrlEncode(input.Credential.RawId);
            var key=await db.ThietBiXacThuc.SingleOrDefaultAsync(x=>x.NguoiDungId==context!.NguoiDungId && x.MaKhoa==keyId);
            if(key is null)return BadRequest(new {loi="Thiết bị không thuộc tài khoản hiện tại."});
            var result=await fido.MakeAssertionAsync(new MakeAssertionParams
            {
                AssertionResponse=input.Credential, OriginalOptions=AssertionOptions.FromJson(phien.DuLieu),
                StoredPublicKey=key.KhoaCongKhai, StoredSignatureCounter=checked((uint)key.BoDem),
                IsUserHandleOwnerOfCredentialIdCallback=(args,ct)=>Task.FromResult(
                    args.UserHandle.SequenceEqual(Encoding.UTF8.GetBytes(context!.NguoiDungId)) && args.CredentialId.SequenceEqual(input.Credential.RawId))
            },HttpContext.RequestAborted);
            key.BoDem=result.SignCount;
            await db.SaveChangesAsync();
            if (!store.XacNhanPasskey(phien))
                return BadRequest(new {loi="Phiên xác thực đã hết hạn. Vui lòng xác thực lại."});
            return Json(new {phienId=phien.Id,thanhCong=true});
        }
        catch(Exception ex)
        {
            logger.LogWarning(ex,"Passkey phê duyệt không hợp lệ.");
            return BadRequest(new {loi="Không xác minh được Windows Hello/passkey. Vui lòng thử lại hoặc dùng email."});
        }
    }

    [HttpPost]
    public async Task<IActionResult> DangKyTuyChon([FromBody] DangKyThietBiInput input)
    {
        if(!ModelState.IsValid)return BadRequest(new {loi="Hãy nhập mật khẩu hiện tại để đăng ký thiết bị."});
        var user=await users.GetUserAsync(User);
        if(user is not {DangHoatDong:true})return Forbid();
        var passwordResult=await signIn.CheckPasswordSignInAsync(user,input.MatKhau,lockoutOnFailure:true);
        if(!passwordResult.Succeeded)return BadRequest(new {loi="Mật khẩu không đúng hoặc tài khoản đang bị khóa."});
        var credentials=await db.ThietBiXacThuc.AsNoTracking().Where(x=>x.NguoiDungId==user.Id).ToListAsync();
        if(credentials.Count>=5)return BadRequest(new {loi="Tài khoản đã đăng ký đủ thiết bị. Vui lòng liên hệ quản trị viên."});
        var context=await documents.NguCanhAsync("DangKyThietBi");
        if(context is null)return Forbid();
        var options=fido.RequestNewCredential(new RequestNewCredentialParams
        {
            User=new Fido2User {Id=Encoding.UTF8.GetBytes(user.Id),Name=user.Email!,DisplayName=user.HoTen},
            ExcludeCredentials=credentials.Select(x=>new PublicKeyCredentialDescriptor(WebEncoders.Base64UrlDecode(x.MaKhoa))).ToList(),
            AuthenticatorSelection=new AuthenticatorSelection
            {
                AuthenticatorAttachment=AuthenticatorAttachment.Platform,
                ResidentKey=ResidentKeyRequirement.Preferred, UserVerification=UserVerificationRequirement.Required
            },
            AttestationPreference=AttestationConveyancePreference.None
        });
        var phien=store.Tao(context,"DangKy",options.ToJson());
        return Json(new {phienId=phien.Id,options=JsonSerializer.Deserialize<JsonElement>(options.ToJson())});
    }

    [HttpPost]
    public async Task<IActionResult> DangKyHoanTat([FromBody] DangKyKetQuaInput input)
    {
        if(!ModelState.IsValid)return BadRequest(new {loi="Phản hồi đăng ký thiết bị không hợp lệ."});
        var context=await documents.NguCanhAsync("DangKyThietBi");
        var phien=context is null ? null : store.BatDauKiemTra(input.PhienId,context,"DangKy");
        if(phien is null)return BadRequest(new {loi="Phiên đăng ký đã hết hạn hoặc đã được sử dụng."});
        try
        {
            var result=await fido.MakeNewCredentialAsync(new MakeNewCredentialParams
            {
                AttestationResponse=input.Credential,OriginalOptions=CredentialCreateOptions.FromJson(phien.DuLieu),
                IsCredentialIdUniqueToUserCallback=async (args,ct)=>
                {
                    var id=WebEncoders.Base64UrlEncode(args.CredentialId);
                    return !await db.ThietBiXacThuc.AnyAsync(x=>x.MaKhoa==id,ct);
                }
            },HttpContext.RequestAborted);
            db.ThietBiXacThuc.Add(new ThietBiXacThuc
            {
                NguoiDungId=context!.NguoiDungId,MaKhoa=WebEncoders.Base64UrlEncode(result.Id),
                KhoaCongKhai=result.PublicKey,BoDem=result.SignCount
            });
            await db.SaveChangesAsync();
            return Json(new {thanhCong=true});
        }
        catch(Exception ex)
        {
            logger.LogWarning(ex,"Không đăng ký được passkey.");
            return BadRequest(new {loi="Không đăng ký được thiết bị. Vui lòng thử lại hoặc dùng mã email."});
        }
    }

    private static string CheEmail(string email)
    {
        var split=email.Split('@');
        return split.Length==2 ? split[0][..Math.Min(2,split[0].Length)]+"***@"+split[1] : "email của bạn";
    }
}
