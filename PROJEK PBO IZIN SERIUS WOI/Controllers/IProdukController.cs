using System.Collections.Generic;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Controllers
{
    public interface IProdukController
    {
        IEnumerable<Produk> GetAll();
        Produk GetById(int id);
        void Create(Produk p);
        void Update(Produk p);
        void Delete(int id);

        // resep management
        void AddResepItem(ResepItem item);
        void RemoveResepItem(int produkId, int bahanId);
        IEnumerable<ResepItem> GetResepByProduk(int produkId);
    }
}
