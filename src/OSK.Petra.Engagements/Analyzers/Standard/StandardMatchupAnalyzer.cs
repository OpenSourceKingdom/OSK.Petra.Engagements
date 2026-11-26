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

    protected override StrikeAssessment ProcessStrike(IEngagementMatchupContext context, Dictionary<object?, List<AppliedEngagementModifier>> appliedModifiers, EngagementParticipant initiator, DamageSource source, EngagementParticipant target)
    {
        var baseDamage = context.ProbabilityRoller.Roll(source.DamageRange);
        var isCritical = context.ProbabilityRoller.Chance(source.CriticalChance);
        var damageMultiplier = isCritical ? context.ProbabilityRoller.Roll(source.CriticalMultiplier) : 1;

        var trueDamage = baseDamage * damageMultiplier;

        var mitigations = new List<StrikeMitigation>();

        foreach (var mitigator in target.DamageMitigators)
        {
            var protection = context.ProbabilityRoller.Roll(mitigator.ProtectionRange);
            var effectiveness = damageEvaluator.EvaluateEffectiveness(source, mitigator);

            var weighted = trueDamage * effectiveness;

            var protectionApplied = Math.Min(protection, weighted);
            var damageOut = weighted - protectionApplied;

            mitigations.Add(new StrikeMitigation
            {
                Mitigator = mitigator,
                Protection = protection,
                StrikeEffectiveness = effectiveness,
                AppliedProtection = protectionApplied
            });

            trueDamage = damageOut;
        }

        appliedModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Strike, source, EngagementModifierRollCondition.OnStrike));
        if (baseDamage != trueDamage)
        {
            appliedModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Strike, source, EngagementModifierRollCondition.OnDamageMitigated));
        }
        if (trueDamage > 0)
        {
            appliedModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Strike, source, EngagementModifierRollCondition.OnDamageIncurred));
        }
        if (isCritical)
        {
             appliedModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Strike, source, EngagementModifierRollCondition.OnCritical));
        }

        AttemptCounterStrike(context, target, initiator);

        return new()
        {
            Striker = initiator,
            Target = target,
            Impact = new()
            {
                DamageSource = source.Entity,
                Damage = baseDamage,
                DamageMultiplier = damageMultiplier,
                AppliedModifiers = appliedModifiers.TryGetValue(source.Entity, out var sourceModifiers) ? sourceModifiers : []
            },
            Mitigations = [.. mitigations.Select(m => new StrikeMitigation() 
            {
                Mitigator = m.Mitigator,
                Protection = m.Protection,
                StrikeEffectiveness = m.StrikeEffectiveness,
                AppliedProtection = m.AppliedProtection,
                AppliedModifiers = appliedModifiers.TryGetValue(m.Mitigator, out var mitigatorModifiers) ? mitigatorModifiers : []
            })],
            TrueDamage = baseDamage,
            Classification = ClassifyStrike(trueDamage, baseDamage)
        };
    }

    #endregion
}
