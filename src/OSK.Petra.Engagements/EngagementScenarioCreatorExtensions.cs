using OSK.Petra.Engagements.Enumerators.Fixed;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements;

public static class EngagementScenarioCreatorExtensions
{
    extension(IEngagementScenarioCreator creator)
    {
        public IEngagementScenarioCreator WithMatchup(IDamageSource initiator, IDamageMitigator target, float distance = 0)
            => creator.WithMatchup(new(new EngagementParticipant(0, [initiator]), new EngagementParticipant(1, [target]), distance));

        public IEngagementScenarioCreator WithMatchup<TAnalyzer>(IDamageSource initiator, IDamageMitigator target, float distance = 0)
            where TAnalyzer : IEngagementMatchupAnalyzer
            => creator.WithMatchup(new EngagementMatchup(new EngagementParticipant(0, [initiator]), new EngagementParticipant(1, [target]), distance).WithAnalyzer<TAnalyzer>());

        public IEngagementScenarioCreator WithMatchups(IEnumerable<(IDamageSource Initiator, IDamageMitigator Target)> matchups, float distance = 0)
            => creator.WithMatchups(matchups.Select(matchup => new EngagementMatchup(new EngagementParticipant(0, [matchup.Initiator]), new EngagementParticipant(1, [matchup.Target]), distance)));

        public IEngagementScenarioCreator WithMatchups<TAnalyzer>(IEnumerable<(IDamageSource Initiator, IDamageMitigator Target)> matchups, float distance = 0)
            where TAnalyzer : IEngagementMatchupAnalyzer
            => creator.WithMatchups(matchups.Select(matchup 
                => new EngagementMatchup(new EngagementParticipant(0, [matchup.Initiator]), new EngagementParticipant(1, [matchup.Target]), distance).WithAnalyzer<TAnalyzer>()));

        public IEngagementScenarioCreator WithMatchup(IEngagementParticipant initiator, IEngagementParticipant target, float distance = 0)
            => creator.WithMatchup(new(initiator, target, distance));
        public IEngagementScenarioCreator WithMatchup<TAnalyzer>(IEngagementParticipant initiator, IEngagementParticipant target, float distance = 0)
            where TAnalyzer : IEngagementMatchupAnalyzer
            => creator.WithMatchup(new EngagementMatchup(initiator, target, distance).WithAnalyzer<TAnalyzer>());

        public IEngagementScenarioCreator WithMatchups(IEnumerable<(IEngagementParticipant Initiator, IEngagementParticipant Target)> matchups, float distance = 0)
            => creator.WithMatchups(matchups.Select(matchup => new EngagementMatchup(matchup.Initiator, matchup.Target, distance)));

        public IEngagementScenarioCreator WithMatchups<TAnalyzer>(IEnumerable<(IEngagementParticipant Initiator, IEngagementParticipant Target)> matchups, float distance = 0)
            where TAnalyzer : IEngagementMatchupAnalyzer
            => creator.WithMatchups(matchups.Select(matchup => new EngagementMatchup(matchup.Initiator, matchup.Target, distance).WithAnalyzer<TAnalyzer>()));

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

        public IEngagementScenarioCreator WithGlobalModiifers(IEngagementModifier[] modifiers)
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

        public IEngagementScenarioCreator WithFixedEnumeration()
        {
            creator.WithEnumerator(matchups => new FixedEngagementEnumerator([.. matchups]));
            return creator;
        }
    }
}
