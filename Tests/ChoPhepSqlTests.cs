using Xunit;
namespace ThuMua.Tests;
// Không tự tạo database chỉ vì chạy dotnet test trên máy thành viên.
public sealed class SqlFactAttribute:FactAttribute
{
    public SqlFactAttribute(){if(!ChoPhepSqlTests.DuocPhep)Skip=ChoPhepSqlTests.LyDo;}
}
public sealed class SqlTheoryAttribute:TheoryAttribute
{
    public SqlTheoryAttribute(){if(!ChoPhepSqlTests.DuocPhep)Skip=ChoPhepSqlTests.LyDo;}
}
public static class ChoPhepSqlTests
{
    public const string LyDo="Kiểm thử SQL tạo database riêng đã tắt mặc định. Chỉ bật THUMUA_CHO_PHEP_TEST_SQL=1 trên môi trường kiểm thử được cho phép.";
    public static bool DuocPhep=>Environment.GetEnvironmentVariable("THUMUA_CHO_PHEP_TEST_SQL")=="1";
    public static void KiemTra(){if(!DuocPhep)throw new InvalidOperationException(LyDo);}
}
