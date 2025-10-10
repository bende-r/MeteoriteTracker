using MeteoriteTracker.Application.Constants;
using MeteoriteTracker.Application.Interfaces;

using Microsoft.Extensions.Logging;

namespace MeteoriteTracker.Application.Services;

public class DataSyncService : IDataSyncService
{
    private readonly IApiClient _apiClient;
    private readonly IMeteoriteMapper _mapper;
    private readonly IMeteoriteBulkRepository _bulkRepository;
    private readonly ICacheService _cacheService;
    private readonly ILogger<DataSyncService> _logger;

    public DataSyncService(
        IApiClient apiClient,
        IMeteoriteMapper mapper,
        IMeteoriteBulkRepository bulkRepository,
        ICacheService cacheService,
        ILogger<DataSyncService> logger)
    {
        _apiClient = apiClient;
        _mapper = mapper;
        _bulkRepository = bulkRepository;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task SynchronizeAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Запуск синхронизации данных о метеоритах...");
        var rawData = await _apiClient.FetchAllAsync(cancellationToken);
        if (rawData is null || !rawData.Any())
        {
            _logger.LogInformation("Нет новых данных для синхронизации.");
            return;
        }

        _logger.LogInformation("Начинается маппинг {Count} записей...", rawData.Count);
        var meteoritesToSync = _mapper.Map(rawData).ToList();
        _logger.LogInformation("Маппинг завершен. {Count} валидных записей готово к синхронизации.", meteoritesToSync.Count);

        await _bulkRepository.BulkSynchronizeAsync(meteoritesToSync, cancellationToken);

        _logger.LogInformation("Сбрасываю кэш по тегу '{Tag}'...", CacheKeys.MeteoritesTag);
        await _cacheService.InvalidateTagAsync(CacheKeys.MeteoritesTag, cancellationToken);
        _logger.LogInformation("Кэш успешно сброшен.");

        _logger.LogInformation("Синхронизация с базой данных успешно завершена.");
    }
}