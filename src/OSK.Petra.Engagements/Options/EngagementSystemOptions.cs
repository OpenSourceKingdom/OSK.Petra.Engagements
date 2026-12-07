using OSK.Petra.Engagements.Ports;
using System;

namespace OSK.Petra.Engagements.Options;

/// <summary>
/// Application-wide settings for the engagement system, set when registering it.
/// </summary>
public class EngagementSystemOptions
{
    #region Variables

    /// <summary>
    /// The analyzer used when neither the matchup nor the scenario options choose one.
    /// When this is also <see langword="null"/>, <see cref="Analyzers.Standard.StandardMatchupAnalyzer"/> is used.
    /// </summary>
    public Type? DefaultMatchupAnalyzerType { get; private set; }

    #endregion

    #region Api

    /// <summary>
    /// Sets the analyzer used when neither the matchup nor the scenario options choose one.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The analyzer is created through the service provider, so its dependencies must be registered.</item>
    /// </list>
    /// </remarks>
    /// <typeparam name="TAnalyzer">The analyzer to use.</typeparam>
    public void WithDefaultAnalyzer<TAnalyzer>()
        where TAnalyzer: IEngagementMatchupAnalyzer
    {
        DefaultMatchupAnalyzerType = typeof(TAnalyzer);
    }

    #endregion
}
