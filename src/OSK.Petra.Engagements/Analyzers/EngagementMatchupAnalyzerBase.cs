using OSK.DataStructures;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Analyzers;

/// <summary>
/// Base for analyzers that resolve a matchup as a series of strikes, handling validation, modifier rolls, counter strikes, and strike classification.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>
/// A valid matchup runs in this order:
/// <list type="number">
/// <item>Modifiers roll for <see cref="EngagementPhase.Start"/>.</item>
/// <item>
/// For each of the striker's damage sources that can reach the strike distance: strike-frequency modifiers reset, modifiers roll for <see cref="EngagementPhase.PreStrike"/>,
/// <see cref="ProcessStrike"/> runs, and modifiers roll for <see cref="EngagementPhase.PostStrike"/>.
/// </item>
/// <item>If a counter strike was triggered, the striker and target swap and step 2 repeats.</item>
/// <item>Modifiers roll for <see cref="EngagementPhase.End"/>.</item>
/// </list>
/// </item>
/// <item>Instances hold counter-strike state while assessing, so one instance must not assess matchups concurrently.</item>
/// </list>
/// </remarks>
public abstract class EngagementMatchupAnalyzerBase : IEngagementMatchupAnalyzer
{
    #region Variables

    // Stand-in key for scenario-wide and matchup-wide modifiers, which aren't held by any composition.
    private static readonly EngagementComposition ScenarioModifierComposition = new DamageSourceComposition();

    private Tuple<EngagementParticipantSnapshot, EngagementParticipantSnapshot>? _counterStrikeMatchup;
    private int _counterStrikeChainCount = 0;

    #endregion

    #region IMatchupAnalyzer

    /// <inheritdoc/>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>When <see cref="ValidateMatchup"/> fails, no strikes or modifiers are processed and the assessment only carries the validation.</item>
    /// </list>
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="context"/> is <see langword="null"/>.</exception>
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

    /// <summary>
    /// Resolves a single strike from one damage source against the target.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>
    /// Implementations should roll <see cref="EngagementPhase.Strike"/> modifiers with <see cref="ProcessModifiers"/>, merge them into
    /// <paramref name="appliedModifiers"/>, and call <see cref="AttemptCounterStrike"/> if the target may strike back.
    /// </item>
    /// </list>
    /// </remarks>
    /// <param name="context">The matchup being assessed.</param>
    /// <param name="appliedModifiers">
    /// The modifiers applied so far in this strike, starting with the <see cref="EngagementPhase.PreStrike"/> results. Add the strike's own results here.
    /// </param>
    /// <param name="initiator">The participant striking. This is the original target during a counter strike.</param>
    /// <param name="source">The damage source used for this strike.</param>
    /// <param name="target">The participant being struck.</param>
    /// <returns>The result of the strike.</returns>
    protected abstract StrikeAssessment ProcessStrike(IEngagementMatchupContext context, Dictionary<EngagementComposition, List<AppliedEngagementModifier>> appliedModifiers,
        EngagementParticipantSnapshot initiator, DamageSourceSnapshot source, EngagementParticipantSnapshot target);

    /// <summary>
    /// Queues a counter strike from <paramref name="counterInitiator"/> if the options and the participant's chance allow it.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>
    /// The counter strike is skipped when any of these is true:
    /// <list type="bullet">
    /// <item><see cref="CounterStrikeOptions.Mode"/> is <see cref="CounterStrikeMode.None"/>, or no counter-strike options are set.</item>
    /// <item>The chain has reached <see cref="CounterStrikeOptions.MaxCounterStrikeDepth"/>. One depth is a counter and the reply to it.</item>
    /// <item>The mode is <see cref="CounterStrikeMode.TargetOnly"/> and a counter strike already happened in this matchup.</item>
    /// <item>None of the counter initiator's damage sources can reach the strike distance.</item>
    /// <item>The roll against <see cref="EngagementParticipantComposition.CounterStrikeChance"/> fails. A chance of 1 or more always succeeds, and 0 or less never does.</item>
    /// </list>
    /// </item>
    /// <item>A queued counter strike starts after the current striker has used all of its damage sources.</item>
    /// </list>
    /// </remarks>
    /// <param name="context">The matchup being assessed.</param>
    /// <param name="counterInitiator">The participant that would strike back.</param>
    /// <param name="target">The participant that would be struck back.</param>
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

    /// <summary>
    /// Rolls every modifier that applies to this point in the matchup and returns the ones that activated.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>
    /// Rolls scenario and matchup modifiers, the initiator's own modifiers, the modifiers on <paramref name="damageSource"/>, and the modifiers
    /// on the target's mitigators.
    /// </item>
    /// <item>Rollers that can no longer roll are skipped.</item>
    /// <item>An activated <see cref="IEngagementMatchupModifier"/> is applied to <paramref name="context"/> immediately.</item>
    /// <item>
    /// The result is keyed by the composition each modifier applies to. Scenario and matchup modifiers share one internal key,
    /// which <see cref="GetEffectiveAppliedModifiers"/> knows how to read.
    /// </item>
    /// </list>
    /// </remarks>
    /// <param name="context">The matchup being assessed.</param>
    /// <param name="initiator">The participant currently striking.</param>
    /// <param name="target">The participant currently being struck.</param>
    /// <param name="phase">The phase to roll for. Modifiers set to a different phase don't roll.</param>
    /// <param name="damageSource">The damage source in use, or <see langword="null"/> outside a strike.</param>
    /// <param name="condition">The event that just happened, or <see langword="null"/> when there isn't one. See <see cref="EngagementModifierRollCondition"/>.</param>
    /// <returns>The modifiers that newly activated, keyed by the composition they apply to.</returns>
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

