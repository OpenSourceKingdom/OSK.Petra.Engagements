namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The outcome of <see cref="IModifierRoller.Roll"/>.
/// </summary>
public enum ModifierRollResult
{
    /// <summary>Wrong phase or condition not met. Nothing was counted.</summary>
    InvalidRoll,

    /// <summary>A usage cap was reached before rolling, and the last roll succeeded. No draw, no attempt.</summary>
    Exhausted,

    /// <summary>Rolled (or cached in this window) and failed, or the usage cap was reached and the final roll failed. Failed rolls never persist.</summary>
    Failed,

    /// <summary>Newly succeeded on this call. Record it and apply it.</summary>
    Activated,

    /// <summary>Succeeded earlier and is still in force (cached window result or persisting effect).</summary>
    Active
}
