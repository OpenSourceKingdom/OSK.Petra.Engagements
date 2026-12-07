using OSK.DataStructures;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Describes how a damage source strikes.
/// </summary>
public class DamageSourceComposition: EngagementComposition
{
    /// <summary>
    /// The distances the source can strike at. The source can only strike when this range contains the matchup distance.
    /// </summary>
    public MinMax<float> StrikeRange { get; set; }

    /// <summary>
    /// The range base damage is rolled from on each strike.
    /// </summary>
    public MinMax<float> DamageRange { get; set; }

    /// <summary>
    /// The range the damage multiplier is rolled from when a strike is critical.
    /// </summary>
    public MinMax<float> CriticalMultiplier { get; set; }

    /// <summary>
    /// The chance, from 0 to 1, that a strike is critical.
    /// </summary>
    public float CriticalChance { get; set; }
}
