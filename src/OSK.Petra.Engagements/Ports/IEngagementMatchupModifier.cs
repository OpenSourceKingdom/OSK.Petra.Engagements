using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.Ports;

public interface IEngagementMatchupModifier
{
    void Modify(IEngagementMatchupContext context);
}
