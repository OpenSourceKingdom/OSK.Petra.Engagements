namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Tracks one modifier for one holder during a run: whether it has activated, how often it has rolled, and any chance adjustments.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>A modifier gets one roll per window, set by its <see cref="IEngagementModifier.RollFrequency"/>. Later rolls in the same window return the cached result.</item>
/// </list>
/// </remarks>
public interface IModifierRoller
{
    /// <summary>
    /// The modifier being rolled.
    /// </summary>
    IEngagementModifier Modifier { get; }

    /// <summary>
    /// The participant that holds the modifier, or <see langword="null"/> for scenario-wide modifiers.
    /// </summary>
    IEngagementParticipant? Holder { get; }

    /// <summary>
    /// The total adjustment added to the modifier's chance in the current window, through <see cref="TryAdjustChance(float)"/>.
    /// </summary>
    float ChanceAdjustment { get; }

    /// <summary>
    /// The chance used for the next roll: the specified chance plus <see cref="ChanceAdjustment"/>, clamped from 0 to 1.
    /// It's 1 when the modifier has no chance specified.
    /// </summary>
    float EffectiveChance { get; }

    /// <summary>
    /// The composition holding the modifier, or <see langword="null"/> for scenario-wide modifiers.
    /// </summary>
    EngagementComposition? Entity { get; }

    /// <summary>
    /// How many times the modifier has rolled.
    /// </summary>
    int RollAttempts { get; }

    /// <summary>
    /// How many of those rolls succeeded.
    /// </summary>
    int RollsSucceeded { get; }

    /// <summary>
    /// Whether the modifier is still under its <see cref="EngagementModifierSpecification.MaxUsageCount"/> and <see cref="EngagementModifierSpecification.MaxActivations"/> limits.
    /// </summary>
    bool CanRoll { get; }

    /// <summary>
    /// Starts a new strike. For <see cref="ModifierRollFrequency.Strike"/> modifiers, this clears the cached roll and any chance adjustment.
    /// </summary>
    void BeginStrike();

    /// <summary>
    /// Adds <paramref name="adjustment"/> to the chance for the next roll in this window.
    /// </summary>
    /// <param name="adjustment">The amount to add. Can be negative.</param>
    /// <returns>
    /// <see langword="false"/> if nothing changed because the modifier has no chance specified, has already rolled in this window,
    /// is still active from an earlier activation, or has reached its usage limits.
    /// </returns>
    bool TryAdjustChance(float adjustment);

    /// <summary>
    /// Rolls the modifier for the given phase and event.
    /// </summary>
    /// <param name="phase">The current phase. The roll is invalid unless it matches <see cref="IEngagementModifier.Phase"/>.</param>
    /// <param name="condition">
    /// The event that just happened, or <see langword="null"/>. During <see cref="EngagementPhase.Strike"/>, <see langword="null"/> is treated as
    /// <see cref="EngagementModifierRollCondition.OnStrike"/>.
    /// </param>
    /// <returns>The outcome of the roll.</returns>
    ModifierRollResult Roll(EngagementPhase phase, EngagementModifierRollCondition? condition);
}
