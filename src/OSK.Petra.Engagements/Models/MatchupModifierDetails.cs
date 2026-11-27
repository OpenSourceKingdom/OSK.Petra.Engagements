using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Models;

public class MatchupModifierDetails(IReadOnlyCollection<IModifierRoller> scenarioModifiers, IReadOnlyCollection<IModifierRoller> matchupModifiers,
    IReadOnlyDictionary<IEngagementParticipant, IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>>> participantModifiers)
{
    #region Variables

    private static readonly IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> EmptyLookup =
        new Dictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>>();

    public IReadOnlyCollection<IModifierRoller> ScenarioModifiers { get; } = scenarioModifiers;

    public IReadOnlyCollection<IModifierRoller> MatchupModifiers { get; } = matchupModifiers;

    #endregion

    #region Api

    public IEnumerable<IModifierRoller> AllModiifers() => ScenarioModifiers.Concat(MatchupModifiers).Concat(participantModifiers.Values.SelectMany(v => v.Values.SelectMany(v => v)));

    public IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> GetParticipantModifierLookup(IEngagementParticipant participant)
        => participantModifiers.TryGetValue(participant, out var modifierLookup)
            ? modifierLookup
            : EmptyLookup;

    #endregion
}
