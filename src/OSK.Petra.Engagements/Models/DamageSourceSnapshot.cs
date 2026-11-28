using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class DamageSourceSnapshot(IDamageSource source, DamageSourceComposition composition, IEnumerable<EngagementModifierSnapshot> modifierSnapshots)
{
    public IDamageSource Source => source;

    public DamageSourceComposition Composition => composition;

    public IEnumerable<EngagementModifierSnapshot> ModifierSnapshots => modifierSnapshots;
}
