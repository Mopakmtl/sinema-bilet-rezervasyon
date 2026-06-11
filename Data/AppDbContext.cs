using Microsoft.EntityFrameworkCore;
using SinemaBilet.Models;

namespace SinemaBilet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Film> Filmler { get; set; }
        public DbSet<Salon> Salonlar { get; set; }
        public DbSet<Seans> Seanslar { get; set; }
        public DbSet<Bilet> Biletler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kullanici>()
                .HasIndex(e => e.Email).IsUnique();

            modelBuilder.Entity<Seans>()
                .HasOne(s => s.Film)
                .WithMany(f => f.Seanslar)
                .HasForeignKey(s => s.FilmId);

            modelBuilder.Entity<Seans>()
                .HasOne(s => s.Salon)
                .WithMany(s => s.Seanslar)
                .HasForeignKey(s => s.SalonId);

            modelBuilder.Entity<Bilet>()
                .HasOne(b => b.Kullanici)
                .WithMany(k => k.Biletler)
                .HasForeignKey(b => b.KullaniciId);

            modelBuilder.Entity<Bilet>()
                .HasOne(b => b.Seans)
                .WithMany(s => s.Biletler)
                .HasForeignKey(b => b.SeansId);

            modelBuilder.Entity<Bilet>()
                .HasIndex(b => new { b.SeansId, b.KoltukNo }).IsUnique();
        }
    }
}
