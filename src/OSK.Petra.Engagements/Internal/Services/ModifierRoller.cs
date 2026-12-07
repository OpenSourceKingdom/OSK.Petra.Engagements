using OSK.Petra.Engagements.Models;
using OSK.Petra.Probabilities;
using System;
using System.Linq.Expressions;

namespace OSK.Petra.Engagements.Internal.Services;

/// <summary>
/// The default <see cref="IModifierRoller"/>. Caches one roll per <see cref="IEngagementModifier.RollFrequency"/> window and tracks persistence.
/// </summary>
internal class ModifierRoller : IModifierRoller
{
    #region Variables

    private readonly ProbabilityProvider _probabilityProvider;

    private readonly EngagementModifierSpecification _modifierSpecification;

    /// <summary>
    /// Result of the roll for the current window (window length is Modifier.RollFrequency)
    /// </summary>
    private bool? _activated;

    /// <summary>
    /// A successful activation is still in force (length is Modifier.Persistence)
    /// </summary>
    private bool _persisting;

    /// <summary>
    /// Result of the most recent roll, kept across windows so a failed final attempt still reports as failed once the usage cap is reached
    /// </summary>
    private bool? _lastRollSucceeded;

    #endregion

    #region Constructors

    public ModifierRoller(IEngagementModifier modifier, ProbabilityProvider probabilityProvider)
    {
        Modifier = modifier ?? throw new ArgumentNullException(nameof(modifier));
        _probabilityProvider = probabilityProvider ?? throw new ArgumentNullException(nameof(probabilityProvider));

        _modifierSpecification = modifier.GetSpecification() ?? throw new ArgumentNullException(nameof(_modifierSpecification));
    }

    public ModifierRoller(IEngagementModifier modifier, IEngagementParticipant holder, EngagementComposition entity, ProbabilityProvider random)
        : this(modifier, random)
    {
        Holder = holder ?? throw new ArgumentNullException(nameof(holder));
        Entity = entity ?? throw new ArgumentNullException(nameof(entity));
    }

    #endregion

    #region Api

    public void ResetMatchupRoll()
    {
        if (Modifier.RollFrequency is not ModifierRollFrequency.Engagement)
        {
            ClearActivation();
        }
        if (Modifier.Persistence is not EngagementModifierPersistence.Engagement)
        {
            _persisting = false;
        }
    }

    #endregion

    #region IModifierRoller

    public IEngagementModifier Modifier { get; }

    public IEngagementParticipant? Holder { get; }

    public EngagementComposition? Entity { get; }

    public float ChanceAdjustment { get; private set; }

    public int RollAttempts { get; private set; }

    public int RollsSucceeded { get; private set; }

    public bool CanRoll =>
        (_modifierSpecification.MaxUsageCount is null || RollAttempts < _modifierSpecification.MaxUsageCount)
        && (_modifierSpecification.MaxActivations is null || RollsSucceeded < _modifierSpecification.MaxActivations);

    public float EffectiveChance
        => _modifierSpecification.Chance.HasValue ? Math.Clamp(_modifierSpecification.Chance.Value + ChanceAdjustment, 0, 1) : 1;

    public ModifierRollResult Roll(EngagementPhase phase, EngagementModifierRollCondition? condition)
    {
        if (Modifier.Phase != phase)
        {
            return ModifierRollResult.InvalidRoll;
        }

        // Roll once per window
        if (_activated is bool cached)
        {
            return cached ? ModifierRollResult.Active : ModifierRollResult.Failed;
        }

        if (_persisting)
        {
            return ModifierRollResult.Active;
        }

        if (!ConditionMet(phase, condition))
        {
            return ModifierRollResult.InvalidRoll;
        }

        // Exhausted: no RNG draw, no attempt recorded
        if (IsExhausted)
        {
            return _lastRollSucceeded is false
                ? ModifierRollResult.Failed
                : ModifierRollResult.Exhausted;
        }

        var success = EffectiveChance switch
        {
            <= 0 => false,
            >= 1 => true,
            _ => _probabilityProvider.Roller.Chance(EffectiveChance)
        };

        _activated = success;
        _lastRollSucceeded = success;
        RollAttempts++;

        if (!success)
        {
            return ModifierRollResult.Failed;
        }

        if (Modifier.Persistence is not EngagementModifierPersistence.None)
        {
            _persisting = true;
        }

        RollsSucceeded++;
        return ModifierRollResult.Activated;
    }

    public bool TryAdjustChance(float adjustment)
    {
        if (!_modifierSpecification.Chance.HasValue || _activated.HasValue || _persisting || IsExhausted)
        {
            return false;
        }

        ChanceAdjustment += adjustment;

        return true;
    }

    public void BeginStrike()
    {
        if (Modifier.RollFrequency is ModifierRollFrequency.Strike)
        {
            ClearActivation();
        }
    }

    #endregion

    #region Helpers

    private bool IsExhausted 
        => (_modifierSpecification.MaxUsageCount is int attempts && RollAttempts >= attempts) || (_modifierSpecification.MaxActivations is int activations && RollsSucceeded >= activations);

    private bool ConditionMet(EngagementPhase phase, EngagementModifierRollCondition? condition)
    {
        if (Modifier.Condition is EngagementModifierRollCondition.Always)
        {
            return true;
        }

        var effectiveCondition = condition ?? phase switch
        {
            EngagementPhase.Strike => EngagementModifierRollCondition.OnStrike,
            _ => null
        };

        return effectiveCondition == Modifier.Condition;
    }

    private void ClearActivation()
    {
        _activated = null;
        ChanceAdjustment = 0;
    }

    #endregion
}