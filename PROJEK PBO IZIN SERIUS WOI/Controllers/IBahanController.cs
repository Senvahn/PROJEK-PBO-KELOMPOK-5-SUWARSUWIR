using System;
using System.Collections.Generic;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Controllers
{
    public interface IBahanController
    {
        IEnumerable<BahanBaku> GetAll();
        BahanBaku GetById(int id);
        void Create(BahanBaku bahan);
        void Update(BahanBaku bahan);
        void Delete(int id);
        IEnumerable<BahanBaku> GetLowStock();
    }
}
