using System.Collections.Generic;
using System.Linq;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Controllers
{
    public class PemasokController : IPemasokController
    {
        private readonly string _conn;

        public PemasokController(string connectionString)
        {
            _conn = connectionString;
        }

        public IEnumerable<Pemasok> GetAll()
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.Pemasoks.OrderBy(p => p.Id).ToList();
        }

        public Pemasok GetById(int id)
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.Pemasoks.Find(id);
        }

        public void Create(Pemasok p)
        {
            using var ctx = DbContextFactory.Create(_conn);
            ctx.Pemasoks.Add(p);
            ctx.SaveChanges();
        }

        public void Update(Pemasok p)
        {
            using var ctx = DbContextFactory.Create(_conn);
            ctx.Pemasoks.Update(p);
            ctx.SaveChanges();
        }

        public void Delete(int id)
        {
            using var ctx = DbContextFactory.Create(_conn);
            var p = ctx.Pemasoks.Find(id);
            if (p != null)
            {
                ctx.Pemasoks.Remove(p);
                ctx.SaveChanges();
            }
        }
    }
}
