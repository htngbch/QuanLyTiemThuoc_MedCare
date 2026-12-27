using Microsoft.EntityFrameworkCore;
using QuanLyTiemThuoc_MedCare.Entities;

namespace QuanLyTiemThuoc_MedCare.DAL;

public class PharmacyDbContext : DbContext
{
    private const string DefaultConnectionString =
        @"Server=.\SQLEXPRESS;Database=QuanLyTiemThuocDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public PharmacyDbContext()
    {
    }

    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options)
    {
    }

    public DbSet<NhomThuoc> NhomThuocs => Set<NhomThuoc>();
    public DbSet<Thuoc> Thuocs => Set<Thuoc>();
    public DbSet<LoThuoc> LoThuocs => Set<LoThuoc>();
    public DbSet<NhanVien> NhanViens => Set<NhanVien>();
    public DbSet<HoaDon> HoaDons => Set<HoaDon>();
    public DbSet<ChiTietHoaDon> ChiTietHoaDons => Set<ChiTietHoaDon>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(DefaultConnectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Thuoc>()
            .HasOne(t => t.NhomThuoc)
            .WithMany(n => n.Thuocs)
            .HasForeignKey(t => t.MaNhom)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LoThuoc>()
            .HasOne(l => l.Thuoc)
            .WithMany(t => t.LoThuocs)
            .HasForeignKey(l => l.MaThuoc)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HoaDon>()
            .HasOne(h => h.NhanVien)
            .WithMany(nv => nv.HoaDons)
            .HasForeignKey(h => h.MaNV)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChiTietHoaDon>()
            .HasOne(ct => ct.HoaDon)
            .WithMany(h => h.ChiTietHoaDons)
            .HasForeignKey(ct => ct.MaHD)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ChiTietHoaDon>()
            .HasOne(ct => ct.LoThuoc)
            .WithMany(l => l.ChiTietHoaDons)
            .HasForeignKey(ct => ct.MaLo)
            .OnDelete(DeleteBehavior.Restrict);
    }
}