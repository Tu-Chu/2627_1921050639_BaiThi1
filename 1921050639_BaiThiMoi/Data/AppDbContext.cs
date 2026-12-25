using _1921050639_BaiThiMoi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _1921050639_BaiThiMoi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>(options)
{
    public DbSet<SinhVien> SinhViens => Set<SinhVien>();
    public DbSet<KyThi> KyThis => Set<KyThi>();
    public DbSet<KetQuaThi> KetQuaThis => Set<KetQuaThi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SinhVien>(entity =>
        {
            entity.ToTable("SinhVien");
            entity.HasKey(student => student.SinhVienId);
            entity.HasIndex(student => student.MaSinhVien).IsUnique();
            entity.Property(student => student.MaSinhVien).HasMaxLength(20).IsRequired();
            entity.Property(student => student.HoTen).HasMaxLength(120).IsRequired();
            entity.Property(student => student.Email).HasMaxLength(160);
            entity.Property(student => student.Lop).HasMaxLength(40).IsRequired();
            entity.Property(student => student.Khoa).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<KyThi>(entity =>
        {
            entity.ToTable("KyThi");
            entity.HasKey(exam => exam.KyThiId);
            entity.Property(exam => exam.TenKyThi).HasMaxLength(150).IsRequired();
            entity.Property(exam => exam.LoaiChungChi).HasConversion<string>().HasMaxLength(10);
            entity.Property(exam => exam.DiaDiem).HasMaxLength(160).IsRequired();
            entity.HasIndex(exam => new { exam.NgayThi, exam.LoaiChungChi });
        });

        modelBuilder.Entity<KetQuaThi>(entity =>
        {
            entity.ToTable("KetQuaThi");
            entity.HasKey(result => result.KetQuaThiId);
            entity.Property(result => result.Diem).HasPrecision(7, 2);
            entity.HasIndex(result => new { result.SinhVienId, result.KyThiId });
            entity.HasOne(result => result.SinhVien)
                .WithMany(student => student.KetQuaThis)
                .HasForeignKey(result => result.SinhVienId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(result => result.KyThi)
                .WithMany(exam => exam.KetQuaThis)
                .HasForeignKey(result => result.KyThiId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ApplicationUser>()
            .HasOne(user => user.SinhVien)
            .WithOne()
            .HasForeignKey<ApplicationUser>(user => user.SinhVienId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}