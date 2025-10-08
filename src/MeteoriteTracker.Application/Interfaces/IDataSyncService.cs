namespace MeteoriteTracker.Application.Interfaces
{
    public interface IDataSyncService
    {
        Task SynchronizeAsync(CancellationToken cancellationToken);
    }
}