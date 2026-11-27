using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Analyzers.Standard;

public class StandardMatchupAnalyzer(IDamageEvaluator damageEvaluator)
    : EngagementMatchupAnalyzerBase
{
    #region EngagementMatchupAnalyzerBase Overrides

    protected override StrikeAssessment ProcessStrike(IEngagementMatchupContext context, 
        Dictionary<EngagementComposition?, List<AppliedEngagementModifier>> appliedModifiers, EngagementParticipantSnapshot initiator, DamageSourceSnapshot source,
        EngagementParticipantSnapshot target)
    {
        var baseDamage = context.ProbabilityRoller.Roll(source.Composition.DamageRange);
        var isCritical = context.ProbabilityRoller.Chance(source.Composition.CriticalChance);
        var damageMultiplier = isCritical ? context.ProbabilityRoller.Roll(source.Composition.CriticalMultiplier) : 1;

        var trueDamage = baseDamage * damageMultiplier;

        var mitigations = new List<(DamageMitigatorSnapshot Snapshot, StrikeMitigation Mitigation)>();

        foreach (var mitigator in target.MitigatorSnapshots)
        {
            var protection = context.ProbabilityRoller.Roll(mitigator.Composition.ProtectionRange);
            var effectiveness = damageEvaluator.EvaluateEffectiveness(source.Source, mitigator.Mitigator);

            var weighted = trueDamage * effectiveness;

            var protectionApplied = Math.Min(protection, weighted);
            var damageOut = weighted - protectionApplied;

            mitigations.Add((mitigator, new StrikeMitigation
            {
                Mitigator = mitigator.Mitigator,
                Protection = protection,
                StrikeEffectiveness = effectiveness,
                AppliedProtection = protectionApplied
            }));

            trueDamage = damageOut;
        }

        appliedModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Strike, source.Composition, EngagementModifierRollCondition.OnStrike));
        if (baseDamage != trueDamage)
        {
            appliedModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Strike, source.Composition, EngagementModifierRollCondition.OnDamageMitigated));
        }
        if (trueDamage > 0)
        {
            appliedModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Strike, source.Composition, EngagementModifierRollCondition.OnDamageIncurred));
        }
        if (isCritical)
        {
             appliedModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Strike, source.Composition, EngagementModifierRollCondition.OnCritical));
        }

        AttemptCounterStrike(context, target, initiator);

        return new()
        {
            Striker = initiator.Participant,
            Target = target.Participant,
            Impact = new()
            {
                DamageSource = source.Source,
                Damage = baseDamage,
                DamageMultiplier = damageMultiplier,
                AppliedModifiers = appliedModifiers.TryGetValue(source.Composition, out var sourceModifiers) ? sourceModifiers : []
            },
            Mitigations = [.. mitigations.Select(m => new StrikeMitigation() 
            {
                Mitigator = m.Snapshot.Mitigator,
                Protection = m.Mitigation.Protection,
                StrikeEffectiveness = m.Mitigation.StrikeEffectiveness,
                AppliedProtection = m.Mitigation.AppliedProtection,
                AppliedModifiers = appliedModifiers.TryGetValue(m.Snapshot.Composition, out var mitigatorModifiers) ? mitigatorModifiers : []
            })],
            TrueDamage = baseDamage,
            Classification = ClassifyStrike(trueDamage, baseDamage)
        };
    }

    #endregion
}
