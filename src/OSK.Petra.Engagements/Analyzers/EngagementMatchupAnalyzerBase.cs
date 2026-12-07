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

    private static readonly EngagementComposition ScenarioModifierComposition = new DamageSourceComposition();

    private Tuple<EngagementParticipantSnapshot, EngagementParticipantSnapshot>? _counterStrikeMatchup;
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
        _counterStrikeChainCount = 0;
        var appliedModifiers = new Dictionary<EngagementComposition, List<AppliedEngagementModifier>>();

        return new()
        {
            Validation = validation,
            Initiator = context.Initiator.Participant,
            Target = context.Target.Participant,
            StrikeAssessments = validation.IsValid
                ? [.. ProcessStrikes(context, appliedModifiers, context.Initiator, context.Target)]
                : [],
            ModifiersAppliedToInitiator = [..GetEffectiveAppliedModifiers(appliedModifiers, context.Initiator.Composition)],
            ModifiersAppliedToTarget = [..GetEffectiveAppliedModifiers(appliedModifiers, context.Target.Composition)],
        };
    }

    #endregion

    #region Helpers

    protected abstract StrikeAssessment ProcessStrike(IEngagementMatchupContext context, Dictionary<EngagementComposition, List<AppliedEngagementModifier>> appliedModifiers, 
        EngagementParticipantSnapshot initiator, DamageSourceSnapshot source, EngagementParticipantSnapshot target);

    protected void AttemptCounterStrike(IEngagementMatchupContext context, EngagementParticipantSnapshot counterInitiator, EngagementParticipantSnapshot target)
    {
        var counterStrikeDepth = _counterStrikeChainCount / 2;
        if (context.Options?.CounterStrikeOptions is not { Mode: not CounterStrikeMode.None } || counterStrikeDepth >= (context.Options?.CounterStrikeOptions?.MaxCounterStrikeDepth ?? 0))
        {
            return;
        }
        if (context.Options?.CounterStrikeOptions.Mode is CounterStrikeMode.TargetOnly && _counterStrikeChainCount >= 1)
        {
            return;
        }
        if (counterInitiator.DamageSourceSnapshots is not { Count: >0 } || counterInitiator.DamageSourceSnapshots.All(source => !source.Composition.StrikeRange.Contains(context.StrikeDistance)))
        {
            return;
        }

        var performCounter = counterInitiator.Composition.CounterStrikeChance > 0
            ? counterInitiator.Composition.CounterStrikeChance >= 1 ? true : context.ProbabilityRoller.Chance(counterInitiator.Composition.CounterStrikeChance)
            : false;
        if (performCounter)
        {
            _counterStrikeMatchup = new(counterInitiator, target);
            _counterStrikeChainCount++;
        }
    }

    protected virtual Dictionary<EngagementComposition, List<AppliedEngagementModifier>> ProcessModifiers(IEngagementMatchupContext context, EngagementParticipantSnapshot initiator,
        EngagementParticipantSnapshot target, EngagementPhase phase, DamageSourceComposition? damageSource = null, EngagementModifierRollCondition? condition = null)
    {
        var appliedModifiers = new Dictionary<EngagementComposition, List<AppliedEngagementModifier>>();
        void RollModifiers(EngagementComposition entity, IEnumerable<IModifierRoller> rollers)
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

                    if (modifierRoller.Modifier is IEngagementMatchupModifier matchupModifier)
                    {
                        matchupModifier.Modify(context);
                    }
                }
            }
        }

        RollModifiers(ScenarioModifierComposition, context.ModifierDetails.ScenarioModifiers);
        RollModifiers(ScenarioModifierComposition, context.ModifierDetails.MatchupModifiers);

        var initiatorLookup = context.ModifierDetails.GetParticipantModifierLookup(initiator.Participant);
        if (initiatorLookup.TryGetValue(initiator.Composition, out var initiatorModifiers))
        {
            RollModifiers(initiator.Composition, initiatorModifiers);
        }
        if (damageSource is not null && initiatorLookup.TryGetValue(damageSource, out var damageSourceModifiers))
        {
            RollModifiers(damageSource, damageSourceModifiers);
        }

        var targetLookup = context.ModifierDetails.GetParticipantModifierLookup(target.Participant);
        var mitigators = target.MitigatorSnapshots ?? [];
        foreach (var mitigator in mitigators)
        {
            if (targetLookup.TryGetValue(mitigator.Composition, out var mitigatorModifiers))
            {
                RollModifiers(mitigator.Composition, mitigatorModifiers);
            }
        }

        return appliedModifiers;
    }

    protected virtual IEnumerable<StrikeAssessment> ProcessStrikes(IEngagementMatchupContext context, Dictionary<EngagementComposition, List<AppliedEngagementModifier>> matchupModifiers, EngagementParticipantSnapshot initiator, EngagementParticipantSnapshot target)
    {
        matchupModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Start));

        var assessments = new List<StrikeAssessment>();

        do
        {
            initiator = _counterStrikeMatchup?.Item1 ?? initiator;
            target = _counterStrikeMatchup?.Item2 ?? target;
            _counterStrikeMatchup = null;

            foreach (var damageSource in initiator.DamageSourceSnapshots)
            {
                context.BeginStrike();

                var strikeModifiers = new Dictionary<EngagementComposition, List<AppliedEngagementModifier>>();

                var pre = ProcessModifiers(context, initiator, target, EngagementPhase.PreStrike, damageSource.Composition);
                strikeModifiers.Merge(pre);
                matchupModifiers.Merge(pre);

                var assessment = ProcessStrike(context, strikeModifiers, initiator, damageSource, target);

                var post = ProcessModifiers(context, initiator, target, EngagementPhase.PostStrike, damageSource.Composition);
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
        if (context.Initiator is { DamageSourceSnapshots: null or { Count: 0 } })
        {
            return new MatchupValidation(MatchupStatus.InvalidMatchup, "The initiator must contain a damage source.");
        }
        if (context.Initiator.DamageSourceSnapshots.All(source => !source.Composition.StrikeRange.Contains(context.StrikeDistance)))
        {
            return new MatchupValidation(MatchupStatus.OutOfRange, $"The initiator has no damage sources that can stike at the distance required ({context.StrikeDistance}).");
        }
        if (context.Options is { FriendlyFireMode: not FriendlyFireMode.Unrestricted })
        {
            var isFriendlyFire = IsFriendlyFire(context.Initiator.Participant, context.Target.Participant);
            var message = context.Options.FriendlyFireMode switch
            {
                FriendlyFireMode.Disallowed when isFriendlyFire => "Friendly fire is not allowed.",
                FriendlyFireMode.OwnerAllowed when isFriendlyFire && context.Initiator.Participant.OwnerId != context.Target.Participant.OwnerId => "Friendly fire on team is not allowed.",
                FriendlyFireMode.TeamAllowed when isFriendlyFire && context.Initiator.Participant.OwnerId == context.Target.Participant.OwnerId => "Friendly fire on the same owner is not allowed.",
                _ => null
            };

            if (!string.IsNullOrWhiteSpace(message))
            {
                return new MatchupValidation(MatchupStatus.Prohibited, message);
            }
        }

        return new MatchupValidation(MatchupStatus.Valid);
    }

    protected bool IsFriendlyFire(IEngagementParticipant initiator, IEngagementParticipant target)
        => initiator.OwnerId == target.OwnerId || (initiator.TeamId is { } teamId && target.TeamId == teamId);

    protected IEnumerable<AppliedEngagementModifier> GetEffectiveAppliedModifiers(Dictionary<EngagementComposition, List<AppliedEngagementModifier>> appliedModifiers, EngagementComposition entity)
    {
        var entityModifiers = appliedModifiers.TryGetValue(entity, out var modifiers) ? modifiers : [];
        var scenarioModifiers = appliedModifiers.TryGetValue(ScenarioModifierComposition, out var scenario) ? scenario : [];

        return entityModifiers.Concat(scenarioModifiers);
    }

    #endregion
}
