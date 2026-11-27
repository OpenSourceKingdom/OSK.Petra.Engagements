using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class StrikeMitigation
{
    /// <summary>
    /// The mitigator used
    /// </summary>
    public required IDamageMitigator Mitigator { get; init; }

    public required float Protection { get; init; }

    /// <summary>
    /// The total amount of protection a mitigator was able to apply
    /// </summary>
    public required float AppliedProtection { get; init; }

    /// <summary>
    /// The total effectiveness of the <see cref="BaseDamage"/> against the protection
    /// </summary>
    public float StrikeEffectiveness { get; init; }

    public IReadOnlyCollection<AppliedEngagementModifier> AppliedModifiers { get; init; } = [];
}
