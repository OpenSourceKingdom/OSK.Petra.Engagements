using OSK.Petra.Engagements.Models;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Ports;

public interface IEngagementScenario
{
    IEnumerable<EngagementParticipant> Participants { get; }

    IEnumerable<EngagementModifier> GlobalModifiers { get; }

    EngagementProperties ExtraProperties { get; }

    IEngagementMatchupEnumerator CreateEnumerator();
}
