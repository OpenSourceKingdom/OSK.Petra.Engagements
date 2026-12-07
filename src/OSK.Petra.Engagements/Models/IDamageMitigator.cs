namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Something that reduces incoming damage, such as armor or a shield.
/// </summary>
public interface IDamageMitigator
{
    /// <summary>
    /// Identifies the kind of mitigator, for example so an <see cref="Ports.IDamageEvaluator"/> can look up how well each damage type works against it.
    /// </summary>
    string TypeId { get; }

    /// <summary>
    /// Gets the mitigator's current stats.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Called once each time the engagement system runs a scenario.</item>
    /// <item>Return a new instance on each call, since the instance is used to track the mitigator's modifiers.</item>
    /// </list>
    /// </remarks>
    /// <returns>The mitigator's composition.</returns>
    MitigatorComposition GetComposition();
}
