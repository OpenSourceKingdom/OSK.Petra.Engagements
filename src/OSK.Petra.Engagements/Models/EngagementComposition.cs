using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The stats of a participant, damage source, or mitigator at the moment the scenario starts running.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>
/// Each composition instance is also the identity that modifiers are tracked against, so return a new instance from each <c>GetComposition</c> call
/// rather than sharing one between entities.
/// </item>
/// </list>
/// </remarks>
public abstract class EngagementComposition
{
    /// <summary>
    /// The modifiers held by this entity. Each modifier's <see cref="IEngagementModifier.Scope"/> decides who it affects.
    /// </summary>
    public IReadOnlyCollection<IEngagementModifier> Modifiers { get; set; } = [];

    /// <summary>
    /// Custom values for analyzers and modifiers.
    /// </summary>
    public EngagementProperties ExtraProperties { get; set; } = new();
}
