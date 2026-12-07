using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// How one mitigator reduced the damage of a strike.
/// </summary>
public class StrikeMitigation
{
    /// <summary>
    /// The mitigator.
    /// </summary>
    public required IDamageMitigator Mitigator { get; init; }

    /// <summary>
    /// The protection rolled from <see cref="MitigatorComposition.ProtectionRange"/>.
    /// </summary>
    public required float Protection { get; init; }

    /// <summary>
    /// The protection actually used. It's less than <see cref="Protection"/> when less damage than that reached this mitigator.
    /// </summary>
    public required float AppliedProtection { get; init; }

    /// <summary>
    /// The multiplier from <see cref="Ports.IDamageEvaluator.EvaluateEffectiveness"/>, applied to the damage before this mitigator's protection.
    /// </summary>
    public float StrikeEffectiveness { get; init; }

    /// <summary>
    /// Modifiers on this mitigator that activated before or during this strike.
    /// </summary>
    public IReadOnlyCollection<AppliedEngagementModifier> AppliedModifiers { get; init; } = [];
}
