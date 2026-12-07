using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A participant's composition and the snapshots of everything it holds, captured once when the scenario starts running.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Analyzers work from snapshots, so changes to a participant during a run are not seen until the next call to the engagement system.</item>
/// </list>
/// </remarks>
/// <param name="participant">The participant.</param>
/// <param name="composition">The participant's composition.</param>
/// <param name="damageSourceSnapshots">Snapshots of the participant's damage sources.</param>
/// <param name="mitigatorSnapshots">Snapshots of the participant's mitigators.</param>
/// <param name="modifierSnapshots">The participant's own modifiers with their specifications.</param>
public class EngagementParticipantSnapshot(IEngagementParticipant participant, EngagementParticipantComposition composition,
    IEnumerable<DamageSourceSnapshot> damageSourceSnapshots, IEnumerable<DamageMitigatorSnapshot> mitigatorSnapshots, IEnumerable<EngagementModifierSnapshot> modifierSnapshots)
{
    #region Variables

    /// <summary>
    /// The participant.
    /// </summary>
    public IEngagementParticipant Participant => participant;

    /// <summary>
    /// The participant's composition. Analyzers use this instance as the key for modifiers applied to the participant.
    /// </summary>
    public EngagementParticipantComposition Composition => composition;

    /// <summary>
    /// Snapshots of the participant's damage sources, in strike order.
    /// </summary>
    public IReadOnlyCollection<DamageSourceSnapshot> DamageSourceSnapshots { get; } = [.. damageSourceSnapshots];

    /// <summary>
    /// Snapshots of the participant's mitigators, in the order strikes pass through them.
    /// </summary>
    public IReadOnlyCollection<DamageMitigatorSnapshot> MitigatorSnapshots { get; } = [.. mitigatorSnapshots];

    /// <summary>
    /// The participant's own modifiers with their specifications.
    /// </summary>
    public IReadOnlyCollection<EngagementModifierSnapshot> ModifierSnapshots { get; } = [.. modifierSnapshots];

    #endregion
}
