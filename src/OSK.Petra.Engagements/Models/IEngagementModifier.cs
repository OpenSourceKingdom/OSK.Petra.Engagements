namespace OSK.Petra.Engagements.Models;

/// <summary>
/// An effect that may activate during an engagement, such as a buff, debuff, or special ability.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>
/// Attach modifiers to a composition's <see cref="EngagementComposition.Modifiers"/>, or to the whole scenario with
/// <see cref="Ports.IEngagementScenarioCreator.WithGlobalModifier(IEngagementModifier)"/>.
/// </item>
/// <item>The library tracks when a modifier activates. To change the matchup when it does, implement <see cref="IEngagementMatchupModifier"/>.</item>
/// </list>
/// </remarks>
public interface IEngagementModifier
{
    /// <summary>
    /// How often the modifier gets a fresh roll.
    /// </summary>
    ModifierRollFrequency RollFrequency { get; }

    /// <summary>
    /// The phase the modifier rolls in. It ignores every other phase.
    /// </summary>
    EngagementPhase Phase { get; }

    /// <summary>
    /// Who the modifier affects, relative to the entity that holds it.
    /// </summary>
    EngagementModifierScope Scope { get; }

    /// <summary>
    /// The event that must happen for the modifier to roll.
    /// </summary>
    EngagementModifierRollCondition Condition { get; }

    /// <summary>
    /// How long the modifier stays active after activating.
    /// </summary>
    EngagementModifierPersistence Persistence { get; }

    /// <summary>
    /// Gets the modifier's odds and usage limits.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Called once when the scenario starts running.</item>
    /// <item>Must not return <see langword="null"/>.</item>
    /// </list>
    /// </remarks>
    /// <returns>The modifier's specification.</returns>
    EngagementModifierSpecification GetSpecification();
}
