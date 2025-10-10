using MeteoriteTracker.DataCollector.Jobs;
using MeteoriteTracker.DataCollector.Service;

using Quartz;

namespace MeteoriteTracker.DataCollector.Configuration
{
    public static class QuartzExtensions
    {
        public static IServiceCollection AddConfiguredQuartz(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddQuartz(q =>
            {
                q.UseMicrosoftDependencyInjectionJobFactory();

                var jobKey = new JobKey(nameof(MeteoriteSyncJob));
                q.AddJob<MeteoriteSyncJob>(opts => opts.WithIdentity(jobKey));

                var quartzOptions = configuration.GetSection(QuartzOptions.SectionName).Get<QuartzOptions>();
                if (string.IsNullOrWhiteSpace(quartzOptions?.MeteoriteSyncJobCronSchedule))
                    throw new InvalidOperationException("Cron-выражение для задачи синхронизации не найдено в конфигурации.");

                q.AddTrigger(opts => opts
                    .ForJob(jobKey)
                    .WithIdentity($"{nameof(MeteoriteSyncJob)}-trigger")
                    .WithCronSchedule(quartzOptions.MeteoriteSyncJobCronSchedule)
                );
            });

            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

            services.AddSingleton<IHostedService, QuartzCronUpdater>();

            services.AddHostedService<QuartzStartupJobRunner>();

            return services;
        }
    }
}