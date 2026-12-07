namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Something that deals damage, such as a weapon or a spell.
/// </summary>
public interface IDamageSource
{
    /// <summary>
    /// Identifies the kind of damage source, for example so an <see cref="Ports.IDamageEvaluator"/> can look up how well it works against each mitigator.
    /// </summary>
    string TypeId { get; }

    /// <summary>
    /// Gets the source's current stats.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Called once each time the engagement system runs a scenario.</item>
    /// <item>Return a new instance on each call, since the instance is used to track the source's modifiers.</item>
    /// </list>
    /// </remarks>
    /// <returns>The source's composition.</returns>
    DamageSourceComposition GetComposition();
}
