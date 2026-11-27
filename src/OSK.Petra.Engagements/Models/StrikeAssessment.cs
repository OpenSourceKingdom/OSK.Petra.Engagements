using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class StrikeAssessment
{
    /// <summary>
    /// The entity performing the strike in the assessment
    /// </summary>
    public required IEngagementParticipant Striker { get; init; }

    /// <summary>
    /// The entity receiving damage in the assessment
    /// </summary>
    public required IEngagementParticipant Target { get; init; }

    public required StrikeImpact Impact { get; init; }

    /// <summary>
    /// The mitigators that were utilized
    /// </summary>
    public IReadOnlyCollection<StrikeMitigation> Mitigations { get; init; } = [];

    /// <summary>
    /// The classification type of the damage vs protection
    /// </summary>
    public StrikeClassification Classification { get; init; }

    /// <summary>
    /// The total amount of damage fully dealt to a target
    /// </summary>
    public float TrueDamage { get; init; }
}
