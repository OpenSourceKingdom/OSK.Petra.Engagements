using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.Ports;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Internal;

internal class ModifierRollerManager
{
    #region Variables

    private readonly List<ModifierRoller> _scenarioModifiers = [];
    private readonly Dictionary<object, List<ModifierRoller>> _entityModifiers = [];
    private readonly Dictionary<int, List<ModifierRoller>> _ownerModifiers = [];
    private readonly Dictionary<int, List<ModifierRoller>> _teamModifiers = [];
    private readonly Dictionary<int, List<ModifierRoller>> _enemyModifiers = [];

    #endregion

    #region Constructors

    public ModifierRollerManager(IEngagementScenario scenario, ProbabilityProvider randomMode)
    {
        _scenarioModifiers.AddRange(scenario.GlobalModifiers.Where(m => m.Scope is EngagementModifierScope.Entity || m.Scope is EngagementModifierScope.Global)
            .Select(modifier => new ModifierRoller(modifier, randomMode)));
        foreach (var participant in scenario.Participants)
        {
            AddParticipantModifiers(participant, randomMode);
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

    public MatchupModifierDetails GetMatchupModifierDetails(EngagementParticipant participant, EngagementParticipant adversary)
    {
        var participantModifierDetails = GetParticipantMatchupModifiers(participant, adversary);
        var adversaryModifierDetails = GetParticipantMatchupModifiers(adversary, participant);

        var uniqueMatchupModifiers = participantModifierDetails.MatchupModifiers.Concat(adversaryModifierDetails.MatchupModifiers)
                                                                                .GroupBy(modiifer => modiifer.Entity)
                                                                                .SelectMany(group => group.Key is null ? group.ToArray() : [group.First()])
                                                                                .ToArray();

        return new(_scenarioModifiers, uniqueMatchupModifiers, new Dictionary<object, IReadOnlyDictionary<object, IReadOnlyCollection<IModifierRoller>>>()
        {
            { participant.Entity, participantModifierDetails.EntityModiiferLookup },
            { adversary.Entity, adversaryModifierDetails.EntityModiiferLookup }
        });
    }

    #endregion

    #region Helpers

    private (IReadOnlyDictionary<object, IReadOnlyCollection<IModifierRoller>> EntityModiiferLookup, IEnumerable<IModifierRoller> MatchupModifiers) GetParticipantMatchupModifiers(EngagementParticipant participant, EngagementParticipant adversary)
    {
        var ownerModifiers = _ownerModifiers.TryGetValue(participant.OwnerId, out var o) ? o : [];
        var allyModiifers = _teamModifiers.TryGetValue(GetTeamId(participant), out var a) ? a : [];

        var allParticipantModifiers = _entityModifiers.TryGetValue(participant.Entity, out var p) ? p : [];
        var allAdversaryModifiers = _entityModifiers.TryGetValue(adversary.Entity, out var am) ? am : [];

        var participantModifiers = allParticipantModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Participant);
        var matchupModifiers = allParticipantModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Matchup)
                                                      .Concat(allAdversaryModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Matchup));

        var adversaryParticipantModifiers = allAdversaryModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Adversary);
        var enemyModifiers = _enemyModifiers.TryGetValue(GetTeamId(adversary), out var em) ? em : [];

        Dictionary<object, List<IModifierRoller>> entityModifierLookup = new()
        {
            { participant.Entity, [.. participantModifiers.Concat(ownerModifiers).Concat(allyModiifers).Concat(adversaryParticipantModifiers).Concat(enemyModifiers) ] }
        };
        foreach (var entity in participant.DamageSources.Select(source => source.Entity).Concat(participant.DamageMitigators.Select(mitigator => mitigator.Entity)))
        {
            if (!entityModifierLookup.TryGetValue(entity, out var modifierList))
            {
                modifierList = [];
                entityModifierLookup[entity] = modifierList;
            }

            if (_entityModifiers.TryGetValue(entity, out var entityModifiers))
            {
                modifierList.AddRange(entityModifiers.Where(m => m.Modifier.Scope is EngagementModifierScope.Entity));
            }
        }

        return (entityModifierLookup.ToDictionary(kvp => kvp.Key, kvp => (IReadOnlyCollection<IModifierRoller>)kvp.Value), matchupModifiers);
    }

    private IEnumerable<ModifierRoller> AllModifiers()
        => _scenarioModifiers
                         .Concat(_entityModifiers.Values.SelectMany(v => v))
                         .Concat(_ownerModifiers.Values.SelectMany(v => v))
                         .Concat(_teamModifiers.Values.SelectMany(v => v))
                         .Concat(_enemyModifiers.Values.SelectMany(v => v));

    private void AddParticipantModifiers(EngagementParticipant participant, ProbabilityProvider randomMode)
    {
        void AddModifier(EngagementParticipant participant, object entity, EngagementModifier modifier)
        {
            var list = modifier.Scope switch
            {
                EngagementModifierScope.Global => _scenarioModifiers,
                EngagementModifierScope.Owner => GetModifierList(_ownerModifiers, participant.OwnerId),
                EngagementModifierScope.Team
                    => GetModifierList(_teamModifiers, GetTeamId(participant)),
                EngagementModifierScope.Enemy
                    => GetModifierList(_enemyModifiers, GetTeamId(participant)),
                EngagementModifierScope.Participant or EngagementModifierScope.Adversary or EngagementModifierScope.Matchup
                    => GetModifierList(_entityModifiers, participant.Entity),
                EngagementModifierScope.Entity
                    => GetModifierList(_entityModifiers, entity),
                _ => null
            };

            list?.Add(new(modifier, participant, entity, randomMode));
        }

        var modifierGroups = new[]
        {
            new { participant.Entity, participant.Modifiers }
        }
        .Concat(participant.DamageSources.Select(source => new { source.Entity, source.Modifiers }))
        .Concat(participant.DamageMitigators.Select(mitigator => new { mitigator.Entity, mitigator.Modifiers }));

        foreach (var modifierGroup in modifierGroups)
        {
            foreach (var modifier in modifierGroup.Modifiers)
            {
                AddModifier(participant, modifierGroup.Entity, modifier);
            }
        }
    }

    private int GetTeamId(EngagementParticipant participant)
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
