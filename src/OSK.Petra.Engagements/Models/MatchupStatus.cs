namespace OSK.Petra.Engagements.Models;

public enum MatchupStatus
{
    /// <summary>
    /// Valid normally. Strikes and damage values are populated.
    /// </summary>
    Valid,

    /// <summary>
    /// Not resolved: the matchup was malformed (null participant, missing source).
    /// </summary>
    InvalidMatchup,

    /// <summary>
    /// Not resolved: a rule forbade it (friendly fire, same-side).
    /// </summary>
    Prohibited,

    /// <summary>
    /// Not resolved: the target was beyond the source's effective range.
    /// </summary>
    OutOfRange,

    /// <summary>
    /// Not resolved: a runner or modifier cancelled it.
    /// </summary>
    Cancelled
}
