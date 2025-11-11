using System;
using System.Collections.Generic;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Controllers
{
    public interface IProduksiController
    {
        IEnumerable<BatchProduksi> GetAll();
        BatchProduksi GetById(int id);

        // Buat batch produksi: harus atomik (transaksi)
        // returns true jika sukses, false jika stok tidak cukup
        bool CreateBatch(int produkId, int jumlah, out string message);

        // Laporan sederhana: produksi antara tanggal
        IEnumerable<BatchProduksi> GetByDateRange(DateTime from, DateTime to);
    }
}