    /// <summary>
    /// Runs every strike in the matchup, including counter strikes, following the order described on <see cref="EngagementMatchupAnalyzerBase"/>.
    /// </summary>
    /// <param name="context">The matchup being assessed.</param>
    /// <param name="matchupModifiers">Collects every modifier applied during the matchup.</param>
    /// <param name="initiator">The participant that strikes first.</param>
    /// <param name="target">The participant struck first.</param>
    /// <returns>The strikes in the order they happened.</returns>
    protected virtual IEnumerable<StrikeAssessment> ProcessStrikes(IEngagementMatchupContext context, Dictionary<EngagementComposition, List<AppliedEngagementModifier>> matchupModifiers, EngagementParticipantSnapshot initiator, EngagementParticipantSnapshot target)
    {
        matchupModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.Start));

        var assessments = new List<StrikeAssessment>();

        do
        {
            initiator = _counterStrikeMatchup?.Item1 ?? initiator;
            target = _counterStrikeMatchup?.Item2 ?? target;
            _counterStrikeMatchup = null;

            foreach (var damageSource in initiator.DamageSourceSnapshots.Where(source => source.Composition.StrikeRange.Contains(context.StrikeDistance)))
            {
                context.BeginStrike();

                var strikeModifiers = new Dictionary<EngagementComposition, List<AppliedEngagementModifier>>();

                var pre = ProcessModifiers(context, initiator, target, EngagementPhase.PreStrike, damageSource.Composition);
                strikeModifiers.Merge(pre);
                matchupModifiers.Merge(pre);

                var assessment = ProcessStrike(context, strikeModifiers, initiator, damageSource, target);

                var post = ProcessModifiers(context, initiator, target, EngagementPhase.PostStrike, damageSource.Composition);
                matchupModifiers.Merge(post);
                // PostStrike results are only recorded for the matchup, because the strike's assessment has already been built.

                assessments.Add(assessment);
            }
        } while (_counterStrikeMatchup is not null);

        matchupModifiers.Merge(ProcessModifiers(context, initiator, target, EngagementPhase.End));
        return assessments;
    }

    /// <summary>
    /// Classifies a strike by the share of its base damage that got through.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The share is <paramref name="trueDamage"/> divided by <paramref name="baseDamage"/>. See <see cref="StrikeClassification"/> for the thresholds.</item>
    /// <item>A base damage of 0 or less is always <see cref="StrikeClassification.Mitigated"/>.</item>
    /// </list>
    /// </remarks>
    /// <param name="trueDamage">The damage dealt after criticals and mitigation.</param>
    /// <param name="baseDamage">The damage rolled before criticals and mitigation.</param>
    /// <returns>The classification of the strike.</returns>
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

    /// <summary>
    /// Checks whether the matchup can be resolved.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>
    /// Checks are made in this order, and the first failure is returned:
    /// <list type="number">
    /// <item><see cref="MatchupStatus.InvalidMatchup"/>: the initiator has no damage sources.</item>
    /// <item><see cref="MatchupStatus.OutOfRange"/>: none of the initiator's damage sources has a strike range that contains the distance.</item>
    /// <item><see cref="MatchupStatus.Prohibited"/>: the matchup is friendly fire that <see cref="Options.ScenarioMatchupOptions.FriendlyFireMode"/> doesn't allow.</item>
    /// </list>
    /// </item>
    /// </list>
    /// </remarks>
    /// <param name="context">The matchup being assessed.</param>
    /// <returns>The validation result.</returns>
    protected virtual MatchupValidation ValidateMatchup(IEngagementMatchupContext context)
    {
        if (context.Initiator is { DamageSourceSnapshots: null or { Count: 0 } })
        {
            return new MatchupValidation(MatchupStatus.InvalidMatchup, "The initiator must contain a damage source.");
        }
        if (context.Initiator.DamageSourceSnapshots.All(source => !source.Composition.StrikeRange.Contains(context.StrikeDistance)))
        {
            return new MatchupValidation(MatchupStatus.OutOfRange, $"The initiator has no damage sources that can strike at the distance required ({context.StrikeDistance}).");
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

    /// <summary>
    /// Checks whether two participants are on the same side.
    /// </summary>
    /// <param name="initiator">The participant striking.</param>
    /// <param name="target">The participant being struck.</param>
    /// <returns><see langword="true"/> if they share an owner, or both have the same non-null team.</returns>
    protected bool IsFriendlyFire(IEngagementParticipant initiator, IEngagementParticipant target)
        => initiator.OwnerId == target.OwnerId || (initiator.TeamId is { } teamId && target.TeamId == teamId);

    /// <summary>
    /// Gets the modifiers applied to <paramref name="entity"/>, followed by every scenario-wide and matchup-wide modifier that was applied.
    /// </summary>
    /// <param name="appliedModifiers">The applied modifiers, as returned by <see cref="ProcessModifiers"/>.</param>
    /// <param name="entity">The composition to get modifiers for.</param>
    /// <returns>The entity's modifiers, then the scenario and matchup modifiers.</returns>
    protected IEnumerable<AppliedEngagementModifier> GetEffectiveAppliedModifiers(Dictionary<EngagementComposition, List<AppliedEngagementModifier>> appliedModifiers, EngagementComposition entity)
    {
        var entityModifiers = appliedModifiers.TryGetValue(entity, out var modifiers) ? modifiers : [];
        var scenarioModifiers = appliedModifiers.TryGetValue(ScenarioModifierComposition, out var scenario) ? scenario : [];

        return entityModifiers.Concat(scenarioModifiers);
    }

    #endregion
}
