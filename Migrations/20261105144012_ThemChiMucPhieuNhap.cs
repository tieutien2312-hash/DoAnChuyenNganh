using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class ThemChiMucPhieuNhap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChiTietPhieuNhap_PhieuNhapHangId",
                table: "ChiTietPhieuNhap");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuNhap_PhieuNhapHangId_ChiTietDonDatHangId",
                table: "ChiTietPhieuNhap",
                columns: new[] { "PhieuNhapHangId", "ChiTietDonDatHangId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChiTietPhieuNhap_PhieuNhapHangId_ChiTietDonDatHangId",
                table: "ChiTietPhieuNhap");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuNhap_PhieuNhapHangId",
                table: "ChiTietPhieuNhap",
                column: "PhieuNhapHangId");
        }
    }
}
