namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The expected outcome of one initiator and target pair, averaged over every valid sample.
/// </summary>
public class MatchupPrediction
{
    /// <summary>
    /// The validation from the first valid sample, or from the first sample if none were valid.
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
    /// The average favor across valid samples. <see cref="EngagementProbability.Neutral"/> with a score of 0 if no sample was valid.
    /// </summary>
    public required EngagementFavor Favor { get; init; }

    /// <summary>
    /// The average total damage the initiator dealt to the target, per sample.
    /// </summary>
    public float EstimatedDamageToTarget { get; init; }

    /// <summary>
    /// The average total damage the target dealt back to the initiator through counter strikes, per sample.
    /// </summary>
    public float EstimatedDamageToInitiator { get; init; }
}
