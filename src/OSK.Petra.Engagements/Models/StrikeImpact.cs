using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The damage a strike brought, before any mitigation.
/// </summary>
public class StrikeImpact
{
    /// <summary>
    /// The damage source that struck.
    /// </summary>
    public required IDamageSource DamageSource { get; init; }

    /// <summary>
    /// The base damage rolled from <see cref="DamageSourceComposition.DamageRange"/>.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>This doesn't include <see cref="DamageMultiplier"/> or any mitigation. See <see cref="StrikeAssessment.TrueDamage"/> for the damage dealt.</item>
    /// </list>
    /// </remarks>
    public required float Damage { get; init; }

    /// <summary>
    /// The critical multiplier applied to <see cref="Damage"/>. It's 1 when the strike wasn't critical.
    /// </summary>
    public float DamageMultiplier { get; init; }

    /// <summary>
    /// Whether the strike was critical, judged by <see cref="DamageMultiplier"/> being greater than 1.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>A critical that rolled a multiplier of 1 or less reports <see langword="false"/> here.</item>
    /// </list>
    /// </remarks>
    public bool IsCritical => DamageMultiplier > 1;

    /// <summary>
    /// Modifiers on the damage source that activated before or during this strike.
    /// </summary>
    public IReadOnlyCollection<AppliedEngagementModifier> AppliedModifiers { get; init; } = [];
}
