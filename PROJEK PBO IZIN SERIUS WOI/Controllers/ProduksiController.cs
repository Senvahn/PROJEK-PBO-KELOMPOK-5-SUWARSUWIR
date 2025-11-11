using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Controllers
{
    public class ProduksiController : IProduksiController
    {
        private readonly string _conn;

        public ProduksiController(string connectionString)
        {
            _conn = connectionString;
        }

        public IEnumerable<BatchProduksi> GetAll()
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.BatchProduks
                .Include(b => b.Produk)
                .Include(b => b.ConsumptionItems)
                .ThenInclude(c => c.BahanBaku)
                .OrderByDescending(b => b.Tanggal)
                .ToList();
        }

        public BatchProduksi GetById(int id)
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.BatchProduks
                .Include(b => b.ConsumptionItems)
                .FirstOrDefault(b => b.Id == id);
        }

        public IEnumerable<BatchProduksi> GetByDateRange(DateTime from, DateTime to)
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.BatchProduks
                .Include(b => b.Produk)
                .Where(b => b.Tanggal >= from && b.Tanggal <= to)
                .ToList();
        }

        // Core: buat batch produksi dengan transaksi
        public bool CreateBatch(int produkId, int jumlah, out string message)
        {
            using var ctx = DbContextFactory.Create(_conn);
            using var tx = ctx.Database.BeginTransaction();
            try
            {
                // ambil resep produk
                var resep = ctx.ResepItems
                    .Where(r => r.ProdukId == produkId)
                    .Include(r => r.BahanBaku)
                    .ToList();

                if (!resep.Any())
                {
                    message = "Produk tidak memiliki resep (tidak dapat memproduksi).";
                    return false;
                }

                // hitung konsumsi untuk setiap bahan
                // consumption = resep.Quantity * jumlah (jumlah produk)
                var consumptions = new List<ConsumptionItem>();
                foreach (var r in resep)
                {
                    var needed = r.Quantity * jumlah; // decimal
                    // cek stok bahan
                    var bahan = ctx.Bahans.Find(r.BahanBakuId);
                    if (bahan == null)
                    {
                        message = $"Bahan dengan Id {r.BahanBakuId} tidak ditemukan.";
                        return false;
                    }

                    if (bahan.Stok < needed)
                    {
                        message = $"Stok bahan '{bahan.Nama}' tidak cukup. Dibutuhkan {needed} {bahan.Satuan}, tersedia {bahan.Stok}.";
                        return false;
                    }

                    // kurangi stok sementara
                    bahan.Stok -= needed;

                    consumptions.Add(new ConsumptionItem
                    {
                        BahanBakuId = bahan.Id,
                        Quantity = needed
                    });

                    // update bahan stok sekarang pada context
                    ctx.Bahans.Update(bahan);
                }

                // buat batch produksi
                var batch = new BatchProduksi
                {
                    ProdukId = produkId,
                    Tanggal = DateTime.Now,
                    Jumlah = jumlah,
                    ConsumptionItems = consumptions
                };

                ctx.BatchProduks.Add(batch);

                // update stok produk jadi (opsional increment stok produk)
                var produk = ctx.Produks.Find(produkId);
                if (produk != null)
                {
                    produk.Stok += jumlah;
                    ctx.Produks.Update(produk);
                }

                ctx.SaveChanges();
                tx.Commit();

                message = "Produksi berhasil dicatat.";
                return true;
            }
            catch (Exception ex)
            {
                tx.Rollback();
                message = $"Error saat produksi: {ex.Message}";
                return false;
            }
        }
    }
}
