namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Controls whether a participant that is struck can strike back.
/// </summary>
public enum CounterStrikeMode
{
    /// <summary>
    /// Counter strikes never happen.
    /// </summary>
    None,

    /// <summary>
    /// Only the original target can strike back, once per matchup. The initiator never replies.
    /// </summary>
    TargetOnly,

    /// <summary>
    /// Each counter strike can be answered by another, until <see cref="CounterStrikeOptions.MaxCounterStrikeDepth"/> is reached.
    /// </summary>
    Chained
}
