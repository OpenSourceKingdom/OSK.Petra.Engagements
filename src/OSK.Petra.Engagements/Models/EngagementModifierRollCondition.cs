namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Defines the conditions that causes a <see cref="IModifierRoller"/> to attempt a roll check
/// </summary>
public enum EngagementModifierRollCondition
{
    /// <summary>
    /// Always attempts to roll
    /// </summary>
    Always,

    /// <summary>
    /// Attempts to roll on a strike
    /// </summary>
    OnStrike,

    /// <summary>
    /// Rolls when any damage is mitigated
    /// </summary>
    OnDamageMitigated,

    /// <summary>
    /// Rolls when damage surpasses mitigation and is incurred
    /// </summary>
    OnDamageIncurred,

    /// <summary>
    /// Rolls when the strike is a critical impact
    /// </summary>
    OnCritical
}