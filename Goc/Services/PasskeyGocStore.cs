using System.Security.Cryptography;
using System.Text.Json;
using DAChuyenNganh.Goc.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Goc.Services;

public record KhoaPasskeyGoc(string CredentialId, byte[] PublicKey, uint Counter, DateTime CreatedAt);

public class PasskeyGocStore(CoSoDuLieuGoc db)
{
    public const string Provider = "TienQuy.Passkey";
    public static string Ten(byte[] credential) => WebEncoders.Base64UrlEncode(SHA256.HashData(credential));
    public Task KhoaNguoiDungAsync(string userId) => db.Database.ExecuteSqlInterpolatedAsync(
        $"SELECT Id FROM dbo.AspNetUsers WITH (UPDLOCK,HOLDLOCK) WHERE Id={userId}");

    public async Task<List<KhoaPasskeyGoc>> LayAsync(string userId)
    {
        var values = await db.UserTokens.AsNoTracking().Where(x => x.UserId == userId && x.LoginProvider == Provider)
            .Select(x => x.Value!).ToListAsync();
        return values.Select(x => JsonSerializer.Deserialize<KhoaPasskeyGoc>(x)!).ToList();
    }
    public Task<bool> DaTonTaiAsync(byte[] id) => db.UserTokens.AnyAsync(x => x.LoginProvider == Provider && x.Name == Ten(id));
    public Task<IdentityUserToken<string>?> LayTokenAsync(string userId, byte[] id) => db.UserTokens
        .SingleOrDefaultAsync(x => x.UserId == userId && x.LoginProvider == Provider && x.Name == Ten(id));
    public void Them(string userId, byte[] id, byte[] key, uint counter) => db.UserTokens.Add(new IdentityUserToken<string>
    {
        UserId = userId, LoginProvider = Provider, Name = Ten(id),
        Value = JsonSerializer.Serialize(new KhoaPasskeyGoc(WebEncoders.Base64UrlEncode(id), key, counter, DateTime.UtcNow))
    });
}
