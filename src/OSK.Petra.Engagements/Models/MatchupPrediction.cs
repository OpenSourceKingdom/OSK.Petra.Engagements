namespace OSK.Petra.Engagements.Models;

public class MatchupPrediction
{
    public required MatchupValidation Validation { get; init; }

    public required IEngagementParticipant Initiator { get; init; }
    
    public required IEngagementParticipant Target { get; init; }

    public required EngagementFavor Favor { get; init; }

    public float EstimatedDamageToTarget { get; init; }
    
    public float EstimatedDamageToInitiator { get; init; }
}
