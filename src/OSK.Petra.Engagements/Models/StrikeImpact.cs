using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace OSK.Petra.Engagements.Models;

public class StrikeImpact
{
    /// <summary>
    /// The damage source that was utilized
    /// </summary>
    public required object DamageSource { get; init; }

    /// <summary>
    /// The damage available to apply, after all applied effects, rolls, etc.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>This is damage that doesn't account for the <see cref="StrikeClassification"/> and related <see cref="Effectiveness"/></item>
    /// </list>
    /// </remarks>
    public required float Damage { get; init; }

    /// <summary>
    /// The total multiplier from a critical hit
    /// </summary>
    public float DamageMultiplier { get; init; }

    /// <summary>
    /// Whether the damage was a critical hit
    /// </summary>
    public bool IsCritical => DamageMultiplier > 1;

    public IReadOnlyCollection<AppliedEngagementModifier> AppliedModifiers { get; init; } = [];
}
