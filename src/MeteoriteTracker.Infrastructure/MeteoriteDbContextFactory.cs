using MeteoriteTracker.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MeteoriteTracker.Infrastructure
{
    public class MeteoriteDbContextFactory : IDesignTimeDbContextFactory<MeteoriteDbContext>
    {
        public MeteoriteDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(System.IO.Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<MeteoriteDbContext>();
            var connectionString = configuration.GetConnectionString("meteorites")
                                   ?? "Host=localhost;Port=5432;Database=meteorites;Username=postgres;Password=password";

            optionsBuilder.UseNpgsql(connectionString);

            return new MeteoriteDbContext(optionsBuilder.Options);
        }
    }
}