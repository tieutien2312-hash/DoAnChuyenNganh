using System.IO.Compression;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace DAChuyenNganh.Goc.Services;

public static class PowerBIService
{
    public static string? EmbedUrl(IConfiguration config)
    {
        if (!Guid.TryParse(config["PowerBI:ReportId"], out var report) || report == Guid.Empty ||
            !Guid.TryParse(config["PowerBI:WorkspaceId"], out var workspace) || workspace == Guid.Empty) return null;
        var url=$"https://app.powerbi.com/reportEmbed?reportId={report:D}&groupId={workspace:D}&autoAuth=true";
        if (Guid.TryParse(config["PowerBI:TenantId"], out var tenant) && tenant != Guid.Empty) url += $"&ctid={tenant:D}";
        return url;
    }

    public static byte[] KetNoi(string? connection)
    {
        var sql = new SqlConnectionStringBuilder(connection);
        if (string.IsNullOrWhiteSpace(sql.DataSource) || string.IsNullOrWhiteSpace(sql.InitialCatalog))
            throw new InvalidOperationException("Chưa có máy chủ/database cho Power BI.");
        return JsonSerializer.SerializeToUtf8Bytes(new
        {
            version="0.1", connections=new[]{new{details=new{protocol="tds",address=new{server=sql.DataSource,database=sql.InitialCatalog}},options=new{},mode="Import"}}
        },new JsonSerializerOptions{WriteIndented=true});
    }

    public static byte[] DuAn()
    {
        using var output=new MemoryStream();
        using(var zip=new ZipArchive(output,ZipArchiveMode.Create,true))
        {
            var assembly=typeof(PowerBIService).Assembly;
            const string prefix="PowerBI/";
            foreach(var name in assembly.GetManifestResourceNames().Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)))
            {
                using var input=assembly.GetManifestResourceStream(name)!;
                using var entry=zip.CreateEntry(name[prefix.Length..].Replace('\\','/')).Open();input.CopyTo(entry);
            }
        }
        return output.ToArray();
    }
}
