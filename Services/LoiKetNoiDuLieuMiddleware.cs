using System.Data.Common;
using System.Net;

namespace DAChuyenNganh.Services;

public sealed class LoiKetNoiDuLieuMiddleware(RequestDelegate next, ILogger<LoiKetNoiDuLieuMiddleware> logger)
{
    public static bool LaLoiDuLieu(Exception error)
    {
        for (Exception? current = error; current is not null; current = current.InnerException)
            if (current is DbException or TimeoutException) return true;
        return false;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception error) when (!context.Response.HasStarted && LaLoiDuLieu(error))
        {
            logger.LogError(error, "Không truy cập được dữ liệu. Trace {Trace}", context.TraceIdentifier);
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.Headers.CacheControl = "no-store";
            var note = HttpMethods.IsGet(context.Request.Method)
                ? "Hãy kiểm tra dịch vụ SQL Server và tải lại trang sau khi kết nối được khôi phục."
                : "Chưa thể xác nhận kết quả thao tác. Hãy mở lại chứng từ để kiểm tra trạng thái trước khi gửi lại.";
            await context.Response.WriteAsync($$"""
                <!doctype html><html lang="vi"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
                <title>Kết nối dữ liệu tạm gián đoạn · Tiên Quý</title><link rel="stylesheet" href="/css/tienquy-type.css">
                <style>body{margin:0;padding:10vh 24px;background:#f4f7f5;color:#163b3d}main{max-width:720px;margin:auto;background:#fff;padding:36px;border:1px solid #dce6e1;border-radius:20px}h1{font-size:27px;line-height:1.5}p{line-height:1.8}a{display:inline-block;margin-top:12px;padding:12px 20px;background:#087c70;color:white;text-decoration:none;border-radius:9px}small{color:#657977;overflow-wrap:anywhere}</style>
                <main><small>TIÊN QUÝ · THU MUA VẬT TƯ</small><h1>Kết nối dữ liệu tạm gián đoạn</h1>
                <p>{{note}}</p><p>Nếu đang chạy trên laptop, hãy kiểm tra SQL Server đang hoạt động đúng với máy chủ đã cấu hình.</p>
                <a href="/">Mở lại tổng quan</a><p><small>Mã hỗ trợ: {{WebUtility.HtmlEncode(context.TraceIdentifier)}}</small></p></main></html>
                """);
        }
    }
}
