using MeteoriteTracker.Domain.Entities;

namespace MeteoriteTracker.Domain.Interfaces
{
    public interface IMeteoriteRepository : IRepository<Meteorite>
    {
        Task<IEnumerable<string>> GetExistingIdsAsync(IEnumerable<string> ids);

        IQueryable<Meteorite> AsQueryable();
    }
}