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
                PropertiesToIncludeOnCompare = new List<string> { nameof(Meteorite.Id) },
                PropertiesToIncludeOnUpdate = new List<string>
                {
                    nameof(Meteorite.Name),
                    nameof(Meteorite.NameType),
                    nameof(Meteorite.RecClass),
                    nameof(Meteorite.Mass),
                    nameof(Meteorite.Fall),
                    nameof(Meteorite.Year),
                    nameof(Meteorite.Latitude),
                    nameof(Meteorite.Longitude)
                }
            };

            var existingIds = await _context.Meteorites
                .Select(m => m.Id)
                .ToListAsync(cancellationToken);

            await _context.BulkInsertOrUpdateAsync(meteorites, bulkConfig, cancellationToken: cancellationToken);

            var idsToDelete = existingIds.Except(meteorites.Select(m => m.Id)).ToList();
            if (idsToDelete.Any())
            {
                var toDelete = _context.Meteorites.Where(m => idsToDelete.Contains(m.Id));
                _context.Meteorites.RemoveRange(toDelete);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public IQueryable<Meteorite> AsQueryable()
        {
            return _context.Meteorites.AsNoTracking();
        }
    }
}