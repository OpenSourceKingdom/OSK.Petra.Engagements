using OSK.Petra.Engagements.Enumerators.Fixed;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements;

/// <summary>
/// Shorthand overloads for building scenarios with an <see cref="IEngagementScenarioCreator"/>.
/// </summary>
public static class EngagementScenarioCreatorExtensions
{
    extension(IEngagementScenarioCreator creator)
    {
        /// <summary>
        /// Adds a one-on-one matchup between a single damage source and a single mitigator.
        /// </summary>
        /// <remarks>
        /// Each side is wrapped in a new <see cref="EngagementParticipant"/>. The initiator gets owner 0 and the target gets owner 1,
        /// so the matchup is never friendly fire.
        /// </remarks>
        /// <param name="initiator">The damage source that strikes.</param>
        /// <param name="target">The mitigator that is struck.</param>
        /// <param name="distance">The distance between the two sides. Negative values are treated as 0.</param>
        /// <returns>The same creator, for chaining.</returns>
        public IEngagementScenarioCreator WithMatchup(IDamageSource initiator, IDamageMitigator target, float distance = 0)
            => creator.WithMatchup(new(new EngagementParticipant(0, [initiator]), new EngagementParticipant(1, [target]), distance));

        /// <summary>
        /// Adds a one-on-one matchup between a single damage source and a single mitigator, assessed by <typeparamref name="TAnalyzer"/>.
        /// </summary>
        /// <remarks>Participants are created the same way as in <see cref="WithMatchup(IEngagementScenarioCreator, IDamageSource, IDamageMitigator, float)"/>.</remarks>
        /// <typeparam name="TAnalyzer">The analyzer that assesses this matchup, overriding the scenario and system defaults.</typeparam>
        /// <param name="initiator">The damage source that strikes.</param>
        /// <param name="target">The mitigator that is struck.</param>
        /// <param name="distance">The distance between the two sides. Negative values are treated as 0.</param>
        /// <returns>The same creator, for chaining.</returns>
        public IEngagementScenarioCreator WithMatchup<TAnalyzer>(IDamageSource initiator, IDamageMitigator target, float distance = 0)
            where TAnalyzer : IEngagementMatchupAnalyzer
            => creator.WithMatchup(new EngagementMatchup(new EngagementParticipant(0, [initiator]), new EngagementParticipant(1, [target]), distance).WithAnalyzer<TAnalyzer>());

        /// <summary>
        /// Adds a one-on-one matchup for each source and mitigator pair, all at the same distance.
        /// </summary>
        /// <remarks>
        /// Every pair gets its own new participants (owner 0 and owner 1), so pairs never share modifiers or state with each other.
        /// </remarks>
        /// <param name="matchups">The source and mitigator pairs.</param>
        /// <param name="distance">The distance used for every pair. Negative values are treated as 0.</param>
        /// <returns>The same creator, for chaining.</returns>
        public IEngagementScenarioCreator WithMatchups(IEnumerable<(IDamageSource Initiator, IDamageMitigator Target)> matchups, float distance = 0)
            => creator.WithMatchups(matchups.Select(matchup => new EngagementMatchup(new EngagementParticipant(0, [matchup.Initiator]), new EngagementParticipant(1, [matchup.Target]), distance)));

        /// <summary>
        /// Adds a one-on-one matchup for each source and mitigator pair, all at the same distance and assessed by <typeparamref name="TAnalyzer"/>.
        /// </summary>
        /// <typeparam name="TAnalyzer">The analyzer that assesses these matchups, overriding the scenario and system defaults.</typeparam>
        /// <param name="matchups">The source and mitigator pairs.</param>
        /// <param name="distance">The distance used for every pair. Negative values are treated as 0.</param>
        /// <returns>The same creator, for chaining.</returns>
        public IEngagementScenarioCreator WithMatchups<TAnalyzer>(IEnumerable<(IDamageSource Initiator, IDamageMitigator Target)> matchups, float distance = 0)
            where TAnalyzer : IEngagementMatchupAnalyzer
            => creator.WithMatchups(matchups.Select(matchup
                => new EngagementMatchup(new EngagementParticipant(0, [matchup.Initiator]), new EngagementParticipant(1, [matchup.Target]), distance).WithAnalyzer<TAnalyzer>()));

        /// <summary>
        /// Adds a matchup between two participants.
        /// </summary>
        /// <param name="initiator">The participant that strikes first.</param>
        /// <param name="target">The participant that is struck.</param>
        /// <param name="distance">The distance between the participants. Negative values are treated as 0.</param>
        /// <returns>The same creator, for chaining.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="initiator"/> or <paramref name="target"/> is <see langword="null"/>.</exception>
        public IEngagementScenarioCreator WithMatchup(IEngagementParticipant initiator, IEngagementParticipant target, float distance = 0)
            => creator.WithMatchup(new(initiator, target, distance));

