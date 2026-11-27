using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Engagements.Models;

public abstract class EngagementComposition
{
    public IReadOnlyCollection<IEngagementModifier> Modifiers { get; set; } = [];

    public EngagementProperties ExtraProperties { get; set; } = new();
}
