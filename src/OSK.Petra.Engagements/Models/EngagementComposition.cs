using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public abstract class EngagementComposition
{
    public IReadOnlyCollection<IEngagementModifier> Modifiers { get; set; } = [];

    public EngagementProperties ExtraProperties { get; set; } = new();
}
