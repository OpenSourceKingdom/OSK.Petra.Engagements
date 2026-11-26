using OSK.DataStructures;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Analyzers;

public abstract class EngagementMatchupAnalyzerBase : IEngagementMatchupAnalyzer
{
    #region Variables

    private Tuple<EngagementParticipant, EngagementParticipant>? _counterStrikeMatchup;
    private int _counterStrikeChainCount = 0;

    #endregion

    #region IMatchupAnalyzer

    public MatchupAssessment AssessMatchup(IEngagementMatchupContext context)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        var validation = ValidateMatchup(context);

        var appliedModifiers = new Dictionary<object?, List<AppliedEngagementModifier>>();

        return new()
        {
            Validation = validation,
            Initiator = context.Initiator,
            Target = context.Target,
            StrikeAssessments = validation.IsValid
                ? [.. ProcessStrikes(context, appliedModifiers, context.Initiator, context.Target)]
                : [],
            ModifiersAppliedToInitiator = appliedModifiers.TryGetValue(context.Initiator.Entity, out var initiatorModifiers) ? initiatorModifiers : [],
            ModifiersAppliedToTarget = appliedModifiers.TryGetValue(context.Target.Entity, out var targetModifiers) ? targetModifiers : [],
        };
    }

    #endregion

    #region Helpers

    protected void AttemptCounterStrike(IEngagementMatchupContext context, EngagementParticipant counterInitiator, EngagementParticipant target)
    {
        var counterStrikeDepth = _counterStrikeChainCount / 2;
        if (context.Options.CounterStrikeOptions is not { Mode: not CounterStrikeMode.None } || counterStrikeDepth >= context.Options.CounterStrikeOptions.MaxCounterStrikeDepth)
        {
            return;
        }
        if (context.Options.CounterStrikeOptions.Mode is CounterStrikeMode.TargetOnly && _counterStrikeChainCount >= 1)
        {
            return;
        }
        if (counterInitiator.DamageSources is not { Count: >0 } || counterInitiator.DamageSources.All(source => !source.StrikeRange.Contains(context.StrikeDistance)))
        {
            return;
        }

        var performCounter = counterInitiator.CounterStrikeChance > 0
            ? counterInitiator.CounterStrikeChance >= 1 ? true : context.ProbabilityRoller.Chance(counterInitiator.CounterStrikeChance)
            : false;
        if (performCounter)
        {
            _counterStrikeMatchup = new(counterInitiator, target);
            _counterStrikeChainCount++;
        }
    }

    protected abstract StrikeAssessment ProcessStrike(IEngagementMatchupContext context, Dictionary<object?, List<AppliedEngagementModifier>> appliedModifiers, EngagementParticipant initiator, DamageSource source, EngagementParticipant target);

    protected virtual Dictionary<object?, List<AppliedEngagementModifier>> ProcessModifiers(IEngagementMatchupContext context, EngagementParticipant initiator, EngagementParticipant target, 
        EngagementPhase phase, DamageSource? damageSource = null, EngagementModifierRollCondition? condition = null)
    {
        var appliedModifiers = new Dictionary<object?, List<AppliedEngagementModifier>>();
        void RollModifiers(object? entity, IEnumerable<IModifierRoller> rollers)
        {
            foreach (var modifierRoller in rollers.Where(roller => roller.CanRoll))
            {
                if (modifierRoller.Roll(phase, condition) is ModifierRollResult.Activated)
                {
                    if (!appliedModifiers.TryGetValue(entity, out var appliedEntityModifiers))
                    {
                        appliedEntityModifiers = [];
                        appliedModifiers[entity] = appliedEntityModifiers;
                    }

                    appliedEntityModifiers.Add(new(modifierRoller.Modifier, modifierRoller.Holder)
                    {
                        UsageAttempts = modifierRoller.RollAttempts,
                        AppliedCount = modifierRoller.RollsSucceeded
                    });

                    if (modifierRoller.Modifier.Entity is IEngagementMatchupModifier matchupModifier)
                    {
                        matchupModifier.Modify(context);
                    }
                }
            }
        }

        RollModifiers(null, context.ModifierDetails.ScenarioModifiers);
        RollModifiers(null, context.ModifierDetails.MatchupModifiers);

        var initiatorLookup = context.ModifierDetails.GetParticipantModifierLookup(initiator);
        if (initiatorLookup.TryGetValue(initiator.Entity, out var initiatorModifiers))
        {
            RollModifiers(initiator.Entity, initiatorModifiers);
        }
        if (damageSource is not null && initiatorLookup.TryGetValue(damageSource.Entity, out var damageSourceModifiers))
        {
            RollModifiers(damageSource, damageSourceModifiers);
        }

        var targetLookup = context.ModifierDetails.GetParticipantModifierLookup(target);
        var mitigators = target.DamageMitigators ?? [];
        foreach (var mitigator in mitigators)
        {
            if (targetLookup.TryGetValue(mitigator, out var mitigatorModifiers))
            {
                RollModifiers(mitigator, mitigatorModifiers);
            }
        }

        return appliedModifiers;
    }

    protected virtual IEnumerable<StrikeAssessment> ProcessStrikes(IEngagementMatchupContext context, Dictionary<object?, List<AppliedEngagementModifier>> matchupModifiers,
        EngagementParticipant initiator, EngagementParticipant target)
    {
        matchupModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Start));

        var assessments = new List<StrikeAssessment>();

        do
        {
            initiator = _counterStrikeMatchup?.Item1 ?? initiator;
            target = _counterStrikeMatchup?.Item2 ?? target;
            _counterStrikeMatchup = null;

            foreach (var damageSource in initiator.DamageSources)
            {
                context.BeginStrike();

                var strikeModifiers = new Dictionary<object?, List<AppliedEngagementModifier>>();

                var pre = ProcessModifiers(context, initiator, target, EngagementPhase.PreStrike, damageSource);
                strikeModifiers.Merge(pre);
                matchupModifiers.Merge(pre);

                var assessment = ProcessStrike(context, strikeModifiers, initiator, damageSource, target);

                var post = ProcessModifiers(context, initiator, target, EngagementPhase.PostStrike, damageSource);
                matchupModifiers.Merge(post);
                // see the PostStrike note below for getting `post` into the assessment

                assessments.Add(assessment);
            }
        } while (_counterStrikeMatchup is not null);

        matchupModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.End));
        return assessments;
    }

    protected virtual StrikeClassification ClassifyStrike(float trueDamage, float baseDamage)
    {
        // Nothing to classify against. No damage was ever available.
        if (baseDamage <= 0)
        {
            return StrikeClassification.Mitigated;
        }

        var penetration = Math.Max(trueDamage / baseDamage, 0f);

        if (penetration <= 0f)
        {
            return StrikeClassification.Mitigated;
        }
        if (penetration <= 0.25f)
        {
            return StrikeClassification.Ineffective;
        }
        if (penetration <= 0.75f)
        {
            return StrikeClassification.Normal;
        }
        if (penetration < 1f)
        {
            return StrikeClassification.Effective;
        }

        return StrikeClassification.OverMatch;   // nothing was mitigated
    }

    protected virtual MatchupValidation ValidateMatchup(IEngagementMatchupContext context)
    {
        if (context.Initiator is { DamageSources: null or { Count: 0 } })
        {
            return new MatchupValidation(MatchupStatus.InvalidMatchup, "The initiator must contain a damage source.");
        }
        if (context.Initiator.DamageSources.All(source => !source.StrikeRange.Contains(context.StrikeDistance)))
        {
            return new MatchupValidation(MatchupStatus.OutOfRange, $"The initiator has no damage sources that can stike at the distance required ({context.StrikeDistance}).");
        }
        if (context.Options.FriendlyFireMode is not FriendlyFireMode.Unrestricted)
        {
            var isFriendlyFire = IsFriendlyFire(context.Initiator, context.Target);
            var message = context.Options.FriendlyFireMode switch
            {
                FriendlyFireMode.Disallowed when isFriendlyFire => "Friendly fire is not allowed.",
                FriendlyFireMode.OwnerAllowed when isFriendlyFire && context.Initiator.OwnerId != context.Target.OwnerId => "Friendly fire on team is not allowed.",
                FriendlyFireMode.TeamAllowed when isFriendlyFire && context.Initiator.OwnerId == context.Target.OwnerId => "Friendly fire on the same owner is not allowed.",
                _ => null
            };

            if (!string.IsNullOrWhiteSpace(message))
            {
                return new MatchupValidation(MatchupStatus.Prohibited, message);
            }
        }

        return new MatchupValidation(MatchupStatus.Resolved);
    }

    protected bool IsFriendlyFire(EngagementParticipant initiator, EngagementParticipant target)
        => initiator.OwnerId == target.OwnerId || (initiator.TeamId is { } teamId && target.TeamId == teamId);

    #endregion
}
