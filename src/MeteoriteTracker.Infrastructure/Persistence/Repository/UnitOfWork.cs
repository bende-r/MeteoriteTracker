using MeteoriteTracker.Domain.Interfaces;

namespace MeteoriteTracker.Infrastructure.Persistence.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MeteoriteDbContext _context;
        public IMeteoriteRepository Meteorites { get; }

        public UnitOfWork(MeteoriteDbContext context, IMeteoriteRepository meteoriteRepository)
        {
            _context = context;
            Meteorites = meteoriteRepository;
        }

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}