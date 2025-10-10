using MediatR;

using MeteoriteTracker.Application.Models.Meteorites;
using MeteoriteTracker.Application.Models.Shared;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetGroupedByYear
{
    public record GetGroupedByYearQuery(
     int? YearFrom,
     int? YearTo,
     string? RecClass,
     string? SortBy,
     bool SortDescending,
     int PageNumber = 1,
     int PageSize = 20
 ) : IRequest<PagedResult<GroupedByYearDto>>, IBaseMeteoriteFilterQuery;
}