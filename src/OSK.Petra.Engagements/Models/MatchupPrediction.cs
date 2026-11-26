namespace OSK.Petra.Engagements.Models;

public class MatchupPrediction
{
    public required EngagementParticipant Initiator { get; init; }
    
    public required EngagementParticipant Target { get; init; }
    
    public required MatchupValidation Validation { get; init; }

    public required EngagementFavor Favor { get; init; }

    public float EstimatedDamageToTarget { get; init; }
    
    public float EstimatedDamageToInitiator { get; init; }
}
