using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OSK.Petra.Engagements.Models;

public class MatchupModifierDetails(IReadOnlyCollection<IModifierRoller> scenarioModifiers, IReadOnlyCollection<IModifierRoller> matchupModifiers,
    IReadOnlyDictionary<object, IReadOnlyDictionary<object, IReadOnlyCollection<IModifierRoller>>> participantModifiers)
{
    #region Variables

    private static readonly IReadOnlyDictionary<object, IReadOnlyCollection<IModifierRoller>> EmptyLookup =
        new Dictionary<object, IReadOnlyCollection<IModifierRoller>>();

    public IReadOnlyCollection<IModifierRoller> ScenarioModifiers { get; } = scenarioModifiers;

    public IReadOnlyCollection<IModifierRoller> MatchupModifiers { get; } = matchupModifiers;

    #endregion

    #region Api

    public IEnumerable<IModifierRoller> AllModiifers() => ScenarioModifiers.Concat(MatchupModifiers).Concat(participantModifiers.Values.SelectMany(v => v.Values.SelectMany(v => v)));

    public IReadOnlyDictionary<object, IReadOnlyCollection<IModifierRoller>> GetParticipantModifierLookup(EngagementParticipant participant)
        => participantModifiers.TryGetValue(participant.Entity, out var modifierLookup)
            ? modifierLookup
            : EmptyLookup;

    #endregion
}
