using MeteoriteTracker.Application;
using MeteoriteTracker.Application.Configuration;
using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.DataCollector.Configuration;
using MeteoriteTracker.Infrastructure.Http;
using MeteoriteTracker.Infrastructure.Persistence;

using Polly;

using QuartzOptions = MeteoriteTracker.DataCollector.Configuration.QuartzOptions;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddApplication();
builder.Services.AddDataCollectorServices();
builder.Services.AddInfrastructure(builder.Configuration);

builder.AddRedisDistributedCache(connectionName: "cache");

builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection(ApiOptions.SectionName));
builder.Services.Configure<QuartzOptions>(builder.Configuration.GetSection(QuartzOptions.SectionName));

builder.Services.AddHttpClient<IApiClient, ApiClient>((serviceProvider, client) =>
{
    var nasaApiOptions = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<ApiOptions>>().Value;
    client.BaseAddress = new Uri(nasaApiOptions.BaseUrl);
})
.AddTransientHttpErrorPolicy(policyBuilder =>
    policyBuilder.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)))
);

builder.Services.AddConfiguredQuartz(builder.Configuration);

builder.Services.AddHostedService<DatabaseInitializer>();

var host = builder.Build();
host.Run();