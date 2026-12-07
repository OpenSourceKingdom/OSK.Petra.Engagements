using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Analyzers.Standard;

/// <summary>
/// The default analyzer. Each strike rolls damage, may land a critical, and is then reduced by each of the target's mitigators in turn.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>
/// For each strike:
/// <list type="number">
/// <item>Base damage is rolled from <see cref="DamageSourceComposition.DamageRange"/>.</item>
/// <item>
/// A critical is rolled against <see cref="DamageSourceComposition.CriticalChance"/>. On success, the damage is multiplied by a roll
/// from <see cref="DamageSourceComposition.CriticalMultiplier"/>.
/// </item>
/// <item>
/// For each mitigator, in order, the remaining damage is multiplied by the <see cref="IDamageEvaluator"/> effectiveness, and then a protection
/// roll from <see cref="MitigatorComposition.ProtectionRange"/> is subtracted. Damage never goes below 0.
/// </item>
/// <item>
/// <see cref="EngagementPhase.Strike"/> modifiers roll for <see cref="EngagementModifierRollCondition.OnStrike"/>, then for each other condition that happened.
/// </item>
/// <item>The target may counter strike.</item>
/// </list>
/// </item>
/// </list>
/// </remarks>
/// <param name="damageEvaluator">Decides how effective each damage source is against each mitigator. Consumers must register one.</param>
public class StandardMatchupAnalyzer(IDamageEvaluator damageEvaluator)
    : EngagementMatchupAnalyzerBase
{
    #region EngagementMatchupAnalyzerBase Overrides

    /// <inheritdoc/>
    protected override StrikeAssessment ProcessStrike(IEngagementMatchupContext context, 
        Dictionary<EngagementComposition, List<AppliedEngagementModifier>> appliedModifiers, EngagementParticipantSnapshot initiator, DamageSourceSnapshot source,
        EngagementParticipantSnapshot target)
    {
        var baseDamage = context.ProbabilityRoller.Roll(source.Composition.DamageRange);
        var isCritical = context.ProbabilityRoller.Chance(source.Composition.CriticalChance);
        var damageMultiplier = isCritical ? context.ProbabilityRoller.Roll(source.Composition.CriticalMultiplier) : 1;

        var trueDamage = baseDamage * damageMultiplier;
        var damageBeforeMitigation = trueDamage;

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
        if (trueDamage < damageBeforeMitigation)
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
            TrueDamage = trueDamage,
            Classification = ClassifyStrike(trueDamage, baseDamage)
        };
    }

    #endregion
}
