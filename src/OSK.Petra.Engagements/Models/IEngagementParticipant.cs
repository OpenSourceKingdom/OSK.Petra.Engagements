namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A combatant in an engagement, such as a unit or character.
/// </summary>
/// <remarks>
/// Participants are matched by reference, so use the same instance everywhere you mean the same combatant.
/// <see cref="EngagementParticipant"/> is a ready-made implementation.
/// </remarks>
public interface IEngagementParticipant
{
    /// <summary>
    /// The owner of the participant, such as a player. Used for friendly fire and <see cref="EngagementModifierScope.Owner"/> modifiers.
    /// </summary>
    int OwnerId { get; }

    /// <summary>
    /// The team of the participant, or <see langword="null"/> if it has none. Used for friendly fire and <see cref="EngagementModifierScope.Team"/> modifiers.
    /// </summary>
    int? TeamId { get; }

    /// <summary>
    /// Gets the participant's current damage sources, mitigators, and modifiers.
    /// </summary>
    /// <remarks>
    /// Called once each time the engagement system runs a scenario. Return a new instance on each call, since the instance is used to track the participant's modifiers.
    /// </remarks>
    /// <returns>The participant's composition.</returns>
    EngagementParticipantComposition GetComposition();
}
