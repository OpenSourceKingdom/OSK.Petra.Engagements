using OSK.Petra.Engagements.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Engagements.Ports;

public interface IEngagementScenarioCreator
{
    IEngagementScenarioCreator WithMatchup(EngagementMatchup matchup);

    IEngagementScenarioCreator WithGlobalModifier(EngagementModifier modifier);

    IEngagementScenarioCreator WithProperty<T>(EngagementProperty<T> property, T value);

    IEngagementScenarioCreator WithEnumerator(Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator> factory);
}
