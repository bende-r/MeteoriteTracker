using MeteoriteTracker.DataCollector;
using MeteoriteTracker.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddDbContext<MeteoriteDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("MeteoritesDb"));
});

var host = builder.Build();
host.Run();
