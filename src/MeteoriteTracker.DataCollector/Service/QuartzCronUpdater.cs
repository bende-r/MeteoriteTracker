using MeteoriteTracker.DataCollector.Jobs;

using Microsoft.Extensions.Options;

using Quartz;

using QuartzOptions = MeteoriteTracker.DataCollector.Configuration.QuartzOptions;

namespace MeteoriteTracker.DataCollector.Service
{
    public class QuartzCronUpdater : IHostedService
    {
        private readonly ISchedulerFactory _schedulerFactory;
        private readonly IOptionsMonitor<QuartzOptions> _quartzOptionsMonitor;

        public QuartzCronUpdater(ISchedulerFactory schedulerFactory, IOptionsMonitor<QuartzOptions> quartzOptionsMonitor)
        {
            _schedulerFactory = schedulerFactory;
            _quartzOptionsMonitor = quartzOptionsMonitor;

            _quartzOptionsMonitor.OnChange(async options =>
            {
                await UpdateTriggerAsync(options.MeteoriteSyncJobCronSchedule);
            });
        }

        public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        private async Task UpdateTriggerAsync(string newCron)
        {
            var scheduler = await _schedulerFactory.GetScheduler();
            var jobKey = new JobKey(nameof(MeteoriteSyncJob));
            var triggerKey = new TriggerKey($"{nameof(MeteoriteSyncJob)}-trigger");

            var oldTrigger = await scheduler.GetTrigger(triggerKey);
            if (oldTrigger == null) return;

            var newTrigger = oldTrigger.GetTriggerBuilder()
                                       .WithCronSchedule(newCron)
                                       .Build();

            var nextFireTime = newTrigger.GetNextFireTimeUtc()?.LocalDateTime;
            await scheduler.RescheduleJob(triggerKey, newTrigger);

            Console.WriteLine($"[Quartz] Cron schedule updated to: {newCron}, next run at: {nextFireTime}");
        }
    }
}