using OSK.Petra.Engagements.Models;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Internal.Services;

/// <summary>
/// Creates one <see cref="ModifierRoller"/> per modifier and holder for a sample, and works out which rollers apply to each matchup.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>
/// Rollers are stored by where their scope makes them reachable: scenario-wide, by holder composition, by owner, by team, or by the
/// holder's team for <see cref="EngagementModifierScope.Enemy"/> modifiers.
/// </item>
/// <item><see cref="GetMatchupModifierDetails"/> then gathers the rollers that reach each side of a matchup.</item>
/// </list>
/// </remarks>
internal class ModifierRollerManager
{
    #region Variables

    private readonly EngagementContext _context;

    private readonly List<ModifierRoller> _scenarioModifiers = [];
    private readonly Dictionary<EngagementComposition, List<ModifierRoller>> _compositionModifiers = [];
    private readonly Dictionary<int, List<ModifierRoller>> _ownerModifiers = [];
    private readonly Dictionary<int, List<ModifierRoller>> _teamModifiers = [];
    private readonly Dictionary<int, List<ModifierRoller>> _enemyModifiers = [];

    #endregion

    #region Constructors

    public ModifierRollerManager(EngagementContext context, IEnumerable<EngagementParticipantSnapshot> participantSnapshots, ProbabilityProvider probabilityProvider)
    {
        _context = context;
        _scenarioModifiers.AddRange(context.Scenario.GlobalModifiers.Where(m => m.Scope is EngagementModifierScope.Entity || m.Scope is EngagementModifierScope.Global)
            .Select(m => new ModifierRoller(m, probabilityProvider)));
        foreach (var snapshot in participantSnapshots)
        {
            AddParticipantModifiers(snapshot, probabilityProvider);
        }
    }

    #endregion

    #region Api

    public void EndMatchup()
    {
        foreach (var modifier in AllModifiers())
        {
            modifier.ResetMatchupRoll();
        }
    }

    public MatchupModifierDetails GetMatchupModifierDetails(IEngagementParticipant participant, IEngagementParticipant adversary)
    {
        var participantModifierDetails = GetParticipantMatchupModifiers(participant, adversary);
        var adversaryModifierDetails = GetParticipantMatchupModifiers(adversary, participant);

        var uniqueMatchupModifiers = participantModifierDetails.MatchupModifiers.Concat(adversaryModifierDetails.MatchupModifiers)
                                                                                .GroupBy(modifier => modifier.Entity)
                                                                                .SelectMany(group => group.Key is null ? group.ToArray() : [group.First()])
                                                                                .ToArray();

        return new(_scenarioModifiers, uniqueMatchupModifiers, new Dictionary<IEngagementParticipant, IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>>>()
        {
            { participant, participantModifierDetails.EntityModifierLookup },
            { adversary, adversaryModifierDetails.EntityModifierLookup }
        });
    }

    #endregion

    #region Helpers

