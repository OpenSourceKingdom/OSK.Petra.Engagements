using Godot;

namespace OSK.Petra.Godot.Engagements.Data;

/// <summary>
/// Represents a resource for a specific damage effectiveness value against a specific mitigator type. 
/// This class should be inherited by a custom implementation in the application so that <see cref="MitigatorTypeId"/> can be retrieved
/// </summary>
[Tool]
[GlobalClass]
public abstract partial class DamageMitigatorEffectiveness : Resource
{
    /// <summary>
    /// The mitigator type id
    /// </summary>
    public abstract string MitigatorTypeId { get; }

    /// <summary>
    /// The damage effectiveness of the damage source type against this mitigator type
    /// </summary>
    [Export]
    public float DamageEffectiveness { get; set; }
}
