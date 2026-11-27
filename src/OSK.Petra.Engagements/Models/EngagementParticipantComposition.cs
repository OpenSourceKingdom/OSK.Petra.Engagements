using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class EngagementParticipantComposition: EngagementComposition
{
    public IReadOnlyCollection<IDamageSource> DamageSources { get; set; } = [];

    public IReadOnlyCollection<IDamageMitigator> DamageMitigators { get; set; } = [];

    public float CounterStrikeChance { get; init; }
}
