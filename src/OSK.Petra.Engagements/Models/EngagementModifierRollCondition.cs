namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The event that must happen for a modifier to roll.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Every value except <see cref="Always"/> is only checked during <see cref="EngagementPhase.Strike"/>. In other phases, only <see cref="Always"/> modifiers roll.</item>
/// </list>
/// </remarks>
public enum EngagementModifierRollCondition
{
    /// <summary>
    /// Rolls whenever its phase is processed, with no event needed.
    /// </summary>
    Always,

    /// <summary>
    /// Rolls on every strike.
    /// </summary>
    OnStrike,

    /// <summary>
    /// Rolls when mitigation reduced the strike's damage.
    /// </summary>
    OnDamageMitigated,

    /// <summary>
    /// Rolls when some damage got through mitigation.
    /// </summary>
    OnDamageIncurred,

    /// <summary>
    /// Rolls when the strike is critical.
    /// </summary>
    OnCritical
}
