namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A readable band for an <see cref="EngagementFavor.Score"/>.
/// </summary>
public enum EngagementProbability
{
    /// <summary>
    /// Score of -0.75 or lower.
    /// </summary>
    TargetOverMatch,

    /// <summary>
    /// Score above -0.75 and up to -0.40.
    /// </summary>
    FavorsTarget,

    /// <summary>
    /// Score above -0.40 and below -0.10.
    /// </summary>
    LeansTarget,

    /// <summary>
    /// Score from -0.10 to 0.10. Also used for matchups that could not be resolved.
    /// </summary>
    Neutral,

    /// <summary>
    /// Score above 0.10 and below 0.40.
    /// </summary>
    LeansInitiator,

    /// <summary>
    /// Score from 0.40 up to, but not including, 0.75.
    /// </summary>
    FavorsInitiator,

    /// <summary>
    /// Score of 0.75 or higher.
    /// </summary>
    InitiatorOverMatch
}
