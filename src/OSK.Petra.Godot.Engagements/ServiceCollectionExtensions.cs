using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Engagements;
using OSK.Petra.Engagements.Options;
using System;

namespace OSK.Petra.Godot.Engagements;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the godot integration of the engagement system, with default options
    /// </summary>
    /// <param name="services">The container to add the engagement system to</param>
    /// <returns>The services for chaining</returns>
    public static IServiceCollection AddGodotEngagementSystem(this IServiceCollection services)
        => services.AddGodotEngagementSystem(_ => { });

    /// <summary>
    /// Adds the godot integration of the engagement system
    /// </summary>
    /// <param name="services">The container to add the engagement system to</param>
    /// <returns>The services for chaining</returns>
    public static IServiceCollection AddGodotEngagementSystem(this IServiceCollection services, Action<EngagementSystemOptions> configurator)
    {
        if (configurator is null)
        {
            throw new ArgumentNullException(nameof(configurator));
        }

        services.AddEngagementSystem(configurator);

        return services;
    }
}
