namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Which side a matchup or engagement favors.
/// </summary>
public class EngagementFavor
{
    /// <summary>
    /// A score from -1 to 1. Positive values favor the initiator, negative values favor the target, and 0 is even.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>
    /// Each strike scores from -2 (<see cref="StrikeClassification.Mitigated"/>) to 2 (<see cref="StrikeClassification.OverMatch"/>), counted against
    /// the striker when the target strikes back. The total is divided by the largest possible total.
    /// </item>
    /// </list>
    /// </remarks>
    public float Score { get; init; }

    /// <summary>
    /// <see cref="Score"/> grouped into a readable band.
    /// </summary>
    public EngagementProbability Probability { get; init; }
}
