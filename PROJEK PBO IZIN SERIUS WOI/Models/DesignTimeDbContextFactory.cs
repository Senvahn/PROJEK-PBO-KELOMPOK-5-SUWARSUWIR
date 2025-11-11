using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SuwarSuwirProduksi.Models
{
    /// <summary>
    /// Factory ini dipakai EF Core saat Add-Migration atau Update-Database,
    /// supaya tahu cara membuat AppDbContext.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        // Ganti connection string di sini sesuai konfigurasi PostgreSQL kamu
        private const string DESIGN_TIME_CONNECTION =
            "Host=localhost;Port=5432;Username=postgres;Password=postgresql;Database=suwarsuwirdb";

        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseNpgsql(DESIGN_TIME_CONNECTION);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
