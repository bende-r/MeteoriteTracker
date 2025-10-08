using MeteoriteTracker.Application.Interfaces;

using Quartz;

namespace MeteoriteTracker.DataCollector.Jobs
{
    [DisallowConcurrentExecution]
    public class MeteoriteSyncJob : IJob
    {
        private readonly IDataSyncService _dataSyncService;
        private readonly ILogger<MeteoriteSyncJob> _logger;

        public MeteoriteSyncJob(IDataSyncService dataSyncService, ILogger<MeteoriteSyncJob> logger)
        {
            _dataSyncService = dataSyncService;
            _logger = logger;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Запуск задачи синхронизации по расписанию...");
            try
            {
                await _dataSyncService.SynchronizeAsync(context.CancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Критическая ошибка во время выполнения задачи синхронизации.");
            }
        }
    }
}