using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Engagements.Models;

public class EngagementModifierSnapshot(IEngagementModifier modifier, EngagementModifierSpecification specification)
{
    public IEngagementModifier Modifier => modifier;

    public EngagementModifierSpecification Specification => specification;
}
