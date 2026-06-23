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

            // Definišemo veze (One-to-Many)
            modelBuilder.Entity<Kupon>()
                .HasOne(k => k.Par)
                .WithMany(p => p.Kuponi)
                .HasForeignKey(k => k.ParId);

            modelBuilder.Entity<Uspomena>()
                .HasOne(u => u.Par)
                .WithMany(p => p.Uspomene)
                .HasForeignKey(u => u.ParId);
        }
    }
}
