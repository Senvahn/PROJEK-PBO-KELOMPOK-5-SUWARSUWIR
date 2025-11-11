using System.ComponentModel.DataAnnotations;

namespace SuwarSuwirProduksi.Models
{
    public class ConsumptionItem
    {
        [Key]
        public int Id { get; set; }

        public int BatchProduksiId { get; set; }
        public BatchProduksi BatchProduksi { get; set; }

        public int BahanBakuId { get; set; }
        public BahanBaku BahanBaku { get; set; }

        // jumlah bahan yang dikonsumsi untuk batch itu (dalam satuan bahan)
        public decimal Quantity { get; set; }
    }
}
