using MediatR;

using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Application.Models.Meteorites;
using MeteoriteTracker.Domain.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetFilterMetadata
{
    public class GetFilterMetadataQueryHandler : IRequestHandler<GetFilterMetadataQuery, FilterMetadataDto>
    {
        private readonly IMeteoriteRepository _meteoriteRepository;
        private readonly ICacheService _cache;

        public GetFilterMetadataQueryHandler(IMeteoriteRepository meteoriteRepository, ICacheService cache)
        {
            _meteoriteRepository = meteoriteRepository;
            _cache = cache;
        }

        public async Task<FilterMetadataDto> Handle(GetFilterMetadataQuery request, CancellationToken cancellationToken)
        {
            const string cacheKey = "meteorites_filter_metadata";

            var cachedData = await _cache.GetAsync<FilterMetadataDto>(cacheKey, cancellationToken);
            if (cachedData != null)
            {
                return cachedData;
            }

            var query = _meteoriteRepository.AsQueryable();

            var minYear = await query.Where(m => m.Year.HasValue).MinAsync(m => m.Year.Value, cancellationToken);
            var maxYear = await query.Where(m => m.Year.HasValue).MaxAsync(m => m.Year.Value, cancellationToken);
            var recClasses = await query.Select(m => m.RecClass).Distinct().OrderBy(c => c).ToListAsync(cancellationToken);

            var result = new FilterMetadataDto(
                MinYear: minYear,
                MaxYear: maxYear,
                RecClasses: recClasses
            );

            await _cache.SetAsync(cacheKey, result, TimeSpan.FromDays(1), cancellationToken);

            return result;
        }
    }
}