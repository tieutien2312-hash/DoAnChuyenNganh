using DAChuyenNganh.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DAChuyenNganh.Data;

public class QuanLyThuMuaDbContext : IdentityDbContext<NguoiDung>
{
    public QuanLyThuMuaDbContext(DbContextOptions<QuanLyThuMuaDbContext> options)
        : base(options)
    {
    }

    public DbSet<BoPhan> BoPhan => Set<BoPhan>();
    public DbSet<DanhMucVatTu> DanhMucVatTu => Set<DanhMucVatTu>();
    public DbSet<VatTu> VatTu => Set<VatTu>();
    public DbSet<NhaCungCap> NhaCungCap => Set<NhaCungCap>();
    public DbSet<YeuCauMua> YeuCauMua => Set<YeuCauMua>();
    public DbSet<ChiTietYeuCauMua> ChiTietYeuCauMua => Set<ChiTietYeuCauMua>();
    public DbSet<LichSuPheDuyetYeuCau> LichSuPheDuyetYeuCau => Set<LichSuPheDuyetYeuCau>();
    public DbSet<BaoGia> BaoGia => Set<BaoGia>();
    public DbSet<ChiTietBaoGia> ChiTietBaoGia => Set<ChiTietBaoGia>();
    public DbSet<DonDatHang> DonDatHang => Set<DonDatHang>();
    public DbSet<ChiTietDonDatHang> ChiTietDonDatHang => Set<ChiTietDonDatHang>();
    public DbSet<LichSuPheDuyetDonHang> LichSuPheDuyetDonHang => Set<LichSuPheDuyetDonHang>();
    public DbSet<PhieuNhapHang> PhieuNhapHang => Set<PhieuNhapHang>();
    public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhap => Set<ChiTietPhieuNhap>();
    public DbSet<HoaDonMuaHang> HoaDonMuaHang => Set<HoaDonMuaHang>();
    public DbSet<ChiTietHoaDonMuaHang> ChiTietHoaDonMuaHang => Set<ChiTietHoaDonMuaHang>();
    public DbSet<KetQuaDoiChieu> KetQuaDoiChieu => Set<KetQuaDoiChieu>();
    public DbSet<CongNoPhaiTra> CongNoPhaiTra => Set<CongNoPhaiTra>();
    public DbSet<GiaoDichThanhToan> GiaoDichThanhToan => Set<GiaoDichThanhToan>();
    public DbSet<LichSuThaoTac> LichSuThaoTac => Set<LichSuThaoTac>();
    public DbSet<ThietBiXacThuc> ThietBiXacThuc => Set<ThietBiXacThuc>();
    public DbSet<BienBanGiaoBu> BienBanGiaoBu => Set<BienBanGiaoBu>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<NguoiDung>().HasOne<BoPhan>().WithMany().HasForeignKey(x=>x.BoPhanId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<BienBanGiaoBu>().ToTable("BienBanGiaoBu",t=>t.HasCheckConstraint("CK_BienBanGiaoBu_Luong","SoLuongDuocBu > 0"));
        builder.Entity<BienBanGiaoBu>().Property(x=>x.SoLuongDuocBu).HasPrecision(18,3);
        builder.Entity<BienBanGiaoBu>().HasIndex(x=>x.SoBienBan).IsUnique();
        builder.Entity<BienBanGiaoBu>().HasOne(x=>x.ChiTietPhieuNhapGoc).WithMany().HasForeignKey(x=>x.ChiTietPhieuNhapGocId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PhieuNhapHang>().HasOne(x=>x.BienBanGiaoBu).WithMany().HasForeignKey(x=>x.BienBanGiaoBuId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PhieuNhapHang>().HasIndex(x=>x.KhoaYeuCau).IsUnique().HasFilter("[KhoaYeuCau] IS NOT NULL");
        builder.Entity<GiaoDichThanhToan>().HasIndex(x=>x.KhoaYeuCau).IsUnique().HasFilter("[KhoaYeuCau] IS NOT NULL");
        builder.Entity<HoaDonMuaHang>().HasOne<HoaDonMuaHang>().WithMany().HasForeignKey(x=>x.HoaDonGocId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<HoaDonMuaHang>().HasIndex(x=>x.HoaDonGocId).IsUnique().HasFilter("[HoaDonGocId] IS NOT NULL");
        builder.Entity<DonDatHang>().HasIndex(x=>new{x.TrangThai,x.NgayDuKienGiao});
        builder.Entity<DonDatHang>().Property(x=>x.PhienBanNoiDung).HasDefaultValue(1);
        builder.Entity<PhieuNhapHang>().ToTable(t=>t.HasTrigger("TR_PhieuNhap_DungDon"));
        builder.Entity<HoaDonMuaHang>().ToTable(t=>t.HasTrigger("TR_HoaDon_DungDon"));
        builder.Entity<ChiTietPhieuNhap>().ToTable(t=>t.HasTrigger("TR_ChiTietPhieuNhap_DungDon"));
        builder.Entity<ChiTietHoaDonMuaHang>().ToTable(t=>t.HasTrigger("TR_ChiTietHoaDon_DungDon"));
        builder.Entity<HoaDonMuaHang>().HasIndex(x=>new{x.TrangThai,x.NgayHoaDon});

        builder.Entity<ThietBiXacThuc>().ToTable("ThietBiXacThuc");
        builder.Entity<ThietBiXacThuc>().Property(x => x.MaKhoa).IsUnicode(false);
        builder.Entity<ThietBiXacThuc>().HasIndex(x => x.MaKhoa).IsUnique();
        builder.Entity<ThietBiXacThuc>().HasOne(x => x.NguoiDung).WithMany()
            .HasForeignKey(x => x.NguoiDungId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<BoPhan>().ToTable("BoPhan");
        builder.Entity<DanhMucVatTu>().ToTable("DanhMucVatTu");
        builder.Entity<VatTu>().ToTable("VatTu");
        builder.Entity<NhaCungCap>().ToTable("NhaCungCap");
        builder.Entity<YeuCauMua>().ToTable("YeuCauMua");
        builder.Entity<ChiTietYeuCauMua>().ToTable("ChiTietYeuCauMua");
        builder.Entity<LichSuPheDuyetYeuCau>().ToTable("LichSuPheDuyetYeuCau");
        builder.Entity<BaoGia>().ToTable("BaoGia");
        builder.Entity<ChiTietBaoGia>().ToTable("ChiTietBaoGia");
        builder.Entity<DonDatHang>().ToTable("DonDatHang");
        builder.Entity<ChiTietDonDatHang>().ToTable("ChiTietDonDatHang");
        builder.Entity<LichSuPheDuyetDonHang>().ToTable("LichSuPheDuyetDonHang");
        builder.Entity<PhieuNhapHang>().ToTable("PhieuNhapHang");
        builder.Entity<ChiTietPhieuNhap>().ToTable("ChiTietPhieuNhap");
        builder.Entity<HoaDonMuaHang>().ToTable("HoaDonMuaHang");
        builder.Entity<ChiTietHoaDonMuaHang>().ToTable("ChiTietHoaDonMuaHang");
        builder.Entity<KetQuaDoiChieu>().ToTable("KetQuaDoiChieu");
        builder.Entity<CongNoPhaiTra>().ToTable("CongNoPhaiTra");
        builder.Entity<GiaoDichThanhToan>().ToTable("GiaoDichThanhToan");
        builder.Entity<LichSuThaoTac>().ToTable("LichSuThaoTac");

        builder.Entity<BoPhan>().HasIndex(x => x.MaBoPhan).IsUnique();
        builder.Entity<DanhMucVatTu>().HasIndex(x => x.MaDanhMuc).IsUnique();
        builder.Entity<VatTu>().HasIndex(x => x.MaVatTu).IsUnique();
        builder.Entity<NhaCungCap>().HasIndex(x => x.MaNhaCungCap).IsUnique();
        builder.Entity<NhaCungCap>().HasIndex(x => x.MaSoThue).IsUnique().HasFilter("[MaSoThue] IS NOT NULL");
        builder.Entity<YeuCauMua>().HasIndex(x => x.SoYeuCau).IsUnique();
        builder.Entity<BaoGia>().HasIndex(x => x.SoBaoGia).IsUnique();
        builder.Entity<BaoGia>().HasIndex(x => new { x.YeuCauMuaId, x.NhaCungCapId });
        builder.Entity<DonDatHang>().HasIndex(x => x.SoDonDatHang).IsUnique();
        builder.Entity<DonDatHang>().HasIndex(x => x.YeuCauMuaId).IsUnique();
        builder.Entity<BaoGia>().HasIndex(x => x.YeuCauMuaId).IsUnique().HasFilter("[DuocChon] = 1");
        builder.Entity<PhieuNhapHang>().HasIndex(x => x.SoPhieuNhap).IsUnique();
        builder.Entity<HoaDonMuaHang>().HasIndex(x => new { x.NhaCungCapId, x.SoHoaDon }).IsUnique();
        builder.Entity<CongNoPhaiTra>().HasIndex(x => x.HoaDonMuaHangId).IsUnique();
        builder.Entity<ChiTietYeuCauMua>().HasIndex(x => new { x.YeuCauMuaId, x.VatTuId }).IsUnique();
        builder.Entity<ChiTietBaoGia>().HasIndex(x => new { x.BaoGiaId, x.VatTuId }).IsUnique();
        builder.Entity<ChiTietDonDatHang>().HasIndex(x => new { x.DonDatHangId, x.VatTuId }).IsUnique();
        builder.Entity<ChiTietPhieuNhap>().HasIndex(x => new { x.PhieuNhapHangId, x.ChiTietDonDatHangId }).IsUnique();
        builder.Entity<ChiTietPhieuNhap>().HasIndex(x => x.ChiTietDonDatHangId);
        builder.Entity<ChiTietHoaDonMuaHang>().HasIndex(x => new { x.HoaDonMuaHangId, x.ChiTietDonDatHangId }).IsUnique();
        builder.Entity<ChiTietHoaDonMuaHang>().HasIndex(x => x.ChiTietDonDatHangId);
        builder.Entity<GiaoDichThanhToan>().HasIndex(x => x.CongNoPhaiTraId);
        builder.Entity<GiaoDichThanhToan>().HasIndex(x => x.MaGiaoDich).IsUnique()
            .HasFilter("[MaGiaoDich] IS NOT NULL");
        builder.Entity<KetQuaDoiChieu>().HasIndex(x => x.HoaDonMuaHangId);

        builder.Entity<ChiTietYeuCauMua>().Property(x => x.SoLuong).HasPrecision(18, 3);
        builder.Entity<ChiTietBaoGia>().Property(x => x.SoLuong).HasPrecision(18, 3);
        builder.Entity<ChiTietBaoGia>().Property(x => x.DonGia).HasPrecision(18, 2);
        builder.Entity<DonDatHang>().Property(x => x.TongTien).HasPrecision(18, 2);
        builder.Entity<ChiTietDonDatHang>().Property(x => x.SoLuong).HasPrecision(18, 3);
        builder.Entity<ChiTietDonDatHang>().Property(x => x.DonGia).HasPrecision(18, 2);
        builder.Entity<ChiTietPhieuNhap>().Property(x => x.SoLuongThucNhan).HasPrecision(18, 3);
        builder.Entity<ChiTietPhieuNhap>().Property(x => x.SoLuongHong).HasPrecision(18, 3);
        builder.Entity<HoaDonMuaHang>().Property(x => x.TongTien).HasPrecision(18, 2);
        builder.Entity<ChiTietHoaDonMuaHang>().Property(x => x.SoLuong).HasPrecision(18, 3);
        builder.Entity<ChiTietHoaDonMuaHang>().Property(x => x.DonGia).HasPrecision(18, 2);
        builder.Entity<KetQuaDoiChieu>().Property(x => x.ChenhLechSoLuong).HasPrecision(18, 3);
        builder.Entity<KetQuaDoiChieu>().Property(x => x.ChenhLechDonGia).HasPrecision(18, 2);
        builder.Entity<CongNoPhaiTra>().Property(x => x.TongTienPhaiTra).HasPrecision(18, 2);
        builder.Entity<GiaoDichThanhToan>().Property(x => x.SoTien).HasPrecision(18, 2);

        builder.Entity<ChiTietYeuCauMua>().ToTable("ChiTietYeuCauMua", table =>
            table.HasCheckConstraint("CK_ChiTietYeuCauMua_SoLuong", "[SoLuong] > 0"));
        builder.Entity<ChiTietBaoGia>().ToTable("ChiTietBaoGia", table =>
        {
            table.HasCheckConstraint("CK_ChiTietBaoGia_SoLuong", "[SoLuong] > 0");
            table.HasCheckConstraint("CK_ChiTietBaoGia_DonGia", "[DonGia] >= 0");
        });
        builder.Entity<ChiTietDonDatHang>().ToTable("ChiTietDonDatHang", table =>
        {
            table.HasCheckConstraint("CK_ChiTietDonDatHang_SoLuong", "[SoLuong] > 0");
            table.HasCheckConstraint("CK_ChiTietDonDatHang_DonGia", "[DonGia] >= 0");
        });
        builder.Entity<ChiTietPhieuNhap>().ToTable("ChiTietPhieuNhap", table =>
        {
            table.HasCheckConstraint("CK_ChiTietPhieuNhap_SoLuongThucNhan", "[SoLuongThucNhan] >= 0");
            table.HasCheckConstraint("CK_ChiTietPhieuNhap_SoLuongHong", "[SoLuongHong] >= 0 AND [SoLuongHong] <= [SoLuongThucNhan]");
        });
        builder.Entity<ChiTietHoaDonMuaHang>().ToTable("ChiTietHoaDonMuaHang", table =>
        {
            table.HasCheckConstraint("CK_ChiTietHoaDonMuaHang_SoLuong", "[SoLuong] > 0");
            table.HasCheckConstraint("CK_ChiTietHoaDonMuaHang_DonGia", "[DonGia] >= 0");
        });
        builder.Entity<CongNoPhaiTra>().ToTable("CongNoPhaiTra", table =>
            table.HasCheckConstraint("CK_CongNoPhaiTra_TongTienPhaiTra", "[TongTienPhaiTra] >= 0"));
        builder.Entity<GiaoDichThanhToan>().ToTable("GiaoDichThanhToan", table =>
            table.HasCheckConstraint("CK_GiaoDichThanhToan_SoTien", "[SoTien] > 0"));

        builder.Entity<VatTu>()
            .HasOne(x => x.DanhMucVatTu)
            .WithMany(x => x.VatTu)
            .HasForeignKey(x => x.DanhMucVatTuId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<YeuCauMua>()
            .HasOne(x => x.BoPhan)
            .WithMany()
            .HasForeignKey(x => x.BoPhanId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietYeuCauMua>().HasOne(x => x.YeuCauMua).WithMany(x => x.ChiTiet)
            .HasForeignKey(x => x.YeuCauMuaId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietYeuCauMua>().HasOne(x => x.VatTu).WithMany()
            .HasForeignKey(x => x.VatTuId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<LichSuPheDuyetYeuCau>().HasOne(x => x.YeuCauMua).WithMany()
            .HasForeignKey(x => x.YeuCauMuaId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<BaoGia>().HasOne(x => x.YeuCauMua).WithMany()
            .HasForeignKey(x => x.YeuCauMuaId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<BaoGia>().HasOne(x => x.NhaCungCap).WithMany()
            .HasForeignKey(x => x.NhaCungCapId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietBaoGia>().HasOne(x => x.BaoGia).WithMany(x => x.ChiTiet)
            .HasForeignKey(x => x.BaoGiaId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietBaoGia>().HasOne(x => x.VatTu).WithMany()
            .HasForeignKey(x => x.VatTuId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DonDatHang>().HasOne(x => x.YeuCauMua).WithMany()
            .HasForeignKey(x => x.YeuCauMuaId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DonDatHang>().HasOne(x => x.NhaCungCap).WithMany()
            .HasForeignKey(x => x.NhaCungCapId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<DonDatHang>().HasOne(x => x.BaoGia).WithMany()
            .HasForeignKey(x => x.BaoGiaId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietDonDatHang>().HasOne(x => x.DonDatHang).WithMany(x => x.ChiTiet)
            .HasForeignKey(x => x.DonDatHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietDonDatHang>().HasOne(x => x.VatTu).WithMany()
            .HasForeignKey(x => x.VatTuId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<LichSuPheDuyetDonHang>().HasOne(x => x.DonDatHang).WithMany()
            .HasForeignKey(x => x.DonDatHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PhieuNhapHang>().HasOne(x => x.DonDatHang).WithMany()
            .HasForeignKey(x => x.DonDatHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietPhieuNhap>().HasOne(x => x.PhieuNhapHang).WithMany(x => x.ChiTiet)
            .HasForeignKey(x => x.PhieuNhapHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietPhieuNhap>().HasOne(x => x.ChiTietDonDatHang).WithMany()
            .HasForeignKey(x => x.ChiTietDonDatHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<HoaDonMuaHang>().HasOne(x => x.DonDatHang).WithMany()
            .HasForeignKey(x => x.DonDatHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<HoaDonMuaHang>().HasOne(x => x.NhaCungCap).WithMany()
            .HasForeignKey(x => x.NhaCungCapId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietHoaDonMuaHang>().HasOne(x => x.HoaDonMuaHang).WithMany(x => x.ChiTiet)
            .HasForeignKey(x => x.HoaDonMuaHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ChiTietHoaDonMuaHang>().HasOne(x => x.ChiTietDonDatHang).WithMany()
            .HasForeignKey(x => x.ChiTietDonDatHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<KetQuaDoiChieu>().HasOne<HoaDonMuaHang>().WithMany()
            .HasForeignKey(x => x.HoaDonMuaHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<CongNoPhaiTra>().HasOne(x => x.HoaDonMuaHang).WithMany()
            .HasForeignKey(x => x.HoaDonMuaHangId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<CongNoPhaiTra>().HasOne(x => x.NhaCungCap).WithMany()
            .HasForeignKey(x => x.NhaCungCapId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<GiaoDichThanhToan>().HasOne(x => x.CongNoPhaiTra).WithMany(x => x.GiaoDich)
            .HasForeignKey(x => x.CongNoPhaiTraId).OnDelete(DeleteBehavior.Restrict);
    }
}
