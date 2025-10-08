using MeteoriteTracker.Application.Models;
using MeteoriteTracker.Domain.Entities;

namespace MeteoriteTracker.Application.Interfaces
{
    public interface IMeteoriteMapper
    {
        IEnumerable<Meteorite> Map(IEnumerable<MeteoriteResponse> source);
    }
}