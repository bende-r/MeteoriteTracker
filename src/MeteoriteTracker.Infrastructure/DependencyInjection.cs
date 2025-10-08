using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Domain.Interfaces;
using MeteoriteTracker.Infrastructure.Persistence.Repository;

using Microsoft.Extensions.DependencyInjection;

namespace MeteoriteTracker.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IMeteoriteRepository, MeteoriteRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IMeteoriteBulkRepository, MeteoriteRepository>();
            return services;
        }
    }
}