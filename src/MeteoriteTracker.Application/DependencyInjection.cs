using System.Reflection;

using MeteoriteTracker.Application.Interfaces;
using MeteoriteTracker.Application.Mapping;
using MeteoriteTracker.Application.Services;
using MeteoriteTracker.Application.Utils;

using Microsoft.Extensions.DependencyInjection;

namespace MeteoriteTracker.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddScoped<IEnumParserUtility, EnumParserUtility>();
            services.AddScoped<IMeteoriteMapper, MeteoriteMapper>();

            services.AddScoped<IDataSyncService, DataSyncService>();

            return services;
        }
    }
}