using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Internal;

internal class EngagementScenario(IEnumerable<EngagementMatchup> matchups, IEnumerable<IEngagementModifier> modifiers, EngagementProperties properties,
    Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator> enumeratorFactory) : IEngagementScenario
{
    #region IEngagementScenario

    public IEnumerable<IEngagementParticipant> Participants 
        => matchups.SelectMany(m => new IEngagementParticipant[] { m.Initiator, m.Target }).GroupBy(m => m).Select(participantGroup => participantGroup.First());

    public IEnumerable<IEngagementModifier> GlobalModifiers => modifiers;

    public EngagementProperties ExtraProperties => properties;

    public IEngagementMatchupEnumerator CreateEnumerator()
        => enumeratorFactory(matchups);

    #endregion
}
