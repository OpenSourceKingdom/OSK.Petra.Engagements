using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class DamageMitigatorSnapshot(IDamageMitigator mitigator, MitigatorComposition composition, IEnumerable<EngagementModifierSnapshot> modifierSnapshots)
{
    public IDamageMitigator Mitigator => mitigator;

    public MitigatorComposition Composition => composition;

    public IEnumerable<EngagementModifierSnapshot> ModifiersSnapshots => modifierSnapshots;
}
