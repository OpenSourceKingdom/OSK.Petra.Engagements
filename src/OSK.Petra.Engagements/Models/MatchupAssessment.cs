using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The result of one matchup: whether it could be resolved, every strike that happened, and the modifiers that activated.
/// </summary>
public class MatchupAssessment
{
    /// <summary>
    /// Whether the matchup could be resolved. When it isn't valid, there are no strikes or modifiers.
    /// </summary>
    public required MatchupValidation Validation { get; init; }

    /// <summary>
    /// The participant that struck first.
    /// </summary>
    public required IEngagementParticipant Initiator { get; init; }

    /// <summary>
    /// The participant that was struck first.
    /// </summary>
    public required IEngagementParticipant Target { get; init; }

    /// <summary>
    /// Every strike in the order it happened, including counter strikes. Check <see cref="StrikeAssessment.Striker"/> to see who struck.
    /// </summary>
    public IReadOnlyCollection<StrikeAssessment> StrikeAssessments { get; init; } = [];

    /// <summary>
    /// Modifiers that activated on the initiator itself, followed by every scenario-wide and matchup-wide modifier that activated.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Modifiers on damage sources and mitigators are listed on <see cref="StrikeImpact.AppliedModifiers"/> and <see cref="StrikeMitigation.AppliedModifiers"/> instead.</item>
    /// </list>
    /// </remarks>
    public IReadOnlyCollection<AppliedEngagementModifier> ModifiersAppliedToInitiator { get; init; } = [];

    /// <summary>
    /// Modifiers that activated on the target itself, followed by every scenario-wide and matchup-wide modifier that activated.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Scenario-wide and matchup-wide modifiers appear in both this list and <see cref="ModifiersAppliedToInitiator"/>, so don't add the two lists together.</item>
    /// </list>
    /// </remarks>
    public IReadOnlyCollection<AppliedEngagementModifier> ModifiersAppliedToTarget { get; init; } = [];
}
