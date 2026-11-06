using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class HoanThienChungTuHoaDon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChiTietHoaDonMuaHang_HoaDonMuaHangId",
                table: "ChiTietHoaDonMuaHang");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "HoaDonMuaHang",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietHoaDonMuaHang_HoaDonMuaHangId_ChiTietDonDatHangId",
                table: "ChiTietHoaDonMuaHang",
                columns: new[] { "HoaDonMuaHangId", "ChiTietDonDatHangId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChiTietHoaDonMuaHang_HoaDonMuaHangId_ChiTietDonDatHangId",
                table: "ChiTietHoaDonMuaHang");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "HoaDonMuaHang");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietHoaDonMuaHang_HoaDonMuaHangId",
                table: "ChiTietHoaDonMuaHang",
                column: "HoaDonMuaHangId");
        }
    }
}
