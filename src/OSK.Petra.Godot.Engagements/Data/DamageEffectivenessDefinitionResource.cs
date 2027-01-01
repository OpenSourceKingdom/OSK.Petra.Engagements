using Godot;

namespace OSK.Petra.Godot.Engagements.Data;

/// <summary>
/// Provides a resource that can configure a set of damage effectiveness values for a set of damage source and mitigator types, with a default value for any unconfigured types.
/// i.e. this acts as the central definition for these comparisons
/// </summary>
[GlobalClass]
public partial class DamageEffectivenessDefinitionResource: Resource
{
    #region Variables

    /// <summary>
    /// The default effectiveness to use if nothing is specified for a specific source or mitigator
    /// </summary>
    [Export]
    public float DefaultEffectiveness { get; set; }

    /// <summary>
    /// The collection of entries for effectiveness configuration
    /// </summary>
    [Export]
    public DamageSourceEffectivenessEntry[] EffectivenessEntries { get; set; }

    #endregion
}
