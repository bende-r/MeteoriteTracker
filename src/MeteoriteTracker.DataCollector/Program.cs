using MeteoriteTracker.Application;
using MeteoriteTracker.Application.Configuration;
using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.DataCollector.Jobs;
using MeteoriteTracker.Infrastructure;
using MeteoriteTracker.Infrastructure.Http;
using MeteoriteTracker.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using Polly;

using Quartz;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure();

builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection(ApiOptions.SectionName));
builder.Services.Configure<MeteoriteTracker.DataCollector.Configuration.QuartzOptions>(builder.Configuration.GetSection(MeteoriteTracker.DataCollector.Configuration.QuartzOptions.SectionName));

builder.Services.AddHttpClient<IApiClient, ApiClient>((serviceProvider, client) =>
{
    var apiOptions = serviceProvider.GetRequiredService<IOptions<ApiOptions>>().Value;
    client.BaseAddress = new Uri(apiOptions.BaseUrl);
})
        .AddTransientHttpErrorPolicy(policyBuilder =>
            policyBuilder.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)))
        );

builder.Services.AddDbContext<MeteoriteDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("MeteoritesDb"));
});

builder.Services.AddQuartz(q =>
{
    var quartzOptions = builder.Configuration.GetSection(MeteoriteTracker.DataCollector.Configuration.QuartzOptions.SectionName).Get<MeteoriteTracker.DataCollector.Configuration.QuartzOptions>();

    if (string.IsNullOrWhiteSpace(quartzOptions?.MeteoriteSyncJobCronSchedule))
    {
        throw new InvalidOperationException("Cron-выражение для задачи синхронизации не найдено в конфигурации.");
    }

    var jobKey = new JobKey(nameof(MeteoriteSyncJob));
    q.AddJob<MeteoriteSyncJob>(opts => opts.WithIdentity(jobKey));

    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity($"{nameof(MeteoriteSyncJob)}-trigger")
                .WithCronSchedule(quartzOptions.MeteoriteSyncJobCronSchedule)
        .StartNow()
    );
});

builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var host = builder.Build();
host.Run();