using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A damage source's composition, captured once when the scenario starts running.
/// </summary>
/// <param name="source">The damage source.</param>
/// <param name="composition">The damage source's composition.</param>
/// <param name="modifierSnapshots">The damage source's modifiers with their specifications.</param>
public class DamageSourceSnapshot(IDamageSource source, DamageSourceComposition composition, IEnumerable<EngagementModifierSnapshot> modifierSnapshots)
{
    /// <summary>
    /// The damage source.
    /// </summary>
    public IDamageSource Source => source;

    /// <summary>
    /// The damage source's composition. Analyzers use this instance as the key for modifiers applied to the source.
    /// </summary>
    public DamageSourceComposition Composition => composition;

    /// <summary>
    /// The damage source's modifiers with their specifications.
    /// </summary>
    public IEnumerable<EngagementModifierSnapshot> ModifierSnapshots => modifierSnapshots;
}
