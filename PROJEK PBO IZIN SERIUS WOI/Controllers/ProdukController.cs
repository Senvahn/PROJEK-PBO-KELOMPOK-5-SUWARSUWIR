using System.Collections.Generic;
using System.Linq;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Controllers
{
    public class ProdukController : IProdukController
    {
        private readonly string _conn;

        public ProdukController(string connectionString)
        {
            _conn = connectionString;
        }

        public IEnumerable<Produk> GetAll()
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.Produks.OrderBy(p => p.Id).ToList();
        }

        public Produk GetById(int id)
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.Produks.Find(id);
        }

        public void Create(Produk p)
        {
            using var ctx = DbContextFactory.Create(_conn);
            ctx.Produks.Add(p);
            ctx.SaveChanges();
        }

        public void Update(Produk p)
        {
            using var ctx = DbContextFactory.Create(_conn);
            ctx.Produks.Update(p);
            ctx.SaveChanges();
        }

        public void Delete(int id)
        {
            using var ctx = DbContextFactory.Create(_conn);
            var p = ctx.Produks.Find(id);
            if (p != null)
            {
                ctx.Produks.Remove(p);
                ctx.SaveChanges();
            }
        }

        public void AddResepItem(ResepItem item)
        {
            using var ctx = DbContextFactory.Create(_conn);
            ctx.ResepItems.Add(item);
            ctx.SaveChanges();
        }

        public void RemoveResepItem(int produkId, int bahanId)
        {
            using var ctx = DbContextFactory.Create(_conn);
            var r = ctx.ResepItems.Find(produkId, bahanId);
            if (r != null)
            {
                ctx.ResepItems.Remove(r);
                ctx.SaveChanges();
            }
        }

        public IEnumerable<ResepItem> GetResepByProduk(int produkId)
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.ResepItems
                .Where(r => r.ProdukId == produkId)
                .ToList();
        }
    }
}