        /// <summary>
        /// Adds a matchup between two participants, assessed by <typeparamref name="TAnalyzer"/>.
        /// </summary>
        /// <typeparam name="TAnalyzer">The analyzer that assesses this matchup, overriding the scenario and system defaults.</typeparam>
        /// <param name="initiator">The participant that strikes first.</param>
        /// <param name="target">The participant that is struck.</param>
        /// <param name="distance">The distance between the participants. Negative values are treated as 0.</param>
        /// <returns>The same creator, for chaining.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="initiator"/> or <paramref name="target"/> is <see langword="null"/>.</exception>
        public IEngagementScenarioCreator WithMatchup<TAnalyzer>(IEngagementParticipant initiator, IEngagementParticipant target, float distance = 0)
            where TAnalyzer : IEngagementMatchupAnalyzer
            => creator.WithMatchup(new EngagementMatchup(initiator, target, distance).WithAnalyzer<TAnalyzer>());

        /// <summary>
        /// Adds a matchup for each participant pair, all at the same distance.
        /// </summary>
        /// <param name="matchups">The initiator and target pairs.</param>
        /// <param name="distance">The distance used for every pair. Negative values are treated as 0.</param>
        /// <returns>The same creator, for chaining.</returns>
        public IEngagementScenarioCreator WithMatchups(IEnumerable<(IEngagementParticipant Initiator, IEngagementParticipant Target)> matchups, float distance = 0)
            => creator.WithMatchups(matchups.Select(matchup => new EngagementMatchup(matchup.Initiator, matchup.Target, distance)));

        /// <summary>
        /// Adds a matchup for each participant pair, all at the same distance and assessed by <typeparamref name="TAnalyzer"/>.
        /// </summary>
        /// <typeparam name="TAnalyzer">The analyzer that assesses these matchups, overriding the scenario and system defaults.</typeparam>
        /// <param name="matchups">The initiator and target pairs.</param>
        /// <param name="distance">The distance used for every pair. Negative values are treated as 0.</param>
        /// <returns>The same creator, for chaining.</returns>
        public IEngagementScenarioCreator WithMatchups<TAnalyzer>(IEnumerable<(IEngagementParticipant Initiator, IEngagementParticipant Target)> matchups, float distance = 0)
            where TAnalyzer : IEngagementMatchupAnalyzer
            => creator.WithMatchups(matchups.Select(matchup => new EngagementMatchup(matchup.Initiator, matchup.Target, distance).WithAnalyzer<TAnalyzer>()));

        /// <summary>
        /// Adds each matchup in order.
        /// </summary>
        /// <param name="matchups">The matchups to add.</param>
        /// <returns>The same creator, for chaining.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="matchups"/> is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">A matchup is missing its initiator or target, such as a <see langword="default"/> <see cref="EngagementMatchup"/>.</exception>
        public IEngagementScenarioCreator WithMatchups(IEnumerable<EngagementMatchup> matchups)
        {
            if (matchups is null)
            {
                throw new ArgumentNullException(nameof(matchups));
            }

            foreach (var matchup in matchups)
            {
                creator.WithMatchup(matchup);
            }

            return creator;
        }

        /// <summary>
        /// Adds each modifier as a scenario-wide modifier.
        /// </summary>
        /// <remarks>
        /// Follows the same rules as <see cref="IEngagementScenarioCreator.WithGlobalModifier(IEngagementModifier)"/>: only
        /// <see cref="EngagementModifierScope.Global"/> and <see cref="EngagementModifierScope.Entity"/> modifiers are kept, and any other scope is silently ignored.
        /// </remarks>
        /// <param name="modifiers">The modifiers to add.</param>
        /// <returns>The same creator, for chaining.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="modifiers"/>, or any modifier in it, is <see langword="null"/>.</exception>
        public IEngagementScenarioCreator WithGlobalModifiers(IEngagementModifier[] modifiers)
        {
            if (modifiers is null)
            {
                throw new ArgumentNullException(nameof(modifiers));
            }

            foreach (var m in modifiers)
            {
                creator.WithGlobalModifier(m);
            }

            return creator;
        }

        /// <summary>
        /// Runs the scenario's matchups once each, in the order they were added.
        /// </summary>
        /// <returns>The same creator, for chaining.</returns>
        public IEngagementScenarioCreator WithFixedEnumeration()
        {
            creator.WithEnumerator(matchups => new FixedEngagementEnumerator([.. matchups]));
            return creator;
        }
    }
}
