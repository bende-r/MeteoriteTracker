using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Domain.Interfaces;
using MeteoriteTracker.Infrastructure.Caching;
using MeteoriteTracker.Infrastructure.Persistence;
using MeteoriteTracker.Infrastructure.Persistence.Repository;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using StackExchange.Redis;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IMeteoriteRepository, MeteoriteRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IMeteoriteBulkRepository, MeteoriteRepository>();

        var pgConn = configuration.GetConnectionString("meteorites")
              ?? Environment.GetEnvironmentVariable("ConnectionStrings__meteorites");

        if (string.IsNullOrWhiteSpace(pgConn))
            throw new InvalidOperationException("Connection string 'meteorites' не найден.");

        services.AddDbContext<MeteoriteDbContext>(options =>
     options.UseNpgsql(pgConn,
         npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(
             maxRetryCount: 5,
             maxRetryDelay: TimeSpan.FromSeconds(5),
             errorCodesToAdd: null
         )
     )
 );

        var redisConn = configuration.GetConnectionString("cache")
                      ?? Environment.GetEnvironmentVariable("ConnectionStrings__cache");

        if (string.IsNullOrWhiteSpace(redisConn))
            throw new InvalidOperationException("Connection string 'cache' не найден.");

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConn));
        services.AddSingleton<ICacheService, RedisCacheService>();

        return services;
    }
}