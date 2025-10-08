using System.Reflection;

using MeteoriteTracker.Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace MeteoriteTracker.Infrastructure.Persistence
{
    public class MeteoriteDbContext : DbContext
    {
        public MeteoriteDbContext(DbContextOptions<MeteoriteDbContext> options) : base(options)
        {
        }

        public DbSet<Meteorite> Meteorites => Set<Meteorite>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}