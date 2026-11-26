using OSK.Petra.Engagements.Models;
using OSK.Petra.Probabilities;
using OSK.Petra.Probabilities.Ports;
using System;

namespace OSK.Petra.Engagements.Internal.Services;

internal class ModifierRoller : IModifierRoller
{
    #region Variables

    private readonly ProbabilityProvider _random;

    // Result of the roll for the current window (window length is Modifier.RollFrequency)
    private bool? _activated;

    // A successful activation is still in force (length is Modifier.Persistence)
    private bool _persisting;

    #endregion

    #region Constructors

    public ModifierRoller(EngagementModifier modifier, ProbabilityProvider random)
    {
        Modifier = modifier ?? throw new ArgumentNullException(nameof(modifier));
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public ModifierRoller(EngagementModifier modifier, EngagementParticipant holder, object entity, ProbabilityProvider random)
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

    public EngagementModifier Modifier { get; }

    public EngagementParticipant? Holder { get; }

    public object? Entity { get; }

    public float ChanceAdjustment { get; private set; }

    public int RollAttempts { get; private set; }

    public int RollsSucceeded { get; private set; }

    public bool CanRoll => Modifier.MaxUsageCount is null && Modifier.MaxActivations is null
        || (Modifier.MaxUsageCount.HasValue && Modifier.MaxUsageCount < RollAttempts) || (Modifier.MaxActivations.HasValue && Modifier.MaxActivations < RollsSucceeded);

    public float EffectiveChance
        => Modifier.Chance.HasValue ? Math.Clamp(Modifier.Chance.Value + ChanceAdjustment, 0, 1) : 1;

    public ModifierRollResult Roll(EngagementPhase phase, EngagementModifierRollCondition? condition)
    {
        if (Modifier.Phase != phase)
        {
            return ModifierRollResult.NotEligible;
        }

        // An active persistent effect never rolls, counts nothing, and ignores caps and conditions.
        // It stays in force even if the random is exhausted.
        if (_persisting)
        {
            return ModifierRollResult.Active;
        }

        if (!ConditionMet(condition))
        {
            return ModifierRollResult.NotEligible;
        }

        // Roll once per window
        if (_activated is bool cached)
        {
            return cached ? ModifierRollResult.Active : ModifierRollResult.Failed;
        }

        // Exhausted: no RNG draw, no attempt recorded
        if (IsExhausted)
        {
            return ModifierRollResult.Exhausted;
        }

        var success = EffectiveChance switch
        {
            <= 0 => false,
            >= 1 => true,
            _ => _random.Roller.Chance(EffectiveChance)
        };

        _activated = success;
        RollAttempts++;

        if (!success)
        {
            return ModifierRollResult.Failed;
        }

        RollsSucceeded++;
        if (Modifier.Persistence is not EngagementModifierPersistence.None)
        {
            _persisting = true;
        }

        return ModifierRollResult.Activated;
    }

    public bool TryAdjustChance(float adjustment)
    {
        if (!Modifier.Chance.HasValue || _activated.HasValue || _persisting || IsExhausted)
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
        => (Modifier.MaxUsageCount is int attempts && RollAttempts >= attempts) || (Modifier.MaxActivations is int activations && RollsSucceeded >= activations);

    private bool ConditionMet(EngagementModifierRollCondition? condition)
        => Modifier.Condition is EngagementModifierRollCondition.Always || condition == Modifier.Condition;

    private void ClearActivation()
    {
        _activated = null;
        ChanceAdjustment = 0;
    }

    #endregion
}