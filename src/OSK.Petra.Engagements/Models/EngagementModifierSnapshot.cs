namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A modifier with its specification, captured once when the scenario starts running.
/// </summary>
/// <param name="modifier">The modifier.</param>
/// <param name="specification">The modifier's specification at capture time.</param>
public class EngagementModifierSnapshot(IEngagementModifier modifier, EngagementModifierSpecification specification)
{
    /// <summary>
    /// The modifier.
    /// </summary>
    public IEngagementModifier Modifier => modifier;

    /// <summary>
    /// The modifier's specification at capture time.
    /// </summary>
    public EngagementModifierSpecification Specification => specification;
}
