using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The result of <see cref="Ports.IEngagementSystem.PredictEngagement"/>: the expected outcome of a scenario averaged over several samples.
/// </summary>
public class EngagementPrediction
{
    #region Variables

    /// <summary>
    /// The average favor score across all matchup predictions.
    /// </summary>
    public required EngagementFavor Favor { get; init; }

    /// <summary>
    /// One prediction per distinct initiator and target pair.
    /// </summary>
    public IReadOnlyCollection<MatchupPrediction> Predictions { get; init; } = [];

    #endregion
}
