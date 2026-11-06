using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BoPhan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaBoPhan = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TenBoPhan = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoPhan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DanhMucVatTu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDanhMuc = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TenDanhMuc = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucVatTu", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LichSuThaoTac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiDungId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    NghiepVu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HanhDong = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaChungTu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ChiTiet = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuThaoTac", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NhaCungCap",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNhaCungCap = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TenNhaCungCap = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    MaSoThue = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NguoiLienHe = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhaCungCap", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "YeuCauMua",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoYeuCau = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCanHang = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BoPhanId = table.Column<int>(type: "int", nullable: false),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YeuCauMua", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YeuCauMua_BoPhan_BoPhanId",
                        column: x => x.BoPhanId,
                        principalTable: "BoPhan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VatTu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaVatTu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TenVatTu = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    DonViTinh = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DanhMucVatTuId = table.Column<int>(type: "int", nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VatTu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VatTu_DanhMucVatTu_DanhMucVatTuId",
                        column: x => x.DanhMucVatTuId,
                        principalTable: "DanhMucVatTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaoGia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoBaoGia = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    YeuCauMuaId = table.Column<int>(type: "int", nullable: false),
                    NhaCungCapId = table.Column<int>(type: "int", nullable: false),
                    NgayBaoGia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayHetHan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianGiaoHangNgay = table.Column<int>(type: "int", nullable: true),
                    LyDoLuaChon = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DuocChon = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaoGia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaoGia_NhaCungCap_NhaCungCapId",
                        column: x => x.NhaCungCapId,
                        principalTable: "NhaCungCap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BaoGia_YeuCauMua_YeuCauMuaId",
                        column: x => x.YeuCauMuaId,
                        principalTable: "YeuCauMua",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuPheDuyetYeuCau",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YeuCauMuaId = table.Column<int>(type: "int", nullable: false),
                    NguoiThucHienId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    HanhDong = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuPheDuyetYeuCau", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuPheDuyetYeuCau_YeuCauMua_YeuCauMuaId",
                        column: x => x.YeuCauMuaId,
                        principalTable: "YeuCauMua",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietYeuCauMua",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YeuCauMuaId = table.Column<int>(type: "int", nullable: false),
                    VatTuId = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietYeuCauMua", x => x.Id);
                    table.CheckConstraint("CK_ChiTietYeuCauMua_SoLuong", "[SoLuong] > 0");
                    table.ForeignKey(
                        name: "FK_ChiTietYeuCauMua_VatTu_VatTuId",
                        column: x => x.VatTuId,
                        principalTable: "VatTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietYeuCauMua_YeuCauMua_YeuCauMuaId",
                        column: x => x.YeuCauMuaId,
                        principalTable: "YeuCauMua",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietBaoGia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaoGiaId = table.Column<int>(type: "int", nullable: false),
                    VatTuId = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietBaoGia", x => x.Id);
                    table.CheckConstraint("CK_ChiTietBaoGia_DonGia", "[DonGia] >= 0");
                    table.CheckConstraint("CK_ChiTietBaoGia_SoLuong", "[SoLuong] > 0");
                    table.ForeignKey(
                        name: "FK_ChiTietBaoGia_BaoGia_BaoGiaId",
                        column: x => x.BaoGiaId,
                        principalTable: "BaoGia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietBaoGia_VatTu_VatTuId",
                        column: x => x.VatTuId,
                        principalTable: "VatTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DonDatHang",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoDonDatHang = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    YeuCauMuaId = table.Column<int>(type: "int", nullable: false),
                    NhaCungCapId = table.Column<int>(type: "int", nullable: false),
                    BaoGiaId = table.Column<int>(type: "int", nullable: true),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonDatHang", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DonDatHang_BaoGia_BaoGiaId",
                        column: x => x.BaoGiaId,
                        principalTable: "BaoGia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DonDatHang_NhaCungCap_NhaCungCapId",
                        column: x => x.NhaCungCapId,
                        principalTable: "NhaCungCap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DonDatHang_YeuCauMua_YeuCauMuaId",
                        column: x => x.YeuCauMuaId,
                        principalTable: "YeuCauMua",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietDonDatHang",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonDatHangId = table.Column<int>(type: "int", nullable: false),
                    VatTuId = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietDonDatHang", x => x.Id);
                    table.CheckConstraint("CK_ChiTietDonDatHang_DonGia", "[DonGia] >= 0");
                    table.CheckConstraint("CK_ChiTietDonDatHang_SoLuong", "[SoLuong] > 0");
                    table.ForeignKey(
                        name: "FK_ChiTietDonDatHang_DonDatHang_DonDatHangId",
                        column: x => x.DonDatHangId,
                        principalTable: "DonDatHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietDonDatHang_VatTu_VatTuId",
                        column: x => x.VatTuId,
                        principalTable: "VatTu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoaDonMuaHang",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoHoaDon = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    DonDatHangId = table.Column<int>(type: "int", nullable: false),
                    NhaCungCapId = table.Column<int>(type: "int", nullable: false),
                    NgayHoaDon = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HanThanhToan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDonMuaHang", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HoaDonMuaHang_DonDatHang_DonDatHangId",
                        column: x => x.DonDatHangId,
                        principalTable: "DonDatHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoaDonMuaHang_NhaCungCap_NhaCungCapId",
                        column: x => x.NhaCungCapId,
                        principalTable: "NhaCungCap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LichSuPheDuyetDonHang",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonDatHangId = table.Column<int>(type: "int", nullable: false),
                    NguoiThucHienId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    HanhDong = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuPheDuyetDonHang", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuPheDuyetDonHang_DonDatHang_DonDatHangId",
                        column: x => x.DonDatHangId,
                        principalTable: "DonDatHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhieuNhapHang",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoPhieuNhap = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DonDatHangId = table.Column<int>(type: "int", nullable: false),
                    NgayNhap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiNhanId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuNhapHang", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhieuNhapHang_DonDatHang_DonDatHangId",
                        column: x => x.DonDatHangId,
                        principalTable: "DonDatHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietHoaDonMuaHang",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoaDonMuaHangId = table.Column<int>(type: "int", nullable: false),
                    ChiTietDonDatHangId = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietHoaDonMuaHang", x => x.Id);
                    table.CheckConstraint("CK_ChiTietHoaDonMuaHang_DonGia", "[DonGia] >= 0");
                    table.CheckConstraint("CK_ChiTietHoaDonMuaHang_SoLuong", "[SoLuong] > 0");
                    table.ForeignKey(
                        name: "FK_ChiTietHoaDonMuaHang_ChiTietDonDatHang_ChiTietDonDatHangId",
                        column: x => x.ChiTietDonDatHangId,
                        principalTable: "ChiTietDonDatHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietHoaDonMuaHang_HoaDonMuaHang_HoaDonMuaHangId",
                        column: x => x.HoaDonMuaHangId,
                        principalTable: "HoaDonMuaHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CongNoPhaiTra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoaDonMuaHangId = table.Column<int>(type: "int", nullable: false),
                    NhaCungCapId = table.Column<int>(type: "int", nullable: false),
                    TongTienPhaiTra = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HanThanhToan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongNoPhaiTra", x => x.Id);
                    table.CheckConstraint("CK_CongNoPhaiTra_TongTienPhaiTra", "[TongTienPhaiTra] >= 0");
                    table.ForeignKey(
                        name: "FK_CongNoPhaiTra_HoaDonMuaHang_HoaDonMuaHangId",
                        column: x => x.HoaDonMuaHangId,
                        principalTable: "HoaDonMuaHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongNoPhaiTra_NhaCungCap_NhaCungCapId",
                        column: x => x.NhaCungCapId,
                        principalTable: "NhaCungCap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KetQuaDoiChieu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoaDonMuaHangId = table.Column<int>(type: "int", nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HopLe = table.Column<bool>(type: "bit", nullable: false),
                    ChenhLechSoLuong = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    ChenhLechDonGia = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NguoiPheDuyetNgoaiLeId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQuaDoiChieu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KetQuaDoiChieu_HoaDonMuaHang_HoaDonMuaHangId",
                        column: x => x.HoaDonMuaHangId,
                        principalTable: "HoaDonMuaHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietPhieuNhap",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhieuNhapHangId = table.Column<int>(type: "int", nullable: false),
                    ChiTietDonDatHangId = table.Column<int>(type: "int", nullable: false),
                    SoLuongThucNhan = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    SoLuongHong = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    TinhTrang = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietPhieuNhap", x => x.Id);
                    table.CheckConstraint("CK_ChiTietPhieuNhap_SoLuongHong", "[SoLuongHong] >= 0 AND [SoLuongHong] <= [SoLuongThucNhan]");
                    table.CheckConstraint("CK_ChiTietPhieuNhap_SoLuongThucNhan", "[SoLuongThucNhan] >= 0");
                    table.ForeignKey(
                        name: "FK_ChiTietPhieuNhap_ChiTietDonDatHang_ChiTietDonDatHangId",
                        column: x => x.ChiTietDonDatHangId,
                        principalTable: "ChiTietDonDatHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietPhieuNhap_PhieuNhapHang_PhieuNhapHangId",
                        column: x => x.PhieuNhapHangId,
                        principalTable: "PhieuNhapHang",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GiaoDichThanhToan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CongNoPhaiTraId = table.Column<int>(type: "int", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NgayThanhToan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhuongThuc = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MaGiaoDich = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    NguoiGhiNhanId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoDichThanhToan", x => x.Id);
                    table.CheckConstraint("CK_GiaoDichThanhToan_SoTien", "[SoTien] > 0");
                    table.ForeignKey(
                        name: "FK_GiaoDichThanhToan_CongNoPhaiTra_CongNoPhaiTraId",
                        column: x => x.CongNoPhaiTraId,
                        principalTable: "CongNoPhaiTra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BaoGia_NhaCungCapId",
                table: "BaoGia",
                column: "NhaCungCapId");

            migrationBuilder.CreateIndex(
                name: "IX_BaoGia_SoBaoGia",
                table: "BaoGia",
                column: "SoBaoGia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BaoGia_YeuCauMuaId_NhaCungCapId",
                table: "BaoGia",
                columns: new[] { "YeuCauMuaId", "NhaCungCapId" });

            migrationBuilder.CreateIndex(
                name: "IX_BoPhan_MaBoPhan",
                table: "BoPhan",
                column: "MaBoPhan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietBaoGia_BaoGiaId_VatTuId",
                table: "ChiTietBaoGia",
                columns: new[] { "BaoGiaId", "VatTuId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietBaoGia_VatTuId",
                table: "ChiTietBaoGia",
                column: "VatTuId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonDatHang_DonDatHangId_VatTuId",
                table: "ChiTietDonDatHang",
                columns: new[] { "DonDatHangId", "VatTuId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonDatHang_VatTuId",
                table: "ChiTietDonDatHang",
                column: "VatTuId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietHoaDonMuaHang_ChiTietDonDatHangId",
                table: "ChiTietHoaDonMuaHang",
                column: "ChiTietDonDatHangId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietHoaDonMuaHang_HoaDonMuaHangId",
                table: "ChiTietHoaDonMuaHang",
                column: "HoaDonMuaHangId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuNhap_ChiTietDonDatHangId",
                table: "ChiTietPhieuNhap",
                column: "ChiTietDonDatHangId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuNhap_PhieuNhapHangId",
                table: "ChiTietPhieuNhap",
                column: "PhieuNhapHangId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietYeuCauMua_VatTuId",
                table: "ChiTietYeuCauMua",
                column: "VatTuId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietYeuCauMua_YeuCauMuaId_VatTuId",
                table: "ChiTietYeuCauMua",
                columns: new[] { "YeuCauMuaId", "VatTuId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CongNoPhaiTra_HoaDonMuaHangId",
                table: "CongNoPhaiTra",
                column: "HoaDonMuaHangId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CongNoPhaiTra_NhaCungCapId",
                table: "CongNoPhaiTra",
                column: "NhaCungCapId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhMucVatTu_MaDanhMuc",
                table: "DanhMucVatTu",
                column: "MaDanhMuc",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DonDatHang_BaoGiaId",
                table: "DonDatHang",
                column: "BaoGiaId");

            migrationBuilder.CreateIndex(
                name: "IX_DonDatHang_NhaCungCapId",
                table: "DonDatHang",
                column: "NhaCungCapId");

            migrationBuilder.CreateIndex(
                name: "IX_DonDatHang_SoDonDatHang",
                table: "DonDatHang",
                column: "SoDonDatHang",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DonDatHang_YeuCauMuaId",
                table: "DonDatHang",
                column: "YeuCauMuaId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoDichThanhToan_CongNoPhaiTraId",
                table: "GiaoDichThanhToan",
                column: "CongNoPhaiTraId");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDonMuaHang_DonDatHangId",
                table: "HoaDonMuaHang",
                column: "DonDatHangId");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDonMuaHang_NhaCungCapId_SoHoaDon",
                table: "HoaDonMuaHang",
                columns: new[] { "NhaCungCapId", "SoHoaDon" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaDoiChieu_HoaDonMuaHangId",
                table: "KetQuaDoiChieu",
                column: "HoaDonMuaHangId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuPheDuyetDonHang_DonDatHangId",
                table: "LichSuPheDuyetDonHang",
                column: "DonDatHangId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuPheDuyetYeuCau_YeuCauMuaId",
                table: "LichSuPheDuyetYeuCau",
                column: "YeuCauMuaId");

            migrationBuilder.CreateIndex(
                name: "IX_NhaCungCap_MaNhaCungCap",
                table: "NhaCungCap",
                column: "MaNhaCungCap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NhaCungCap_MaSoThue",
                table: "NhaCungCap",
                column: "MaSoThue",
                unique: true,
                filter: "[MaSoThue] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhapHang_DonDatHangId",
                table: "PhieuNhapHang",
                column: "DonDatHangId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhapHang_SoPhieuNhap",
                table: "PhieuNhapHang",
                column: "SoPhieuNhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VatTu_DanhMucVatTuId",
                table: "VatTu",
                column: "DanhMucVatTuId");

            migrationBuilder.CreateIndex(
                name: "IX_VatTu_MaVatTu",
                table: "VatTu",
                column: "MaVatTu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_YeuCauMua_BoPhanId",
                table: "YeuCauMua",
                column: "BoPhanId");

            migrationBuilder.CreateIndex(
                name: "IX_YeuCauMua_SoYeuCau",
                table: "YeuCauMua",
                column: "SoYeuCau",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ChiTietBaoGia");

            migrationBuilder.DropTable(
                name: "ChiTietHoaDonMuaHang");

            migrationBuilder.DropTable(
                name: "ChiTietPhieuNhap");

            migrationBuilder.DropTable(
                name: "ChiTietYeuCauMua");

            migrationBuilder.DropTable(
                name: "GiaoDichThanhToan");

            migrationBuilder.DropTable(
                name: "KetQuaDoiChieu");

            migrationBuilder.DropTable(
                name: "LichSuPheDuyetDonHang");

            migrationBuilder.DropTable(
                name: "LichSuPheDuyetYeuCau");

            migrationBuilder.DropTable(
                name: "LichSuThaoTac");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ChiTietDonDatHang");

            migrationBuilder.DropTable(
                name: "PhieuNhapHang");

            migrationBuilder.DropTable(
                name: "CongNoPhaiTra");

            migrationBuilder.DropTable(
                name: "VatTu");

            migrationBuilder.DropTable(
                name: "HoaDonMuaHang");

            migrationBuilder.DropTable(
                name: "DanhMucVatTu");

            migrationBuilder.DropTable(
                name: "DonDatHang");

            migrationBuilder.DropTable(
                name: "BaoGia");

            migrationBuilder.DropTable(
                name: "NhaCungCap");

            migrationBuilder.DropTable(
                name: "YeuCauMua");

            migrationBuilder.DropTable(
                name: "BoPhan");
        }
    }
}
