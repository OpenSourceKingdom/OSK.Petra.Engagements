using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The modifier rollers that can apply in one matchup, grouped by who they apply to.
/// </summary>
/// <param name="scenarioModifiers">Rollers for modifiers that apply to the whole scenario.</param>
/// <param name="matchupModifiers">Rollers for <see cref="EngagementModifierScope.Matchup"/> modifiers held by either participant.</param>
/// <param name="participantModifiers">For each participant, the rollers that apply to each of its compositions.</param>
public class MatchupModifierDetails(IReadOnlyCollection<IModifierRoller> scenarioModifiers, IReadOnlyCollection<IModifierRoller> matchupModifiers,
    IReadOnlyDictionary<IEngagementParticipant, IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>>> participantModifiers)
{
    #region Variables

    private static readonly IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> EmptyLookup =
        new Dictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>>();

    /// <summary>
    /// Rollers for modifiers that apply to the whole scenario.
    /// </summary>
    public IReadOnlyCollection<IModifierRoller> ScenarioModifiers { get; } = scenarioModifiers;

    /// <summary>
    /// Rollers for <see cref="EngagementModifierScope.Matchup"/> modifiers held by either participant.
    /// </summary>
    public IReadOnlyCollection<IModifierRoller> MatchupModifiers { get; } = matchupModifiers;

    #endregion

    #region Api

    /// <summary>
    /// Gets every roller in the matchup: scenario, matchup, then participant rollers.
    /// </summary>
    /// <returns>All rollers.</returns>
    public IEnumerable<IModifierRoller> AllModifiers() => ScenarioModifiers.Concat(MatchupModifiers).Concat(participantModifiers.Values.SelectMany(v => v.Values.SelectMany(v => v)));

    /// <summary>
    /// Gets the rollers that apply to <paramref name="participant"/>, keyed by the composition they apply to.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The participant's own composition holds its participant, owner, team, adversary, and enemy modifiers.</item>
    /// <item>Each damage source and mitigator composition holds that entity's own modifiers.</item>
    /// </list>
    /// </remarks>
    /// <param name="participant">The participant to get rollers for.</param>
    /// <returns>The rollers by composition, or an empty lookup if the participant isn't in this matchup.</returns>
    public IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> GetParticipantModifierLookup(IEngagementParticipant participant)
        => participantModifiers.TryGetValue(participant, out var modifierLookup)
            ? modifierLookup
            : EmptyLookup;

    #endregion
}
