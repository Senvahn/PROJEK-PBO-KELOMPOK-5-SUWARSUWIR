using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SuwarSuwirProduksi.Models
{
    public class BahanBaku
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; }

        // contoh: kg, liter, gram
        public string Satuan { get; set; }

        // stok saat ini (bisa decimal untuk berat)
        public decimal Stok { get; set; }

        // batas minimum untuk notifikasi
        public decimal MinimumStock { get; set; }

        // navigasi
        public ICollection<ResepItem> ResepItems { get; set; }
        public ICollection<ConsumptionItem> ConsumptionItems { get; set; }
    }
}
