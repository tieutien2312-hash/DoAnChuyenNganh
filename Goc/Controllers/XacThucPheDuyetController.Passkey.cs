using System.Data;
using System.Text;
using System.Text.Json;
using DAChuyenNganh.Goc.Models.Entities;
using DAChuyenNganh.Goc.Models.ViewModels;
using DAChuyenNganh.Goc.Services;
using Fido2NetLib;
using Fido2NetLib.Objects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Controllers;

public partial class XacThucPheDuyetController
{
    [HttpPost]
    public async Task<IActionResult> DangKyTuyChon([FromBody] DangKyThietBiInput input)
    {
        if (!ModelState.IsValid) return BadRequest(new { loi = "Nhập mật khẩu tài khoản web để đăng ký thiết bị." });
        var user = await users.GetUserAsync(User);
        if (user is not { DangHoatDong: true }) return Forbid();
        if (!(await signIn.CheckPasswordSignInAsync(user, input.MatKhau, true)).Succeeded)
            return BadRequest(new { loi = "Mật khẩu không đúng hoặc tài khoản đã bị khóa." });
        var credentials = await keys.LayAsync(user.Id);
        if (credentials.Count >= 5) return BadRequest(new { loi = "Đã có 5 passkey; hãy gỡ thiết bị cũ trước khi thêm." });
        var context = await documents.NguCanhAsync("DangKyThietBi");
        if (context is null) return Forbid();
        var options = fido.RequestNewCredential(new RequestNewCredentialParams
        {
            User = new Fido2User { Id = Encoding.UTF8.GetBytes(user.Id), Name = user.Email!, DisplayName = user.HoTen },
            ExcludeCredentials = credentials.Select(x => new PublicKeyCredentialDescriptor(WebEncoders.Base64UrlDecode(x.CredentialId))).ToList(),
            AuthenticatorSelection = new AuthenticatorSelection { ResidentKey = ResidentKeyRequirement.Preferred, UserVerification = UserVerificationRequirement.Required },
            AttestationPreference = AttestationConveyancePreference.None
        });
        var session = store.Tao(context, "DangKy", options.ToJson());
        return Json(new { phienId = session.Id, options = JsonSerializer.Deserialize<JsonElement>(options.ToJson()) });
    }

    [HttpPost]
    public async Task<IActionResult> DangKyHoanTat([FromBody] DangKyKetQuaInput input)
    {
        if (!ModelState.IsValid) return BadRequest(new { loi = "Phản hồi đăng ký không hợp lệ." });
        var context = await documents.NguCanhAsync("DangKyThietBi");
        var session = context is null ? null : store.BatDauKiemTra(input.PhienId, context, "DangKy");
        if (session is null) return BadRequest(new { loi = "Phiên đăng ký đã hết hạn hoặc đã được dùng." });
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            await keys.KhoaNguoiDungAsync(context!.NguoiDungId);
            if ((await keys.LayAsync(context.NguoiDungId)).Count >= 5)
                return BadRequest(new { loi = "Tài khoản đã có đủ 5 passkey." });
            var result = await fido.MakeNewCredentialAsync(new MakeNewCredentialParams
            {
                AttestationResponse = input.Credential, OriginalOptions = CredentialCreateOptions.FromJson(session.DuLieu),
                IsCredentialIdUniqueToUserCallback = async (args, ct) => !await keys.DaTonTaiAsync(args.CredentialId)
            }, HttpContext.RequestAborted);
            keys.Them(context.NguoiDungId, result.Id, result.PublicKey, result.SignCount);
            db.LichSuThaoTac.Add(new LichSuThaoTac { NguoiDungId = context.NguoiDungId, NghiepVu = "XacThuc", HanhDong = "DangKyPasskey", MaChungTu = PasskeyGocStore.Ten(result.Id) });
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return Json(new { thanhCong = true });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        { logger.LogWarning(ex, "Đăng ký passkey không hoàn tất."); return BadRequest(new { loi = "Không đăng ký được passkey. Hãy kiểm tra thiết bị và thử lại." }); }
    }

    [HttpPost]
    public async Task<IActionResult> TuyChonPasskey([FromBody] BatDauXacThucInput input)
    {
        if (!ModelState.IsValid) return BadRequest(new { loi = "Chứng từ không hợp lệ." });
        var doc = await documents.LayAsync(input.Loai, input.Id);
        var context = doc is null ? null : await documents.NguCanhAsync(doc.DauVanTay);
        if (context is null) return Conflict(new { loi = "Chứng từ không còn chờ duyệt." });
        var credentials = await keys.LayAsync(context.NguoiDungId);
        if (credentials.Count == 0) return BadRequest(new { loi = "Đăng ký passkey cho tài khoản này trước khi xác thực." });
        var options = fido.GetAssertionOptions(new GetAssertionOptionsParams
        {
            AllowedCredentials = credentials.Select(x => new PublicKeyCredentialDescriptor(WebEncoders.Base64UrlDecode(x.CredentialId))).ToList(),
            UserVerification = UserVerificationRequirement.Required
        });
        var session = store.Tao(context, "Passkey", options.ToJson());
        return Json(new { phienId = session.Id, options = JsonSerializer.Deserialize<JsonElement>(options.ToJson()) });
    }

