using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SuwarSuwirProduksi.Models
{
    public class BatchProduksi
    {
        [Key]
        public int Id { get; set; }

        public int ProdukId { get; set; }
        public Produk Produk { get; set; }

        public DateTime Tanggal { get; set; }

        // jumlah unit produk yang dihasilkan dalam batch ini
        public int Jumlah { get; set; }

        // stok bahan yang terpakai tercatat di sini
        public ICollection<ConsumptionItem> ConsumptionItems { get; set; }
    }
}