    private (IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> EntityModifierLookup, IEnumerable<IModifierRoller> MatchupModifiers) GetParticipantMatchupModifiers(IEngagementParticipant participant, IEngagementParticipant adversary)
    {
        var participantSnapshot = _context.GetParticipantSnapshot(participant);
        var adversarySnapshot = _context.GetParticipantSnapshot(adversary);

        var ownerModifiers = _ownerModifiers.TryGetValue(participant.OwnerId, out var o) ? o : [];
        var allyModifiers = _teamModifiers.TryGetValue(GetTeamId(participant), out var a) ? a : [];

        var allParticipantModifiers = _compositionModifiers.TryGetValue(participantSnapshot.Composition, out var p) ? p : [];
        var allAdversaryModifiers = _compositionModifiers.TryGetValue(adversarySnapshot.Composition, out var am) ? am : [];

        var participantModifiers = allParticipantModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Participant);
        var matchupModifiers = allParticipantModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Matchup)
                                                      .Concat(allAdversaryModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Matchup));

        var adversaryParticipantModifiers = allAdversaryModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Adversary);
        var enemyModifiers = _enemyModifiers.TryGetValue(GetTeamId(adversary), out var em) ? em : [];

        Dictionary<EngagementComposition, List<IModifierRoller>> compositionModifierLookup = new()
        {
            { participantSnapshot.Composition, [.. participantModifiers.Concat(ownerModifiers).Concat(allyModifiers).Concat(adversaryParticipantModifiers).Concat(enemyModifiers) ] }
        };

        IEnumerable<EngagementComposition> compositions = participantSnapshot.DamageSourceSnapshots
                                                                                .Select(source => (EngagementComposition) source.Composition)
                                                                                .Concat(participantSnapshot.MitigatorSnapshots.Select(mitigator => mitigator.Composition));

        foreach (var composition in compositions)
        {
            if (!compositionModifierLookup.TryGetValue(composition, out var modifierList))
            {
                modifierList = [];
                compositionModifierLookup[composition] = modifierList;
            }

            if (_compositionModifiers.TryGetValue(composition, out var entityModifiers))
            {
                modifierList.AddRange(entityModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Entity));
            }
        }

        return (compositionModifierLookup.ToDictionary(kvp => kvp.Key, kvp => (IReadOnlyCollection<IModifierRoller>)kvp.Value), matchupModifiers);
    }

    private IEnumerable<ModifierRoller> AllModifiers()
        => _scenarioModifiers
                         .Concat(_compositionModifiers.Values.SelectMany(v => v))
                         .Concat(_ownerModifiers.Values.SelectMany(v => v))
                         .Concat(_teamModifiers.Values.SelectMany(v => v))
                         .Concat(_enemyModifiers.Values.SelectMany(v => v));

    private void AddParticipantModifiers(EngagementParticipantSnapshot snapshot, ProbabilityProvider probabilityProvider)
    {
        void AddModifier(EngagementParticipantSnapshot participantSnapshot, EngagementComposition entity, IEngagementModifier modifier)
        {
            var list = modifier.Scope switch
            {
                EngagementModifierScope.Global => _scenarioModifiers,
                EngagementModifierScope.Owner => GetModifierList(_ownerModifiers, participantSnapshot.Participant.OwnerId),
                EngagementModifierScope.Team
                    => GetModifierList(_teamModifiers, GetTeamId(participantSnapshot.Participant)),
                EngagementModifierScope.Enemy
                    => GetModifierList(_enemyModifiers, GetTeamId(participantSnapshot.Participant)),
                EngagementModifierScope.Participant or EngagementModifierScope.Adversary or EngagementModifierScope.Matchup
                    => GetModifierList(_compositionModifiers, participantSnapshot.Composition),
                EngagementModifierScope.Entity
                    => GetModifierList(_compositionModifiers, entity),
                _ => null
            };

            list?.Add(new(modifier, participantSnapshot.Participant, entity, probabilityProvider));
        }

        var modifierGroups = new[]
        {
            new
            {
                Composition = (EngagementComposition)snapshot.Composition,
                snapshot.Composition.Modifiers
            }
        }
        .Concat(snapshot.DamageSourceSnapshots.Select(source => new
        {
            Composition = (EngagementComposition)source.Composition,
            source.Composition.Modifiers
        }))
        .Concat(snapshot.MitigatorSnapshots.Select(mitigator => new
        {
            Composition = (EngagementComposition)mitigator.Composition,
            mitigator.Composition.Modifiers
        }));

        foreach (var modifierGroup in modifierGroups)
        {
            foreach (var modifier in modifierGroup.Modifiers)
            {
                AddModifier(snapshot, modifierGroup.Composition, modifier);
            }
        }
    }

    private int GetTeamId(IEngagementParticipant participant)
        => participant.TeamId.GetValueOrDefault(-participant.OwnerId);

    private static List<ModifierRoller> GetModifierList<TKey>(Dictionary<TKey, List<ModifierRoller>> dict, TKey key)
        where TKey : notnull
    {
        if (!dict.TryGetValue(key, out var list))
        {
            dict[key] = list = [];
        }
        return list;
    }

    #endregion
}
