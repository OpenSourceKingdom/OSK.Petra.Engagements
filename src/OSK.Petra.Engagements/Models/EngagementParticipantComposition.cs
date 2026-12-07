using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Describes what a participant fights with and what protects it.
/// </summary>
public class EngagementParticipantComposition: EngagementComposition
{
    /// <summary>
    /// The sources the participant strikes with. Each one that can reach the matchup distance strikes once per turn, in order.
    /// </summary>
    public IReadOnlyCollection<IDamageSource> DamageSources { get; set; } = [];

    /// <summary>
    /// The mitigators that protect the participant. Each strike passes through them in order.
    /// </summary>
    public IReadOnlyCollection<IDamageMitigator> DamageMitigators { get; set; } = [];

    /// <summary>
    /// The chance, from 0 to 1, that the participant strikes back after being struck. Values of 1 or more always strike back.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Only used when <see cref="CounterStrikeOptions"/> allow counter strikes.</item>
    /// </list>
    /// </remarks>
    public float CounterStrikeChance { get; set; }
}
