using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ThuMua.Tests;

public partial class ChucNangTests
{
    private async Task DangKy(PhienHttp p,ThietBiAo device)
    {
        var start=await p.Json("DangKyTuyChon",new {matKhau=DAChuyenNganh.Data.DuLieuKiemThu.MatKhau});await Status(start,HttpStatusCode.OK);
        var body=await start.Content.ReadFromJsonAsync<JsonElement>();
        await Status(await p.Json("DangKyHoanTat",new {phienId=body.GetProperty("phienId").GetString(),credential=device.DangKy(body.GetProperty("options"))}),HttpStatusCode.OK);
    }
    [SqlFact] public async Task FR08_passkey_can_mat_khau_truoc_khi_dang_ky()
    {
        var p=await f.Login("pheduyet");await Status(await p.Json("DangKyTuyChon",new {matKhau="Sai!"}),HttpStatusCode.BadRequest);
    }
    [SqlTheory][InlineData("https://gia-mao.test",true)][InlineData("http://localhost:5176",false)]
    public async Task FR08_passkey_chan_sai_origin_hoac_khong_xac_minh_nguoi_dung(string origin,bool uv)
    {
        using var device=new ThietBiAo();var p=await f.Login("pheduyet");await DangKy(p,device);var id=await f.PendingRequest();
        var start=await p.Json("TuyChonPasskey",new {loai="YeuCau",id});await Status(start,HttpStatusCode.OK);var body=await start.Content.ReadFromJsonAsync<JsonElement>();
        var proof=body.GetProperty("phienId").GetString();
        await Status(await p.Json("KiemTraPasskey",new {loai="YeuCau",id,phienId=proof,credential=device.XacThuc(body.GetProperty("options"),origin:origin,uv:uv)}),HttpStatusCode.BadRequest);
        await Status(await p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof!}),HttpStatusCode.BadRequest);
    }
    [SqlFact] public async Task FR08_passkey_chu_ky_that_duyet_dung_chung_tu()
    {
        using var device=new ThietBiAo();var p=await f.Login("pheduyet");await DangKy(p,device);var id=await f.PendingRequest();
        var start=await p.Json("TuyChonPasskey",new {loai="YeuCau",id});var body=await start.Content.ReadFromJsonAsync<JsonElement>();
        var proof=body.GetProperty("phienId").GetString();
        await Status(await p.Json("KiemTraPasskey",new {loai="YeuCau",id,phienId=proof,credential=device.XacThuc(body.GetProperty("options"))}),HttpStatusCode.OK);
        await Status(await p.Form("/PheDuyetYeuCau/PheDuyet/"+id,new(){["xacThucId"]=proof!}),HttpStatusCode.Redirect);
        Assert.Contains("passkey",await f.Db(db=>db.LichSuPheDuyetYeuCau.Where(x=>x.YeuCauMuaId==id && x.HanhDong=="PheDuyet").Select(x=>x.LyDo!).SingleAsync()));
    }
}
