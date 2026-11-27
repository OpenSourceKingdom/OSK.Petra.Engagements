using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using System;

namespace OSK.Petra.Engagements;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddEngagementSystem()
            => services.AddEngagementSystem(_ => { });

        public IServiceCollection AddEngagementSystem(Action<EngagementSystemOptions> configurator)
        {
            services.AddTransient<IEngagementSystem, EngagementSystem>();
            services.Configure(configurator);

            return services;
        }
    }
}
