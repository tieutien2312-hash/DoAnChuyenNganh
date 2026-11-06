using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class RangBuocLuaChonBaoGia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DonDatHang_YeuCauMuaId",
                table: "DonDatHang");

            migrationBuilder.CreateIndex(
                name: "IX_DonDatHang_YeuCauMuaId",
                table: "DonDatHang",
                column: "YeuCauMuaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BaoGia_YeuCauMuaId",
                table: "BaoGia",
                column: "YeuCauMuaId",
                unique: true,
                filter: "[DuocChon] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DonDatHang_YeuCauMuaId",
                table: "DonDatHang");

            migrationBuilder.DropIndex(
                name: "IX_BaoGia_YeuCauMuaId",
                table: "BaoGia");

            migrationBuilder.CreateIndex(
                name: "IX_DonDatHang_YeuCauMuaId",
                table: "DonDatHang",
                column: "YeuCauMuaId");
        }
    }
}
