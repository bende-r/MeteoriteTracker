using MeteoriteTracker.Application.Models;

namespace MeteoriteTracker.Application.Interfaces
{
    public interface IApiClient
    {
        Task<IReadOnlyCollection<MeteoriteResponse>?> FetchAllAsync(CancellationToken cancellationToken);
    }
}