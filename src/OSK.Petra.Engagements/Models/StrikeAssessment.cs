using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The result of one strike from one damage source.
/// </summary>
public class StrikeAssessment
{
    /// <summary>
    /// The participant that struck. During a counter strike, this is the matchup's target.
    /// </summary>
    public required IEngagementParticipant Striker { get; init; }

    /// <summary>
    /// The participant that was struck.
    /// </summary>
    public required IEngagementParticipant Target { get; init; }

    /// <summary>
    /// The damage the strike brought, before mitigation.
    /// </summary>
    public required StrikeImpact Impact { get; init; }

    /// <summary>
    /// How each of the target's mitigators reduced the damage, in the order they were applied.
    /// </summary>
    public IReadOnlyCollection<StrikeMitigation> Mitigations { get; init; } = [];

    /// <summary>
    /// How much of the base damage got through. See <see cref="StrikeClassification"/>.
    /// </summary>
    public StrikeClassification Classification { get; init; }

    /// <summary>
    /// The damage the target actually took, after the critical multiplier and all mitigation.
    /// </summary>
    public float TrueDamage { get; init; }
}
