using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;

namespace OSK.Petra.Engagements.Options;

public class ScenarioMatchupOptions
{
    #region Variables

    public ProbabilityProvider? ProbabilityProvider { get; init; }

    public Type? DefaultMatchupAnalyzerType { get; private set; }

    public CounterStrikeOptions? CounterStrikeOptions { get; init; }

    public FriendlyFireMode FriendlyFireMode { get; init; }

    #endregion

    #region Helpers

    public ScenarioMatchupOptions WithAnalyzer<TAnalyzer>()
        where TAnalyzer: IEngagementMatchupAnalyzer
    {
        DefaultMatchupAnalyzerType = typeof(TAnalyzer);

        return this;
    }

    #endregion
}
