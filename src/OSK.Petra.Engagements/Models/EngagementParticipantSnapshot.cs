using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Engagements.Models;

public class EngagementParticipantSnapshot(IEngagementParticipant participant, EngagementParticipantComposition composition,
    IEnumerable<DamageSourceSnapshot> damageSourceSnapshots, IEnumerable<DamageMitigatorSnapshot> mitigatorSnapshots, IEnumerable<EngagementModifierSnapshot> modifierSnapshots)
{
    #region Variables

    public IEngagementParticipant Participant => participant;

    public EngagementParticipantComposition Composition => composition;

    public IReadOnlyCollection<DamageSourceSnapshot> DamageSourceSnapshots { get; } = [.. damageSourceSnapshots];

    public IReadOnlyCollection<DamageMitigatorSnapshot> MitigatorSnapshots { get; } = [.. mitigatorSnapshots];

    public IReadOnlyCollection<EngagementModifierSnapshot> ModifierSnapshots { get; } = [.. modifierSnapshots];

    #endregion
}
