namespace OSK.Petra.Engagements.Models;

public interface IEngagementMatchupModifier: IEngagementModifier
{
    void Modify(IEngagementMatchupContext context);
}
