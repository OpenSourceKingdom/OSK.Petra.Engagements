using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class MatchupAssessment
{
    public required MatchupValidation Validation { get; init; }

    public required EngagementParticipant Initiator { get; init; }

    public required EngagementParticipant Target { get; init; }

    public IReadOnlyCollection<StrikeAssessment> StrikeAssessments { get; init; } = [];

    public IReadOnlyCollection<AppliedEngagementModifier> ModifiersAppliedToInitiator { get; init; } = [];

    public IReadOnlyCollection<AppliedEngagementModifier> ModifiersAppliedToTarget { get; init; } = [];
}
