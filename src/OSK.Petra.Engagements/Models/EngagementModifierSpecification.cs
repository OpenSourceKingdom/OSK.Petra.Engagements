namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The odds and usage limits for a modifier.
/// </summary>
public class EngagementModifierSpecification
{
    /// <summary>
    /// The chance, from 0 to 1, that the modifier activates when it rolls. <see langword="null"/> means it always activates.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Only modifiers with a chance can be adjusted through <see cref="IModifierRoller.TryAdjustChance(float)"/>.</item>
    /// </list>
    /// </remarks>
    public float? Chance { get; set; }

    /// <summary>
    /// The maximum number of times the modifier can roll, whether or not it activates. <see langword="null"/> means no limit.
    /// </summary>
    public int? MaxUsageCount { get; set; }

    /// <summary>
    /// The maximum number of times the modifier can activate. <see langword="null"/> means no limit.
    /// </summary>
    public int? MaxActivations { get; set; }
}
