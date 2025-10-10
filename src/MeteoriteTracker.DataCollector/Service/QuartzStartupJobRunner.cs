using MeteoriteTracker.DataCollector.Jobs;

using Quartz;

namespace MeteoriteTracker.DataCollector.Service
{
    public class QuartzStartupJobRunner : IHostedService
    {
        private readonly ISchedulerFactory _schedulerFactory;

        public QuartzStartupJobRunner(ISchedulerFactory schedulerFactory)
        {
            _schedulerFactory = schedulerFactory;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
            var jobKey = new JobKey(nameof(MeteoriteSyncJob));

            if (!await scheduler.CheckExists(jobKey, cancellationToken))
            {
                var job = JobBuilder.Create<MeteoriteSyncJob>()
                                    .WithIdentity(jobKey)
                                    .Build();

                var trigger = TriggerBuilder.Create()
                                            .StartNow()
                                            .Build();

                await scheduler.ScheduleJob(job, trigger, cancellationToken);
            }
            else
            {
                await scheduler.TriggerJob(jobKey, cancellationToken);
            }

            Console.WriteLine($"[Quartz] {nameof(MeteoriteSyncJob)} triggered on startup.");
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}