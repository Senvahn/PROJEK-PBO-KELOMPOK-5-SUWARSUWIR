using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SuwarSuwirProduksi.Models
{
    public class Pemasok
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; }

        public string Kontak { get; set; }

        // navigasi (opsional)
        public ICollection<Produk> ProdukSupplied { get; set; }
    }
}
