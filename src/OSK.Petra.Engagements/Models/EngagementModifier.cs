using OSK.DataStructures;
using OSK.Petra.Engagements.Ports;

namespace OSK.Petra.Engagements.Models;

public class EngagementModifier
{
    public required object Entity { get; init; }

    public ModifierRollFrequency RollFrequency { get; init; }

    public EngagementPhase Phase { get; init; }
    
    public EngagementModifierScope Scope { get; init; }

    public EngagementModifierRollCondition Condition { get; init; }

    public EngagementModifierPersistence Persistence { get; init; }

    public float? Chance { get; init; }

    public int? MaxUsageCount { get; init; }

    public int? MaxActivations { get; init; }
}