    [HttpPost]
    public async Task<IActionResult> KiemTraPasskey([FromBody] XacThucKetQuaInput input)
    {
        if (!ModelState.IsValid) return BadRequest(new { loi = "Phản hồi xác thực không hợp lệ." });
        var doc = await documents.LayAsync(input.Loai, input.Id);
        var context = doc is null ? null : await documents.NguCanhAsync(doc.DauVanTay);
        var session = context is null ? null : store.BatDauKiemTra(input.PhienId, context, "Passkey");
        if (session is null) return BadRequest(new { loi = "Phiên xác thực hết hạn, đã được dùng hoặc chứng từ đã đổi." });
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            await keys.KhoaNguoiDungAsync(context!.NguoiDungId);
            var token = await keys.LayTokenAsync(context.NguoiDungId, input.Credential.RawId);
            if (token is null) return BadRequest(new { loi = "Passkey không thuộc tài khoản hiện tại." });
            var key = JsonSerializer.Deserialize<KhoaPasskeyGoc>(token.Value!)!;
            var result = await fido.MakeAssertionAsync(new MakeAssertionParams
            {
                AssertionResponse = input.Credential, OriginalOptions = AssertionOptions.FromJson(session.DuLieu),
                StoredPublicKey = key.PublicKey, StoredSignatureCounter = key.Counter,
                IsUserHandleOwnerOfCredentialIdCallback = (args, ct) => Task.FromResult(
                    (args.UserHandle is null || args.UserHandle.Length == 0 || args.UserHandle.SequenceEqual(Encoding.UTF8.GetBytes(context.NguoiDungId))) && args.CredentialId.SequenceEqual(input.Credential.RawId))
            }, HttpContext.RequestAborted);
            token.Value = JsonSerializer.Serialize(key with { Counter = result.SignCount });
            await db.SaveChangesAsync(); await tx.CommitAsync();
            if (!store.XacNhanPasskey(session)) return BadRequest(new { loi = "Phiên xác thực đã hết hạn. Hãy thử lại." });
            return Json(new { phienId = session.Id, thanhCong = true });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        { logger.LogWarning(ex, "Không xác minh được passkey."); return BadRequest(new { loi = "Không xác minh được passkey. Hãy thử lại hoặc dùng mã email." }); }
    }

    [HttpGet]
    public async Task<IActionResult> ThietBi()
    {
        var user = await users.GetUserAsync(User);
        return user is null ? Forbid() : View(await keys.LayAsync(user.Id));
    }

    [HttpPost]
    public async Task<IActionResult> GoThietBi(string credentialId, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(credentialId) || string.IsNullOrWhiteSpace(matKhau)) return BadRequest(new { loi = "Cần thiết bị và mật khẩu tài khoản web." });
        var user = await users.GetUserAsync(User);
        if (user is null) return Forbid();
        if (!(await signIn.CheckPasswordSignInAsync(user, matKhau, true)).Succeeded) return BadRequest(new { loi = "Mật khẩu không đúng hoặc tài khoản đã bị khóa." });
        byte[] id; try { id = WebEncoders.Base64UrlDecode(credentialId); } catch (FormatException) { return BadRequest(); }
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        await keys.KhoaNguoiDungAsync(user.Id);
        var token = await keys.LayTokenAsync(user.Id, id);
        if (token is null) return NotFound();
        db.UserTokens.Remove(token);
        db.LichSuThaoTac.Add(new LichSuThaoTac { NguoiDungId = user.Id, NghiepVu = "XacThuc", HanhDong = "GoPasskey", MaChungTu = token.Name });
        var updated = await users.UpdateSecurityStampAsync(user);
        if (!updated.Succeeded) return Conflict("Tài khoản vừa thay đổi. Hãy đăng nhập lại.");
        await db.SaveChangesAsync(); await tx.CommitAsync();
        await signIn.RefreshSignInAsync(user);
        TempData["ThongBao"] = "Đã gỡ passkey. Các phiên xác thực cũ đã hết hiệu lực.";
        return RedirectToAction(nameof(ThietBi));
    }
}
