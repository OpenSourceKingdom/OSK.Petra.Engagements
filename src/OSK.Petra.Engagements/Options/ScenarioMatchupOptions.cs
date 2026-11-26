using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.Ports;
using System;

namespace OSK.Petra.Engagements.Options;

public class ScenarioMatchupOptions
{
    #region Variables

    public ProbabilityProvider? RandomMode { get; init; }

    public Type? DefaultMatchupAnalyzerType { get; private set; }

    public CounterStrikeOptions? CounterStrikeOptions { get; init; }

    public FriendlyFireMode FriendlyFireMode { get; init; }

    #endregion

    #region Helpers

    public void WithAnalyzer<TAnalyzer>()
        where TAnalyzer: IEngagementMatchupAnalyzer
    {
        DefaultMatchupAnalyzerType = typeof(TAnalyzer);
    }

    #endregion
}
