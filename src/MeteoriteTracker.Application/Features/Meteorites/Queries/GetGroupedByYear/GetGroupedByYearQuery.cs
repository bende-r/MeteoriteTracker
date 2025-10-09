using MediatR;

using MeteoriteTracker.Application.Models.Meteorites;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetGroupedByYear
{
    public record GetGroupedByYearQuery(
        int? YearFrom,
        int? YearTo,
        string? RecClass
    ) : IRequest<IEnumerable<GroupedByYearDto>>, IBaseMeteoriteFilterQuery;
}