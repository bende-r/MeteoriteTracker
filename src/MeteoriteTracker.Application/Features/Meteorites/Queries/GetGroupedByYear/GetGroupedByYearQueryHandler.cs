using System.Text.Json;

using MediatR;

using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Application.Models.Meteorites;
using MeteoriteTracker.Domain.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetGroupedByYear;

public class GetGroupedByYearQueryHandler : IRequestHandler<GetGroupedByYearQuery, IEnumerable<GroupedByYearDto>>
{
    private readonly IMeteoriteRepository _meteoriteRepository;
    private readonly ICacheService _cache;

    public GetGroupedByYearQueryHandler(IMeteoriteRepository meteoriteRepository, ICacheService cache)
    {
        _meteoriteRepository = meteoriteRepository;
        _cache = cache;
    }

    public async Task<IEnumerable<GroupedByYearDto>> Handle(GetGroupedByYearQuery request, CancellationToken cancellationToken)
    {
        string cacheKey = $"meteorites_grouped_{JsonSerializer.Serialize(request)}";

        var cachedData = await _cache.GetAsync<IEnumerable<GroupedByYearDto>>(cacheKey, cancellationToken);
        if (cachedData != null)
        {
            return cachedData;
        }

        var query = _meteoriteRepository.AsQueryable();

        query = query.ApplyCommonFilters(request);

        var result = await query
            .Where(m => m.Year.HasValue).GroupBy(m => m.Year.Value).Select(g => new GroupedByYearDto(g.Key, g.Count(), g.Sum(m => m.Mass ?? 0)))
            .OrderBy(dto => dto.Year).ToListAsync(cancellationToken);

        await _cache.SetAsync(cacheKey, result, TimeSpan.FromHours(1), cancellationToken);

        return result;
    }
}