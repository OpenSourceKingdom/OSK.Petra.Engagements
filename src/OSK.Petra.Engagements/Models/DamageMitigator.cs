using OSK.DataStructures;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class DamageMitigator
{
    public required object Entity { get; init; }

    public required string TypeId { get; init; }

    public MinMax<float> ProtectionRange { get; init; }

    public IReadOnlyCollection<EngagementModifier> Modifiers { get; set; } = [];

    public EngagementProperties ExtraProperties { get; set; } = new();
}
