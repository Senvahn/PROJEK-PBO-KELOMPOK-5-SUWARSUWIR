using System;
using System.Collections.Generic;
using System.Linq;
using SuwarSuwirProduksi.Models;

namespace SuwarSuwirProduksi.Controllers
{
    public class BahanController : IBahanController
    {
        private readonly string _conn;

        public BahanController(string connectionString)
        {
            _conn = connectionString;
        }

        public IEnumerable<BahanBaku> GetAll()
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.Bahans.OrderBy(b => b.Id).ToList();
        }

        public BahanBaku GetById(int id)
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.Bahans.Find(id);
        }

        public void Create(BahanBaku bahan)
        {
            using var ctx = DbContextFactory.Create(_conn);
            ctx.Bahans.Add(bahan);
            ctx.SaveChanges();
        }

        public void Update(BahanBaku bahan)
        {
            using var ctx = DbContextFactory.Create(_conn);
            ctx.Bahans.Update(bahan);
            ctx.SaveChanges();
        }

        public void Delete(int id)
        {
            using var ctx = DbContextFactory.Create(_conn);
            var b = ctx.Bahans.Find(id);
            if (b != null)
            {
                ctx.Bahans.Remove(b);
                ctx.SaveChanges();
            }
        }

        public IEnumerable<BahanBaku> GetLowStock()
        {
            using var ctx = DbContextFactory.Create(_conn);
            return ctx.Bahans.Where(b => b.Stok < b.MinimumStock).ToList();
        }
    }
}
