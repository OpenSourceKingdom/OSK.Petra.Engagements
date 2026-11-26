using OSK.DataStructures;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class DamageSource
{
    public required object Entity { get; init; }

    public required string TypeId { get; init; }

    public MinMax<float> StrikeRange { get; set; }

    public MinMax<float> DamageRange { get; set; }

    public MinMax<float> CriticalMultiplier { get; set; }

    public float CriticalChance { get; set; }

    public IReadOnlyCollection<EngagementModifier> Modifiers { get; set; } = [];

    public EngagementProperties ExtraProperties { get; set; } = new();
}
