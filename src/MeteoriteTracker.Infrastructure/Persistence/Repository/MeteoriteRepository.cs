using EFCore.BulkExtensions;

using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Domain.Entities;
using MeteoriteTracker.Domain.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace MeteoriteTracker.Infrastructure.Persistence.Repository
{
    public class MeteoriteRepository : GenericRepository<Meteorite>, IMeteoriteRepository, IMeteoriteBulkRepository
    {
        public MeteoriteRepository(MeteoriteDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<string>> GetExistingIdsAsync(IEnumerable<string> ids)
        {
            return await _context.Meteorites
                .Where(m => ids.Contains(m.Id.ToString()))
                .Select(m => m.Id.ToString())
                .ToListAsync();
        }

        public async Task BulkSynchronizeAsync(IList<Meteorite> meteorites, CancellationToken cancellationToken)
        {
            var bulkConfig = new BulkConfig
            {
                PropertiesToIncludeOnCompare = [nameof(Meteorite.Id)],
                PropertiesToIncludeOnUpdate =
                [
                    nameof(Meteorite.Name),
                nameof(Meteorite.NameType),
                nameof(Meteorite.RecClass),
                nameof(Meteorite.Mass),
                nameof(Meteorite.Fall),
                nameof(Meteorite.Year),
                nameof(Meteorite.Geolocation)
                ]
            };

            await _context.BulkInsertOrUpdateOrDeleteAsync(meteorites, bulkConfig, cancellationToken: cancellationToken);
        }

        public IQueryable<Meteorite> AsQueryable()
        {
            return _context.Meteorites.AsNoTracking();
        }
    }
}