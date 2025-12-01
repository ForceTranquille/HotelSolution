using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Hotel.Infrastructure.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<HotelDbContext>
    {
        public HotelDbContext CreateDbContext(string[] args)
        {
            var basePath = Directory.GetCurrentDirectory();

            var config = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()   // Doit fonctionner après l'installation du package
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<HotelDbContext>();

            var connectionString = config.GetConnectionString("HotelDb")
                ?? "Server=(localdb)\\mssqllocaldb;Database=HotelDb;Trusted_Connection=True;";

            optionsBuilder.UseSqlServer(connectionString);

            return new HotelDbContext(optionsBuilder.Options);
        }
    }
}
