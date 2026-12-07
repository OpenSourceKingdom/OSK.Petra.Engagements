using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;

namespace OSK.Petra.Engagements.Options;

/// <summary>
/// Rules applied to every matchup in a scenario run.
/// </summary>
public class ScenarioMatchupOptions
{
    #region Variables

    /// <summary>
    /// The source of randomness for the run. When <see langword="null"/>, a new randomly seeded generator is used, so results differ between calls.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Use <see cref="ProbabilityProvider.MostLikely"/> or a seeded generator for repeatable results.</item>
    /// </list>
    /// </remarks>
    public ProbabilityProvider? ProbabilityProvider { get; init; }

    /// <summary>
    /// The analyzer for matchups that don't choose their own. When <see langword="null"/>, the system-wide default from
    /// <see cref="EngagementSystemOptions.DefaultMatchupAnalyzerType"/> is used.
    /// </summary>
    public Type? DefaultMatchupAnalyzerType { get; private set; }

    /// <summary>
    /// The counter-strike settings. When <see langword="null"/>, counter strikes never happen.
    /// </summary>
    public CounterStrikeOptions? CounterStrikeOptions { get; init; }

    /// <summary>
    /// Which allied matchups are allowed. Defaults to <see cref="FriendlyFireMode.Disallowed"/>.
    /// </summary>
    public FriendlyFireMode FriendlyFireMode { get; init; }

    #endregion

    #region Helpers

    /// <summary>
    /// Sets the analyzer for matchups that don't choose their own.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The analyzer is created through the service provider, so its dependencies must be registered.</item>
    /// </list>
    /// </remarks>
    /// <typeparam name="TAnalyzer">The analyzer to use.</typeparam>
    /// <returns>This instance, for chaining.</returns>
    public ScenarioMatchupOptions WithAnalyzer<TAnalyzer>()
        where TAnalyzer: IEngagementMatchupAnalyzer
    {
        DefaultMatchupAnalyzerType = typeof(TAnalyzer);

        return this;
    }

    #endregion
}
