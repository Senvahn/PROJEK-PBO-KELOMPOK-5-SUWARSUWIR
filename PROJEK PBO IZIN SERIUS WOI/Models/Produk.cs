using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SuwarSuwirProduksi.Models
{
    public class Produk
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; }

        // Jumlah stok produk jadi (opsional - kita bisa perbarui saat produksi/penjualan)
        public int Stok { get; set; }

        public ICollection<ResepItem> ResepItems { get; set; }
        public ICollection<BatchProduksi> BatchProduks { get; set; }
    }
}
