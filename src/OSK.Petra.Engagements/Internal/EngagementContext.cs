using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace OSK.Petra.Engagements.Internal;

internal class EngagementContext: IEngagementContext
{
    #region Variables

    private readonly ProbabilityProvider _probabilityProvider;

    private readonly Dictionary<IEngagementParticipant, EngagementParticipantSnapshot> _snapshotLookup;
    private long? _generation;

    #endregion

    #region Constructors

    public EngagementContext(IEngagementScenario scenario, ProbabilityProvider probabilityProvider)
    {
        Scenario = scenario ?? throw new ArgumentNullException(nameof(scenario));
        _probabilityProvider = probabilityProvider ?? throw new ArgumentNullException(nameof(probabilityProvider));

        _snapshotLookup = [];

        UpdateGeneration();
    }

    #endregion

    #region Api

    public IEnumerable<EngagementParticipantSnapshot> ParticipantSnapshots => _snapshotLookup.Values;

    public EngagementParticipantSnapshot GetParticipantSnapshot(IEngagementParticipant participant)
        => _snapshotLookup[participant];

    public IEngagementScenario Scenario { get; }

    public long Generation => _generation.GetValueOrDefault(0);

    public ModifierRollerManager ModifierRollerManager { get; private set; }

    [MemberNotNull(nameof(ModifierRollerManager))]
    [MemberNotNull(nameof(Generation))]
    public void UpdateGeneration()
    {
        _generation = _generation is null
            ? 0
            : _generation + 1;

        _snapshotLookup.Clear();

        foreach (var participant in Scenario.Participants)
        {
            var participantComposition = participant.GetComposition();

            var damageSnapshots = participantComposition.DamageSources?.Select(d =>
            {
                var composition = d.GetComposition();
                return new DamageSourceSnapshot(d, composition, composition.Modifiers.Select(m => new EngagementModifierSnapshot(m, m.GetSpecification())));
            }) ?? [];
            var mitigatorSnapshots = participantComposition.DamageMitigators?.Select(d =>
            {
                var composition = d.GetComposition();
                return new DamageMitigatorSnapshot(d, composition, composition.Modifiers.Select(m => new EngagementModifierSnapshot(m, m.GetSpecification())));
            }) ?? [];

            _snapshotLookup[participant] = new(participant, participantComposition, damageSnapshots, mitigatorSnapshots, 
                participantComposition.Modifiers.Select(m => new EngagementModifierSnapshot(m, m.GetSpecification())));
        }

        ModifierRollerManager = new(this, _snapshotLookup.Values, _probabilityProvider);
    }

    #endregion
}
