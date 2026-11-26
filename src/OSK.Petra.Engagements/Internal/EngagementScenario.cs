using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OSK.Petra.Engagements.Internal;

internal class EngagementScenario(IEnumerable<EngagementMatchup> matchups, IEnumerable<EngagementModifier> modifiers, EngagementProperties properties,
    Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator> enumeratorFactory) : IEngagementScenario
{
    #region IEngagementScenario

    public IEnumerable<EngagementParticipant> Participants 
        => matchups.SelectMany(m => new EngagementParticipant[] { m.Initiator, m.Target }).GroupBy(m => m.Entity).Select(entityGroup => entityGroup.First());

    public IEnumerable<EngagementModifier> GlobalModifiers => modifiers;

    public EngagementProperties ExtraProperties => properties;

    public IEngagementMatchupEnumerator CreateEnumerator()
        => enumeratorFactory(matchups);

    #endregion
}
