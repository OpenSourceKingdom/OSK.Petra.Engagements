using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using System;

namespace OSK.Petra.Engagements;

/// <summary>
/// Registers the engagement system with dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers <see cref="IEngagementSystem"/> with default options.
        /// </summary>
        /// <remarks>
        /// 💡Notes:
        /// <list type="bullet">
        /// <item>
        /// The default <see cref="Analyzers.Standard.StandardMatchupAnalyzer"/> needs an <see cref="IDamageEvaluator"/>,
        /// which you must register yourself.
        /// </item>
        /// </list>
        /// </remarks>
        /// <returns>The same service collection, for chaining.</returns>
        public IServiceCollection AddEngagementSystem()
            => services.AddEngagementSystem(_ => { });

        /// <summary>
        /// Registers <see cref="IEngagementSystem"/> as a transient service and configures its options.
        /// </summary>
        /// <remarks>
        /// 💡Notes:
        /// <list type="bullet">
        /// <item>Analyzers are created through the service provider, so any constructor dependency they need must also be registered.</item>
        /// <item>The default <see cref="Analyzers.Standard.StandardMatchupAnalyzer"/> needs an <see cref="IDamageEvaluator"/>.</item>
        /// </list>
        /// </remarks>
        /// <param name="configurator">Configures the system options, such as the default analyzer.</param>
        /// <returns>The same service collection, for chaining.</returns>
        public IServiceCollection AddEngagementSystem(Action<EngagementSystemOptions> configurator)
        {
            services.AddTransient<IEngagementSystem, EngagementSystem>();
            services.Configure(configurator);

            return services;
        }
    }
}
