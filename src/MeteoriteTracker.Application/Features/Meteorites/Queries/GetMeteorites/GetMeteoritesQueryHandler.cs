using System.Linq.Expressions;
using System.Text.Json;

using MediatR;

using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Application.Models.Meteorites;
using MeteoriteTracker.Domain.Entities;
using MeteoriteTracker.Domain.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetMeteorites;

public class GetMeteoritesQueryHandler : IRequestHandler<GetMeteoritesQuery, IEnumerable<MeteoriteDto>>
{
    private readonly IMeteoriteRepository _meteoriteRepository;
    private readonly ICacheService _cache;

    public GetMeteoritesQueryHandler(IMeteoriteRepository meteoriteRepository, ICacheService cache)
    {
        _meteoriteRepository = meteoriteRepository;
        _cache = cache;
    }

    public async Task<IEnumerable<MeteoriteDto>> Handle(GetMeteoritesQuery request, CancellationToken cancellationToken)
    {
        string cacheKey = $"meteorites_list_{JsonSerializer.Serialize(request)}";

        var cachedData = await _cache.GetAsync<IEnumerable<MeteoriteDto>>(cacheKey, cancellationToken);
        if (cachedData != null)
        {
            return cachedData;
        }

        var query = _meteoriteRepository.AsQueryable();

        query = query.ApplyCommonFilters(request);

        if (!string.IsNullOrWhiteSpace(request.NameContains)) query = query.Where(m => EF.Functions.ILike(m.Name, $"%{request.NameContains}%"));

        var (sortExpression, isDescending) = GetSortExpression(request.SortBy, request.SortDescending);
        query = isDescending ? query.OrderByDescending(sortExpression) : query.OrderBy(sortExpression);

        var meteorites = await query
            .Select(m => new MeteoriteDto(
                m.Id,
                m.Name,
                m.NameType.ToString(),
                m.RecClass,
                m.Mass,
                m.Fall.ToString(),
                m.Year,
                m.Geolocation.Latitude,
                m.Geolocation.Longitude
            ))
            .ToListAsync(cancellationToken);

        await _cache.SetAsync(cacheKey, meteorites, TimeSpan.FromHours(1), cancellationToken);

        return meteorites;
    }

    private static (Expression<Func<Meteorite, object>> sortExpression, bool isDescending) GetSortExpression(string? sortBy, bool sortDescending)
    {
        Expression<Func<Meteorite, object>> keySelector = sortBy?.ToLowerInvariant() switch
        {
            "year" => m => m.Year ?? 0,
            "mass" => m => m.Mass ?? 0,
            "name" => m => m.Name,
            _ => m => m.Id
        };

        return (keySelector, sortDescending);
    }
}