namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A modifier that activated during a matchup, with its usage counts at the time it activated.
/// </summary>
/// <param name="modifier">The modifier that activated.</param>
/// <param name="holder">The participant that holds the modifier, or <see langword="null"/> for scenario-wide modifiers.</param>
public class AppliedEngagementModifier(IEngagementModifier modifier, IEngagementParticipant? holder = null)
{
    /// <summary>
    /// The participant that holds the modifier, or <see langword="null"/> for scenario-wide modifiers.
    /// </summary>
    public IEngagementParticipant? Holder { get; } = holder;

    /// <summary>
    /// The modifier that activated.
    /// </summary>
    public IEngagementModifier Modifier { get; } = modifier;

    /// <summary>
    /// How many times the modifier had rolled, including this one.
    /// </summary>
    public int UsageAttempts { get; set; }

    /// <summary>
    /// How many of those rolls succeeded, including this one.
    /// </summary>
    public int AppliedCount { get; set; }
}
