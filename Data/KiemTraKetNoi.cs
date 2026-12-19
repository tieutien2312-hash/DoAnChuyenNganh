using Microsoft.Data.SqlClient;
using System.Net;
namespace DAChuyenNganh.Data;

public sealed record KetQuaKetNoi(string MayChu,string Database,string CheDo,string ThongBao,int SoMigration=0)
{public bool LaGoc=>CheDo=="Goc";public bool LaMoRong=>CheDo=="MoRong";}

/// <summary>Chỉ SELECT để chọn mô hình, không tạo DB/bảng/tài khoản/migration.</summary>
public static class KiemTraKetNoi
{
    public static async Task<KetQuaKetNoi> DocAsync(string? connectionString)
    {
        SqlConnectionStringBuilder settings;
        try{settings=new(connectionString??"");}catch(ArgumentException){return new("","","CanCauHinh","Chuỗi kết nối SQL không hợp lệ.");}
        var server=settings.DataSource;var database=settings.InitialCatalog;
        if(string.IsNullOrWhiteSpace(server)||string.IsNullOrWhiteSpace(database))return new(server,database,"CanCauHinh","Chưa cấu hình máy chủ và tên database của nhóm.");
        settings.ConnectTimeout=5;
        try
        {
            await using var connection=new SqlConnection(settings.ConnectionString);await connection.OpenAsync();
            await using var command=connection.CreateCommand();command.CommandTimeout=5;
            command.CommandText="""
                SELECT CASE WHEN OBJECT_ID(N'dbo.AspNetUsers',N'U') IS NOT NULL
                  AND OBJECT_ID(N'dbo.YeuCauMua',N'U') IS NOT NULL
                  AND OBJECT_ID(N'dbo.LichSuThaoTac',N'U') IS NOT NULL THEN 1 ELSE 0 END,
                  CASE WHEN COL_LENGTH(N'dbo.AspNetUsers',N'BoPhanId') IS NOT NULL
                    AND OBJECT_ID(N'dbo.BienBanGiaoBu',N'U') IS NOT NULL THEN 1 ELSE 0 END;
                """;
            await using var reader=await command.ExecuteReaderAsync();await reader.ReadAsync();
            var original=reader.GetInt32(0)==1;var extended=reader.GetInt32(1)==1;await reader.CloseAsync();
            if(!original)return new(server,database,"CanCauHinh","Database chưa có bộ bảng dbo của bản MVC gốc. Không tự chuyển schema Tuan4 hoặc tạo bảng.");
            command.CommandText="SELECT CASE WHEN OBJECT_ID(N'dbo.__EFMigrationsHistory',N'U') IS NULL THEN 0 ELSE 1 END";
            var history=Convert.ToInt32(await command.ExecuteScalarAsync())==1;var migrations=0;
            if(history){command.CommandText="SELECT COUNT(*) FROM dbo.__EFMigrationsHistory";migrations=Convert.ToInt32(await command.ExecuteScalarAsync());}
            return new(server,database,extended?"MoRong":"Goc",extended?"Đã nhận diện cấu trúc mở rộng có sẵn.":"Đã nhận diện cấu trúc MVC gốc; giữ nguyên database.",migrations);
        }
        catch(SqlException){return new(server,database,"CanCauHinh","Không kết nối được SQL Server/database đã cấu hình. Kiểm tra tên instance, Windows Authentication và database đang có; ứng dụng không tự tạo hoặc thay database.");}
    }
    public static async Task HienHuongDanAsync(WebApplicationBuilder builder,KetQuaKetNoi result)
    {
        var app=builder.Build();
        app.MapGet("/{**path}",()=>Results.Content($$"""
            <!doctype html><html lang="vi"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
            <title>Tiên Quý · Kết nối database</title><style>body{font:16px/1.65 'Segoe UI',sans-serif;background:#f4f7f3;color:#173b38;margin:0;padding:8vh 22px}main{max-width:730px;margin:auto;background:white;border:1px solid #dce5db;border-radius:20px;padding:34px}h1{font-size:27px}code{background:#f1f5ef;padding:6px;border-radius:6px;overflow-wrap:anywhere}</style>
            <main><small>TIÊN QUÝ · ASP.NET CORE MVC</small><h1>Cần cấu hình kết nối database của nhóm</h1>
            <p>{{WebUtility.HtmlEncode(result.ThongBao)}}</p><p>Máy chủ: <code>{{WebUtility.HtmlEncode(result.MayChu)}}</code><br>Database: <code>{{WebUtility.HtmlEncode(result.Database)}}</code></p>
            <p>Tạo <code>appsettings.Local.json</code> trong thư mục dự án, đặt <code>ConnectionStrings:KetNoiMacDinh</code> theo SQL Server đang dùng. Xem <code>appsettings.Local.example.json</code> và README, rồi khởi động lại web.</p>
            <p><strong>Không cần chạy update-database, reset, seed hoặc tạo database mới để xử lý màn hình này.</strong></p>
            <p>Ứng dụng chưa ghi dữ liệu hay sửa cấu trúc database.</p></main></html>
            ""","text/html; charset=utf-8",statusCode:503));
        await app.RunAsync();
    }
}
