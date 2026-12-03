using System.Buffers.Binary;
using System.Formats.Cbor;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace ThuMua.Tests;

// An actual ES256 authenticator in tests: the production FIDO2 verifier checks its signatures.
public sealed class ThietBiAo(string rpId="localhost") : IDisposable
{
    private readonly ECDsa _key=ECDsa.Create(ECCurve.NamedCurves.nistP256);
    private readonly byte[] _credential=RandomNumberGenerator.GetBytes(32);
    private uint _counter;
    public object DangKy(JsonElement options,string origin="http://localhost:5176",bool uv=true)
    {
        var parameters=_key.ExportParameters(false);
        var cose=new CborWriter();cose.WriteStartMap(5);
        cose.WriteInt32(1);cose.WriteInt32(2);cose.WriteInt32(3);cose.WriteInt32(-7);
        cose.WriteInt32(-1);cose.WriteInt32(1);cose.WriteInt32(-2);cose.WriteByteString(parameters.Q.X!);
        cose.WriteInt32(-3);cose.WriteByteString(parameters.Q.Y!);cose.WriteEndMap();
        var auth=new byte[37+16+2+_credential.Length+cose.BytesWritten];
        SHA256.HashData(Encoding.UTF8.GetBytes(rpId)).CopyTo(auth,0);auth[32]=(byte)(0x41|(uv?4:0));
        BinaryPrimitives.WriteUInt16BigEndian(auth.AsSpan(53,2),(ushort)_credential.Length);
        _credential.CopyTo(auth,55);cose.Encode().CopyTo(auth,55+_credential.Length);
        var att=new CborWriter();att.WriteStartMap(3);att.WriteTextString("fmt");att.WriteTextString("none");
        att.WriteTextString("attStmt");att.WriteStartMap(0);att.WriteEndMap();att.WriteTextString("authData");att.WriteByteString(auth);att.WriteEndMap();
        var client=ClientData("webauthn.create",options,origin);
        return new {id=Encode(_credential),rawId=Encode(_credential),type="public-key",response=new {clientDataJSON=Encode(client),attestationObject=Encode(att.Encode()),transports=new[]{"internal"}},clientExtensionResults=new {}};
    }
    public object XacThuc(JsonElement options,string user="kt-pheduyet",string origin="http://localhost:5176",bool uv=true)
    {
        var auth=new byte[37];SHA256.HashData(Encoding.UTF8.GetBytes(rpId)).CopyTo(auth,0);auth[32]=(byte)(1|(uv?4:0));
        BinaryPrimitives.WriteUInt32BigEndian(auth.AsSpan(33),++_counter);
        var client=ClientData("webauthn.get",options,origin);
        var payload=auth.Concat(SHA256.HashData(client)).ToArray();
        var signature=_key.SignData(payload,HashAlgorithmName.SHA256,DSASignatureFormat.Rfc3279DerSequence);
        return new {id=Encode(_credential),rawId=Encode(_credential),type="public-key",response=new {clientDataJSON=Encode(client),authenticatorData=Encode(auth),signature=Encode(signature),userHandle=Encode(Encoding.UTF8.GetBytes(user))},clientExtensionResults=new {}};
    }
    private static byte[] ClientData(string type,JsonElement options,string origin)=>JsonSerializer.SerializeToUtf8Bytes(new {type,challenge=options.GetProperty("challenge").GetString(),origin,crossOrigin=false});
    private static string Encode(byte[] bytes)=>WebEncoders.Base64UrlEncode(bytes);
    public void Dispose()=>_key.Dispose();
}
