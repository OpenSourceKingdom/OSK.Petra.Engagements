namespace OSK.Petra.Engagements.Models;

public enum StrikeClassification
{
    /// <summary>
    /// The damage was completely mitigated
    /// </summary>
    Mitigated,

    /// <summary>
    /// DamageRange was incurred but was mostly mitigated
    /// </summary>
    Ineffective,

    /// <summary>
    /// DamageRange was incurred and was not resisted
    /// </summary>
    Normal,

    /// <summary>
    /// DamageRange was incurred and achieved significant impact
    /// </summary>
    Effective,

    /// <summary>
    /// Damaged was incurred and obliterated the target
    /// </summary>
    OverMatch
}
