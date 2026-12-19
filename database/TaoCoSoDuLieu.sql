IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
-- Chốt an toàn: script bàn giao chỉ dùng trong CSDL thử có tên KiemThu.
IF DB_NAME() NOT LIKE N'%KiemThu%' THROW 51002,N'Chỉ chạy script trong CSDL thử riêng',1;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
BEGIN TRANSACTION;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [HoTen] nvarchar(120) NOT NULL,
        [DangHoatDong] bit NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [BoPhan] (
        [Id] int NOT NULL IDENTITY,
        [MaBoPhan] nvarchar(30) NOT NULL,
        [TenBoPhan] nvarchar(120) NOT NULL,
        [DangHoatDong] bit NOT NULL,
        CONSTRAINT [PK_BoPhan] PRIMARY KEY ([Id])
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [DanhMucVatTu] (
        [Id] int NOT NULL IDENTITY,
        [MaDanhMuc] nvarchar(30) NOT NULL,
        [TenDanhMuc] nvarchar(120) NOT NULL,
        [DangHoatDong] bit NOT NULL,
        CONSTRAINT [PK_DanhMucVatTu] PRIMARY KEY ([Id])
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [LichSuThaoTac] (
        [Id] bigint NOT NULL IDENTITY,
        [NguoiDungId] nvarchar(450) NOT NULL,
        [NghiepVu] nvarchar(100) NOT NULL,
        [HanhDong] nvarchar(100) NOT NULL,
        [MaChungTu] nvarchar(100) NULL,
        [ChiTiet] nvarchar(1000) NULL,
        [ThoiDiem] datetime2 NOT NULL,
        CONSTRAINT [PK_LichSuThaoTac] PRIMARY KEY ([Id])
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [NhaCungCap] (
        [Id] int NOT NULL IDENTITY,
        [MaNhaCungCap] nvarchar(30) NOT NULL,
        [TenNhaCungCap] nvarchar(180) NOT NULL,
        [DiaChi] nvarchar(300) NULL,
        [SoDienThoai] nvarchar(30) NULL,
        [Email] nvarchar(160) NULL,
        [MaSoThue] nvarchar(30) NULL,
        [NguoiLienHe] nvarchar(120) NULL,
        [DangHoatDong] bit NOT NULL,
        CONSTRAINT [PK_NhaCungCap] PRIMARY KEY ([Id])
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [YeuCauMua] (
        [Id] int NOT NULL IDENTITY,
        [SoYeuCau] nvarchar(30) NOT NULL,
        [NgayTao] datetime2 NOT NULL,
        [NgayCanHang] datetime2 NOT NULL,
        [BoPhanId] int NOT NULL,
        [NguoiTaoId] nvarchar(450) NOT NULL,
        [TrangThai] nvarchar(30) NOT NULL,
        [GhiChu] nvarchar(500) NULL,
        CONSTRAINT [PK_YeuCauMua] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_YeuCauMua_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [VatTu] (
        [Id] int NOT NULL IDENTITY,
        [MaVatTu] nvarchar(30) NOT NULL,
        [TenVatTu] nvarchar(160) NOT NULL,
        [DonViTinh] nvarchar(30) NOT NULL,
        [MoTa] nvarchar(500) NULL,
        [DanhMucVatTuId] int NOT NULL,
        [DangHoatDong] bit NOT NULL,
        CONSTRAINT [PK_VatTu] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_VatTu_DanhMucVatTu_DanhMucVatTuId] FOREIGN KEY ([DanhMucVatTuId]) REFERENCES [DanhMucVatTu] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [BaoGia] (
        [Id] int NOT NULL IDENTITY,
        [SoBaoGia] nvarchar(40) NOT NULL,
        [YeuCauMuaId] int NOT NULL,
        [NhaCungCapId] int NOT NULL,
        [NgayBaoGia] datetime2 NOT NULL,
        [NgayHetHan] datetime2 NULL,
        [ThoiGianGiaoHangNgay] int NULL,
        [LyDoLuaChon] nvarchar(500) NULL,
        [DuocChon] bit NOT NULL,
        CONSTRAINT [PK_BaoGia] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BaoGia_NhaCungCap_NhaCungCapId] FOREIGN KEY ([NhaCungCapId]) REFERENCES [NhaCungCap] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BaoGia_YeuCauMua_YeuCauMuaId] FOREIGN KEY ([YeuCauMuaId]) REFERENCES [YeuCauMua] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [LichSuPheDuyetYeuCau] (
        [Id] int NOT NULL IDENTITY,
        [YeuCauMuaId] int NOT NULL,
        [NguoiThucHienId] nvarchar(450) NOT NULL,
        [HanhDong] nvarchar(30) NOT NULL,
        [LyDo] nvarchar(500) NULL,
        [ThoiDiem] datetime2 NOT NULL,
        CONSTRAINT [PK_LichSuPheDuyetYeuCau] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LichSuPheDuyetYeuCau_YeuCauMua_YeuCauMuaId] FOREIGN KEY ([YeuCauMuaId]) REFERENCES [YeuCauMua] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [ChiTietYeuCauMua] (
        [Id] int NOT NULL IDENTITY,
        [YeuCauMuaId] int NOT NULL,
        [VatTuId] int NOT NULL,
        [SoLuong] decimal(18,3) NOT NULL,
        [GhiChu] nvarchar(300) NULL,
        CONSTRAINT [PK_ChiTietYeuCauMua] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ChiTietYeuCauMua_SoLuong] CHECK ([SoLuong] > 0),
        CONSTRAINT [FK_ChiTietYeuCauMua_VatTu_VatTuId] FOREIGN KEY ([VatTuId]) REFERENCES [VatTu] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ChiTietYeuCauMua_YeuCauMua_YeuCauMuaId] FOREIGN KEY ([YeuCauMuaId]) REFERENCES [YeuCauMua] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [ChiTietBaoGia] (
        [Id] int NOT NULL IDENTITY,
        [BaoGiaId] int NOT NULL,
        [VatTuId] int NOT NULL,
        [SoLuong] decimal(18,3) NOT NULL,
        [DonGia] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_ChiTietBaoGia] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ChiTietBaoGia_DonGia] CHECK ([DonGia] >= 0),
        CONSTRAINT [CK_ChiTietBaoGia_SoLuong] CHECK ([SoLuong] > 0),
        CONSTRAINT [FK_ChiTietBaoGia_BaoGia_BaoGiaId] FOREIGN KEY ([BaoGiaId]) REFERENCES [BaoGia] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ChiTietBaoGia_VatTu_VatTuId] FOREIGN KEY ([VatTuId]) REFERENCES [VatTu] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [DonDatHang] (
        [Id] int NOT NULL IDENTITY,
        [SoDonDatHang] nvarchar(30) NOT NULL,
        [YeuCauMuaId] int NOT NULL,
        [NhaCungCapId] int NOT NULL,
        [BaoGiaId] int NULL,
        [NgayLap] datetime2 NOT NULL,
        [TrangThai] nvarchar(30) NOT NULL,
        [TongTien] decimal(18,2) NOT NULL,
        [NguoiTaoId] nvarchar(450) NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DonDatHang] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DonDatHang_BaoGia_BaoGiaId] FOREIGN KEY ([BaoGiaId]) REFERENCES [BaoGia] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DonDatHang_NhaCungCap_NhaCungCapId] FOREIGN KEY ([NhaCungCapId]) REFERENCES [NhaCungCap] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DonDatHang_YeuCauMua_YeuCauMuaId] FOREIGN KEY ([YeuCauMuaId]) REFERENCES [YeuCauMua] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [ChiTietDonDatHang] (
        [Id] int NOT NULL IDENTITY,
        [DonDatHangId] int NOT NULL,
        [VatTuId] int NOT NULL,
        [SoLuong] decimal(18,3) NOT NULL,
        [DonGia] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_ChiTietDonDatHang] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ChiTietDonDatHang_DonGia] CHECK ([DonGia] >= 0),
        CONSTRAINT [CK_ChiTietDonDatHang_SoLuong] CHECK ([SoLuong] > 0),
        CONSTRAINT [FK_ChiTietDonDatHang_DonDatHang_DonDatHangId] FOREIGN KEY ([DonDatHangId]) REFERENCES [DonDatHang] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ChiTietDonDatHang_VatTu_VatTuId] FOREIGN KEY ([VatTuId]) REFERENCES [VatTu] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [HoaDonMuaHang] (
        [Id] int NOT NULL IDENTITY,
        [SoHoaDon] nvarchar(40) NOT NULL,
        [DonDatHangId] int NOT NULL,
        [NhaCungCapId] int NOT NULL,
        [NgayHoaDon] datetime2 NOT NULL,
        [HanThanhToan] datetime2 NOT NULL,
        [TongTien] decimal(18,2) NOT NULL,
        [TrangThai] nvarchar(30) NOT NULL,
        CONSTRAINT [PK_HoaDonMuaHang] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HoaDonMuaHang_DonDatHang_DonDatHangId] FOREIGN KEY ([DonDatHangId]) REFERENCES [DonDatHang] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HoaDonMuaHang_NhaCungCap_NhaCungCapId] FOREIGN KEY ([NhaCungCapId]) REFERENCES [NhaCungCap] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [LichSuPheDuyetDonHang] (
        [Id] int NOT NULL IDENTITY,
        [DonDatHangId] int NOT NULL,
        [NguoiThucHienId] nvarchar(450) NOT NULL,
        [HanhDong] nvarchar(30) NOT NULL,
        [LyDo] nvarchar(500) NULL,
        [ThoiDiem] datetime2 NOT NULL,
        CONSTRAINT [PK_LichSuPheDuyetDonHang] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LichSuPheDuyetDonHang_DonDatHang_DonDatHangId] FOREIGN KEY ([DonDatHangId]) REFERENCES [DonDatHang] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [PhieuNhapHang] (
        [Id] int NOT NULL IDENTITY,
        [SoPhieuNhap] nvarchar(30) NOT NULL,
        [DonDatHangId] int NOT NULL,
        [NgayNhap] datetime2 NOT NULL,
        [NguoiNhanId] nvarchar(450) NOT NULL,
        [GhiChu] nvarchar(500) NULL,
        CONSTRAINT [PK_PhieuNhapHang] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PhieuNhapHang_DonDatHang_DonDatHangId] FOREIGN KEY ([DonDatHangId]) REFERENCES [DonDatHang] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [ChiTietHoaDonMuaHang] (
        [Id] int NOT NULL IDENTITY,
        [HoaDonMuaHangId] int NOT NULL,
        [ChiTietDonDatHangId] int NOT NULL,
        [SoLuong] decimal(18,3) NOT NULL,
        [DonGia] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_ChiTietHoaDonMuaHang] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ChiTietHoaDonMuaHang_DonGia] CHECK ([DonGia] >= 0),
        CONSTRAINT [CK_ChiTietHoaDonMuaHang_SoLuong] CHECK ([SoLuong] > 0),
        CONSTRAINT [FK_ChiTietHoaDonMuaHang_ChiTietDonDatHang_ChiTietDonDatHangId] FOREIGN KEY ([ChiTietDonDatHangId]) REFERENCES [ChiTietDonDatHang] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ChiTietHoaDonMuaHang_HoaDonMuaHang_HoaDonMuaHangId] FOREIGN KEY ([HoaDonMuaHangId]) REFERENCES [HoaDonMuaHang] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [CongNoPhaiTra] (
        [Id] int NOT NULL IDENTITY,
        [HoaDonMuaHangId] int NOT NULL,
        [NhaCungCapId] int NOT NULL,
        [TongTienPhaiTra] decimal(18,2) NOT NULL,
        [HanThanhToan] datetime2 NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_CongNoPhaiTra] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_CongNoPhaiTra_TongTienPhaiTra] CHECK ([TongTienPhaiTra] >= 0),
        CONSTRAINT [FK_CongNoPhaiTra_HoaDonMuaHang_HoaDonMuaHangId] FOREIGN KEY ([HoaDonMuaHangId]) REFERENCES [HoaDonMuaHang] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CongNoPhaiTra_NhaCungCap_NhaCungCapId] FOREIGN KEY ([NhaCungCapId]) REFERENCES [NhaCungCap] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [KetQuaDoiChieu] (
        [Id] int NOT NULL IDENTITY,
        [HoaDonMuaHangId] int NOT NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [HopLe] bit NOT NULL,
        [ChenhLechSoLuong] decimal(18,3) NOT NULL,
        [ChenhLechDonGia] decimal(18,2) NOT NULL,
        [GhiChu] nvarchar(1000) NULL,
        [NguoiPheDuyetNgoaiLeId] nvarchar(450) NULL,
        CONSTRAINT [PK_KetQuaDoiChieu] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_KetQuaDoiChieu_HoaDonMuaHang_HoaDonMuaHangId] FOREIGN KEY ([HoaDonMuaHangId]) REFERENCES [HoaDonMuaHang] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [ChiTietPhieuNhap] (
        [Id] int NOT NULL IDENTITY,
        [PhieuNhapHangId] int NOT NULL,
        [ChiTietDonDatHangId] int NOT NULL,
        [SoLuongThucNhan] decimal(18,3) NOT NULL,
        [SoLuongHong] decimal(18,3) NOT NULL,
        [TinhTrang] nvarchar(300) NULL,
        CONSTRAINT [PK_ChiTietPhieuNhap] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ChiTietPhieuNhap_SoLuongHong] CHECK ([SoLuongHong] >= 0 AND [SoLuongHong] <= [SoLuongThucNhan]),
        CONSTRAINT [CK_ChiTietPhieuNhap_SoLuongThucNhan] CHECK ([SoLuongThucNhan] >= 0),
        CONSTRAINT [FK_ChiTietPhieuNhap_ChiTietDonDatHang_ChiTietDonDatHangId] FOREIGN KEY ([ChiTietDonDatHangId]) REFERENCES [ChiTietDonDatHang] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ChiTietPhieuNhap_PhieuNhapHang_PhieuNhapHangId] FOREIGN KEY ([PhieuNhapHangId]) REFERENCES [PhieuNhapHang] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE TABLE [GiaoDichThanhToan] (
        [Id] int NOT NULL IDENTITY,
        [CongNoPhaiTraId] int NOT NULL,
        [SoTien] decimal(18,2) NOT NULL,
        [NgayThanhToan] datetime2 NOT NULL,
        [PhuongThuc] nvarchar(30) NOT NULL,
        [MaGiaoDich] nvarchar(80) NULL,
        [NguoiGhiNhanId] nvarchar(450) NOT NULL,
        [GhiChu] nvarchar(500) NULL,
        CONSTRAINT [PK_GiaoDichThanhToan] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_GiaoDichThanhToan_SoTien] CHECK ([SoTien] > 0),
        CONSTRAINT [FK_GiaoDichThanhToan_CongNoPhaiTra_CongNoPhaiTraId] FOREIGN KEY ([CongNoPhaiTraId]) REFERENCES [CongNoPhaiTra] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_BaoGia_NhaCungCapId] ON [BaoGia] ([NhaCungCapId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BaoGia_SoBaoGia] ON [BaoGia] ([SoBaoGia]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_BaoGia_YeuCauMuaId_NhaCungCapId] ON [BaoGia] ([YeuCauMuaId], [NhaCungCapId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BoPhan_MaBoPhan] ON [BoPhan] ([MaBoPhan]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChiTietBaoGia_BaoGiaId_VatTuId] ON [ChiTietBaoGia] ([BaoGiaId], [VatTuId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_ChiTietBaoGia_VatTuId] ON [ChiTietBaoGia] ([VatTuId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChiTietDonDatHang_DonDatHangId_VatTuId] ON [ChiTietDonDatHang] ([DonDatHangId], [VatTuId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_ChiTietDonDatHang_VatTuId] ON [ChiTietDonDatHang] ([VatTuId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_ChiTietHoaDonMuaHang_ChiTietDonDatHangId] ON [ChiTietHoaDonMuaHang] ([ChiTietDonDatHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_ChiTietHoaDonMuaHang_HoaDonMuaHangId] ON [ChiTietHoaDonMuaHang] ([HoaDonMuaHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_ChiTietPhieuNhap_ChiTietDonDatHangId] ON [ChiTietPhieuNhap] ([ChiTietDonDatHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_ChiTietPhieuNhap_PhieuNhapHangId] ON [ChiTietPhieuNhap] ([PhieuNhapHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_ChiTietYeuCauMua_VatTuId] ON [ChiTietYeuCauMua] ([VatTuId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChiTietYeuCauMua_YeuCauMuaId_VatTuId] ON [ChiTietYeuCauMua] ([YeuCauMuaId], [VatTuId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CongNoPhaiTra_HoaDonMuaHangId] ON [CongNoPhaiTra] ([HoaDonMuaHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_CongNoPhaiTra_NhaCungCapId] ON [CongNoPhaiTra] ([NhaCungCapId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DanhMucVatTu_MaDanhMuc] ON [DanhMucVatTu] ([MaDanhMuc]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_DonDatHang_BaoGiaId] ON [DonDatHang] ([BaoGiaId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_DonDatHang_NhaCungCapId] ON [DonDatHang] ([NhaCungCapId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DonDatHang_SoDonDatHang] ON [DonDatHang] ([SoDonDatHang]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_DonDatHang_YeuCauMuaId] ON [DonDatHang] ([YeuCauMuaId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_GiaoDichThanhToan_CongNoPhaiTraId] ON [GiaoDichThanhToan] ([CongNoPhaiTraId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_HoaDonMuaHang_DonDatHangId] ON [HoaDonMuaHang] ([DonDatHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_HoaDonMuaHang_NhaCungCapId_SoHoaDon] ON [HoaDonMuaHang] ([NhaCungCapId], [SoHoaDon]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_KetQuaDoiChieu_HoaDonMuaHangId] ON [KetQuaDoiChieu] ([HoaDonMuaHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_LichSuPheDuyetDonHang_DonDatHangId] ON [LichSuPheDuyetDonHang] ([DonDatHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_LichSuPheDuyetYeuCau_YeuCauMuaId] ON [LichSuPheDuyetYeuCau] ([YeuCauMuaId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_NhaCungCap_MaNhaCungCap] ON [NhaCungCap] ([MaNhaCungCap]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_NhaCungCap_MaSoThue] ON [NhaCungCap] ([MaSoThue]) WHERE [MaSoThue] IS NOT NULL');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_PhieuNhapHang_DonDatHangId] ON [PhieuNhapHang] ([DonDatHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PhieuNhapHang_SoPhieuNhap] ON [PhieuNhapHang] ([SoPhieuNhap]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_VatTu_DanhMucVatTuId] ON [VatTu] ([DanhMucVatTuId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_VatTu_MaVatTu] ON [VatTu] ([MaVatTu]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE INDEX [IX_YeuCauMua_BoPhanId] ON [YeuCauMua] ([BoPhanId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    CREATE UNIQUE INDEX [IX_YeuCauMua_SoYeuCau] ON [YeuCauMua] ([SoYeuCau]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105142037_KhoiTao'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261105142037_KhoiTao', N'8.0.19');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
COMMIT;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
BEGIN TRANSACTION;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105143217_ThemPhienBanYeuCau'
)
BEGIN
    ALTER TABLE [YeuCauMua] ADD [RowVersion] rowversion NOT NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105143217_ThemPhienBanYeuCau'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261105143217_ThemPhienBanYeuCau', N'8.0.19');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
COMMIT;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
BEGIN TRANSACTION;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105143739_RangBuocLuaChonBaoGia'
)
BEGIN
    DROP INDEX [IX_DonDatHang_YeuCauMuaId] ON [DonDatHang];
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105143739_RangBuocLuaChonBaoGia'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DonDatHang_YeuCauMuaId] ON [DonDatHang] ([YeuCauMuaId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105143739_RangBuocLuaChonBaoGia'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_BaoGia_YeuCauMuaId] ON [BaoGia] ([YeuCauMuaId]) WHERE [DuocChon] = 1');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105143739_RangBuocLuaChonBaoGia'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261105143739_RangBuocLuaChonBaoGia', N'8.0.19');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
COMMIT;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
BEGIN TRANSACTION;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105144012_ThemChiMucPhieuNhap'
)
BEGIN
    DROP INDEX [IX_ChiTietPhieuNhap_PhieuNhapHangId] ON [ChiTietPhieuNhap];
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105144012_ThemChiMucPhieuNhap'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChiTietPhieuNhap_PhieuNhapHangId_ChiTietDonDatHangId] ON [ChiTietPhieuNhap] ([PhieuNhapHangId], [ChiTietDonDatHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105144012_ThemChiMucPhieuNhap'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261105144012_ThemChiMucPhieuNhap', N'8.0.19');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
COMMIT;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
BEGIN TRANSACTION;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105144324_HoanThienChungTuHoaDon'
)
BEGIN
    DROP INDEX [IX_ChiTietHoaDonMuaHang_HoaDonMuaHangId] ON [ChiTietHoaDonMuaHang];
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105144324_HoanThienChungTuHoaDon'
)
BEGIN
    ALTER TABLE [HoaDonMuaHang] ADD [RowVersion] rowversion NOT NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105144324_HoanThienChungTuHoaDon'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ChiTietHoaDonMuaHang_HoaDonMuaHangId_ChiTietDonDatHangId] ON [ChiTietHoaDonMuaHang] ([HoaDonMuaHangId], [ChiTietDonDatHangId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105144324_HoanThienChungTuHoaDon'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261105144324_HoanThienChungTuHoaDon', N'8.0.19');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
COMMIT;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
BEGIN TRANSACTION;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105144605_ThemChiMucThanhToan'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_GiaoDichThanhToan_MaGiaoDich] ON [GiaoDichThanhToan] ([MaGiaoDich]) WHERE [MaGiaoDich] IS NOT NULL');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105144605_ThemChiMucThanhToan'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261105144605_ThemChiMucThanhToan', N'8.0.19');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
COMMIT;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
BEGIN TRANSACTION;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203101744_ThemThietBiXacThuc'
)
BEGIN
    CREATE TABLE [ThietBiXacThuc] (
        [Id] int NOT NULL IDENTITY,
        [NguoiDungId] nvarchar(450) NOT NULL,
        [MaKhoa] varchar(1400) NOT NULL,
        [KhoaCongKhai] varbinary(max) NOT NULL,
        [BoDem] bigint NOT NULL,
        [NgayDangKy] datetime2 NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ThietBiXacThuc] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ThietBiXacThuc_AspNetUsers_NguoiDungId] FOREIGN KEY ([NguoiDungId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203101744_ThemThietBiXacThuc'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ThietBiXacThuc_MaKhoa] ON [ThietBiXacThuc] ([MaKhoa]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203101744_ThemThietBiXacThuc'
)
BEGIN
    CREATE INDEX [IX_ThietBiXacThuc_NguoiDungId] ON [ThietBiXacThuc] ([NguoiDungId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203101744_ThemThietBiXacThuc'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203101744_ThemThietBiXacThuc', N'8.0.19');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
COMMIT;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
BEGIN TRANSACTION;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [PhieuNhapHang] ADD [BienBanGiaoBuId] int NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [PhieuNhapHang] ADD [KhoaYeuCau] nvarchar(64) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [PhieuNhapHang] ADD [SoPhieuGiaoNcc] nvarchar(80) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [LichSuThaoTac] ADD [DuLieuSau] nvarchar(max) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [LichSuThaoTac] ADD [DuLieuTruoc] nvarchar(max) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [KetQuaDoiChieu] ADD [ChiTietJson] nvarchar(max) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [KetQuaDoiChieu] ADD [NguoiThucHienId] nvarchar(450) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [HoaDonMuaHang] ADD [HoaDonGocId] int NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [HoaDonMuaHang] ADD [LyDoHuy] nvarchar(500) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [GiaoDichThanhToan] ADD [KhoaYeuCau] nvarchar(64) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [DonDatHang] ADD [NgayDuKienGiao] datetime2 NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [DonDatHang] ADD [PhienBanNoiDung] int NOT NULL DEFAULT 0;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [BaoGia] ADD [DieuKienGiaoNhan] nvarchar(300) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [BaoGia] ADD [DieuKienThanhToan] nvarchar(300) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [BaoGia] ADD [NguoiLuaChonId] nvarchar(450) NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [BaoGia] ADD [ThoiDiemLuaChon] datetime2 NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [BoPhanId] int NULL;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    CREATE TABLE [BienBanGiaoBu] (
        [Id] int NOT NULL IDENTITY,
        [SoBienBan] nvarchar(30) NOT NULL,
        [ChiTietPhieuNhapGocId] int NOT NULL,
        [SoLuongDuocBu] decimal(18,3) NOT NULL,
        [LyDo] nvarchar(500) NOT NULL,
        [NguoiLapId] nvarchar(450) NOT NULL,
        [ThoiDiem] datetime2 NOT NULL,
        [TrangThai] nvarchar(30) NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_BienBanGiaoBu] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_BienBanGiaoBu_Luong] CHECK (SoLuongDuocBu > 0),
        CONSTRAINT [FK_BienBanGiaoBu_ChiTietPhieuNhap_ChiTietPhieuNhapGocId] FOREIGN KEY ([ChiTietPhieuNhapGocId]) REFERENCES [ChiTietPhieuNhap] ([Id]) ON DELETE NO ACTION
    );
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    CREATE INDEX [IX_PhieuNhapHang_BienBanGiaoBuId] ON [PhieuNhapHang] ([BienBanGiaoBuId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PhieuNhapHang_KhoaYeuCau] ON [PhieuNhapHang] ([KhoaYeuCau]) WHERE [KhoaYeuCau] IS NOT NULL');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HoaDonMuaHang_HoaDonGocId] ON [HoaDonMuaHang] ([HoaDonGocId]) WHERE [HoaDonGocId] IS NOT NULL');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    CREATE INDEX [IX_HoaDonMuaHang_TrangThai_NgayHoaDon] ON [HoaDonMuaHang] ([TrangThai], [NgayHoaDon]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_GiaoDichThanhToan_KhoaYeuCau] ON [GiaoDichThanhToan] ([KhoaYeuCau]) WHERE [KhoaYeuCau] IS NOT NULL');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    CREATE INDEX [IX_DonDatHang_TrangThai_NgayDuKienGiao] ON [DonDatHang] ([TrangThai], [NgayDuKienGiao]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    CREATE INDEX [IX_AspNetUsers_BoPhanId] ON [AspNetUsers] ([BoPhanId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    CREATE INDEX [IX_BienBanGiaoBu_ChiTietPhieuNhapGocId] ON [BienBanGiaoBu] ([ChiTietPhieuNhapGocId]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BienBanGiaoBu_SoBienBan] ON [BienBanGiaoBu] ([SoBienBan]);
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD CONSTRAINT [FK_AspNetUsers_BoPhan_BoPhanId] FOREIGN KEY ([BoPhanId]) REFERENCES [BoPhan] ([Id]) ON DELETE NO ACTION;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [HoaDonMuaHang] ADD CONSTRAINT [FK_HoaDonMuaHang_HoaDonMuaHang_HoaDonGocId] FOREIGN KEY ([HoaDonGocId]) REFERENCES [HoaDonMuaHang] ([Id]) ON DELETE NO ACTION;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    ALTER TABLE [PhieuNhapHang] ADD CONSTRAINT [FK_PhieuNhapHang_BienBanGiaoBu_BienBanGiaoBuId] FOREIGN KEY ([BienBanGiaoBuId]) REFERENCES [BienBanGiaoBu] ([Id]) ON DELETE NO ACTION;
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217110743_TienQuyGiaoBuVaTruyVet'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217110743_TienQuyGiaoBuVaTruyVet', N'8.0.19');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
COMMIT;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
BEGIN TRANSACTION;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217111650_RangBuocDongChungTuDungDon'
)
BEGIN
    EXEC(N'CREATE OR ALTER TRIGGER dbo.TR_ChiTietPhieuNhap_DungDon ON dbo.ChiTietPhieuNhap AFTER INSERT,UPDATE AS BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM inserted i JOIN dbo.PhieuNhapHang p ON p.Id=i.PhieuNhapHangId JOIN dbo.ChiTietDonDatHang d ON d.Id=i.ChiTietDonDatHangId WHERE p.DonDatHangId<>d.DonDatHangId) THROW 51001,N''Dong chung tu khong thuoc dung don dat hang'',1; END');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217111650_RangBuocDongChungTuDungDon'
)
BEGIN
    EXEC(N'CREATE OR ALTER TRIGGER dbo.TR_ChiTietHoaDon_DungDon ON dbo.ChiTietHoaDonMuaHang AFTER INSERT,UPDATE AS BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM inserted i JOIN dbo.HoaDonMuaHang p ON p.Id=i.HoaDonMuaHangId JOIN dbo.ChiTietDonDatHang d ON d.Id=i.ChiTietDonDatHangId WHERE p.DonDatHangId<>d.DonDatHangId) THROW 51001,N''Dong chung tu khong thuoc dung don dat hang'',1; END');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217111650_RangBuocDongChungTuDungDon'
)
BEGIN
    EXEC(N'CREATE OR ALTER TRIGGER dbo.TR_PhieuNhap_DungDon ON dbo.PhieuNhapHang AFTER UPDATE AS BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM inserted i JOIN dbo.ChiTietPhieuNhap c ON c.PhieuNhapHangId=i.Id JOIN dbo.ChiTietDonDatHang d ON d.Id=c.ChiTietDonDatHangId WHERE i.DonDatHangId<>d.DonDatHangId) THROW 51001,N''Khong the chuyen chung tu sang don khac'',1; END');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217111650_RangBuocDongChungTuDungDon'
)
BEGIN
    EXEC(N'CREATE OR ALTER TRIGGER dbo.TR_HoaDon_DungDon ON dbo.HoaDonMuaHang AFTER UPDATE AS BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM inserted i JOIN dbo.ChiTietHoaDonMuaHang c ON c.HoaDonMuaHangId=i.Id JOIN dbo.ChiTietDonDatHang d ON d.Id=c.ChiTietDonDatHangId WHERE i.DonDatHangId<>d.DonDatHangId) THROW 51001,N''Khong the chuyen chung tu sang don khac'',1; END');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217111650_RangBuocDongChungTuDungDon'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DonDatHang]') AND [c].[name] = N'PhienBanNoiDung');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [DonDatHang] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [DonDatHang] ADD DEFAULT 1 FOR [PhienBanNoiDung];
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217111650_RangBuocDongChungTuDungDon'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217111650_RangBuocDongChungTuDungDon', N'8.0.19');
END;

GO
IF DB_NAME() NOT LIKE N'%KiemThu%'
BEGIN
    ;THROW 51010, N'Script mở rộng chỉ dành cho DB kiểm thử được cho phép; không áp dụng vào database gốc.', 1;
END;
COMMIT;

GO
