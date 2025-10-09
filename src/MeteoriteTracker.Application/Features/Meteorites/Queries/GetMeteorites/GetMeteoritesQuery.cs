using MediatR;

using MeteoriteTracker.Application.Models.Meteorites;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetMeteorites
{
    public record GetMeteoritesQuery(
     int? YearFrom,
     int? YearTo,
     string? RecClass,
     string? NameContains,
     string? SortBy,
     bool SortDescending
 ) : IRequest<IEnumerable<MeteoriteDto>>, IBaseMeteoriteFilterQuery;
}