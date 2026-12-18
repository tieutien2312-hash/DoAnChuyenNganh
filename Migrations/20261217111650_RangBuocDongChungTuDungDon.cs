using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class RangBuocDongChungTuDungDon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach(var item in new[]{("TR_ChiTietPhieuNhap_DungDon","ChiTietPhieuNhap","PhieuNhapHang","PhieuNhapHangId"),("TR_ChiTietHoaDon_DungDon","ChiTietHoaDonMuaHang","HoaDonMuaHang","HoaDonMuaHangId")})
                migrationBuilder.Sql($"EXEC(N'CREATE OR ALTER TRIGGER dbo.{item.Item1} ON dbo.{item.Item2} AFTER INSERT,UPDATE AS BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM inserted i JOIN dbo.{item.Item3} p ON p.Id=i.{item.Item4} JOIN dbo.ChiTietDonDatHang d ON d.Id=i.ChiTietDonDatHangId WHERE p.DonDatHangId<>d.DonDatHangId) THROW 51001,N''Dong chung tu khong thuoc dung don dat hang'',1; END');");
            foreach(var item in new[]{("TR_PhieuNhap_DungDon","PhieuNhapHang","ChiTietPhieuNhap","PhieuNhapHangId"),("TR_HoaDon_DungDon","HoaDonMuaHang","ChiTietHoaDonMuaHang","HoaDonMuaHangId")})
                migrationBuilder.Sql($"EXEC(N'CREATE OR ALTER TRIGGER dbo.{item.Item1} ON dbo.{item.Item2} AFTER UPDATE AS BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM inserted i JOIN dbo.{item.Item3} c ON c.{item.Item4}=i.Id JOIN dbo.ChiTietDonDatHang d ON d.Id=c.ChiTietDonDatHangId WHERE i.DonDatHangId<>d.DonDatHangId) THROW 51001,N''Khong the chuyen chung tu sang don khac'',1; END');");
            migrationBuilder.AlterColumn<int>(
                name: "PhienBanNoiDung",
                table: "DonDatHang",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach(var trigger in new[]{"TR_ChiTietPhieuNhap_DungDon","TR_ChiTietHoaDon_DungDon","TR_PhieuNhap_DungDon","TR_HoaDon_DungDon"})migrationBuilder.Sql($"DROP TRIGGER IF EXISTS dbo.{trigger};");
            migrationBuilder.AlterColumn<int>(
                name: "PhienBanNoiDung",
                table: "DonDatHang",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1);
        }
    }
}
