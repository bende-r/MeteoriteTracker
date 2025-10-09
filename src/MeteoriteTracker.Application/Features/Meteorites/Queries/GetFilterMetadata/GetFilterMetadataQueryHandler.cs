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

            var minYearTask = query.Where(m => m.Year.HasValue).MinAsync(m => m.Year.Value, cancellationToken);
            var maxYearTask = query.Where(m => m.Year.HasValue).MaxAsync(m => m.Year.Value, cancellationToken);
            var recClassesTask = query.Select(m => m.RecClass).Distinct().OrderBy(c => c).ToListAsync(cancellationToken);

            await Task.WhenAll(minYearTask, maxYearTask, recClassesTask);

            var result = new FilterMetadataDto(
                MinYear: await minYearTask,
                MaxYear: await maxYearTask,
                RecClasses: await recClassesTask
            );

            await _cache.SetAsync(cacheKey, result, TimeSpan.FromDays(1), cancellationToken);

            return result;
        }
    }
}