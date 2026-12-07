namespace OSK.Petra.Engagements.Models;

/// <summary>
/// How often a modifier gets a fresh roll. Within a window, the modifier rolls once and later rolls reuse that result.
/// </summary>
public enum ModifierRollFrequency
{
    /// <summary>
    /// Rolls again on every strike.
    /// </summary>
    Strike,

    /// <summary>
    /// Rolls again in every matchup.
    /// </summary>
    Matchup,

    /// <summary>
    /// Rolls once for the whole engagement. When predicting, each sample is its own engagement.
    /// </summary>
    Engagement
}
