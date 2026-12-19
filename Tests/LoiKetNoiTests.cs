using System.Data.Common;
using System.Net;
using DAChuyenNganh.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ThuMua.Tests;

public class LoiKetNoiTests
{
    private sealed class DatabaseUnavailable : DbException { public DatabaseUnavailable() : base("INTERNAL_CONNECTION_DETAIL") { } }

    [Theory]
    [InlineData("GET")]
    [InlineData("POST")]
    public async Task SQL_mat_ket_noi_truoc_MVC_khong_lo_stacktrace_va_khong_tuyen_bo_da_rollback(string method)
    {
        using var server = new TestServer(new WebHostBuilder().ConfigureServices(s => s.AddLogging()).Configure(app =>
        {
            app.UseMiddleware<LoiKetNoiDuLieuMiddleware>();
            // Tương đương lỗi phát sinh trong xác thực cookie, trước khi MVC chạy.
            app.Run(_ => throw new DatabaseUnavailable());
        }));
        using var client = server.CreateClient();
        var result = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), "/DonDatHang"));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, result.StatusCode);
        var html = await result.Content.ReadAsStringAsync();
        Assert.Contains("Kết nối dữ liệu tạm gián đoạn", html);
        Assert.DoesNotContain("INTERNAL_CONNECTION_DETAIL", html);
        Assert.DoesNotContain("đã được hoàn tác", html);
        if (method == "POST") Assert.Contains("kiểm tra trạng thái trước khi gửi lại", html);
        Assert.Equal("no-store", result.Headers.CacheControl?.ToString());
    }
}
