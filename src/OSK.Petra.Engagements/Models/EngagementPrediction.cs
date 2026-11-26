using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class EngagementPrediction
{
    #region Variables

    public required EngagementFavor Favor { get; init; }

    public IReadOnlyCollection<MatchupPrediction> Predictions { get; init; } = [];

    #endregion
}
