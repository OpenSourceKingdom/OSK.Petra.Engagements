using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A mitigator's composition, captured once when the scenario starts running.
/// </summary>
/// <param name="mitigator">The mitigator.</param>
/// <param name="composition">The mitigator's composition.</param>
/// <param name="modifierSnapshots">The mitigator's modifiers with their specifications.</param>
public class DamageMitigatorSnapshot(IDamageMitigator mitigator, MitigatorComposition composition, IEnumerable<EngagementModifierSnapshot> modifierSnapshots)
{
    /// <summary>
    /// The mitigator.
    /// </summary>
    public IDamageMitigator Mitigator => mitigator;

    /// <summary>
    /// The mitigator's composition. Analyzers use this instance as the key for modifiers applied to the mitigator.
    /// </summary>
    public MitigatorComposition Composition => composition;

    /// <summary>
    /// The mitigator's modifiers with their specifications.
    /// </summary>
    public IEnumerable<EngagementModifierSnapshot> ModifiersSnapshots => modifierSnapshots;
}
