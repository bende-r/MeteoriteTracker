using System.Text.Json;

using MediatR;

using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Application.Models.Meteorites;
using MeteoriteTracker.Application.Models.Shared;
using MeteoriteTracker.Domain.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetGroupedByYear;

public class GetGroupedByYearQueryHandler : IRequestHandler<GetGroupedByYearQuery, PagedResult<GroupedByYearDto>>
{
    private readonly IMeteoriteRepository _meteoriteRepository;
    private readonly ICacheService _cache;

    public GetGroupedByYearQueryHandler(IMeteoriteRepository meteoriteRepository, ICacheService cache)
    {
        _meteoriteRepository = meteoriteRepository;
        _cache = cache;
    }

    public async Task<PagedResult<GroupedByYearDto>> Handle(GetGroupedByYearQuery request, CancellationToken cancellationToken)
    {
        string cacheKey = $"meteorites_grouped_paged_{JsonSerializer.Serialize(request)}";

        var cachedData = await _cache.GetAsync<PagedResult<GroupedByYearDto>>(cacheKey, cancellationToken);
        if (cachedData != null)
        {
            return cachedData;
        }

        var query = _meteoriteRepository.AsQueryable();

        if (request.YearFrom.HasValue) query = query.Where(m => m.Year >= request.YearFrom.Value);
        if (request.YearTo.HasValue) query = query.Where(m => m.Year <= request.YearTo.Value);
        if (!string.IsNullOrWhiteSpace(request.RecClass)) query = query.Where(m => m.RecClass == request.RecClass);

        var groupedQuery = query
            .Where(m => m.Year.HasValue)
            .GroupBy(m => m.Year.Value)
            .Select(g => new
            {
                Year = g.Key,
                Count = g.Count(),
                TotalMass = g.Sum(m => m.Mass ?? 0)
            });

        var totalCount = await groupedQuery.CountAsync(cancellationToken);

        var orderedQuery = request.SortBy?.ToLowerInvariant() switch
        {
            "count" => request.SortDescending ? groupedQuery.OrderByDescending(g => g.Count) : groupedQuery.OrderBy(g => g.Count),
            "totalmass" => request.SortDescending ? groupedQuery.OrderByDescending(g => g.TotalMass) : groupedQuery.OrderBy(g => g.TotalMass),
            _ => request.SortDescending ? groupedQuery.OrderByDescending(g => g.Year) : groupedQuery.OrderBy(g => g.Year)
        };

        var items = await orderedQuery
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(g => new GroupedByYearDto(
                g.Year,
                g.Count,
                g.TotalMass
            ))
            .ToListAsync(cancellationToken);

        var pagedResult = new PagedResult<GroupedByYearDto>(items, totalCount, request.PageNumber, request.PageSize);

        await _cache.SetAsync(cacheKey, pagedResult, TimeSpan.FromHours(1), cancellationToken);

        return pagedResult;
    }
}