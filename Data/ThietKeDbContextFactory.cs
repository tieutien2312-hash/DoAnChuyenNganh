using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace DAChuyenNganh.Data;

/// <summary>Công cụ EF cho bản mở rộng không được cập nhật nhầm database gốc.</summary>
public sealed class ThietKeDbContextFactory:IDesignTimeDbContextFactory<QuanLyThuMuaDbContext>
{
    public QuanLyThuMuaDbContext CreateDbContext(string[] args)
    {
        var config=new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json",optional:true).AddJsonFile("appsettings.Local.json",optional:true)
            .AddEnvironmentVariables().AddCommandLine(args).Build();
        var connection=config.GetConnectionString("KetNoiMacDinh");
        var settings=new SqlConnectionStringBuilder(connection??"");
        if(!settings.InitialCatalog.Contains("KiemThu",StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Công cụ EF của bản mở rộng không áp dụng vào database gốc. Bản Goc chạy cấu trúc đang có và không cần update-database.");
        return new(new DbContextOptionsBuilder<QuanLyThuMuaDbContext>().UseSqlServer(connection).Options);
    }
}
