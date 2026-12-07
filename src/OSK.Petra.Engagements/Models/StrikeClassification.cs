namespace OSK.Petra.Engagements.Models;

/// <summary>
/// How effective a strike was, based on its true damage as a share of its base damage.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>A critical multiplier can push the share above 100%.</item>
/// </list>
/// </remarks>
public enum StrikeClassification
{
    /// <summary>
    /// No damage got through, or the strike had no base damage.
    /// </summary>
    Mitigated,

    /// <summary>
    /// Up to 25% of the base damage got through.
    /// </summary>
    Ineffective,

    /// <summary>
    /// More than 25% and up to 75% of the base damage got through.
    /// </summary>
    Normal,

    /// <summary>
    /// More than 75%, but less than all, of the base damage got through.
    /// </summary>
    Effective,

    /// <summary>
    /// All of the base damage or more got through.
    /// </summary>
    OverMatch
}
