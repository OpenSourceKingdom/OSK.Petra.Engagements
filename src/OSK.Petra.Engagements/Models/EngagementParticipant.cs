using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class EngagementParticipant
{
    public required int OwnerId { get; init; }

    public int? TeamId { get; init; }

    public required object Entity { get; init; }

    public IReadOnlyCollection<DamageSource> DamageSources { get; set; } = [];

    public IReadOnlyCollection<DamageMitigator> DamageMitigators { get; set; } = [];

    public IReadOnlyCollection<EngagementModifier> Modifiers { get; set; } = [];

    public float CounterStrikeChance { get; init; }

    public EngagementProperties ExtraProperties { get; set; } = new();
}
