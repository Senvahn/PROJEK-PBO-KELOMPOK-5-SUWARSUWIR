using System.Collections.Generic;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Controllers
{
    public interface IPemasokController
    {
        IEnumerable<Pemasok> GetAll();
        Pemasok GetById(int id);
        void Create(Pemasok p);
        void Update(Pemasok p);
        void Delete(int id);
    }
}
