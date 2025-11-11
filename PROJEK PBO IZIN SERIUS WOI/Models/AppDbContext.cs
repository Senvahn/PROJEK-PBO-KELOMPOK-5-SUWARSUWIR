using Microsoft.EntityFrameworkCore;
using System;

namespace SuwarSuwirProduksi.Models
{
    // DbContext utama untuk aplikasi
    public class AppDbContext : DbContext
    {
        public DbSet<BahanBaku> Bahans { get; set; }
        public DbSet<Pemasok> Pemasoks { get; set; }
        public DbSet<Produk> Produks { get; set; }
        public DbSet<ResepItem> ResepItems { get; set; }
        public DbSet<BatchProduksi> BatchProduks { get; set; }
        public DbSet<ConsumptionItem> ConsumptionItems { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        // Konfigurasi default (gunakan kalau migrasi)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Connection string default (bisa diganti sesuai setting kamu)
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Username=postgres;Password=postgresql;Database=suwarsuwirdb");
            }
        }
        // konfigurasi relasi
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ResepItem: hubungan produk - bahan (many)
            modelBuilder.Entity<ResepItem>()
                .HasKey(r => new { r.ProdukId, r.BahanBakuId });

            modelBuilder.Entity<ResepItem>()
                .HasOne(r => r.Produk)
                .WithMany(p => p.ResepItems)
                .HasForeignKey(r => r.ProdukId);

            modelBuilder.Entity<ResepItem>()
                .HasOne(r => r.BahanBaku)
                .WithMany(b => b.ResepItems)
                .HasForeignKey(r => r.BahanBakuId);

            // ConsumptionItem: setiap konsumsi untuk batch produksi
            modelBuilder.Entity<ConsumptionItem>()
                .HasOne(c => c.BatchProduksi)
                .WithMany(b => b.ConsumptionItems)
                .HasForeignKey(c => c.BatchProduksiId);

            modelBuilder.Entity<ConsumptionItem>()
                .HasOne(c => c.BahanBaku)
                .WithMany(b => b.ConsumptionItems)
                .HasForeignKey(c => c.BahanBakuId);
        }
    }
}
