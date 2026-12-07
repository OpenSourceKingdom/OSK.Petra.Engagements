namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The points in a matchup where modifiers roll.
/// </summary>
public enum EngagementPhase
{
    /// <summary>
    /// Once, before the first strike of the matchup.
    /// </summary>
    Start,

    /// <summary>
    /// Before each strike.
    /// </summary>
    PreStrike,

    /// <summary>
    /// During each strike, once the damage is known. This is the only phase that checks <see cref="EngagementModifierRollCondition"/> events.
    /// </summary>
    Strike,

    /// <summary>
    /// After each strike. Modifiers activated here count for the matchup but are not listed on the strike's assessment.
    /// </summary>
    PostStrike,

    /// <summary>
    /// Once, after the last strike of the matchup.
    /// </summary>
    End
}
