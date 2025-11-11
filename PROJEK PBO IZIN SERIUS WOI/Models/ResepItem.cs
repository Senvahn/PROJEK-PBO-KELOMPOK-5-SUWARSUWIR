using System.ComponentModel.DataAnnotations;

namespace SuwarSuwirProduksi.Models
{
    // Item resep: berapa banyak bahan diperlukan untuk 1 unit produk
    public class ResepItem
    {
        // composite key (ProdukId + BahanBakuId)
        public int ProdukId { get; set; }
        public Produk Produk { get; set; }

        public int BahanBakuId { get; set; }
        public BahanBaku BahanBaku { get; set; }

        // quantity bahan per 1 unit produk (misal 0.5 kg)
        public decimal Quantity { get; set; }
    }
}
