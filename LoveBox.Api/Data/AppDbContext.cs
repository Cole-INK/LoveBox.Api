using LoveBox.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LoveBox.Api.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Par> Parovi { get; set; }
        public DbSet<Kupon> Kuponi { get; set; }
        public DbSet<Uspomena> Uspomene { get; set; }
        public DbSet<DnevnaPoruka> DnevnePoruke {  get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Definišemo veze (One-to-Many), sa brisanjem dece kad se par obriše.
            modelBuilder.Entity<Kupon>()
                .HasOne(k => k.Par)
                .WithMany(p => p.Kuponi)
                .HasForeignKey(k => k.ParId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Uspomena>()
                .HasOne(u => u.Par)
                .WithMany(p => p.Uspomene)
                .HasForeignKey(u => u.ParId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DnevnaPoruka>()
                .HasOne(d => d.Par)
                .WithMany(p => p.DnevnePoruke)
                .HasForeignKey(d => d.ParId)
                .OnDelete(DeleteBehavior.Cascade);

            // Pairing code must be unique so two couples can't collide.
            modelBuilder.Entity<Par>()
                .HasIndex(p => p.PairingCode)
                .IsUnique();
        }
    }
}
