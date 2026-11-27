using OSK.Petra.Engagements.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OSK.Petra.Engagements;

public class EngagementParticipant : IEngagementParticipant
{
    #region Variables

    private readonly IEnumerable<IDamageSource> _damageSources;
    private readonly IEnumerable<IDamageMitigator> _mitigators;
    private readonly IEnumerable<IEngagementModifier>? _modifiers;

    #endregion

    #region Constructors

    public EngagementParticipant(int ownerId, IEnumerable<IDamageSource> damageSources, IEnumerable<IEngagementModifier>? modifiers = null)
     : this(ownerId, damageSources, [], modifiers)
    {
    }

    public EngagementParticipant(int ownerId, IEnumerable<IDamageMitigator> mitigators, IEnumerable<IEngagementModifier>? modifiers = null)
        : this(ownerId, [], mitigators, modifiers)
    {

    }

    public EngagementParticipant(int ownerId, IEnumerable<IDamageSource> damageSources, IEnumerable<IDamageMitigator> mitigators, IEnumerable<IEngagementModifier>? modifiers = null)
    {
        OwnerId = ownerId;
        _damageSources = damageSources ?? throw new ArgumentNullException(nameof(damageSources));
        _mitigators = mitigators ?? throw new ArgumentNullException(nameof(mitigators));
        _modifiers = modifiers;
    }

    #endregion

    #region IEngagementParticipant

    public int OwnerId { get; }

    public int? TeamId { get; init; }

    public float CounterStrikeChance { get; init; }

    public EngagementProperties ExtraProperties { get; } = new();

    public EngagementParticipantComposition GetComposition()
        => new()
        {
            DamageSources = [.. _damageSources],
            DamageMitigators = [.. _mitigators],
            Modifiers = _modifiers?.ToArray() ?? [],
            CounterStrikeChance = CounterStrikeChance,
            ExtraProperties = ExtraProperties
        };

    #endregion
}
