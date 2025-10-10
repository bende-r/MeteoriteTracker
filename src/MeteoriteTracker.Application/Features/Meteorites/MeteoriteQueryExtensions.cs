using MeteoriteTracker.Domain.Entities;

namespace MeteoriteTracker.Application.Features.Meteorites
{
    public static class MeteoriteQueryExtensions
    {
        public static IQueryable<Meteorite> ApplyCommonFilters(this IQueryable<Meteorite> query, IBaseMeteoriteFilterQuery request)
        {
            if (request.YearFrom.HasValue)
            {
                query = query.Where(m => m.Year >= request.YearFrom.Value);
            }
            if (request.YearTo.HasValue)
            {
                query = query.Where(m => m.Year <= request.YearTo.Value);
            }
            if (!string.IsNullOrWhiteSpace(request.RecClass))
            {
                query = query.Where(m => m.RecClass == request.RecClass);
            }
            return query;
        }
    }
}