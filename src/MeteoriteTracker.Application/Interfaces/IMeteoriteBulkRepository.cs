using MeteoriteTracker.Domain.Entities;

namespace MeteoriteTracker.Application.Interfaces
{
    public interface IMeteoriteBulkRepository
    {
        Task BulkSynchronizeAsync(IList<Meteorite> meteorites, CancellationToken cancellationToken);
    }
}