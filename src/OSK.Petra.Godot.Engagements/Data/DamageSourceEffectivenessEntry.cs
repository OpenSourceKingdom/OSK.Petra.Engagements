using Godot;
using OSK.Petra.Godot.Primitives.Data.Nullables;

namespace OSK.Petra.Godot.Engagements.Data;

/// <summary>
/// Represents a resource that an application can utilize to specify specific effectiveness damage source values.
/// This class should be inherited by a custom implementation in the application so that <see cref="SourceTypeId"/> can be retrieved
/// </summary>
[Tool]
[GlobalClass]
public abstract partial class DamageSourceEffectivenessEntry: Resource
{
    /// <summary>
    /// The damage source type id
    /// </summary>
    public abstract string SourceTypeId { get; }

    /// <summary>
    /// The default effectiveness to apply for this damage source against other mitigators that are not listed
    /// </summary>
    [Export]
    public NullableFloat DefaultEffectiveness { get; set; }

    /// <summary>
    /// The collection of mitigator effectivenesses that this damage source possesses
    /// </summary>
    [Export]
    public DamageMitigatorEffectiveness[] MitigatorEffectivnessCollection { get; set; }
}
