using OSK.Petra.Engagements.Enumerators.Fixed;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace OSK.Petra.Engagements;

public static class EngagementScenarioCreatorExtensions
{
    extension(IEngagementScenarioCreator creator)
    {
        public IEngagementScenarioCreator WithMatchup<TAnalyzer>(EngagementParticipant initiator, EngagementParticipant target, float distance = 0)
            where TAnalyzer: IEngagementMatchupAnalyzer
            => creator.WithMatchup(new EngagementMatchup(initiator, target, distance).WithAnalyzer<TAnalyzer>());

        public IEngagementScenarioCreator WithMatchup(EngagementParticipant initiator, EngagementParticipant target, float distance = 0)
            => creator.WithMatchup(new(initiator, target, distance));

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

        public IEngagementScenarioCreator WithGlobalModiifers(EngagementModifier[] modifiers)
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
