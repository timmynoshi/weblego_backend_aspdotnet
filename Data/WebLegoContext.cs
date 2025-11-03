using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using weblego_backend_aspdotnet.Models.Entities;

namespace weblego_backend_aspdotnet.Data;

public partial class WebLegoContext : DbContext
{
    public WebLegoContext()
    {
    }

    public WebLegoContext(DbContextOptions<WebLegoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; }

    public virtual DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }

    public virtual DbSet<ChiTietThanhToan> ChiTietThanhToans { get; set; }

    public virtual DbSet<ChuDe> ChuDes { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<HinhAnhSanPham> HinhAnhSanPhams { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<LichSuChat> LichSuChats { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<PhuongXa> PhuongXas { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<SanPhamYeuThich> SanPhamYeuThiches { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<TinhTp> TinhTps { get; set; }

    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietGioHang>(entity =>
        {
            entity.HasKey(e => new { e.IdGh, e.IdSp }).HasName("PK__ChiTietG__63D4F59435B43736");

            entity.ToTable("ChiTietGioHang");

            entity.Property(e => e.IdGh).HasColumnName("ID_GH");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");

            entity.HasOne(d => d.IdGhNavigation).WithMany(p => p.ChiTietGioHangs)
                .HasForeignKey(d => d.IdGh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietGi__ID_GH__628FA481");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.ChiTietGioHangs)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietGi__ID_SP__6383C8BA");
        });

        modelBuilder.Entity<ChiTietHoaDon>(entity =>
        {
            entity.HasKey(e => new { e.IdHd, e.IdSp }).HasName("PK__ChiTietH__63D4EDB91C8C4264");

            entity.ToTable("ChiTietHoaDon");

            entity.Property(e => e.IdHd).HasColumnName("ID_HD");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.DonGia).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.SoLuongSp).HasColumnName("SoLuongSP");
            entity.Property(e => e.ThanhTien)
                .HasComputedColumnSql("([SoLuongSP]*[DonGia])", true)
                .HasColumnType("decimal(23, 2)");

            entity.HasOne(d => d.IdHdNavigation).WithMany(p => p.ChiTietHoaDons)
                .HasForeignKey(d => d.IdHd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietHo__ID_HD__52593CB8");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.ChiTietHoaDons)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietHo__ID_SP__534D60F1");
        });

        modelBuilder.Entity<ChiTietThanhToan>(entity =>
        {
            entity.HasKey(e => e.IdTt).HasName("PK__ChiTietT__8B63B1A2A267C620");

            entity.ToTable("ChiTietThanhToan");

            entity.Property(e => e.IdTt).HasColumnName("ID_TT");
            entity.Property(e => e.IdHd).HasColumnName("ID_HD");
            entity.Property(e => e.MaGiaoDich).HasMaxLength(50);
            entity.Property(e => e.NgayThanhToan)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PhuongThuc).HasMaxLength(20);
            entity.Property(e => e.SoTien).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TrangThai).HasMaxLength(20);

            entity.HasOne(d => d.IdHdNavigation).WithMany(p => p.ChiTietThanhToans)
                .HasForeignKey(d => d.IdHd)
                .HasConstraintName("FK__ChiTietTh__ID_HD__571DF1D5");
        });

        modelBuilder.Entity<ChuDe>(entity =>
        {
            entity.HasKey(e => e.IdCd).HasName("PK__ChuDe__8B622F8F7CF2B105");

            entity.ToTable("ChuDe");

            entity.Property(e => e.IdCd).HasColumnName("ID_CD");
            entity.Property(e => e.TenChuDe).HasMaxLength(50);
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => e.IdGh).HasName("PK__GioHang__8B62CF0CD15B6113");

            entity.ToTable("GioHang");

            entity.Property(e => e.IdGh).HasColumnName("ID_GH");
            entity.Property(e => e.IdNd).HasColumnName("ID_ND");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdNdNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.IdNd)
                .HasConstraintName("FK__GioHang__ID_ND__5FB337D6");
        });

        modelBuilder.Entity<HinhAnhSanPham>(entity =>
        {
            entity.HasKey(e => e.IdHasp).HasName("PK__HinhAnhS__631D10FCBFECBE8F");

            entity.ToTable("HinhAnhSanPham");

            entity.Property(e => e.IdHasp).HasColumnName("ID_HASP");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.UrlHinhAnh)
                .HasMaxLength(100)
                .HasColumnName("URL_HinhAnh");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.HinhAnhSanPhams)
                .HasForeignKey(d => d.IdSp)
                .HasConstraintName("FK__HinhAnhSa__ID_SP__4BAC3F29");
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.IdHd).HasName("PK__HoaDon__8B62D7217D286BBE");

            entity.ToTable("HoaDon");

            entity.Property(e => e.IdHd).HasColumnName("ID_HD");
            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(200);
            entity.Property(e => e.IdNd).HasColumnName("ID_ND");
            entity.Property(e => e.MaVanDon).HasMaxLength(20);
            entity.Property(e => e.NgayDatHang)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TongTien).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TrangThaiDonHang).HasMaxLength(20);

            entity.HasOne(d => d.IdNdNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.IdNd)
                .HasConstraintName("FK__HoaDon__ID_ND__4F7CD00D");
        });

        modelBuilder.Entity<LichSuChat>(entity =>
        {
            entity.HasKey(e => e.IdNd).HasName("PK__LichSuCh__8B63E075A70B49BC");

            entity.ToTable("LichSuChat");

            entity.Property(e => e.IdNd)
                .ValueGeneratedNever()
                .HasColumnName("ID_ND");
            entity.Property(e => e.Ngay)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdNdNavigation).WithOne(p => p.LichSuChat)
                .HasForeignKey<LichSuChat>(d => d.IdNd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LichSuCha__ID_ND__440B1D61");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.IdNd).HasName("PK__NguoiDun__8B63E075BCAA515E");

            entity.ToTable("NguoiDung");

            entity.Property(e => e.IdNd).HasColumnName("ID_ND");
            entity.Property(e => e.DiaChi).HasMaxLength(200);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.Phuong).HasMaxLength(10);
            entity.Property(e => e.SoDienThoai).HasMaxLength(10);

            entity.HasOne(d => d.PhuongNavigation).WithMany(p => p.NguoiDungs)
                .HasForeignKey(d => d.Phuong)
                .HasConstraintName("FK__NguoiDung__Phuon__3C69FB99");
        });

        modelBuilder.Entity<PhuongXa>(entity =>
        {
            entity.HasKey(e => e.IdPhuongXa).HasName("PK__PhuongXa__DE23F39C468FAB7E");

            entity.ToTable("PhuongXa");

            entity.Property(e => e.IdPhuongXa)
                .HasMaxLength(10)
                .HasColumnName("ID_PhuongXa");
            entity.Property(e => e.IdTinhTp)
                .HasMaxLength(10)
                .HasColumnName("ID_TinhTP");
            entity.Property(e => e.TenPhuongXa)
                .HasMaxLength(50)
                .HasColumnName("Ten_PhuongXa");

            entity.HasOne(d => d.IdTinhTpNavigation).WithMany(p => p.PhuongXas)
                .HasForeignKey(d => d.IdTinhTp)
                .HasConstraintName("FK__PhuongXa__ID_Tin__398D8EEE");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.IdSp).HasName("PK__SanPham__8B63A98FB2C51EC1");

            entity.ToTable("SanPham");

            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.DonGia).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.HinhAnhSp)
                .HasMaxLength(1)
                .HasColumnName("HinhAnhSP");
            entity.Property(e => e.MaSp)
                .HasMaxLength(10)
                .HasColumnName("MaSP");
            entity.Property(e => e.SltonKho).HasColumnName("SLTonKho");
            entity.Property(e => e.TenSp)
                .HasMaxLength(200)
                .HasColumnName("TenSP");

            entity.HasOne(d => d.ChuDeNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.ChuDe)
                .HasConstraintName("FK__SanPham__ChuDe__48CFD27E");
        });

        modelBuilder.Entity<SanPhamYeuThich>(entity =>
        {
            entity.HasKey(e => new { e.IdNd, e.IdSp }).HasName("PK__SanPhamY__63D5DAED50C04454");

            entity.ToTable("SanPhamYeuThich");

            entity.Property(e => e.IdNd).HasColumnName("ID_ND");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.NgayThem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdNdNavigation).WithMany(p => p.SanPhamYeuThiches)
                .HasForeignKey(d => d.IdNd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SanPhamYe__ID_ND__5AEE82B9");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.SanPhamYeuThiches)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SanPhamYe__ID_SP__5BE2A6F2");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.IdTk).HasName("PK__TaiKhoan__8B63B1A935E4425B");

            entity.ToTable("TaiKhoan");

            entity.Property(e => e.IdTk).HasColumnName("ID_TK");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IdNd).HasColumnName("ID_ND");
            entity.Property(e => e.LanDangNhapCuoi).HasColumnType("datetime");
            entity.Property(e => e.LoaiTk)
                .HasMaxLength(20)
                .HasColumnName("LoaiTK");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenDangNhap).HasMaxLength(50);
            entity.Property(e => e.VaiTro).HasMaxLength(10);

            entity.HasOne(d => d.IdNdNavigation).WithMany(p => p.TaiKhoans)
                .HasForeignKey(d => d.IdNd)
                .HasConstraintName("FK__TaiKhoan__ID_ND__403A8C7D");
        });

        modelBuilder.Entity<TinhTp>(entity =>
        {
            entity.HasKey(e => e.IdTinhTp).HasName("PK__TinhTP__C698B1DFE6EA0A2F");

            entity.ToTable("TinhTP");

            entity.Property(e => e.IdTinhTp)
                .HasMaxLength(10)
                .HasColumnName("ID_TinhTP");
            entity.Property(e => e.TenTinhTp)
                .HasMaxLength(50)
                .HasColumnName("Ten_TinhTP");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
