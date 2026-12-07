using OSK.Petra.Engagements.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements;

/// <summary>
/// A ready-made <see cref="IEngagementParticipant"/> built from a fixed set of damage sources, mitigators, and modifiers.
/// </summary>
public class EngagementParticipant : IEngagementParticipant
{
    #region Variables

    private readonly IEnumerable<IDamageSource> _damageSources;
    private readonly IEnumerable<IDamageMitigator> _mitigators;
    private readonly IEnumerable<IEngagementModifier>? _modifiers;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a participant that can only strike, with no mitigators.
    /// </summary>
    /// <param name="ownerId">The owner of the participant, used for friendly fire and owner-scoped modifiers.</param>
    /// <param name="damageSources">The sources the participant strikes with.</param>
    /// <param name="modifiers">Modifiers held by the participant itself.</param>
    /// <exception cref="ArgumentNullException"><paramref name="damageSources"/> is <see langword="null"/>.</exception>
    public EngagementParticipant(int ownerId, IEnumerable<IDamageSource> damageSources, IEnumerable<IEngagementModifier>? modifiers = null)
     : this(ownerId, damageSources, [], modifiers)
    {
    }

    /// <summary>
    /// Creates a participant that can only defend, with no damage sources.
    /// </summary>
    /// <param name="ownerId">The owner of the participant, used for friendly fire and owner-scoped modifiers.</param>
    /// <param name="mitigators">The mitigators that protect the participant, applied in order.</param>
    /// <param name="modifiers">Modifiers held by the participant itself.</param>
    /// <exception cref="ArgumentNullException"><paramref name="mitigators"/> is <see langword="null"/>.</exception>
    public EngagementParticipant(int ownerId, IEnumerable<IDamageMitigator> mitigators, IEnumerable<IEngagementModifier>? modifiers = null)
        : this(ownerId, [], mitigators, modifiers)
    {

    }

    /// <summary>
    /// Creates a participant that can both strike and defend.
    /// </summary>
    /// <param name="ownerId">The owner of the participant, used for friendly fire and owner-scoped modifiers.</param>
    /// <param name="damageSources">The sources the participant strikes with.</param>
    /// <param name="mitigators">The mitigators that protect the participant, applied in order.</param>
    /// <param name="modifiers">Modifiers held by the participant itself.</param>
    /// <exception cref="ArgumentNullException"><paramref name="damageSources"/> or <paramref name="mitigators"/> is <see langword="null"/>.</exception>
    public EngagementParticipant(int ownerId, IEnumerable<IDamageSource> damageSources, IEnumerable<IDamageMitigator> mitigators, IEnumerable<IEngagementModifier>? modifiers = null)
    {
        OwnerId = ownerId;
        _damageSources = damageSources ?? throw new ArgumentNullException(nameof(damageSources));
        _mitigators = mitigators ?? throw new ArgumentNullException(nameof(mitigators));
        _modifiers = modifiers;
    }

    #endregion

    #region IEngagementParticipant

    /// <inheritdoc/>
    public int OwnerId { get; }

    /// <inheritdoc/>
    public int? TeamId { get; init; }

    /// <summary>
    /// The chance, from 0 to 1, that this participant strikes back after being struck. See <see cref="EngagementParticipantComposition.CounterStrikeChance"/>.
    /// </summary>
    public float CounterStrikeChance { get; init; }

    /// <summary>
    /// Custom values passed through to the participant's composition for use by analyzers and modifiers.
    /// </summary>
    public EngagementProperties ExtraProperties { get; } = new();

    /// <inheritdoc/>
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
