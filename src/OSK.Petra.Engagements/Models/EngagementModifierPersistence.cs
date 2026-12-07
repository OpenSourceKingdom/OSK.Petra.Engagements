namespace OSK.Petra.Engagements.Models;

/// <summary>
/// How long a modifier stays active once it has activated.
/// </summary>
public enum EngagementModifierPersistence
{
    /// <summary>
    /// The modifier is only active for its current roll window. See <see cref="ModifierRollFrequency"/>.
    /// </summary>
    None,

    /// <summary>
    /// The modifier stays active until the end of the current matchup.
    /// </summary>
    Matchup,

    /// <summary>
    /// The modifier stays active for the rest of the engagement.
    /// </summary>
    Engagement
}
