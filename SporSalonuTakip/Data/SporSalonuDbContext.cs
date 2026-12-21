using Microsoft.EntityFrameworkCore;
using SporSalonuTakip.Core;

namespace SporSalonuTakip.Data
{
    public class SporSalonuDbContext : DbContext
    {
        public SporSalonuDbContext(DbContextOptions<SporSalonuDbContext> options) : base(options)
        {
        }

        public DbSet<Uye> Uyeler => Set<Uye>();
        public DbSet<Antrenor> Antrenorler => Set<Antrenor>();
        public DbSet<UyelikPaketi> UyelikPaketleri => Set<UyelikPaketi>();
        public DbSet<Odeme> Odemeler => Set<Odeme>();
        public DbSet<GirisKaydi> GirisKayitlari => Set<GirisKaydi>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UyelikPaketi>(entity =>
            {
                entity.ToTable("UyelikPaketleri");
                entity.Property(p => p.PaketAdi).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Aciklama).HasMaxLength(300);
                entity.Property(p => p.Ucret).HasPrecision(10, 2);
            });

            modelBuilder.Entity<Antrenor>(entity =>
            {
                entity.ToTable("Antrenorler");
                entity.Property(a => a.Ad).IsRequired().HasMaxLength(60);
                entity.Property(a => a.Soyad).IsRequired().HasMaxLength(60);
                entity.Property(a => a.Telefon).HasMaxLength(25);
                entity.Property(a => a.Email).HasMaxLength(120);
                entity.Property(a => a.UzmanlikAlani).HasMaxLength(120);
                entity.Property(a => a.SaatlikUcret).HasPrecision(10, 2);
                entity.Ignore(a => a.AdSoyad);
                entity.Ignore(a => a.RolAdi);
            });

            modelBuilder.Entity<Uye>(entity =>
            {
                entity.ToTable("Uyeler");
                entity.Property(u => u.Ad).IsRequired().HasMaxLength(60);
                entity.Property(u => u.Soyad).IsRequired().HasMaxLength(60);
                entity.Property(u => u.Telefon).HasMaxLength(25);
                entity.Property(u => u.Email).HasMaxLength(120);
                entity.Property(u => u.Hedef).HasMaxLength(200);
                entity.Ignore(u => u.AdSoyad);
                entity.Ignore(u => u.RolAdi);
                entity.Ignore(u => u.KalanGun);
                entity.Ignore(u => u.VucutKitleIndeksi);

                entity.HasOne(u => u.UyelikPaketi)
                      .WithMany(p => p.Uyeler)
                      .HasForeignKey(u => u.UyelikPaketiId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(u => u.Antrenor)
                      .WithMany(a => a.Uyeler)
                      .HasForeignKey(u => u.AntrenorId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Odeme>(entity =>
            {
                entity.ToTable("Odemeler");
                entity.Property(o => o.Tutar).HasPrecision(10, 2);
                entity.Property(o => o.Aciklama).HasMaxLength(250);

                entity.HasOne(o => o.Uye)
                      .WithMany(u => u.Odemeler)
                      .HasForeignKey(o => o.UyeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<GirisKaydi>(entity =>
            {
                entity.ToTable("GirisKayitlari");
                entity.Property(g => g.Notlar).HasMaxLength(250);

                entity.HasOne(g => g.Uye)
                      .WithMany(u => u.GirisKayitlari)
                      .HasForeignKey(g => g.UyeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
