using System.Text.Json;
using DAChuyenNganh.Data;
using DAChuyenNganh.Models.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ThuMua.Tests;

public sealed class ToanVenDuLieuTests(WebFixture f) : IClassFixture<WebFixture>
{
    [SqlTheory][InlineData(0)][InlineData(-1)]
    public async Task DATA_CHECK_SQL_chan_so_luong_khong_duong(decimal quantity)
    {
        var id=await f.PendingRequest();
        await f.Db(async db=>
        {
            var line=await db.ChiTietYeuCauMua.SingleAsync(x=>x.YeuCauMuaId==id);line.SoLuong=quantity;
            var error=await Assert.ThrowsAsync<DbUpdateException>(()=>db.SaveChangesAsync());
            var sql=Assert.IsType<SqlException>(error.InnerException);Assert.Equal(547,sql.Number);Assert.Contains("CK_ChiTietYeuCauMua_SoLuong",sql.Message);return 0;
        });
        Assert.Equal(2m,await f.Db(db=>db.ChiTietYeuCauMua.Where(x=>x.YeuCauMuaId==id).Select(x=>x.SoLuong).SingleAsync()));
    }
    [SqlFact] public async Task DATA_FK_SQL_chan_dong_tham_chieu_vat_tu_khong_ton_tai()
    {
        var id=await f.PendingRequest();
        await f.Db(async db=>
        {
            var line=await db.ChiTietYeuCauMua.SingleAsync(x=>x.YeuCauMuaId==id);line.VatTuId=int.MaxValue;
            var error=await Assert.ThrowsAsync<DbUpdateException>(()=>db.SaveChangesAsync());var sql=Assert.IsType<SqlException>(error.InnerException);
            Assert.Equal(547,sql.Number);Assert.Contains("FOREIGN KEY",sql.Message);return 0;
        });
    }
    [SqlFact] public async Task DATA_UNIQUE_SQL_chan_so_yeu_cau_trung()
    {
        await f.Db(async db=>
        {
            db.Add(new YeuCauMua {SoYeuCau="KT-YC-01",BoPhanId=await db.BoPhan.Select(x=>x.Id).FirstAsync(),NguoiTaoId="kt-nhanvien",NgayCanHang=DateTime.Today.AddDays(1)});
            var error=await Assert.ThrowsAsync<DbUpdateException>(()=>db.SaveChangesAsync());var sql=Assert.IsType<SqlException>(error.InnerException);
            Assert.Contains(sql.Number,new[]{2601,2627});Assert.Contains("SoYeuCau",sql.Message);return 0;
        });
        Assert.Equal(1,await f.Db(db=>db.YeuCauMua.CountAsync(x=>x.SoYeuCau=="KT-YC-01")));
    }
    [SqlFact] public async Task DATA_RESTRICT_SQL_giu_chung_tu_da_co_don_hang()
    {
        var id=await f.Db(db=>db.YeuCauMua.Where(x=>x.SoYeuCau=="KT-YC-DH-02").Select(x=>x.Id).SingleAsync());
        await f.Db(async db=>
        {
            var error=await Assert.ThrowsAsync<SqlException>(()=>db.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM YeuCauMua WHERE Id={id}"));Assert.Equal(547,error.Number);return 0;
        });
        Assert.True(await f.Db(db=>db.YeuCauMua.AnyAsync(x=>x.Id==id)));
    }
    [SqlFact] public async Task DATA_TRANSACTION_rollback_khong_luu_nua_chung_tu()
    {
        var marker="ROLLBACK-"+Guid.NewGuid().ToString("N")[..10];
        await f.Db(async db=>
        {
            await using var transaction=await db.Database.BeginTransactionAsync();
            var materials=await db.VatTu.OrderBy(x=>x.Id).Take(2).Select(x=>x.Id).ToListAsync();
            var req=new YeuCauMua {SoYeuCau=marker,BoPhanId=await db.BoPhan.Select(x=>x.Id).FirstAsync(),NguoiTaoId="kt-nhanvien",NgayCanHang=DateTime.Today.AddDays(2),ChiTiet=[new ChiTietYeuCauMua {VatTuId=materials[0],SoLuong=2}]};
            db.Add(req);await db.SaveChangesAsync();
            db.Add(new ChiTietYeuCauMua {YeuCauMuaId=req.Id,VatTuId=materials[1],SoLuong=0});
            await Assert.ThrowsAsync<DbUpdateException>(()=>db.SaveChangesAsync());await transaction.RollbackAsync();return 0;
        });
        Assert.False(await f.Db(db=>db.YeuCauMua.AnyAsync(x=>x.SoYeuCau==marker)));
    }
    [SqlFact] public async Task DATA_ROWVERSION_chan_hai_phien_ghi_de_noi_dung()
    {
        var id=await f.PendingRequest();using var s1=f.App.Services.CreateScope();using var s2=f.App.Services.CreateScope();
        var db1=s1.ServiceProvider.GetRequiredService<QuanLyThuMuaDbContext>();var db2=s2.ServiceProvider.GetRequiredService<QuanLyThuMuaDbContext>();
        var first=(await db1.YeuCauMua.FindAsync(id))!;var second=(await db2.YeuCauMua.FindAsync(id))!;
        first.GhiChu="Phiên A đã lưu";await db1.SaveChangesAsync();second.GhiChu="Phiên B dùng bản cũ";
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(()=>db2.SaveChangesAsync());
        Assert.Equal("Phiên A đã lưu",await f.Db(db=>db.YeuCauMua.Where(x=>x.Id==id).Select(x=>x.GhiChu).SingleAsync()));
    }
    [SqlFact] public async Task DATA_SCHEMA_luoc_do_SQL_khop_chuoi_nghiep_vu()
    {
        var schema=await f.Db(async db=>
        {
            await db.Database.OpenConnectionAsync();using var cmd=db.Database.GetDbConnection().CreateCommand();
            cmd.CommandText="""
            SELECT t.name AS Bang,c.name AS Cot,ty.name AS Kieu,c.max_length AS DoDai,c.precision AS DoChinhXac,c.scale AS SoLe,c.is_nullable AS ChoNull,c.is_identity AS TuTang
            FROM sys.tables t JOIN sys.columns c ON c.object_id=t.object_id JOIN sys.types ty ON ty.user_type_id=c.user_type_id
            WHERE t.is_ms_shipped=0 AND t.name<>'__EFMigrationsHistory' ORDER BY t.name,c.column_id;
            SELECT t.name AS Bang,i.name AS ChiMuc,i.is_primary_key AS KhoaChinh,i.is_unique AS DuyNhat,c.name AS Cot,ic.key_ordinal AS ThuTu,i.filter_definition AS DieuKien
            FROM sys.tables t JOIN sys.indexes i ON i.object_id=t.object_id JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id JOIN sys.columns c ON c.object_id=t.object_id AND c.column_id=ic.column_id
            WHERE t.is_ms_shipped=0 AND i.index_id>0 AND ic.key_ordinal>0 AND t.name<>'__EFMigrationsHistory' ORDER BY t.name,i.name,ic.key_ordinal;
            SELECT fk.name AS Ten,OBJECT_NAME(fk.parent_object_id) AS BangCon,c.name AS CotCon,OBJECT_NAME(fk.referenced_object_id) AS BangCha,COL_NAME(fkc.referenced_object_id,fkc.referenced_column_id) AS CotCha,c.is_nullable AS ChoNull,fk.delete_referential_action_desc AS KhiXoa
            FROM sys.foreign_keys fk JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id=fk.object_id JOIN sys.columns c ON c.object_id=fkc.parent_object_id AND c.column_id=fkc.parent_column_id ORDER BY BangCon,Ten;
            SELECT OBJECT_NAME(parent_object_id) AS Bang,name AS Ten,definition AS DieuKien FROM sys.check_constraints ORDER BY Bang,Ten;
            """;
            using var reader=await cmd.ExecuteReaderAsync();var result=new Dictionary<string,List<Dictionary<string,object?>>>();
            foreach(var set in new[]{"Cot","ChiMuc","KhoaNgoai","CHECK"})
            {
                var rows=new List<Dictionary<string,object?>>();while(await reader.ReadAsync()) {var row=new Dictionary<string,object?>();for(var i=0;i<reader.FieldCount;i++)row[reader.GetName(i)]=reader.IsDBNull(i)?null:reader.GetValue(i);rows.Add(row);}result[set]=rows;await reader.NextResultAsync();
            }
            return result;
        });
        foreach(var (child,parent) in new[]{("BaoGia","YeuCauMua"),("DonDatHang","YeuCauMua"),("DonDatHang","BaoGia"),("ChiTietPhieuNhap","ChiTietDonDatHang"),("ChiTietHoaDonMuaHang","ChiTietDonDatHang"),("CongNoPhaiTra","HoaDonMuaHang"),("GiaoDichThanhToan","CongNoPhaiTra"),("ThietBiXacThuc","AspNetUsers")})
            Assert.Contains(schema["KhoaNgoai"],r=>r["BangCon"]?.ToString()==child && r["BangCha"]?.ToString()==parent);
        Assert.Contains(schema["CHECK"],r=>r["Ten"]?.ToString()=="CK_GiaoDichThanhToan_SoTien");
        Assert.Contains(schema["ChiMuc"],r=>r["Bang"]?.ToString()=="CongNoPhaiTra" && r["Cot"]?.ToString()=="HoaDonMuaHangId" && Equals(r["DuyNhat"],true));
        var rounding=await f.Db(async db=>{
            var rows=new List<object>();
            foreach(var (qty,price) in new[]{(0.005m,1.00m),(1.255m,1.00m),(2.345m,1.25m)}){
                var qtyParam=new SqlParameter("@sl",System.Data.SqlDbType.Decimal){Precision=18,Scale=3,Value=qty};
                var priceParam=new SqlParameter("@gia",System.Data.SqlDbType.Decimal){Precision=18,Scale=2,Value=price};
                var sql=await db.Database.SqlQueryRaw<decimal>("SELECT CAST(ROUND(@sl*@gia,2) AS decimal(18,2)) AS [Value]",qtyParam,priceParam).SingleAsync();
                var csharp=DAChuyenNganh.Services.QuyUoc.ThanhTien(qty,price);Assert.Equal(csharp,sql);rows.Add(new{SoLuong=qty,DonGia=price,CSharp=csharp,SQL=sql});
            }return rows;
        });
        var folder=Path.Combine(BaoCaoFixture.Root,"TestResults");Directory.CreateDirectory(folder);
        await File.WriteAllTextAsync(Path.Combine(folder,"LuocDoSQL.json"),JsonSerializer.Serialize(schema,new JsonSerializerOptions {WriteIndented=true}));
        await File.WriteAllTextAsync(Path.Combine(folder,"LamTronSQL.json"),JsonSerializer.Serialize(rounding,new JsonSerializerOptions {WriteIndented=true}));
    }
    [SqlFact] public async Task DATA_SCRIPT_SQL_tao_CSDL_moi_va_chay_lai_an_toan()
    {
        var name="ThuMua_KiemThu_Script_"+Guid.NewGuid().ToString("N");
        var connection=await f.Db(db=>Task.FromResult(db.Database.GetConnectionString()!));
        var builder=new SqlConnectionStringBuilder(connection){InitialCatalog="master",MultipleActiveResultSets=false};
        var made=false;
        try
        {
            await using(var master=new SqlConnection(builder.ConnectionString))
            {
                await master.OpenAsync();using var create=master.CreateCommand();create.CommandText="CREATE DATABASE ["+name+"]";await create.ExecuteNonQueryAsync();made=true;
            }
            builder.InitialCatalog=name;await using(var target=new SqlConnection(builder.ConnectionString))
            {
                await target.OpenAsync();var script=await File.ReadAllTextAsync(Path.Combine(BaoCaoFixture.Root,"sql","TaoCoSoDuLieu.sql"));
                var batches=System.Text.RegularExpressions.Regex.Split(script,@"^\s*GO\s*$",System.Text.RegularExpressions.RegexOptions.Multiline|System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                for(var turn=0;turn<2;turn++)foreach(var batch in batches.Where(x=>!string.IsNullOrWhiteSpace(x))) {using var cmd=target.CreateCommand();cmd.CommandText=batch;cmd.CommandTimeout=60;await cmd.ExecuteNonQueryAsync();}
                using var count=target.CreateCommand();count.CommandText="SELECT COUNT(*) FROM __EFMigrationsHistory";
                var expected=await f.Db(async db=>(await db.Database.GetAppliedMigrationsAsync()).Count());Assert.Equal(expected,Convert.ToInt32(await count.ExecuteScalarAsync()));
                count.CommandText="SELECT COUNT(*) FROM sys.foreign_keys WHERE OBJECT_NAME(parent_object_id)='ThietBiXacThuc' AND OBJECT_NAME(referenced_object_id)='AspNetUsers'";Assert.Equal(1,Convert.ToInt32(await count.ExecuteScalarAsync()));
            }
        }
        finally
        {
            if(made && name.StartsWith("ThuMua_KiemThu_Script_",StringComparison.Ordinal))
            {
                // Giữ database riêng của ca script để có thể mở SSMS kiểm tra.
                Assert.StartsWith("ThuMua_KiemThu_Script_",name);
            }
        }
    }
}
