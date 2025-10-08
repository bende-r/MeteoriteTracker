namespace MeteoriteTracker.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IMeteoriteRepository Meteorites { get; }
        Task<int> CompleteAsync();
    }
}
