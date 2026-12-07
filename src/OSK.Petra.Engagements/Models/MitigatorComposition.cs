using OSK.DataStructures;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Describes how much damage a mitigator absorbs.
/// </summary>
public class MitigatorComposition : EngagementComposition
{
    /// <summary>
    /// The range protection is rolled from on each strike. The rolled amount is subtracted from the damage reaching this mitigator.
    /// </summary>
    public MinMax<float> ProtectionRange { get; init; }
}
