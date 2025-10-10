using MediatR;

using MeteoriteTracker.Application.Models.Meteorites;
using MeteoriteTracker.Application.Models.Shared;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetMeteorites
{
    public record GetMeteoritesQuery(
     int? YearFrom,
     int? YearTo,
     string? RecClass,
     string? NameContains,
     string? SortBy,
     bool SortDescending,
     int PageNumber = 1,
     int PageSize = 20
 ) : IRequest<PagedResult<MeteoriteDto>>, IBaseMeteoriteFilterQuery;
}