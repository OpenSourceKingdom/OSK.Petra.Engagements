using OSK.Petra.Engagements.Models;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Ports;

public interface IEngagementScenario
{
    IEnumerable<IEngagementParticipant> Participants { get; }

    IEnumerable<IEngagementModifier> GlobalModifiers { get; }

    EngagementProperties ExtraProperties { get; }

    IEngagementMatchupEnumerator CreateEnumerator();
}
