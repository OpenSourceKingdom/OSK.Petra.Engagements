namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Who a modifier affects, relative to the entity that holds it.
/// </summary>
public enum EngagementModifierScope
{
    /// <summary>
    /// Affects only the participant, damage source, or mitigator that holds it.
    /// </summary>
    Entity,

    /// <summary>
    /// Affects the participant that holds it, in any matchup.
    /// </summary>
    Participant,

    /// <summary>
    /// Affects every participant with the same owner as the holder.
    /// </summary>
    Owner,

    /// <summary>
    /// Affects every participant on the holder's team. A participant with no team is treated as a team of its owner's participants.
    /// </summary>
    Team,

    /// <summary>
    /// Affects whoever the holder is matched against.
    /// </summary>
    Adversary,

    /// <summary>
    /// Affects every participant matched against the holder's team.
    /// </summary>
    Enemy,

    /// <summary>
    /// Affects both sides of every matchup the holder is in.
    /// </summary>
    Matchup,

    /// <summary>
    /// Affects every participant in the scenario.
    /// </summary>
    Global
}
