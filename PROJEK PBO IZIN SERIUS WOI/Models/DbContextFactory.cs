using Microsoft.EntityFrameworkCore;

namespace SuwarSuwirProduksi.Models
{
    // Factory sederhana untuk membuat DbContext
    public static class DbContextFactory
    {
        // contoh penggunaan: var ctx = DbContextFactory.Create(connectionString);
        public static AppDbContext Create(string connectionString)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseNpgsql(connectionString);
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
