namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Whether a matchup could be resolved, and if not, why.
/// </summary>
public enum MatchupStatus
{
    /// <summary>
    /// The matchup was resolved. Strikes and damage values are filled in.
    /// </summary>
    Valid,

    /// <summary>
    /// Not resolved: the matchup was malformed, for example the initiator has no damage sources.
    /// </summary>
    InvalidMatchup,

    /// <summary>
    /// Not resolved: a rule forbade it, such as friendly fire. See <see cref="FriendlyFireMode"/>.
    /// </summary>
    Prohibited,

    /// <summary>
    /// Not resolved: none of the initiator's damage sources can strike at the matchup distance, whether it's too far or too close.
    /// </summary>
    OutOfRange,

    /// <summary>
    /// Not resolved: something cancelled it. The built-in analyzers never return this, so it's available for custom analyzers.
    /// </summary>
    Cancelled
}
