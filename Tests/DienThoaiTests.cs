using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ThuMua.Tests;

public sealed class DienThoaiFixture : WebFixture
{
    public const string Domain="thu-mua.example.test";
    public const string Origin="https://thu-mua.example.test";
    public override UngDungKiemThu App {get;}=new(){PasskeyDomain=Domain,PasskeyOrigin=Origin};
}
public sealed class DienThoaiTests(DienThoaiFixture f) : IClassFixture<DienThoaiFixture>
{
    private static async Task OK(HttpResponseMessage r)=>Assert.True(r.StatusCode==HttpStatusCode.OK,await r.Content.ReadAsStringAsync());
    [SqlFact] public async Task MOBILE_PASSKEY_HTTPS_dang_ky_va_duyet_bang_thiet_bi()
    {
        using var device=new ThietBiAo(DienThoaiFixture.Domain);var p=await f.Login("pheduyet",DienThoaiFixture.Origin);
        p.Client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Linux; Android 14) AppleWebKit/537.36 Chrome/131.0 Mobile Safari/537.36");
        var start=await p.Json("DangKyTuyChon",new {matKhau=DAChuyenNganh.Data.DuLieuKiemThu.MatKhau});await OK(start);
        var body=await start.Content.ReadFromJsonAsync<JsonElement>();var options=body.GetProperty("options");var selection=options.GetProperty("authenticatorSelection");
        Assert.Equal("required",selection.GetProperty("userVerification").GetString());
        Assert.True(!selection.TryGetProperty("authenticatorAttachment",out var attachment)||attachment.ValueKind==JsonValueKind.Null);
        await OK(await p.Json("DangKyHoanTat",new {phienId=body.GetProperty("phienId").GetString(),credential=device.DangKy(options,DienThoaiFixture.Origin)}));
        var id=await f.PendingRequest();var assertion=await p.Json("TuyChonPasskey",new {loai="YeuCau",id});await OK(assertion);var a=await assertion.Content.ReadFromJsonAsync<JsonElement>();
        var proof=a.GetProperty("phienId").GetString();await OK(await p.Json("KiemTraPasskey",new {loai="YeuCau",id,phienId=proof,credential=device.XacThuc(a.GetProperty("options"),origin:DienThoaiFixture.Origin)}));
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof!})).StatusCode);
        Assert.Equal("DaPheDuyet",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==id).Select(x=>x.TrangThai).SingleAsync()));
    }
    [SqlFact] public async Task MOBILE_PASSKEY_chan_thiet_bi_co_RP_hash_sai()
    {
        using var device=new ThietBiAo("gia-mao.example.test");var p=await f.Login("pheduyet",DienThoaiFixture.Origin);
        var start=await p.Json("DangKyTuyChon",new {matKhau=DAChuyenNganh.Data.DuLieuKiemThu.MatKhau});await OK(start);var body=await start.Content.ReadFromJsonAsync<JsonElement>();
        var response=await p.Json("DangKyHoanTat",new {phienId=body.GetProperty("phienId").GetString(),credential=device.DangKy(body.GetProperty("options"),DienThoaiFixture.Origin)});
        Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);
    }
    [SqlFact] public async Task MOBILE_OTP_host_mang_noi_bo_duyet_dung_phien()
    {
        var p=await f.Login("pheduyet","http://192.0.2.10:5176");var id=await f.PendingRequest();
        var html=await p.Client.GetStringAsync("/XacThucPheDuyet/XacNhan/"+id+"?loai=YeuCau");Assert.Contains("data-api=\"/XacThucPheDuyet/\"",html);
        var proof=await f.EmailProof(p,"YeuCau",id);
        Assert.Equal(HttpStatusCode.Redirect,(await p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof})).StatusCode);
    }
    [SqlFact] public async Task MOBILE_bang_chung_khong_chuyen_sang_phien_thiet_bi_khac()
    {
        var first=await f.Login("pheduyet",DienThoaiFixture.Origin);var second=await f.Login("pheduyet",DienThoaiFixture.Origin);
        var id=await f.PendingRequest();var proof=await f.EmailProof(first,"YeuCau",id);
        Assert.Equal(HttpStatusCode.BadRequest,(await second.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof})).StatusCode);
        Assert.Equal("ChoPheDuyet",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==id).Select(x=>x.TrangThai).SingleAsync()));
    }
}
