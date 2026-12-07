namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Settings for counter strikes in a matchup.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Whether a participant actually strikes back is also rolled against its <see cref="EngagementParticipantComposition.CounterStrikeChance"/>.</item>
/// </list>
/// </remarks>
public class CounterStrikeOptions
{
    /// <summary>
    /// Whether counter strikes can happen, and whether they can chain. Defaults to <see cref="CounterStrikeMode.None"/>.
    /// </summary>
    public CounterStrikeMode Mode { get; init; }

    /// <summary>
    /// The maximum number of counter-strike rounds, where one round is a counter strike and the reply to it.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The default of 0 turns counter strikes off, even when <see cref="Mode"/> allows them. Set it to at least 1.</item>
    /// </list>
    /// </remarks>
    public int MaxCounterStrikeDepth { get; init; }
}
