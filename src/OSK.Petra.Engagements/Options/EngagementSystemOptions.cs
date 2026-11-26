using OSK.Petra.Engagements.Ports;
using System;

namespace OSK.Petra.Engagements.Options;

public class EngagementSystemOptions
{
    #region Variables

    public Type? DefaultMatchupAnalyzerType { get; private set; }

    #endregion

    #region Api

    public void WithDefaultAnalyzer<TAnalyzer>()
        where TAnalyzer: IEngagementMatchupAnalyzer
    {
        DefaultMatchupAnalyzerType = typeof(TAnalyzer);
    }

    #endregion
}
