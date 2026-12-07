namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A modifier that acts on the matchup when it activates.
/// </summary>
public interface IEngagementMatchupModifier: IEngagementModifier
{
    /// <summary>
    /// Applies the modifier's effect. Called each time the modifier newly activates, before the analyzer continues.
    /// </summary>
    /// <param name="context">The matchup being assessed.</param>
    void Modify(IEngagementMatchupContext context);
}
