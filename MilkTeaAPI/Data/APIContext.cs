using Microsoft.EntityFrameworkCore;
using MilkTeaAPI.Models;
using static MilkTeaAPI.Models.MilkTeaAPI.Models.Enum;

namespace MilkTeaAPI.Data
{
    // ✅ CHỈ CÓ 1 CLASS DUY NHẤT
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        // ===== DbSets =====
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<ThucUong> ThucUongs { get; set; }
        public DbSet<Topping> Toppings { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public DbSet<KhuyenMai> KhuyenMais { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<NguyenLieu> NguyenLieus { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<DinhLuongCongThuc> DinhLuongCongThucs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================================================
            // TAIKHOAN - Base table
            // =====================================================
            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.ToTable("taikhoan");
                entity.HasKey(e => e.IdTK);
                entity.Property(e => e.IdTK).HasColumnName("idTK");
                entity.Property(e => e.TenTK).HasColumnName("tenTK").IsRequired().HasMaxLength(100);
                entity.Property(e => e.DiaChi).HasColumnName("diaChi").HasMaxLength(255);
                entity.Property(e => e.SoDienThoai).HasColumnName("soDienThoai").HasMaxLength(15);
                entity.Property(e => e.TenDangNhap).HasColumnName("tenDangNhap").IsRequired().HasMaxLength(50);
                entity.Property(e => e.MatKhau).HasColumnName("matKhau").IsRequired().HasMaxLength(255);
                entity.Property(e => e.VaiTro).HasColumnName("vaiTro")
                    .HasConversion<string>();
                entity.Property(e => e.BiKhoa).HasColumnName("biKhoa").HasDefaultValue(false);
            });

            // =====================================================
            // NHANVIEN - Inherits from TaiKhoan
            // =====================================================
            modelBuilder.Entity<NhanVien>(entity =>
            {
                entity.ToTable("nhanvien");
                entity.HasKey(e => e.IdTK);

                entity.Property(e => e.ChucVu).HasColumnName("chucVu").HasMaxLength(100);
                entity.Property(e => e.CaLam).HasColumnName("caLam").HasMaxLength(50);
                entity.Property(e => e.Luong).HasColumnName("luong").HasColumnType("decimal(10,2)");

                // ✅ Foreign key mapping
                entity.HasOne<TaiKhoan>()
                    .WithOne()
                    .HasForeignKey<NhanVien>(e => e.IdTK)
                    .HasPrincipalKey<TaiKhoan>(t => t.IdTK)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // =====================================================
            // KHACHHANG - Inherits from TaiKhoan
            // =====================================================
            modelBuilder.Entity<KhachHang>(entity =>
            {
                entity.ToTable("khachhang");
                entity.HasKey(e => e.IdTK);

                entity.Property(e => e.DiemTichLuy).HasColumnName("diemTichLuy").HasDefaultValue(0);
                entity.Property(e => e.LoaiKH).HasColumnName("loaiKH")
                    .HasConversion<string>()
                    .HasDefaultValue(LoaiKhachHang.Dong);

                // ✅ Foreign key mapping
                entity.HasOne<TaiKhoan>()
                    .WithOne()
                    .HasForeignKey<KhachHang>(e => e.IdTK)
                    .HasPrincipalKey<TaiKhoan>(t => t.IdTK)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // =====================================================
            // SANPHAM - Base table for products
            // =====================================================
            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.ToTable("sanpham");
                entity.HasKey(e => e.IdSP);
                entity.Property(e => e.IdSP).HasColumnName("idSP");
                entity.Property(e => e.TenSP).HasColumnName("tenSP").IsRequired().HasMaxLength(150);
                entity.Property(e => e.GiaSP).HasColumnName("giaSP").HasColumnType("decimal(10,2)");
                entity.Property(e => e.LoaiSP).HasColumnName("loaiSP")
                    .HasConversion<string>();
                entity.Property(e => e.MoTa).HasColumnName("moTa");
                entity.Property(e => e.TinhTrang).HasColumnName("tinhTrang").HasDefaultValue(true);
            });

            // =====================================================
            // DONHANG
            // =====================================================
            modelBuilder.Entity<DonHang>(entity =>
            {
                entity.ToTable("donhang");
                entity.HasKey(e => e.IdDH);
                entity.Property(e => e.IdDH).HasColumnName("idDH");
                entity.Property(e => e.IdKH).HasColumnName("idKH");
                entity.Property(e => e.IdNV).HasColumnName("idNV");
                entity.Property(e => e.NgayDat).HasColumnName("ngayDat")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.TrangThai).HasColumnName("trangThai")
                    .HasConversion<string>()
                    .HasDefaultValue(TrangThaiDonHang.ChoXacNhan);
                entity.Property(e => e.HinhThucThanhToan).HasColumnName("hinhThucThanhToan").HasMaxLength(50);
                entity.Property(e => e.TongTien).HasColumnName("tongTien").HasColumnType("decimal(10,2)");
                entity.Property(e => e.GhiChu).HasColumnName("ghiChu");
                entity.Property(e => e.IdKM).HasColumnName("idKM");

                // Relationships
                entity.HasOne<KhachHang>()
                    .WithMany()
                    .HasForeignKey(e => e.IdKH)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne<NhanVien>()
                    .WithMany()
                    .HasForeignKey(e => e.IdNV)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne<KhuyenMai>()
                    .WithMany()
                    .HasForeignKey(e => e.IdKM)
                    .OnDelete(DeleteBehavior.SetNull);

                // Navigation property
                entity.HasMany(d => d.DanhSachChiTiet)
                    .WithOne()
                    .HasForeignKey(ct => ct.IdDonHang)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // =====================================================
            // CHITIETDONHANG
            // =====================================================
            modelBuilder.Entity<ChiTietDonHang>(entity =>
            {
                entity.ToTable("chitietdonhang");
                entity.HasKey(e => e.IdChiTiet);
                entity.Property(e => e.IdChiTiet).HasColumnName("idChiTiet")
                    .ValueGeneratedOnAdd();
                entity.Property(e => e.IdDonHang).HasColumnName("idDonHang").IsRequired();
                entity.Property(e => e.IdSP).HasColumnName("idSP").IsRequired();
                entity.Property(e => e.SoLuong).HasColumnName("soLuong");
                entity.Property(e => e.DonGia).HasColumnName("donGia").HasColumnType("decimal(10,2)");
                entity.Property(e => e.Size).HasColumnName("size")
                    .HasConversion<string>()
                    .HasDefaultValue(SizeThucUong.M);
                entity.Property(e => e.Duong).HasColumnName("duong").HasDefaultValue(100);
                entity.Property(e => e.Da).HasColumnName("da").HasDefaultValue(100);

                // Relationships
                entity.HasOne<SanPham>()
                    .WithMany()
                    .HasForeignKey(e => e.IdSP)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =====================================================
            // KHUYENMAI
            // =====================================================
            modelBuilder.Entity<KhuyenMai>(entity =>
            {
                entity.ToTable("khuyenmai");
                entity.HasKey(e => e.IdKM);
                entity.Property(e => e.IdKM).HasColumnName("idKM");
                entity.Property(e => e.TenKM).HasColumnName("tenKM").IsRequired().HasMaxLength(200);
                entity.Property(e => e.PhanTramGiam).HasColumnName("phanTramGiam").HasColumnType("decimal(5,2)");
                entity.Property(e => e.NgayBatDau).HasColumnName("ngayBatDau");
                entity.Property(e => e.NgayKetThuc).HasColumnName("ngayKetThuc");
            });

            // =====================================================
            // HOADON
            // =====================================================
            modelBuilder.Entity<HoaDon>(entity =>
            {
                entity.ToTable("hoadon");
                entity.HasKey(e => e.MaHD);
                entity.Property(e => e.MaHD).HasColumnName("maHD");
                entity.Property(e => e.IdDonHang).HasColumnName("idDonHang");
                entity.Property(e => e.PhuongThuc).HasColumnName("phuongThuc").HasMaxLength(50);
                entity.Property(e => e.SoTien).HasColumnName("soTien").HasColumnType("decimal(10,2)");
                entity.Property(e => e.Ngay).HasColumnName("ngay")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne<DonHang>()
                    .WithMany()
                    .HasForeignKey(e => e.IdDonHang)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // =====================================================
            // NGUYENLIEU
            // =====================================================
            modelBuilder.Entity<NguyenLieu>(entity =>
            {
                entity.ToTable("nguyenlieu");
                entity.HasKey(e => e.IdNL);
                entity.Property(e => e.IdNL).HasColumnName("idNL");
                entity.Property(e => e.TenNL).HasColumnName("tenNL").IsRequired().HasMaxLength(150);
                entity.Property(e => e.SoLuongTon).HasColumnName("soLuongTon").HasColumnType("decimal(10,2)");
                entity.Property(e => e.DonVi).HasColumnName("donVi").HasMaxLength(30);
                entity.Property(e => e.HanSuDung).HasColumnName("hanSuDung");
            });

            // =====================================================
            // NHACUNGCAP
            // =====================================================
            modelBuilder.Entity<NhaCungCap>(entity =>
            {
                entity.ToTable("nhacungcap");
                entity.HasKey(e => e.IdNCC);
                entity.Property(e => e.IdNCC).HasColumnName("idNCC");
                entity.Property(e => e.TenNCC).HasColumnName("tenNCC").IsRequired().HasMaxLength(200);
                entity.Property(e => e.SoDienThoai).HasColumnName("soDienThoai").HasMaxLength(15);
                entity.Property(e => e.DiaChi).HasColumnName("diaChi").HasMaxLength(255);
                entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(100);
            });

            // =====================================================
            // DINHLUONGCONGTHUC
            // =====================================================
            modelBuilder.Entity<DinhLuongCongThuc>(entity =>
            {
                entity.ToTable("dinhluongcongthuc");
                entity.HasKey(e => new { e.IdSP, e.IdNL });
                entity.Property(e => e.IdSP).HasColumnName("idSP");
                entity.Property(e => e.IdNL).HasColumnName("idNL");
                entity.Property(e => e.SoLuongTieuHao).HasColumnName("soLuongTieuHao").HasColumnType("decimal(10,2)");
                entity.Property(e => e.DonVi).HasColumnName("donVi").HasMaxLength(30);

                entity.HasOne<SanPham>()
                    .WithMany()
                    .HasForeignKey(e => e.IdSP)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<NguyenLieu>()
                    .WithMany()
                    .HasForeignKey(e => e.IdNL)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}