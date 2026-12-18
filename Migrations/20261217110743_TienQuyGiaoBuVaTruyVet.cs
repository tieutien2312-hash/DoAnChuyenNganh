using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class TienQuyGiaoBuVaTruyVet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BienBanGiaoBuId",
                table: "PhieuNhapHang",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KhoaYeuCau",
                table: "PhieuNhapHang",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoPhieuGiaoNcc",
                table: "PhieuNhapHang",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DuLieuSau",
                table: "LichSuThaoTac",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DuLieuTruoc",
                table: "LichSuThaoTac",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChiTietJson",
                table: "KetQuaDoiChieu",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NguoiThucHienId",
                table: "KetQuaDoiChieu",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HoaDonGocId",
                table: "HoaDonMuaHang",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LyDoHuy",
                table: "HoaDonMuaHang",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KhoaYeuCau",
                table: "GiaoDichThanhToan",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayDuKienGiao",
                table: "DonDatHang",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PhienBanNoiDung",
                table: "DonDatHang",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DieuKienGiaoNhan",
                table: "BaoGia",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DieuKienThanhToan",
                table: "BaoGia",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NguoiLuaChonId",
                table: "BaoGia",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiDiemLuaChon",
                table: "BaoGia",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BoPhanId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BienBanGiaoBu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoBienBan = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ChiTietPhieuNhapGocId = table.Column<int>(type: "int", nullable: false),
                    SoLuongDuocBu = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NguoiLapId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BienBanGiaoBu", x => x.Id);
                    table.CheckConstraint("CK_BienBanGiaoBu_Luong", "SoLuongDuocBu > 0");
                    table.ForeignKey(
                        name: "FK_BienBanGiaoBu_ChiTietPhieuNhap_ChiTietPhieuNhapGocId",
                        column: x => x.ChiTietPhieuNhapGocId,
                        principalTable: "ChiTietPhieuNhap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhapHang_BienBanGiaoBuId",
                table: "PhieuNhapHang",
                column: "BienBanGiaoBuId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhapHang_KhoaYeuCau",
                table: "PhieuNhapHang",
                column: "KhoaYeuCau",
                unique: true,
                filter: "[KhoaYeuCau] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDonMuaHang_HoaDonGocId",
                table: "HoaDonMuaHang",
                column: "HoaDonGocId",
                unique: true,
                filter: "[HoaDonGocId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDonMuaHang_TrangThai_NgayHoaDon",
                table: "HoaDonMuaHang",
                columns: new[] { "TrangThai", "NgayHoaDon" });

            migrationBuilder.CreateIndex(
                name: "IX_GiaoDichThanhToan_KhoaYeuCau",
                table: "GiaoDichThanhToan",
                column: "KhoaYeuCau",
                unique: true,
                filter: "[KhoaYeuCau] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DonDatHang_TrangThai_NgayDuKienGiao",
                table: "DonDatHang",
                columns: new[] { "TrangThai", "NgayDuKienGiao" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_BoPhanId",
                table: "AspNetUsers",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_BienBanGiaoBu_ChiTietPhieuNhapGocId",
                table: "BienBanGiaoBu",
                column: "ChiTietPhieuNhapGocId");

            migrationBuilder.CreateIndex(
                name: "IX_BienBanGiaoBu_SoBienBan",
                table: "BienBanGiaoBu",
                column: "SoBienBan",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_BoPhan_BoPhanId",
                table: "AspNetUsers",
                column: "BoPhanId",
                principalTable: "BoPhan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HoaDonMuaHang_HoaDonMuaHang_HoaDonGocId",
                table: "HoaDonMuaHang",
                column: "HoaDonGocId",
                principalTable: "HoaDonMuaHang",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuNhapHang_BienBanGiaoBu_BienBanGiaoBuId",
                table: "PhieuNhapHang",
                column: "BienBanGiaoBuId",
                principalTable: "BienBanGiaoBu",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_BoPhan_BoPhanId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_HoaDonMuaHang_HoaDonMuaHang_HoaDonGocId",
                table: "HoaDonMuaHang");

            migrationBuilder.DropForeignKey(
                name: "FK_PhieuNhapHang_BienBanGiaoBu_BienBanGiaoBuId",
                table: "PhieuNhapHang");

            migrationBuilder.DropTable(
                name: "BienBanGiaoBu");

            migrationBuilder.DropIndex(
                name: "IX_PhieuNhapHang_BienBanGiaoBuId",
                table: "PhieuNhapHang");

            migrationBuilder.DropIndex(
                name: "IX_PhieuNhapHang_KhoaYeuCau",
                table: "PhieuNhapHang");

            migrationBuilder.DropIndex(
                name: "IX_HoaDonMuaHang_HoaDonGocId",
                table: "HoaDonMuaHang");

            migrationBuilder.DropIndex(
                name: "IX_HoaDonMuaHang_TrangThai_NgayHoaDon",
                table: "HoaDonMuaHang");

            migrationBuilder.DropIndex(
                name: "IX_GiaoDichThanhToan_KhoaYeuCau",
                table: "GiaoDichThanhToan");

            migrationBuilder.DropIndex(
                name: "IX_DonDatHang_TrangThai_NgayDuKienGiao",
                table: "DonDatHang");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_BoPhanId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "BienBanGiaoBuId",
                table: "PhieuNhapHang");

            migrationBuilder.DropColumn(
                name: "KhoaYeuCau",
                table: "PhieuNhapHang");

            migrationBuilder.DropColumn(
                name: "SoPhieuGiaoNcc",
                table: "PhieuNhapHang");

            migrationBuilder.DropColumn(
                name: "DuLieuSau",
                table: "LichSuThaoTac");

            migrationBuilder.DropColumn(
                name: "DuLieuTruoc",
                table: "LichSuThaoTac");

            migrationBuilder.DropColumn(
                name: "ChiTietJson",
                table: "KetQuaDoiChieu");

            migrationBuilder.DropColumn(
                name: "NguoiThucHienId",
                table: "KetQuaDoiChieu");

            migrationBuilder.DropColumn(
                name: "HoaDonGocId",
                table: "HoaDonMuaHang");

            migrationBuilder.DropColumn(
                name: "LyDoHuy",
                table: "HoaDonMuaHang");

            migrationBuilder.DropColumn(
                name: "KhoaYeuCau",
                table: "GiaoDichThanhToan");

            migrationBuilder.DropColumn(
                name: "NgayDuKienGiao",
                table: "DonDatHang");

            migrationBuilder.DropColumn(
                name: "PhienBanNoiDung",
                table: "DonDatHang");

            migrationBuilder.DropColumn(
                name: "DieuKienGiaoNhan",
                table: "BaoGia");

            migrationBuilder.DropColumn(
                name: "DieuKienThanhToan",
                table: "BaoGia");

            migrationBuilder.DropColumn(
                name: "NguoiLuaChonId",
                table: "BaoGia");

            migrationBuilder.DropColumn(
                name: "ThoiDiemLuaChon",
                table: "BaoGia");

            migrationBuilder.DropColumn(
                name: "BoPhanId",
                table: "AspNetUsers");
        }
    }
}
